using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BadProps.Core;

public enum Textures
{
    /// <summary>In every file, with only the bands it needs.</summary>
    Inside,
    /// <summary>One set of PNG files for the whole era beside the models, the same for every export.</summary>
    Shared,
}

public sealed record ExportOptions
{
    /// <summary>Lids, doors and flames as nodes of their own. Without, the whole prop is one mesh and one draw call.</summary>
    public bool MovingParts { get; init; } = true;
    /// <summary>The two coarser models.</summary>
    public bool Levels { get; init; } = true;
    public bool Collision { get; init; } = true;
    /// <summary>Puts the collision into the model, under names that Godot turns into a static body.</summary>
    public bool Godot { get; init; }
    public Textures Textures { get; init; }
    /// <summary>A model with the pieces of what can break.</summary>
    public bool Broken { get; init; } = true;
    /// <summary>The origin in the middle of the prop instead of its base, for things that a game turns or stacks. The root node is moved, so what it says about itself still fits.</summary>
    public bool Middle { get; init; }
}

/// <summary>Writes GLB files. docs/prop-types.md describes what is in them.</summary>
public static class Exporter
{
    /// <summary>One prop as GLB files and a JSON file with its recipe. Returns the paths.</summary>
    public static List<string> Save(PropRecipe recipe, string folder, ExportOptions? options = null)
    {
        options ??= new();
        var prop = Prop.Generate(recipe);
        string name = recipe.FileName;
        var output = new Output(folder);
        var atlas = options.Textures == Textures.Shared ? Atlas.For(recipe.Era, recipe.Look) : Atlas.Of(recipe.Era, prop.Bands, recipe.Look);
        string? shared = options.Textures == Textures.Shared ? SaveAtlas(recipe.Era, recipe.Look, output) : null;
        Write(output, name, [(name, prop)], atlas, shared, options);
        var json = About(prop, options, name, atlas);
        output.Write(name + ".prop.json", Text(json));
        return output.Files;
    }

    /// <summary>All props of a set in one model per level, each a node at the origin with everything belonging to it below.</summary>
    public static List<string> Save(PropSet set, string folder, ExportOptions? options = null)
    {
        options ??= new();
        var props = set.Named().Select(p => (p.Id, Prop: Prop.Generate(p.Recipe))).ToList();
        var output = new Output(folder);
        var look = props[0].Prop.Recipe.Look;
        if (props.Any(p => Atlas.PaintedAs(p.Prop.Recipe.Look) != Atlas.PaintedAs(look))) throw new ArgumentException("Neat and old props are on different textures. Make a set of each.");
        var atlas = Atlas.Of(props.All(p => p.Prop.Recipe.Era == Era.SciFi) ? Era.SciFi : Era.Medieval, [.. props.SelectMany(p => p.Prop.Bands)], look);
        string? shared = null;
        if (options.Textures == Textures.Shared)
        {
            var eras = props.Select(p => p.Prop.Recipe.Era).Distinct().ToList();
            if (eras.Select(e => Atlas.For(e)).Select(a => a.Bands.Count + ":" + a.Bands[0].Name + a.Bands[^1].Name).Distinct().Count() > 1) throw new ArgumentException("Hand-made, factory-made and sci-fi props are on different shared textures. Export this set with its texture inside.");
            atlas = Atlas.For(eras[0], look);
            shared = SaveAtlas(eras[0], look, output);
        }
        Write(output, set.FileName, props, atlas, shared, options);
        var list = new JsonObject();
        foreach (var (id, prop) in props) list[id] = About(prop, options, null, atlas);
        output.Write(set.FileName + ".set.json", Text(new JsonObject { ["set"] = JsonNode.Parse(set.ToJson()), ["props"] = list }));
        return output.Files;
    }

    /// <summary>A recipe from a file that was saved or exported.</summary>
    public static PropRecipe LoadRecipe(string path)
    {
        string text = File.ReadAllText(path);
        try { if (JsonNode.Parse(text) is JsonObject o && o["recipe"] is { } recipe) return PropRecipe.FromNode(recipe); } catch (JsonException) { }
        return PropRecipe.FromJson(text);
    }

    public static PropSet LoadSet(string path)
    {
        string text = File.ReadAllText(path);
        try { if (JsonNode.Parse(text) is JsonObject o && o["set"] is { } set) return PropSet.FromJson(set.ToJsonString()); } catch (JsonException) { }
        return PropSet.FromJson(text);
    }

    private sealed class Output
    {
        private readonly string _folder;
        public List<string> Files { get; } = [];
        public Output(string folder) { _folder = folder; Directory.CreateDirectory(folder); }
        public void Write(string name, byte[] bytes) { string path = Path.Combine(_folder, name); File.WriteAllBytes(path, bytes); Files.Add(path); }
    }

    private static byte[] Text(JsonObject json) => Encoding.UTF8.GetBytes(json.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));

    private static string SaveAtlas(Era era, Look look, Output output)
    {
        string name = "badprops_" + (look != Look.Neat ? "rustic_" : "") + era switch { Era.Medieval or Era.Fantasy => "crafted", Era.SciFi => "scifi", _ => "factory" };
        var atlas = Atlas.For(era, look);
        output.Write(name + "_color.png", atlas.Color.ToPng());
        output.Write(name + "_normal.png", atlas.Normal.ToPng());
        output.Write(name + "_surface.png", atlas.Surface.ToPng());
        output.Write(name + "_glow.png", atlas.Glow.ToPng());
        return name;
    }

    private static void Write(Output output, string name, IReadOnlyList<(string Id, Prop Prop)> props, Atlas atlas, string? shared, ExportOptions options)
    {
        byte[]? color = null, normal = null, surface = null, glow = null;
        if (shared is null) (color, normal, surface, glow) = (atlas.Color.ToPng(), atlas.Normal.ToPng(), atlas.Surface.ToPng(), atlas.Glows ? atlas.Glow.ToPng() : null);
        for (int level = 0; level < (options.Levels ? Prop.LevelCount : 1); level++)
        {
            var glb = new Glb();
            var paint = Paint(glb);
            foreach (var (id, prop) in props)
            {
                var parts = prop.Levels[level].Parts;
                if (!options.MovingParts && parts.Count > 1) parts = [Prop.Merge(parts)];
                int root = glb.Node(NodeName(id), null, at: Origin(prop, options), extras: Extras(prop));
                var nodes = new Dictionary<string, int>();
                foreach (var part in parts)
                {
                    int mesh = glb.Mesh(props.Count > 1 ? $"{id}_{part.Name}" : part.Name, part.Mesh.On(atlas), paint(part.Mesh));
                    var (parent, at, turn) = Rest(part, root, nodes);
                    nodes[part.Name] = glb.Node(part.Name, parent, mesh, at, turn, part.Motion is { } motion ? new JsonObject { ["moves"] = Moves(motion) } : part.Glows ? new JsonObject { ["glows"] = true } : part.Label is { } label ? new JsonObject { ["label"] = Sign(label, atlas) } : null);
                }
                if (options is { Godot: true, Collision: true } && level == 0) Solids(glb, root, id, prop, "-convcolonly", nodes);
            }
            output.Write(level == 0 ? name + ".glb" : $"{name}_lod{level}.glb", glb.Build());
        }
        if (options.Broken && props.Any(p => p.Prop.Broken.Count > 0))
        {
            var glb = new Glb();
            var paint = Paint(glb);
            foreach (var (id, prop) in props.Where(p => p.Prop.Broken.Count > 0))
            {
                int root = glb.Node(NodeName(id), null, at: Origin(prop, options));
                foreach (var shard in prop.Broken) glb.Node(shard.Part.Name, root, glb.Mesh(props.Count > 1 ? $"{id}_{shard.Part.Name}" : shard.Part.Name, shard.Part.Mesh.On(atlas), paint(shard.Part.Mesh)), shard.Part.Pivot, extras: new JsonObject { ["mass"] = Kilos(shard.Mass), ["size"] = PropRecipe.Numbers(shard.Size) });
            }
            output.Write(name + "_broken.glb", glb.Build());
        }
        if (!options.Collision) return;
        var solids = new Glb();
        foreach (var (id, prop) in props) Solids(solids, solids.Node(NodeName(id), null, at: Origin(prop, options)), id, prop, "", []);
        output.Write(name + "_collision.glb", solids.Build());

        // Adds the textures and says which triangles get which material. Only what has holes needs a second one.
        Func<MeshData, IReadOnlyList<(int[], int?)>> Paint(Glb glb)
        {
            int? Picture(string kind, byte[]? png) => png is null && shared is null ? null : glb.Texture(kind, png, shared is null ? null : $"{shared}_{kind}.png");
            int one = Picture("color", color)!.Value, two = Picture("normal", normal)!.Value, three = Picture("surface", surface)!.Value;
            int? four = Picture("glow", glow), holes = null;
            int material = glb.Material(shared ?? "props", one, two, three, four);
            return mesh =>
            {
                bool Cut(int i) => Bands.All[mesh.Bands[mesh.Indices[i - i % 3]]].Holes;
                int[] cut = [.. mesh.Indices.Where((_, i) => Cut(i))];
                if (cut.Length == 0) return [(mesh.Indices, material)];
                holes ??= glb.Material((shared ?? "props") + "_holes", one, two, three, four, true);
                int[] rest = [.. mesh.Indices.Where((_, i) => !Cut(i))];
                return rest.Length == 0 ? [(cut, holes)] : [(rest, material), (cut, holes)];
            };
        }
    }

    private static JsonObject Extras(Prop prop)
    {
        var extras = new JsonObject { ["prop"] = Slot.Describe(prop) };
        if (prop.Physics is { } physics) extras["physics"] = Describe(physics);
        return extras;
    }

    private static float Kilos(float mass) => MathF.Round(mass, mass < 10 ? 2 : 1);

    private static JsonObject Describe(Physics p)
    {
        var json = new JsonObject { ["mass"] = Kilos(p.Mass), ["material"] = PropRecipe.Word(p.Material), ["fixed"] = p.Fixed, ["floats"] = p.Floats, ["hazard"] = PropRecipe.Word(p.Hazard) };
        if (p.Anchors.Count > 0) json["anchors"] = new JsonArray([.. p.Anchors.Select(a => (JsonNode)new JsonObject { ["at"] = PropRecipe.Numbers(a.At), ["way"] = PropRecipe.Numbers(a.Way) })]);
        return json;
    }

    /// <summary>Where a sign goes on the texture: left, top, right and bottom, from 0 to 1.</summary>
    private static JsonObject Sign(Label label, Atlas atlas)
    {
        Vector2 a = atlas.Map(Bands.Blank.Index, default), b = atlas.Map(Bands.Blank.Index, new(label.Across, 1));
        return new() { ["size"] = new JsonArray(PropRecipe.Round(label.Size.X), PropRecipe.Round(label.Size.Y)), ["uv"] = new JsonArray(MathF.Round(a.X, 6), MathF.Round(a.Y, 6), MathF.Round(b.X, 6), MathF.Round(b.Y, 6)) };
    }

    /// <summary>Godot takes the end of some names as an order: a wagon_wheel would become the wheel of a vehicle and lose what it says about itself.</summary>
    internal static string NodeName(string id) => _orders.Contains(id[(id.LastIndexOfAny(['_', '-', '$']) + 1)..].ToLowerInvariant()) && id.IndexOfAny(['_', '-', '$']) >= 0 ? id + "_prop" : id;

    private static readonly HashSet<string> _orders = ["wheel", "vehicle", "col", "colonly", "convcol", "convcolonly", "rigid", "navmesh", "occ", "occonly", "noimp", "loop", "cycle"];

    private static Vector3 Origin(Prop prop, ExportOptions options) => options.Middle ? -(prop.Bounds.Min + prop.Bounds.Max) / 2 : default;

    /// <summary>The node a part hangs below, and where it is there.</summary>
    private static (int Parent, Vector3 At, Quaternion Turn) Rest(PropPart part, int root, Dictionary<string, int> nodes)
    {
        int parent = root;
        var at = part.Pivot;
        if (part.On is { } on && nodes.TryGetValue(on.Name, out parent)) at -= on.Pivot;
        else if (part.On is not null) { Matrix4x4.Decompose(part.Place(), out _, out var whole, out at); return (root, at, whole); }
        return part.Motion switch
        {
            null => (parent, at, Quaternion.Identity),
            { Slides: true } m => (parent, at + m.Axis * m.Rest, Quaternion.Identity),
            { } m => (parent, at, Quaternion.CreateFromAxisAngle(m.Axis, Geo.Radians(m.Rest))),
        };
    }

    private static JsonObject Moves(Motion m) => new() { ["kind"] = m.Slides ? "slide" : "turn", ["axis"] = PropRecipe.Numbers(m.Axis), ["max"] = PropRecipe.Round(m.Max), ["rest"] = PropRecipe.Round(m.Rest) };

    /// <param name="nodes">The nodes of the moving parts, if the model has them. Their solids hang below them and are around the hinge.</param>
    private static void Solids(Glb glb, int root, string id, Prop prop, string suffix, Dictionary<string, int> nodes)
    {
        for (int i = 0; i < prop.Solids.Count; i++)
        {
            var s = prop.Solids[i];
            int parent = root;
            if (prop.Levels[0].Parts.FirstOrDefault(p => s.Part != "" && p.Name == s.Part) is { } part)
            {
                if (!nodes.TryGetValue(part.Name, out parent)) { var (on, at, turn) = Rest(part, root, nodes); parent = nodes[part.Name] = glb.Node(part.Name, on, null, at, turn); }
                s = s with { Min = s.Min - part.Pivot, Max = s.Max - part.Pivot };
            }
            Vector3 middle = (s.Min + s.Max) / 2, half = (s.Max - s.Min) / 2;
            int sides = s.Round ? 8 : 4;
            var ring = Enumerable.Range(0, sides).Select(k => s.Round ? new Vector2(MathF.Sin(MathF.Tau * k / 8), MathF.Cos(MathF.Tau * k / 8)) : new Vector2(k is 0 or 1 ? 1 : -1, k is 0 or 3 ? 1 : -1)).ToArray();
            Vertex[] points = [.. ring.Select(p => Point(p, -1)), .. ring.Select(p => Point(p, 1))];
            var indices = new List<int>();
            for (int k = 0; k < sides; k++) { int n = (k + 1) % sides; int[] quad = s.Round ? [k, n, n + sides, k, n + sides, k + sides] : [k, k + sides, n + sides, k, n + sides, n]; indices.AddRange(quad); }
            for (int k = 2; k < sides; k++) { int[] caps = s.Round ? [0, k, k - 1, sides, sides + k - 1, sides + k] : [0, k - 1, k, sides, sides + k, sides + k - 1]; indices.AddRange(caps); }
            glb.Node($"block_{i + 1}{suffix}", parent, glb.Mesh($"{id}_block_{i + 1}", points, [.. indices], null));

            Vertex Point(Vector2 p, int up) => new(middle + new Vector3(p.X * half.X, up * half.Y, p.Y * half.Z), Vector3.UnitY, default, 0);
        }
    }

    private static JsonObject About(Prop prop, ExportOptions options, string? file, Atlas atlas)
    {
        var levels = new JsonArray();
        for (int i = 0; i < (options.Levels ? Prop.LevelCount : 1); i++)
        {
            var level = new JsonObject { ["triangles"] = prop.Levels[i].Triangles, ["until"] = PropRecipe.Round(prop.Levels[i].Until) };
            if (file is not null) level.Insert(0, "model", i == 0 ? file + ".glb" : $"{file}_lod{i}.glb");
            levels.Add(level);
        }
        var json = new JsonObject { ["format"] = PropRecipe.Format, ["prop"] = Slot.Describe(prop), ["bounds"] = new JsonObject { ["min"] = PropRecipe.Numbers(prop.Bounds.Min), ["max"] = PropRecipe.Numbers(prop.Bounds.Max) }, ["levels"] = levels };
        var moving = prop.Levels[0].Parts.Where(p => p.Motion is not null).ToList();
        if (options.MovingParts && moving.Count > 0) { var parts = new JsonObject(); foreach (var p in moving) parts[p.Name] = Moves(p.Motion!); json["parts"] = parts; }
        if (prop.Physics is { } physics) json["physics"] = Describe(physics);
        if (options.MovingParts && prop.Levels[0].Parts.Where(p => p.Glows).Select(p => (JsonNode)p.Name).ToArray() is { Length: > 0 } glows) json["glows"] = new JsonArray(glows);
        if (options.MovingParts && prop.Levels[0].Parts.Where(p => p.Label is not null).ToList() is { Count: > 0 } signs) { var labels = new JsonObject(); foreach (var p in signs) labels[p.Name] = Sign(p.Label!, atlas); json["labels"] = labels; }
        if (options.Broken && prop.Broken.Count > 0)
        {
            var pieces = new JsonObject();
            foreach (var s in prop.Broken) pieces[s.Part.Name] = new JsonObject { ["at"] = PropRecipe.Numbers(s.Part.Pivot), ["size"] = PropRecipe.Numbers(s.Size), ["mass"] = Kilos(s.Mass) };
            json["broken"] = new JsonObject { ["pieces"] = pieces };
            if (file is not null) ((JsonObject)json["broken"]!).Insert(0, "model", file + "_broken.glb");
        }
        json["recipe"] = prop.Recipe.ToNode();
        return json;
    }
}
