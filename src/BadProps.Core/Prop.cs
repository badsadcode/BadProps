using System.Numerics;

namespace BadProps.Core;

/// <summary>A piece of a prop that is a node of its own in the exported file.</summary>
/// <param name="Mesh">Around the pivot, not turned.</param>
/// <param name="Pivot">Where the hinge is, in the prop's coordinates.</param>
public sealed record PropPart(string Name, MeshData Mesh, Vector3 Pivot, Motion? Motion)
{
    /// <summary>A light that is on. Hiding the part puts it out.</summary>
    public bool Glows { get; init; }
    /// <summary>A flat place for a sign.</summary>
    public Label? Label { get; init; }
    /// <summary>The part that carries it along, like the door that a sign is on.</summary>
    public PropPart? On { get; init; }
    /// <summary>Where the part is when it has moved this far; the exported position if left out.</summary>
    public Matrix4x4 Place(float? value = null) => Place(p => p == this ? value : null);
    /// <summary>The same if what carries it may have moved too.</summary>
    /// <param name="moved">How far a part has moved. Null for the exported position.</param>
    public Matrix4x4 Place(Func<PropPart, float?> moved)
    {
        var turned = Motion?.At(moved(this) ?? Motion.Rest) ?? Matrix4x4.Identity;
        return On is null ? turned * Matrix4x4.CreateTranslation(Pivot) : turned * Matrix4x4.CreateTranslation(Pivot - On.Pivot) * On.Place(moved);
    }
}

/// <summary>A flat place for a sign.</summary>
/// <param name="Size">Width and height in metres.</param>
/// <param name="Across">It shows the band <see cref="Bands.Blank"/> from its left edge to here.</param>
public sealed record Label(Vector2 Size, float Across);

/// <param name="Until">Distance in metres up to which it is meant. Past the last one the prop is too small to matter.</param>
public sealed record PropLevel(IReadOnlyList<PropPart> Parts, float Until)
{
    public int Triangles => Parts.Sum(p => p.Mesh.Triangles);
}

/// <summary>A finished prop. <see cref="Generate"/> makes the same one from the same recipe every time.</summary>
public sealed class Prop
{
    public const int LevelCount = 3;

    public PropRecipe Recipe { get; }
    public PropType Type => Recipe.Definition;
    public IReadOnlyList<PropLevel> Levels { get; }
    public IReadOnlyList<Use> Uses { get; }
    public IReadOnlyList<Shelfspace> Shelves { get; }
    public IReadOnlyList<Solid> Solids { get; }
    public IReadOnlyList<Band> Bands { get; }
    /// <summary>For the types that have it so far.</summary>
    public Physics? Physics { get; }
    /// <summary>What is left when it breaks, if it can.</summary>
    public IReadOnlyList<Shard> Broken { get; } = [];
    /// <summary>What it really fills, with everything closed.</summary>
    public (Vector3 Min, Vector3 Max) Bounds { get; }
    /// <summary>What the user should know, in plain words.</summary>
    public IReadOnlyList<string> Notes { get; }

    public static Prop Generate(PropRecipe recipe) => new(recipe.Checked());

    /// <summary>For pictures: the pieces of the broken version, moved apart.</summary>
    public Prop InPieces()
    {
        if (Broken.Count == 0) throw new ArgumentException($"{Type.Label}: this type does not break.");
        var middle = (Bounds.Min + Bounds.Max) / 2;
        var parts = Broken.Select(s => s.Part with { Pivot = s.Part.Pivot + (s.Part.Pivot - middle) * 0.35f }).ToList();
        return new(this, parts);
    }

    private Prop(Prop whole, List<PropPart> parts)
    {
        (Recipe, Uses, Shelves, Solids, Bands, Notes) = (whole.Recipe, [], [], [], whole.Bands, []);
        Levels = [.. whole.Levels.Select(l => new PropLevel(parts, l.Until))];
        var all = parts.SelectMany(p => p.Mesh.Vertices.Select(v => v.Position + p.Pivot)).ToList();
        Bounds = (all.Aggregate(Vector3.Min), all.Aggregate(Vector3.Max));
    }

    private Prop(PropRecipe recipe)
    {
        Recipe = recipe;
        var notes = new List<string>();
        var size = Type.Fit(recipe.Size);
        // Too small a place: made at the smallest size that works and shrunk as a whole.
        float shrink = MathF.Min(1, MathF.Min(recipe.Size.X / size.X, MathF.Min(recipe.Size.Y / size.Y, recipe.Size.Z / size.Z)));
        if (shrink < 0.999f) notes.Add($"The place is smaller than a {Type.Label.ToLowerInvariant()} should be, so it was shrunk to {shrink:P0}.");
        if (recipe.Size.X > size.X * 1.001f || recipe.Size.Y > size.Y * 1.001f || recipe.Size.Z > size.Z * 1.001f) notes.Add($"It does not fill the whole place: the largest {Type.Label.ToLowerInvariant()} is {Type.Max.X} x {Type.Max.Y} x {Type.Max.Z} m.");

        var levels = new List<PropLevel>();
        Maker? first = null;
        Wonk? wonk = null;
        for (int level = 0; level < LevelCount; level++)
        {
            var maker = new Maker(recipe, size, level);
            Type.Make(maker);
            first ??= maker;
            if (recipe.Bent) (wonk ??= Wonk.For(recipe, size, maker)).Bend(maker);
            float diagonal = size.Length() * shrink;
            levels.Add(new(Finish(maker, shrink), diagonal * level switch { 0 => 6, 1 => 20, _ => 130 }));
        }
        Levels = levels;
        Uses = [.. first!.Uses.Select(u => u with { At = u.At * shrink })];
        Shelves = [.. first.Shelves.Select(s => new Shelfspace(s.At * shrink, s.Size * shrink, s.Clear * shrink))];
        Bands = [.. levels.SelectMany(l => l.Parts).SelectMany(p => p.Mesh.Bands).Distinct().Order().Select(b => Core.Bands.All[b])];

        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        foreach (var part in levels[0].Parts) foreach (var v in part.Mesh.Vertices) { var p = v.Position + part.Pivot; (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p)); }
        Bounds = (min, max);
        Solids = first.Solids.Count > 0 ? [.. first.Solids.Select(s => s with { Min = s.Min * shrink, Max = s.Max * shrink })] : [new Solid(min, max)];
        Notes = notes;
        Physics = first.Physics is { } p0 ? p0 with { Mass = p0.Mass * MathF.Pow(shrink, 3), Anchors = [.. first.Anchors.Select(a => a with { At = a.At * shrink })] } : null;
        if (!Type.Breaks) return;

        var broken = new Maker(recipe, size, 0, true);
        Type.Make(broken);
        wonk?.Bend(broken);
        var shares = broken.Nodes.Where(n => n.Indices.Count > 0).Select(n => n.Share).ToList();
        Broken = [.. Finish(broken, shrink).Zip(shares).Select(p => new Shard(p.First, p.First.Mesh.Vertices.Select(v => v.Position).Aggregate(Vector3.Max) - p.First.Mesh.Vertices.Select(v => v.Position).Aggregate(Vector3.Min), (Physics?.Mass ?? 0) * p.Second / shares.Sum()))];
        // The pieces may show what is hidden while it is whole.
        Bands = [.. Bands.Concat(Broken.SelectMany(s => s.Part.Mesh.Bands).Select(b => Core.Bands.All[b])).Distinct().OrderBy(b => b.Index)];
    }

    /// <summary>Adds shade and dirt, and gathers what needs no node of its own.</summary>
    private List<PropPart> Finish(Maker maker, float shrink)
    {
        var recipe = Recipe;
        var nodes = maker.Nodes.Where(n => n.Indices.Count > 0).ToList();
        var body = Triangles(maker.Nodes[0]).ToList();
        float reach = Math.Clamp(maker.Size.Length() * 0.22f, 0.05f, 0.4f) * maker.Reach;
        var parts = new List<PropPart>();
        foreach (var node in nodes)
        {
            // Something that moves throws no shadow on the rest: it would stay there when the lid is open.
            var blockers = node == maker.Nodes[0] ? body : node.Motion is null ? [.. body, .. Triangles(node)] : Triangles(node).ToList();
            var missing = Occlusion.Of(node.Positions, node.Normals, blockers, reach, Ground);
            var vertices = new Vertex[node.Positions.Count];
            for (int i = 0; i < vertices.Length; i++)
            {
                missing[i] *= Core.Bands.All[node.Bands[i]].Shade;
                var at = node.Positions[i];
                var color = node.Colors[i];
                if (!Core.Bands.All[node.Bands[i]].Glows)
                {
                    float low = recipe.Mount == Mount.Floor ? 1 - Geo.Smooth(0, 0.3f, at.Y) : 0, dirt = recipe.Age * (0.10f + 0.55f * low + 0.6f * missing[i]);
                    color *= MathF.Max(0.12f, MathF.Pow(1 - missing[i], 1.35f)) * Vector3.Lerp(Vector3.One, new(0.50f, 0.42f, 0.33f), MathF.Min(dirt, 0.8f));
                }
                vertices[i] = new((at - node.Pivot) * shrink, node.Normals[i], node.Uvs[i], MeshData.Pack(color));
            }
            parts.Add(new(node.Name, new(vertices, [.. node.Bands], [.. node.Indices]), node.Pivot * shrink, node.Motion is { Slides: true } slide ? slide with { Max = slide.Max * shrink, Rest = slide.Rest * shrink } : node.Motion) 
            {
                Glows = node.Glows, Label = node.Label is { } l ? l with { Size = l.Size * shrink } : null, On = node.On is { } on ? parts.FirstOrDefault(p => p.Name == on.Name) : null,
            });
        }
        // From afar nothing moves any more, and one mesh is one draw call. Only a light still has to go out.
        return maker.Level == 2 && parts.Count > 1 ? [Merge([.. parts.Where(p => !p.Glows)]), .. parts.Where(p => p.Glows).Select(p => p.On is null ? p : p with { On = null, Mesh = p.Mesh.Moved(p.Place() * Matrix4x4.CreateTranslation(-p.Pivot)) })] : parts;

        float Ground(Vector3 from, Vector3 ray) => recipe.Mount switch
        {
            Mount.Floor or Mount.Surface when ray.Y < -1e-4f => from.Y / -ray.Y,
            Mount.Wall when ray.Z < -1e-4f => from.Z / -ray.Z,
            _ => float.MaxValue,
        };
        static IEnumerable<(Vector3, Vector3, Vector3)> Triangles(Maker.Node n)
        {
            for (int i = 0; i < n.Indices.Count; i += 3) if (!Core.Bands.All[n.Bands[n.Indices[i]]].Holes) yield return (n.Positions[n.Indices[i]], n.Positions[n.Indices[i + 1]], n.Positions[n.Indices[i + 2]]);
        }
    }

    /// <summary>All parts in one, as they stand in the exported file.</summary>
    public static PropPart Merge(IReadOnlyList<PropPart> parts) => new("body", MeshData.Join([.. parts.Select(p => p.Mesh.Moved(p.Place()))]), default, null);
}
