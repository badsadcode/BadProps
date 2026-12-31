using System.Numerics;

namespace BadProps.Core;

/// <summary>A band with a colour. <paramref name="End"/> is what shows where the material is cut across, like the end of a beam.</summary>
/// <param name="Tint">sRGB, multiplied with the band.</param>
public sealed record Finish(Band Band, Vector3 Tint, Band? End = null)
{
    public Finish Shade(float by) => this with { Tint = Tint * by };
}

/// <summary>
/// What a definition gets to build with: the wishes of the recipe, the materials that suit them, shapes and ready-made parts.
/// It runs once per level of detail with the same random numbers. Shapes take care of the level themselves.
/// </summary>
public sealed partial class Maker
{
    internal sealed class Node(string name, Vector3 pivot, Motion? motion)
    {
        public string Name { get; } = name;
        public Vector3 Pivot { get; set; } = pivot;
        public Motion? Motion { get; } = motion;
        public List<Vector3> Positions { get; } = [];
        public List<Vector3> Normals { get; } = [];
        public List<Vector2> Uvs { get; } = [];
        /// <summary>Linear.</summary>
        public List<Vector3> Colors { get; } = [];
        public List<byte> Bands { get; } = [];
        public List<int> Indices { get; } = [];
        /// <summary>A light that a game can put out by hiding the node.</summary>
        public bool Glows { get; init; }
        /// <summary>A flat place for a sign: its size in metres and its rectangle on the band.</summary>
        public Label? Label { get; init; }
        /// <summary>For a broken piece: its share of the weight.</summary>
        public float Share { get; init; }
        /// <summary>The moving part that carries it along, like the door that a sign is on.</summary>
        public Node? On { get; set; }
    }

    private readonly PropRecipe _recipe;
    private readonly ulong _key;
    private float _diagonal;
    private Node _node = new("body", default, null);
    private Matrix4x4 _transform = Matrix4x4.Identity;
    private bool _keepAll;
    /// <summary>Cut edges and round sides on every piece from close by, however thin it is. For things that a player holds in front of the camera.</summary>
    internal bool Fine { get; set; }
    /// <summary>How far the shade in corners reaches, compared to other props.</summary>
    internal float Reach { get; set; } = 1;

    internal List<Node> Nodes { get; } = [];
    internal List<Use> Uses { get; } = [];
    internal List<Shelfspace> Shelves { get; } = [];
    internal List<Solid> Solids { get; } = [];
    internal List<Anchor> Anchors { get; } = [];
    internal Physics? Physics { get; private set; }
    /// <summary>Asks for the broken version: a few closed pieces, each built inside <see cref="Piece"/>.</summary>
    public bool Broken { get; }

    internal Maker(PropRecipe recipe, Vector3 size, int level, bool broken = false)
    {
        (_recipe, Size, Level, Broken) = (recipe, size, level, broken);
        _key = Rng.Key(recipe.Seed, recipe.Type);
        _diagonal = size.Length();
        Nodes.Add(_node);
        ChooseMaterials();
    }

    /// <summary>0 from close by, 2 from far away.</summary>
    public int Level { get; }
    public bool Close => Level == 0;
    /// <summary>Close by, with every board and edge.</summary>
    public bool Rich => Level == 0 && _recipe.Detail == Detail.Rich;

    // ---------------------------------------------------------------- the recipe

    /// <summary>Width, height and depth it may fill, already within the limits of the type.</summary>
    public Vector3 Size { get; }
    public float W => Size.X;
    public float H => Size.Y;
    public float D => Size.Z;
    public Era Era => _recipe.Era;
    public Mount Mount => _recipe.Mount;
    public float Wealth => _recipe.Wealth;
    public float Wear => _recipe.Age;
    /// <summary>Uneven and out of true. Shapes see to most of it themselves.</summary>
    public bool Rustic => _recipe.Look != Look.Neat;
    /// <summary>Rustic and far from straight. <see cref="Wonk"/> bends the prop as a whole.</summary>
    public bool Stylized => _recipe.Bent;
    public Chimney? Chimney => _recipe.Chimney;

    /// <summary>Random numbers for one purpose, the same at every level of detail.</summary>
    public Rng Random(string purpose) => new(Rng.Key(_key, purpose));

    public float Number(string key) => float.Parse(_recipe[key], System.Globalization.CultureInfo.InvariantCulture);
    public bool On(string key) => _recipe[key] == "yes";

    /// <summary>The chosen option, or one that suits the wealth if none was chosen.</summary>
    public string Choice(string key)
    {
        if (_recipe[key] is var chosen and not ChoiceSetting.Auto) return chosen;
        var options = _recipe.Definition.Settings.OfType<ChoiceSetting>().First(s => s.Key == key).Options;
        var suitable = options.Where(o => Wealth >= o.From && Wealth <= o.To).ToList();
        return Random(key).Pick(suitable.Count > 0 ? suitable : [.. options]).Id;
    }

    /// <summary>Nobody chose, so the prop may decide by its size.</summary>
    public bool IsOpen(string key) => _recipe[key] == ChoiceSetting.Auto;

    private bool Has(string key) => _recipe.Definition.Settings.Any(s => s.Key == key);

    // ---------------------------------------------------------------- placing

    /// <summary>Everything built inside is moved by <paramref name="place"/>.</summary>
    public void At(Matrix4x4 place, Action build)
    {
        var before = _transform;
        _transform = place * before;
        build();
        _transform = before;
    }

    public void At(float x, float y, float z, Action build) => At(Matrix4x4.CreateTranslation(x, y, z), build);

    /// <summary>What is built inside becomes <paramref name="by"/> times as large, together with its texture. For coarser weaving than the bands have.</summary>
    public void Enlarged(float by, Action build)
    {
        float before = _diagonal;
        _diagonal /= by;
        At(Matrix4x4.CreateScale(by), build);
        _diagonal = before;
    }

    /// <summary>Both on the left, with -1, and on the right, with 1.</summary>
    public static void Sides(Action<int> build) { build(-1); build(1); }

    /// <summary>What is built inside is drawn at every level, however small it is.</summary>
    public void Always(Action build)
    {
        bool before = _keepAll;
        _keepAll = true;
        build();
        _keepAll = before;
    }

    /// <summary>A part that turns around a hinge, like a lid or a door, up to <paramref name="max"/> degrees.</summary>
    /// <param name="open">How far it is open in the exported file, from 0 to 1.</param>
    public void Hinged(string name, Vector3 hinge, Vector3 axis, float max, float open, Action build) => Part(name, hinge, new Motion(Vector3.Normalize(Vector3.TransformNormal(axis, _transform)), max, max * open), build);

    /// <summary>A part that slides, like a drawer, up to <paramref name="max"/> metres.</summary>
    public void Sliding(string name, Vector3 origin, Vector3 axis, float max, float open, Action build) => Part(name, origin, new Motion(Vector3.Normalize(Vector3.TransformNormal(axis, _transform)), max, max * open, true), build);

    /// <summary>A part a game may want to hide or replace, like a flame.</summary>
    public void Loose(string name, Vector3 origin, Action build) => Part(name, origin, null, build);

    /// <summary>A lamp or screen that is on. It covers what is there when it is off, so a game puts it out by hiding the node.</summary>
    public void Glowing(string name, Vector3 origin, Action build)
    {
        if (!Broken) Build(new(name, Vector3.Transform(origin, _transform), null) { Glows = true }, () => Always(build));
    }

    /// <summary>A flat blank place where a game can put a sign, label or poster. A node of its own, with a rectangle of the texture that nothing else uses.</summary>
    /// <param name="foot">Its lower edge from left to right. More than two points go around something.</param>
    public void Blank(string name, Vector3 up, params Vector3[] foot)
    {
        if (Level == 2 || Broken) return;
        float width = foot.Zip(foot.Skip(1), Vector3.Distance).Sum(), across = MathF.Min(width / up.Length() * Bands.Blank.Rows / Atlas.Width, 1);
        Build(new(name, Vector3.Transform((foot[0] + foot[^1] + up) / 2, _transform), null) { Label = new(new(width, up.Length()), across) }, () => Always(() =>
        {
            float from = 0;
            for (int i = 1; i < foot.Length; i++) { float to = from + Vector3.Distance(foot[i - 1], foot[i]) / width * across; Picture(new(Bands.Blank, Vector3.One), foot[i - 1], foot[i] - foot[i - 1], up, from, to); from = to; }
        }));
    }

    /// <summary>A closed piece of the broken version. Its origin comes to lie in its middle.</summary>
    /// <param name="share">How heavy it is compared to the other pieces.</param>
    public void Piece(string name, float share, Action build)
    {
        var node = new Node(name, default, null) { Share = share };
        Build(node, () => Always(build));
        node.Pivot = (node.Positions.Aggregate(Vector3.Min) + node.Positions.Aggregate(Vector3.Max)) / 2;
    }

    private void Part(string name, Vector3 pivot, Motion? motion, Action build)
    {
        // Nothing moves any more once it is broken: the part belongs to the piece that it is on.
        if (Broken) build(); else Build(new(name, Vector3.Transform(pivot, _transform), motion), build);
    }

    private void Build(Node node, Action build)
    {
        var before = _node;
        node.On = before == Nodes[0] ? null : before;
        _node = node;
        Nodes.Add(node);
        build();
        _node = before;
    }

    // ---------------------------------------------------------------- what games need to know

    public void Use(string kind, Vector3 at, Vector3? facing = null) => Uses.Add(new(kind, Vector3.Transform(at, _transform), facing is { } f ? Vector3.TransformNormal(f, _transform) : null));
    /// <summary>Where a hand holds a tool: <paramref name="kind"/> is grip for the first hand and support for the second. The working side is at <paramref name="facing"/>.</summary>
    public void Grip(string kind, Vector3 at, Vector3 facing, Vector3 up) => Uses.Add(new(kind, Vector3.Transform(at, _transform), Vector3.TransformNormal(facing, _transform), Up: Vector3.TransformNormal(up, _transform)));
    /// <summary>A light source: <paramref name="kind"/> is light for candles and lamps, fire for a hearth.</summary>
    public void Shine(string kind, Vector3 at, Vector3 color, float range, Vector3? facing = null) => Uses.Add(new(kind, Vector3.Transform(at, _transform), facing is { } f ? Vector3.TransformNormal(f, _transform) : null, color, range));
    /// <summary>Room for smaller things to stand on, <paramref name="clear"/> metres high.</summary>
    public void Holds(Vector3 at, float width, float depth, float clear) => Shelves.Add(new(Vector3.Transform(at, _transform), new(width, depth), clear));
    /// <summary>What it weighs and is made of.</summary>
    public void Weighs(float mass, Material material, bool @fixed = false, bool floats = false, Hazard hazard = Hazard.None) => Physics = new(mass, material, @fixed, floats, hazard);
    /// <summary>Where a cable can be hooked, and the way it may pull there.</summary>
    public void Anchor(Vector3 at, Vector3 way) => Anchors.Add(new(Vector3.Transform(at, _transform), Vector3.Normalize(Vector3.TransformNormal(way, _transform))));
    /// <summary>A box to bump into. Without any, the whole prop is one box.</summary>
    /// <param name="moves">It belongs to the moving part that is being built, and moves with it.</param>
    public void Bump(Vector3 min, Vector3 max, bool round = false, bool moves = false)
    {
        Vector3 low = new(float.MaxValue), high = new(float.MinValue);
        for (int i = 0; i < 8; i++)
        {
            var p = Vector3.Transform(new((i & 1) == 0 ? min.X : max.X, (i & 2) == 0 ? min.Y : max.Y, (i & 4) == 0 ? min.Z : max.Z), _transform);
            (low, high) = (Vector3.Min(low, p), Vector3.Max(high, p));
        }
        Solids.Add(new(low, high, round, moves ? _node.Name : ""));
    }

    // ---------------------------------------------------------------- the smallest pieces

    /// <summary>Whether something of this size can still be seen at this level.</summary>
    private bool Visible(float longest, float middle) => _keepAll || Level switch
    {
        0 => true,
        1 => longest > _diagonal * 0.075f && middle > _diagonal * 0.008f,
        _ => longest > _diagonal * 0.20f && middle > _diagonal * 0.022f,
    };

    /// <summary>Like a cup on a big table.</summary>
    private bool Small(float radius) => !(Fine && Close) && radius < _diagonal * 0.045f;

    /// <summary>How many sides something round has at this level. A cup on a big table needs fewer than a cup alone.</summary>
    private int Round(int sides, float radius) => sides <= 4 ? sides : Level switch { 0 => sides < 7 ? sides : Math.Max(6, (int)MathF.Ceiling(sides * (Small(radius) ? 0.7f : 0.85f) * (Rich ? 1.18f : 1))), 1 => Math.Max(5, (int)MathF.Ceiling(sides * 0.6f)), _ => Math.Max(4, (int)MathF.Ceiling(sides * 0.4f)) };

    /// <summary>A little lighter or darker, so that no two boards are the same.</summary>
    private Vector3 Varied(Finish f, Vector3 place) => f.Tint * (1 + (Rng.At(Vector3.Transform(place, _transform), 3) - 0.5f) * 0.16f);

    private int Vertex(Finish f, Vector3 position, Vector3 normal, Vector2 uv, Vector3 tint, Band? band = null)
    {
        _node.Positions.Add(Vector3.Transform(position, _transform));
        _node.Normals.Add(Geo.Normal(Vector3.TransformNormal(normal, _transform)));
        // The old boards in the texture are not all as wide.
        _node.Uvs.Add(Rustic && (band ?? f.Band) == Core.Bands.Boards ? uv with { Y = Core.Bands.Uneven(uv.Y) } : uv);
        _node.Colors.Add(MeshData.Linear(tint));
        _node.Bands.Add((byte)(band ?? f.Band).Index);
        return _node.Positions.Count - 1;
    }

    private void Triangle(int a, int b, int c)
    {
        Vector3 pa = _node.Positions[a], pb = _node.Positions[b], pc = _node.Positions[c];
        if (Vector3.Cross(pb - pa, pc - pa).LengthSquared() < 1e-14f) return;
        _node.Indices.Add(a); _node.Indices.Add(b); _node.Indices.Add(c);
    }

    /// <summary>Joins four corners, turned towards <paramref name="outside"/>.</summary>
    private void Quad(int a, int b, int c, int d, Vector3 outside)
    {
        var n = Vector3.Cross(_node.Positions[c] - _node.Positions[a], _node.Positions[d] - _node.Positions[b]);
        if (Vector3.Dot(n, Vector3.TransformNormal(outside, _transform)) < 0) (b, d) = (d, b);
        Triangle(a, b, c);
        Triangle(a, c, d);
    }
}
