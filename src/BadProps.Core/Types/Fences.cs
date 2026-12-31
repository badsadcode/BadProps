using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Fences of wire mesh. At each end stands half a post, so that two pieces make a whole one.</summary>
internal static class Fences
{
    private static readonly Setting[] Shared = [Setting.Choice("post", "Posts", new("steel", "Steel"), new("concrete", "Concrete", 0, 0.5f)), Setting.Choice("top", "On top", new("rail", "A rail"), new("barbed", "Barbed wire")), Setting.Switch("label", "Place for a sign", false)];

    public static readonly PropType Panel = new("chain_link_fence", "Chain-link fence", Category.Street)
    {
        About = "Goes on to the left and right. Tagged gate it has two leaves, tagged cut somebody has been here before.", Eras = [Era.Modern], Joins = true, Breaks = true,
        Size = new(3, 2.4f, 0.1f), Min = new(1, 1, 0.06f), Max = new(4, 4, 0.4f), Budget = 240,
        Settings = [Setting.Choice("kind", "Kind", new("panel", "Panel"), new("gate", "Gate", 2), new("cut", "Cut open", 2)), .. Shared, Setting.Number("open", "Gate open", 0, 0, 1, 0.05f, "Only for the gate")],
        Make = m =>
        {
            string kind = m.Choice("kind");
            float x = m.W / 2;
            m.Weighs(22 * m.W, Material.Metal, @fixed: true);
            Maker.Sides(s => m.Use("join", new(s * x, 0, 0), Vector3.UnitX * s));
            if (m.Broken) { Fallen(m); return; }
            if (kind == "gate") Gate(m); else Run(m, -x, x, kind == "cut");
            if (m.On("label") && kind != "gate") { float wide = MathF.Min(0.6f, m.W * 0.25f); m.Blank("label", new(0, wide * 0.66f, 0), new(-wide / 2, m.H * 0.56f, 0.02f), new(wide / 2, m.H * 0.56f, 0.02f)); }
        },
    };

    public static readonly PropType Corner = new("chain_link_corner", "Chain-link corner", Category.Street)
    {
        About = "Comes from the right (+X) and turns to the front (+Z). It meets the next pieces in the middle of these two sides of its place.", Eras = [Era.Modern], Joins = true, For = ("chain_link_fence", "corner"),
        Size = new(2, 2.4f, 2), Min = new(1, 1, 1), Max = new(4, 4, 4), Budget = 170,
        Settings = [Shared[0], Shared[1]],
        Make = m =>
        {
            float thick = Thick(m) / 2;
            m.Weighs(22 * (m.W + m.D) / 2, Material.Metal, @fixed: true);
            m.Block(Post(m), new(-thick, 0, -thick), new(thick, m.H, thick), 0.01f, Edges.AlongY, Faces.Bottom, 1);
            Run(m, 0, m.W / 2, false, true);
            m.At(Matrix4x4.CreateRotationY(-MathF.PI / 2), () => Run(m, 0, m.D / 2, false, true));
            m.Use("join", new(m.W / 2, 0, 0), Vector3.UnitX);
            m.Use("join", new(0, 0, m.D / 2), Vector3.UnitZ);
        },
    };

    private static Finish Post(Maker m) => m.Choice("post") == "concrete" ? Maker.Concrete : m.Painted(Bands.Paint, "grey");
    private static float Thick(Maker m) => m.Choice("post") == "concrete" ? 0.12f : 0.075f;
    private static Finish Mesh { get; } = new(Bands.ChainLink, Vector3.One);
    /// <summary>Where the mesh ends.</summary>
    private static float Top(Maker m) => m.Choice("top") == "barbed" ? m.H - MathF.Min(0.36f, m.H * 0.18f) : m.H - 0.05f;

    /// <summary>From <paramref name="x0"/> to <paramref name="x1"/>, with half a post inside each end.</summary>
    /// <param name="corner">At its beginning stands a post already.</param>
    private static void Run(Maker m, float x0, float x1, bool cut, bool corner = false)
    {
        float half = Thick(m) / 2, deep = MathF.Min(half, m.D / 2), top = Top(m), a = x0 + half, b = x1 - half;
        if (!corner) m.Block(Post(m), new(x0, 0, -deep), new(a, m.H, deep), 0, Edges.None, Faces.Bottom, 1);
        m.Block(Post(m), new(b, 0, -deep), new(x1, m.H, deep), 0, Edges.None, Faces.Bottom, 1);
        var steel = Maker.Steel.Shade(0.75f);
        if (m.Level < 2) m.Always(() =>
        {
            if (m.Choice("top") == "rail") m.Tube(steel, [new(a, top + 0.02f, 0), new(b, top + 0.02f, 0)], 0.022f, 5);
            else foreach (float t in (float[])[0.02f, 0.5f, 0.92f]) m.Tube(Maker.Rust, [new(a, Geo.Lerp(top, m.H, t), 0), new((a + b) / 2, Geo.Lerp(top, m.H, t) - 0.015f, 0), new(b, Geo.Lerp(top, m.H, t), 0)], t < 0.1f ? 0.009f : 0.007f, 3);
        });
        else m.Always(() => m.Block(steel, new(a, top, -0.02f), new(b, top + 0.04f, 0.02f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Bottom, 0));
        if (!cut)
        {
            m.BothFaces(Mesh, new(a, 0.03f, 0), new(b, 0.03f, 0), new(b, top, 0), new(a, top, 0));
            m.Bump(new(x0, 0, -deep), new(x1, m.H, deep));
            return;
        }
        // A slit from the ground up, with its two sides bent away.
        float middle = Geo.Lerp(a, b, 0.5f + m.Random("cut").Around(0.12f)), high = MathF.Min(1.25f, top * 0.7f), wide = MathF.Min(0.42f, (b - a) * 0.2f), low = 0.03f;
        Vector3 tip = new(middle, high, 0);
        m.BothFaces(Mesh, new(a, low, 0), new(middle - wide, low, 0), tip, new(a, high, 0));
        m.BothFaces(Mesh, new(middle + wide, low, 0), new(b, low, 0), new(b, high, 0), tip);
        m.BothFaces(Mesh, new(a, high, 0), new(b, high, 0), new(b, top, 0), new(a, top, 0));
        float fold = MathF.Min(m.D / 2, 0.16f);
        if (m.Level < 2)
        {
            m.BothFaces(Mesh, new(middle - wide, low, 0), new(middle - wide * 1.6f, low + 0.05f, fold), tip);
            m.BothFaces(Mesh, new(middle + wide * 1.6f, low + 0.08f, fold), new(middle + wide, low, 0), tip);
        }
        m.Bump(new(x0, 0, -deep), new(middle - wide, high, deep));
        m.Bump(new(middle + wide, 0, -deep), new(x1, high, deep));
        m.Bump(new(x0, high, -deep), new(x1, m.H, deep));
        m.Use("open", new(middle, 0, 0), Vector3.UnitZ);
    }

    private static void Gate(Maker m)
    {
        float x = m.W / 2, half = Thick(m) / 2, deep = MathF.Min(half, m.D / 2), high = Top(m), low = 0.07f, bar = 0.045f;
        var steel = m.Painted(Bands.Paint, "grey");
        Maker.Sides(s =>
        {
            m.Block(Post(m), new(s < 0 ? -x : x - half * 2, 0, -deep), new(s < 0 ? -x + half * 2 : x, m.H, deep), 0, Edges.None, Faces.Bottom, 1);
            m.Bump(new(s < 0 ? -x : x - half * 2, 0, -deep), new(s < 0 ? -x + half * 2 : x, m.H, deep));
            float from = s * (x - half * 2 - 0.012f), to = s * 0.01f, left = MathF.Min(from, to), right = MathF.Max(from, to);
            m.Hinged(s < 0 ? "gate_left" : "gate_right", new(from, m.H / 2, 0), Vector3.UnitY * s, 110, m.Number("open"), () => m.Always(() =>
            {
                foreach (float at in (float[])[left, right - bar]) m.Block(steel, new(at, low, -bar / 2), new(at + bar, high, bar / 2), 0, Edges.None, Faces.None, 1);
                foreach (float at in (float[])[low, high - bar]) m.Block(steel, new(left + bar, at, -bar / 2), new(right - bar, at + bar, bar / 2), 0, Edges.None, Faces.Left | Faces.Right, 0);
                if (m.Level < 2) m.Tube(steel, [new(from - s * bar, low + bar, 0), new(to + s * bar, high - bar, 0)], 0.014f, 4);
                m.BothFaces(Mesh, new(left + bar, low + bar, 0), new(right - bar, low + bar, 0), new(right - bar, high - bar, 0), new(left + bar, high - bar, 0));
                m.Bump(new(left, low, -bar / 2), new(right, high, bar / 2), moves: true);
            }));
        });
        m.Use("open", new(0, m.H * 0.45f, 0), Vector3.UnitZ);
    }

    /// <summary>Two posts, torn off above the ground, and the mesh in folds.</summary>
    private static void Fallen(Maker m)
    {
        float x = m.W / 2, half = Thick(m) / 2, top = Top(m), a = -x + half, b = x - half;
        Maker.Sides(s => m.Piece(s < 0 ? "post_left" : "post_right", 3, () => m.Block(Post(m), new(s < 0 ? -x : b, 0.02f, -half), new(s < 0 ? a : x, m.H, half), 0, Edges.None, Faces.None, 1)));
        m.Piece("rail", 1, () => m.Tube(Maker.Steel.Shade(0.75f), [new(a, top + 0.02f, 0), new(Geo.Lerp(a, b, 0.4f), top - 0.16f, 0.1f), new(b, top + 0.02f, 0)], 0.022f, 5, ends: true));
        m.Piece("mesh", 2, () =>
        {
            float[] folds = [0, 0.14f, -0.10f, 0.18f, 0];
            Vector3 P(int i, float y) => new(Geo.Lerp(a, b, i / 4f), y - (i is 1 or 3 ? 0.12f : 0) * (y > 1 ? 1 : 0), folds[i]);
            for (int i = 0; i < 4; i++) m.BothFaces(Mesh, P(i, 0.03f), P(i + 1, 0.03f), P(i + 1, top), P(i, top));
        });
    }
}
