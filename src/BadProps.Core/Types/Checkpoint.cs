using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>What an army leaves on a road and in a small base.</summary>
internal static class Checkpoint
{
    private static readonly Setting Color = Common.Paint(2, "olive", "sand", "grey", "green");

    public static readonly PropType Gabion = Type("gabion_barrier", "Gabion barrier", Category.Military, V(1.1f, 1.4f, 1.1f), 180, "Wire baskets with cloth inside, full of earth. They join on the left and right.", [Setting.Choice("fabric", "Cloth", new("sand", "Sand"), new("green", "Green"), new("grey", "Grey"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.95f, bulge = MathF.Min(0.05f, z * 0.08f);
        var tint = m.Choice("fabric") switch { "green" => new Vector3(0.50f, 0.54f, 0.38f), "grey" => new(0.62f, 0.61f, 0.58f), _ => new(0.78f, 0.69f, 0.52f) };
        var cloth = new Finish(Bands.Cloth, tint * m.Random("sun").Between(0.88f, 1.05f));
        int n = Math.Max(1, (int)MathF.Round(m.W / 1.1f));
        foreach (int s in (int[])[-1, 1]) m.Always(() => m.Sheet(cloth, m.Close ? 3 * n : 1, m.Close ? 3 : 1, new(m.W, top), (u, v) =>
        {
            float a = u * n % 1, belly = m.Close ? bulge * MathF.Sin(MathF.PI * a) * MathF.Sin(MathF.PI * MathF.Min(1, v * 0.9f + 0.1f)) : 0;
            return new(s * (u * 2 - 1) * x, v * top, s * (z - bulge - 0.012f + belly));
        }));
        foreach (int s in (int[])[-1, 1]) m.Face(cloth.Shade(0.9f), new(s * x, 0, s * (z - bulge - 0.012f)), new(s * x, 0, -s * (z - bulge - 0.012f)), new(s * x, top, -s * (z - bulge - 0.012f)), new(s * x, top, s * (z - bulge - 0.012f)));
        // The earth stands a little higher in the middle.
        m.Always(() => m.Sheet(new(Bands.Concrete, new(0.56f, 0.44f, 0.31f)), 2 * n, 2, new(m.W, m.D), (u, v) => new((u * 2 - 1) * x, top - 0.05f + (h - top + 0.05f) * MathF.Sin(MathF.PI * (u * n % 1)) * MathF.Sin(MathF.PI * v), (1 - v * 2) * (z - bulge - 0.012f))));
        if (m.Close)
            foreach (int s in (int[])[-1, 1])
            {
                for (int i = 1; i < 4 * n; i++) { float a = -x + m.W * i / (4 * n); m.Tube(Maker.Steel.Shade(0.8f), [new(a, 0.01f, s * (z - 0.008f)), new(a, top, s * (z - 0.008f))], 0.007f, 3); }
                for (int i = 1; i < 6; i++) m.Tube(Maker.Steel.Shade(0.8f), [new(-x, top * i / 5, s * (z - 0.008f)), new(x, top * i / 5, s * (z - 0.008f))], 0.007f, 3);
            }
        foreach (int s in (int[])[-1, 1]) m.Use("join", new(s * x, 0, 0), Vector3.UnitX * s);
        m.Weighs(1600 * m.W * h * m.D, Material.Cloth, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Holds(new(0, h, 0), m.W * 0.9f, m.D * 0.8f, 2);
    }, joins: true, max: V(4.4f, 2.2f, 1.6f));

    public static readonly PropType ConcreteBarrier = Type("concrete_barrier", "Concrete barrier", Category.Military, V(2, 0.85f, 0.6f), 90, "For roads, and in a place higher than 1.5 m a wall. They join on the left and right.", [Setting.Choice("paint", "Paint", new("bare", "Bare"), new("stripes", "Red and white stripes", 2)), Setting.Switch("label", "Place for a poster", false)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        bool wall = h > 1.5f;
        // From the ground up along the front.
        (float Z, float Y)[] line = wall ? [(1, 0), (1, 0.09f), (0.30f, 0.16f), (0.24f, 1)] : [(1, 0), (1, 0.09f), (0.52f, 0.38f), (0.36f, 1)];
        var f = Maker.Concrete.Shade(m.Random("cast").Between(0.88f, 1.05f));
        if (m.Broken)
        {
            float[] cuts = [-1, -0.42f, 0.10f, 0.55f, 1];
            for (int i = 0; i < 4; i++) { float a = cuts[i] * x, b = cuts[i + 1] * x, la = i == 0 ? 0 : 0.08f, lb = i == 3 ? 0 : 0.08f; m.Piece("piece_" + (i + 1), b - a, () => Part(a, b, la, lb)); }
        }
        else Part(-x, x, 0, 0);
        foreach (int s in (int[])[-1, 1]) { m.Use("join", new(s * x, 0, 0), Vector3.UnitX * s); m.Anchor(new(s * x * 0.5f, h, 0), Vector3.UnitY); }
        if (m.Level < 2 && !m.Broken) foreach (int s in (int[])[-1, 1]) m.Tube(Maker.Rust, [new(s * x * 0.5f - 0.07f, h - 0.035f, 0), new(s * x * 0.5f - 0.06f, h - 0.012f, 0), new(s * x * 0.5f + 0.06f, h - 0.012f, 0), new(s * x * 0.5f + 0.07f, h - 0.035f, 0)], 0.011f, 4);
        if (m.On("label") && wall) { float w = MathF.Min(1, m.W * 0.45f), y = h * 0.42f; m.Blank("label", new(0, w * 1.3f > h * 0.45f ? h * 0.45f : w * 1.3f, 0), new(-w / 2, y, z * 0.29f + 0.01f), new(w / 2, y, z * 0.29f + 0.01f)); }
        m.Weighs(2300 * m.W * h * m.D * (wall ? 0.34f : 0.55f), Material.Concrete);
        m.Bump(new(-x, 0, -z), new(x, h * 0.16f, z));
        m.Bump(new(-x, h * 0.16f, -z * line[2].Z), new(x, h * 0.965f, z * line[2].Z));
        m.Holds(new(0, h * 0.965f, 0), m.W, z * 0.6f, 2);

        void Part(float a, float b, float slantA, float slantB)
        {
            float top = m.Broken ? 1 : 0.965f;
            foreach (int s in (int[])[-1, 1])
                for (int i = 0; i < 3; i++)
                {
                    var paint = m.Choice("paint") == "stripes" && i == 2 && !m.Broken ? Maker.Striped : f;
                    Vector3 p0 = P(-s, i, s), p1 = P(s, i, s), p2 = P(s, i + 1, s), p3 = P(-s, i + 1, s);
                    if (paint == Maker.Striped && m.Level < 2) { m.Patch(f, p0, p1, p2, p3); m.Picture(paint, Vector3.Lerp(p0, p3, 0.35f) + V(0, 0, s * 0.004f), p1 - p0, (p3 - p0) * 0.45f, 0, m.W / 3.2f); }
                    else m.Patch(f, p0, p1, p2, p3);
                }
            m.Always(() => m.Patch(f.Shade(1.05f), P(-1, 3, 1), P(1, 3, 1), P(1, 3, -1), P(-1, 3, -1)));
            foreach (int s in (int[])[-1, 1]) for (int i = 0; i < 3; i++) m.Patch(f.Shade(0.9f), P(s, i, s), P(s, i, -s), P(s, i + 1, -s), P(s, i + 1, s));
            if (m.Broken) m.Patch(f, P(-1, 0, -1), P(1, 0, -1), P(1, 0, 1), P(-1, 0, 1));

            Vector3 P(int end, int i, int side) => new((end < 0 ? a : b) + (line[i].Y - 0.5f) * 2 * (end < 0 ? slantA : slantB), line[i].Y * h * (i == 3 ? top : 1), side * line[i].Z * z);
        }
    }, breaks: true, joins: true, max: V(3, 4, 1.4f), aliases: ["concrete_wall"]);

    public static readonly PropType BarrierGate = Type("barrier_gate", "Lifting barrier", Category.Military, V(5, 1.2f, 0.5f), 160, "The bar turns up. The post stands at the left end of its place.", [Color, Setting.Switch("label", "Place for a sign", true), Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, post = -x + 0.72f, axle = h * 0.84f, bar = 0.05f;
        var f = m.Painted(Bands.Paint);
        m.Lump("post", 3, () =>
        {
            m.Box(Maker.Concrete, post - 0.24f, 0, -z, post + 0.24f, h * 0.08f, z, 0, Faces.Bottom);
            m.Always(() => m.Box(f, post - 0.13f, h * 0.08f, -z * 0.8f, post + 0.13f, h * 0.70f, z * 0.3f, 0.02f, Faces.Bottom));
            foreach (int s in (int[])[-1, 1]) m.Box(f, post - 0.06f, h * 0.70f, s < 0 ? -bar - 0.03f : bar + 0.005f, post + 0.06f, h, s < 0 ? -bar - 0.005f : bar + 0.03f);
        });
        m.Hinged("bar", new(post, axle, 0), Vector3.UnitZ, 82, m.Number("open"), () => m.Always(() =>
        {
            float mid = Geo.Lerp(post, x, 0.5f);
            foreach (var (a, b, name) in ((float, float, string)[])[(-x + 0.05f, mid, "bar_near"), (mid, x, "bar_far")]) m.Lump(name, 1, () =>
            {
                m.Box(m.Coat("white"), a, axle - bar, -bar, b, axle + bar, bar);
                if (!m.Broken) foreach (int s in (int[])[-1, 1]) m.Picture(Maker.Striped, new(s > 0 ? MathF.Max(a, post + 0.15f) : b, axle - bar, s * (bar + 0.002f)), new(s > 0 ? b - MathF.Max(a, post + 0.15f) : MathF.Max(a, post + 0.15f) - b, 0, 0), new(0, bar * 2, 0), 0, (b - a) / 1.6f);
            });
            m.Lump("weight", 2, () => m.Box(Maker.Concrete, -x, axle - 0.24f, -0.12f, -x + 0.26f, axle + 0.10f, 0.12f, 0.02f));
            m.Bump(new(-x, axle - bar, -bar), new(x, axle + bar, bar), moves: true);
        }));
        m.Lump("rest", 1, () =>
        {
            m.Always(() => m.Box(f, x - 0.18f, 0, -0.04f, x - 0.10f, axle - bar, 0.04f, 0, Faces.Bottom));
            foreach (int s in (int[])[-1, 1]) m.Box(f, x - 0.18f, axle - bar * 2.4f, s * (bar + 0.004f), x - 0.10f, axle + bar * 0.6f, s * (bar + 0.022f));
        });
        if (m.On("label")) { float s = 0.10f; m.Blank("label", new(0, h * 0.3f, 0), new(post - s, h * 0.28f, z * 0.3f + 0.004f), new(post + s, h * 0.28f, z * 0.3f + 0.004f)); }
        m.Weighs(190, Material.Metal, @fixed: true);
        m.Bump(new(post - 0.24f, 0, -z), new(post + 0.24f, h, z));
        m.Bump(new(x - 0.2f, 0, -0.06f), new(x - 0.08f, axle, 0.06f));
        m.Use("open", new(post, h * 0.8f, z), Vector3.UnitZ);
    }, breaks: true, min: V(3, 0.8f, 0.3f), bend: 0.2f);

    public static readonly PropType Booth = Type("guard_booth", "Guard booth", Category.Military, V(1.4f, 2.5f, 1.4f), 310, "For one person. The door is at the front, and there are windows on three sides.", [Color, Open, Lit, Setting.Switch("label", "Place for a sign", true)], m =>
    {
        float x = m.W / 2 - 0.06f, z = m.D / 2 - 0.06f, h = m.H, floor = 0.08f, eave = h * 0.93f, t = 0.05f, sill = h * 0.42f, head = h * 0.80f, door = MathF.Min(x * 0.8f, 0.42f);
        Finish f = m.Painted(Bands.Paint), inside = m.Coat("white").Shade(0.8f);
        m.Lump("floor", 2, () => m.Box(Maker.Concrete, -x - 0.04f, 0, -z - 0.04f, x + 0.04f, floor, z + 0.04f, 0, Faces.Bottom));
        m.Lump("roof", 2, () => m.Box(f.Shade(0.8f), -x - 0.06f, eave, -z - 0.06f, x + 0.06f, h, z + 0.06f, 0.02f));
        // The walls with windows: below, above and at both ends of the opening.
        m.Lump("back", 2, () => Wall((a, y0, b, y1) => { m.Always(() => m.Box(f, a, y0, -z, b, y1, -z + t)); }, x));
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "left" : "right", 2, () => Wall((a, y0, b, y1) => m.Always(() => m.Box(f, s * x, y0, a, s * (x - t), y1, b, 0, Faces.Front | Faces.Back)), z - t));
        m.Lump("front", 1, () =>
        {
            foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(f, s * x, floor, z - t, s * door, eave, z, 0, Faces.Top | Faces.Bottom));
            m.Always(() => m.Box(f, -door, h * 0.84f, z - t, door, eave, z, 0, Faces.Left | Faces.Right | Faces.Top));
        });
        m.Lump("door", 1, () => m.Hinged("door", new(-door, h * 0.45f, z), -Vector3.UnitY, 110, m.Number("open"), () => m.Always(() =>
        {
            m.Box(f.Shade(0.85f), -door + 0.006f, floor + 0.01f, z - t * 0.8f, door - 0.006f, h * 0.84f - 0.006f, z + 0.002f);
            if (m.Level < 2) m.Box(Maker.DarkGlass, -door * 0.6f, h * 0.5f, z - t, door * 0.6f, h * 0.74f, z + 0.008f);
            if (m.Close) m.Rod(Maker.Steel, 0.012f, new(door * 0.75f, h * 0.40f, z + 0.03f), new(door * 0.75f, h * 0.47f, z + 0.03f));
            m.Bump(new(-door, floor, z - t), new(door, h * 0.84f, z), moves: true);
        })));
        // A shelf below the back window, and a lamp.
        if (m.Level < 2) m.Lump("shelf", 0.5f, () => m.Box(m.Wood, -x + t, sill - 0.05f, -z + t, x - t, sill - 0.02f, -z + t + 0.32f, 0, Faces.Back | Faces.Left | Faces.Right));
        if (!m.Broken) m.Lamp("glow", V(-0.18f, eave - 0.05f, -0.05f), V(0.18f, eave - 0.01f, 0.05f), "white", m.On("lit"), 4);
        if (m.On("label")) m.Blank("label", new(0, 0.18f, 0), new(-door * 0.9f, h * 0.85f, z + 0.004f), new(door * 0.9f, h * 0.85f, z + 0.004f));
        m.Weighs(260 * m.W * h * m.D / 4.9f, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, floor, z));
        m.Bump(new(-x, eave, -z), new(x, h, z));
        m.Bump(new(-x, 0, -z), new(x, eave, -z + t));
        foreach (int s in (int[])[-1, 1]) { m.Bump(new(s < 0 ? -x : x - t, 0, -z), new(s < 0 ? -x + t : x, eave, z)); m.Bump(new(s < 0 ? -x : door, 0, z - t), new(s < 0 ? -door : x, eave, z)); }
        m.Use("open", new(0, h * 0.45f, z), Vector3.UnitZ);

        void Wall(Action<float, float, float, float> put, float half)
        {
            float edge = half * 0.18f;
            put(-half, floor, half, sill);
            put(-half, head, half, eave);
            put(-half, sill, -half + edge, head);
            put(half - edge, sill, half, head);
        }
    }, breaks: true, min: V(1.2f, 2.2f, 1.2f), max: V(2.4f, 3, 2.4f), bend: 0.25f);

    public static readonly PropType RazorWire = Type("razor_wire", "Razor wire", Category.Military, V(2, 0.9f, 0.9f), 810, "A coil on the ground, or on top of a wall. It joins on the left and right.", [Setting.Choice("posts", "Posts", new("none", "None"), new("stakes", "Stakes at the ends", 0, 0.6f))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, r = MathF.Min(h / 2, z) - 0.012f, y = r + 0.012f;
        var wire = m.Wear > 0.5f ? Maker.Rust : Maker.Steel;
        int turns = Math.Max(2, (int)MathF.Round(m.W / 0.4f)), steps = m.Level == 0 ? 9 : m.Level == 1 ? 6 : 5;
        float phase = m.Random("coil").Next() * 0.4f;
        m.Always(() => m.Tube(wire, [.. Enumerable.Range(0, turns * steps + 1).Select(i => { float a = i * MathF.Tau / steps + phase, u = i / (float)(turns * steps); return new Vector3(-x + m.W * u, y + MathF.Cos(a) * r, MathF.Sin(a) * r); })], m.Level == 0 ? 0.009f : 0.012f, 3));
        // The blades.
        if (m.Close) for (int i = 0; i < turns * 9; i++)
        {
            float a = (i + 0.5f) * MathF.Tau / 9 + phase, u = (i + 0.5f) / (turns * 9);
            Vector3 at = new(-x + m.W * u, y + MathF.Cos(a) * r * 0.94f, MathF.Sin(a) * r * 0.94f), way = new(0, -MathF.Sin(a), MathF.Cos(a)), side = V(0.045f, 0, 0);
            if (at.X - 0.045f < -x || at.X + 0.045f > x) continue;
            m.BothFaces(Maker.Steel, at - side, at + way * 0.018f, at + side, at - way * 0.018f);
        }
        if (m.Choice("posts") == "stakes") foreach (int s in (int[])[-1, 1]) m.Always(() => m.Rod(Maker.Rust, 0.016f, new(s * (x - 0.02f), 0, 0), new(s * (x - 0.02f), h - 0.01f, 0)));
        foreach (int s in (int[])[-1, 1]) m.Use("join", new(s * x, 0, 0), Vector3.UnitX * s);
        m.Weighs(6 * m.W / 2, Material.Metal);
        m.Bump(new(-x, 0, -r), new(x, h, r));
    }, joins: true);

    public static readonly PropType TankTrap = Type("tank_trap", "Tank trap", Category.Military, V(1.4f, 1.2f, 1.4f), 120, "Three steel beams, crossed.", [Setting.Choice("state", "State", new("rust", "Rusty"), new("paint", "Painted"))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, w = MathF.Min(0.15f, h * 0.12f);
        var f = m.Choice("state") == "rust" ? Maker.Rust.Shade(0.8f) : m.Coat("red").Shade(0.8f);
        float turn = m.Random("turn").Around(0.12f), e = w * 0.75f;
        (Vector3, Vector3)[] beams = [(new(-x + e, e, -z * 0.5f + e), new(x - e, h - e, z * 0.5f - e)), (new(x * 0.72f, e, -z + e * 1.4f), new(-x * 0.72f, h - e, z - e * 1.4f)), (new(x * 0.25f, e, z - e * 1.2f), new(-x * 0.25f, h - e, -z + e * 1.2f))];
        foreach (var (a, b) in beams)
        {
            // Two flanges with a web between them.
            var way = Vector3.Normalize(b - a);
            var side = Vector3.Normalize(Vector3.Cross(way, Vector3.UnitY));
            var up = Vector3.Cross(side, way);
            foreach (int s in (int[])[-1, 1]) m.Always(() => m.Beam(f.Shade(1 + turn), a + up * s * w * 0.42f, b + up * s * w * 0.42f, up, w, w * 0.14f));
            if (m.Level < 2) m.Always(() => m.Beam(f.Shade(0.9f), a, b, up, w * 0.14f, w * 0.72f, hide: Faces.Top | Faces.Bottom));
        }
        m.Weighs(190 * h / 1.2f, Material.Metal);
        m.Anchor(new(0, h * 0.6f, 0), Vector3.UnitY);
        m.Bump(new(-x * 0.55f, 0, -z * 0.55f), new(x * 0.55f, h * 0.9f, z * 0.55f));
    });

    public static readonly PropType AmmoCrate = Type("ammo_crate", "Ammunition crate", Category.Military, V(0.9f, 0.4f, 0.4f), 200, "Of wood or of steel, with a lid on hinges and room inside.", [Setting.Choice("kind", "Kind", new("wood", "Wood"), new("steel", "Steel box")), Color, Open, Setting.Switch("label", "Place for a stencil", true)], m =>
    {
        bool wood = m.Choice("kind") == "wood";
        float x = m.W / 2 - (wood ? 0.03f : 0.012f), z = m.D / 2 - 0.014f, h = m.H, t = wood ? 0.02f : 0.008f, rim = h * 0.8f;
        // Paint on wood is a thin wash.
        var f = wood ? m.Wood with { Tint = m.Wood.Tint * new Vector3(0.72f, 0.80f, 0.56f) } : m.Painted(Bands.Paint);
        m.Tray(f, V(-x, 0, -z), V(x, rim, z), t);
        m.Hinged("lid", new(0, rim, -z), -Vector3.UnitX, 105, m.Number("open"), () =>
        {
            m.Always(() => m.Box(f, -x, rim, -z, x, h - 0.012f, z));
            foreach (int s in (int[])[-1, 1]) m.Box(f.Shade(0.85f), s * x * 0.62f - 0.03f, h - 0.013f, -z, s * x * 0.62f + 0.03f, h, z, 0, Faces.Bottom);
            m.Bump(new(-x, rim, -z), new(x, h, z), moves: true);
        });
        foreach (int s in (int[])[-1, 1])
        {
            if (wood)
            {
                m.Box(f.Shade(0.85f), s * x, 0, -z, s * (x + 0.018f), rim, -z + 0.05f, 0, s > 0 ? Faces.Left : Faces.Right);
                m.Box(f.Shade(0.85f), s * x, 0, z - 0.05f, s * (x + 0.018f), rim, z, 0, s > 0 ? Faces.Left : Faces.Right);
                m.Tube(m.Linen, [new(s * x, rim * 0.72f, -z * 0.5f), new(s * (x + 0.02f), rim * 0.45f, 0), new(s * x, rim * 0.72f, z * 0.5f)], 0.009f, 4);
            }
            else m.Tube(Maker.Steel, [new(s * x, rim * 0.7f, -z * 0.4f), new(s * (x + 0.006f), rim * 0.55f, -z * 0.4f), new(s * (x + 0.006f), rim * 0.55f, z * 0.4f), new(s * x, rim * 0.7f, z * 0.4f)], 0.006f, 4);
            m.Box(Maker.Steel, s * x * 0.62f - 0.018f, rim * 0.78f, z, s * x * 0.62f + 0.018f, rim + (h - rim) * 0.5f, z + 0.012f, 0, Faces.Back);
        }
        if (m.On("label")) { float w = m.W * 0.32f; m.Blank("label", new(0, rim * 0.4f, 0), new(-w / 2, rim * 0.25f, z + 0.003f), new(w / 2, rim * 0.25f, z + 0.003f)); }
        m.Weighs((wood ? 14 : 18) * m.W * h * m.D / 0.144f + 30, wood ? Material.Wood : Material.Metal, hazard: Hazard.Explosive);
        m.Bump(new(-x, 0, -z), new(x, rim, z));
        m.Use("open", new(0, rim, z), Vector3.UnitZ);
        m.Holds(new(0, t, 0), x * 1.8f, z * 1.8f, rim - t);
    }, min: V(0.3f, 0.18f, 0.16f));

    public static readonly PropType Locker = Type("weapon_locker", "Weapon locker", Category.Military, V(1, 1.9f, 0.5f), 170, "A steel cabinet with a rack inside. It is empty: weapons come from elsewhere.", [Color, Open, Setting.Switch("label", "Place for a sign", false)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.02f, front = z - 0.03f, low = 0.05f;
        var f = m.Painted(Bands.Paint);
        m.Shell(f, f.Shade(0.6f), V(-x, 0, -z), V(x, h, front), t);
        if (m.Level < 2)
        {
            // A shelf above, and a bar with notches for barrels.
            m.Box(f.Shade(0.75f), -x + t, h * 0.82f, -z + t, x - t, h * 0.835f, front - 0.03f, 0, Faces.Left | Faces.Right | Faces.Back);
            m.Box(Maker.Rubber, -x + t, h * 0.60f, -z + t, x - t, h * 0.63f, -z + t + 0.08f, 0, Faces.Left | Faces.Right | Faces.Back);
            m.Box(Maker.Rubber, -x + t, t, -z + t, x - t, 0.07f, front - 0.08f, 0, Faces.Left | Faces.Right | Faces.Back | Faces.Bottom);
        }
        foreach (int s in (int[])[-1, 1]) m.Hinged(s < 0 ? "door_left" : "door_right", new(s * x, h / 2, front), Vector3.UnitY * s, 115, m.Number("open"), () =>
        {
            m.Always(() => m.Box(f, s * (x - 0.004f), low, front, s * 0.003f, h - 0.02f, front + 0.02f));
            if (m.Close) m.Front(Maker.Vent, MathF.Min(s * x * 0.25f, s * x * 0.75f), h * 0.84f, MathF.Max(s * x * 0.25f, s * x * 0.75f), h * 0.90f, front + 0.021f);
            m.Rod(Maker.Steel, 0.008f, new(s * 0.05f, h * 0.48f, front + 0.021f), new(s * 0.05f, h * 0.55f, front + 0.021f));
            m.Bump(new(MathF.Min(0, s * x), low, front), new(MathF.Max(0, s * x), h - 0.02f, front + 0.02f), moves: true);
        });
        if (m.On("label")) m.Blank("label", new(0, h * 0.10f, 0), new(x + 0.003f, h * 0.7f, z * 0.6f), new(x + 0.003f, h * 0.7f, -z * 0.6f));
        m.Weighs(85 * m.W * h * m.D / 0.95f, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, h, front));
        m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
        m.Holds(new(0, 0.07f, -0.02f), m.W * 0.9f, m.D * 0.75f, h * 0.74f);
        m.Holds(new(0, h * 0.835f, -0.02f), m.W * 0.9f, m.D * 0.75f, h * 0.14f);
    });

    public static readonly PropType Tent = Type("military_tent", "Army tent", Category.Military, V(5, 2.8f, 6), 790, "One can walk in at the front. Two poles hold it up.", [Color, Setting.Switch("flap", "Closed", false)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, eave = h * 0.55f, w = x * 0.86f, d = z * 0.94f, t = 0.03f, door = MathF.Min(0.7f, w * 0.4f), ridge = h * 0.985f;
        Finish f = m.Painted(Bands.Cloth), inside = f.Shade(0.55f);
        foreach (int s in (int[])[-1, 1])
        {
            // The roof sags between its poles, the wall leans out a little.
            Vector3 Roof(float u, float v) { float across = v, sag = MathF.Sin(MathF.PI * u) * 0.10f * MathF.Min(1, h / 2.8f); return new(s * Geo.Lerp(w * 1.03f, 0, across), Geo.Lerp(eave - 0.04f, ridge, across) - sag * (0.4f + 0.6f * across) - MathF.Sin(MathF.PI * across) * 0.08f, s * (1 - 2 * u) * d); }
            m.Always(() => m.Sheet(f, 6, 4, new(d * 2, w * 1.3f), Roof));
            m.Always(() => m.Sheet(inside, 6, 4, new(d * 2, w * 1.3f), (u, v) => Roof(1 - u, v) - V(0, t, 0)));
            m.Always(() => m.Sheet(f, 4, 1, new(d * 2, eave), (u, v) => new(s * Geo.Lerp(w, w * 0.985f, v), v * (eave - 0.02f), s * (1 - 2 * u) * d)));
            m.Always(() => m.Sheet(inside, 4, 1, new(d * 2, eave), (u, v) => new(s * (Geo.Lerp(w, w * 0.985f, v) - t), v * (eave - 0.02f), -s * (1 - 2 * u) * d)));
            // Ropes to the pegs.
            for (int i = 0; i < 4; i++) { float at = (i / 1.5f - 1) * d * 0.96f; m.Tube(m.Linen, [new(s * w * 1.02f, eave - 0.05f, at), new(s * (x - 0.03f), 0.03f, at)], 0.009f, 3); if (m.Close) m.Box(m.Wood, s * (x - 0.05f), 0, at - 0.02f, s * (x - 0.01f), 0.10f, at + 0.02f, 0, Faces.Bottom); }
            m.Always(() => m.Pillar(m.Wood, 0, 0, s * (d - 0.10f), 0.04f, ridge - 0.12f, 6));
            // The gable, open in the middle at the front.
            foreach (int k in (int[])[-1, 1])
            {
                bool open = s > 0 && !m.On("flap");
                float a = k * (open ? door : 0), at = s * d, slope = Geo.Lerp(ridge, eave, MathF.Abs(a) / w) - 0.05f;
                Vector3[] shape = [new(k * w, 0, at), new(k * w, eave - 0.03f, at), new(a, slope, at), new(a, 0, at)];
                if (s * k > 0) Array.Reverse(shape);
                // Seen from outside its corners go against the clock.
                m.Face(f.Shade(0.95f), [.. s > 0 == k > 0 ? shape : shape]);
                m.Face(inside, [.. shape.Reverse().Select(p => p - V(0, 0, s * t))]);
                if (open && m.Level < 2) m.Block(f, new(MathF.Min(a, a + k * 0.14f), 0.05f, at), new(MathF.Max(a, a + k * 0.14f), slope * 0.92f, at + 0.10f), 0.03f, Edges.AlongY, Faces.Bottom);
                m.Bump(new(MathF.Min(a, k * w), 0, at - 0.05f), new(MathF.Max(a, k * w), eave, at + 0.05f));
            }
            m.Bump(new(s < 0 ? -w : w - 0.08f, 0, -d), new(s < 0 ? -w + 0.08f : w, eave, d));
        }
        m.Weighs(180 * m.W * m.D / 30, Material.Cloth, @fixed: true);
        m.Bump(new(-w, eave, -d), new(w, h * 0.8f, d));
    }, bend: 0.4f, min: V(3, 2, 3), max: V(7, 3.6f, 10));

    public static readonly PropType CamoNet = Type("camo_net", "Camouflage net", Category.Military, V(6, 2.8f, 6), 510, "On poles, with room for a vehicle below it.", [Setting.Number("poles", "Poles in the middle", 1, 1, 3, 1)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H * 0.985f;
        int poles = (int)m.Number("poles");
        var random = m.Random("poles");
        List<Vector3> tops = [.. Enumerable.Range(0, poles).Select(i => new Vector3(poles == 1 ? random.Around(0.15f) : (i - (poles - 1) / 2f) * 0.8f / MathF.Max(1, poles - 1) + random.Around(0.05f), i == 0 ? 1 : random.Between(0.88f, 1), random.Around(0.2f)))];
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) tops.Add(new(s * 0.68f, random.Between(0.62f, 0.75f), k * 0.68f));
        var net = new Finish(Bands.Camo, Vector3.One);
        int n = m.Level switch { 0 => 9, 1 => 6, _ => 3 };
        var at = new Vector3[n + 1, n + 1];
        for (int i = 0; i <= n; i++) for (int k = 0; k <= n; k++) at[i, k] = At(i * 2f / n - 1, k * 2f / n - 1);
        for (int i = 0; i < n; i++) for (int k = 0; k < n; k++)
        {
            Vector3 a = at[i, k + 1], b = at[i + 1, k + 1], c = at[i + 1, k], d = at[i, k];
            m.Always(() => { m.Patch(net, a, b, c); m.Patch(net, a, c, d); m.Patch(net.Shade(0.6f), c, b, a); m.Patch(net.Shade(0.6f), d, c, a); });
        }
        foreach (var p in tops)
        {
            var top = At(p.X, p.Z);
            m.Always(() => m.Pillar(m.Wood, top.X, 0, top.Z, 0.03f, MathF.Min(top.Y + 0.02f, h), 5));
            m.Bump(new(top.X - 0.05f, 0, top.Z - 0.05f), new(top.X + 0.05f, top.Y, top.Z + 0.05f));
        }
        m.Weighs(45 * m.W * m.D / 36, Material.Cloth, @fixed: true);

        Vector3 At(float a, float b)
        {
            // Highest at the poles, and it falls in a curve to the ground around it.
            float up = 0;
            foreach (var p in tops) { float far = MathF.Sqrt((a - p.X) * (a - p.X) + (b - p.Z) * (b - p.Z)); up = MathF.Max(up, p.Y * MathF.Max(0, 1 - far * 0.55f) + 0.0f); }
            float edge = MathF.Max(MathF.Abs(a), MathF.Abs(b));
            up *= edge > 0.999f ? 0.02f : MathF.Min(1, (1 - edge) * 3.2f + 0.25f);
            return new(a * x, MathF.Max(up * h, 0.01f), b * z);
        }
    }, bend: 0.3f, min: V(3, 2, 3), max: V(10, 4, 10));

    public static readonly PropType FieldRadio = Type("field_radio", "Field radio", Category.Military, V(0.4f, 0.35f, 0.3f), 330, "With an antenna, a handset and a lamp.", [Color, Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.62f, front = z * 0.88f;
        Finish f = m.Painted(Bands.Paint), dark = Maker.Rubber;
        m.Lump("case", 4, () =>
        {
            m.Box(f, -x, 0, -z, x, top, front, 0.012f, Faces.Bottom);
            if (m.Broken) return;
            m.Box(dark.Shade(1.6f), -x * 0.88f, top * 0.12f, front, x * 0.88f, top * 0.9f, front + 0.006f, 0, Faces.Back);
            m.Front(Maker.Vent, -x * 0.8f, top * 0.2f, -x * 0.1f, top * 0.75f, front + 0.008f, 0, 0.2f);
            if (m.Close) for (int i = 0; i < 4; i++) m.Lying(false, x * (0.15f + 0.2f * i), top * (i % 2 == 0 ? 0.32f : 0.40f), front + 0.006f, () => m.Lathe(Maker.Steel, [(x * 0.07f, 0), (x * 0.06f, z * 0.1f)], 7, top: true));
        });
        m.Lump("dial", 0.5f, () => m.Box(Maker.DarkGlass, x * 0.1f, top * 0.56f, front + 0.004f, x * 0.78f, top * 0.8f, front + 0.012f));
        if (m.On("lit")) m.Glowing("glow", new(x * 0.44f, top * 0.68f, front), () => m.Front(new(Bands.Signal, new(0.7f)), x * 0.12f, top * 0.58f, x * 0.76f, top * 0.78f, front + 0.014f, 0.65f, 0.75f));
        m.Shine("light", new(x * 0.44f, top * 0.68f, front + 0.02f), m.On("lit") ? Bands.SignalColor(3) : default, m.On("lit") ? 0.8f : 0);
        m.Lump("handset", 0.6f, () =>
        {
            m.Always(() => m.Box(dark, -x * 0.7f, top + 0.012f, -z * 0.35f, x * 0.35f, top + 0.032f, -z * 0.12f));
            foreach (float a in (float[])[-0.62f, 0.27f]) m.Pillar(dark, a * x, top, -z * 0.24f, z * 0.17f, 0.022f, 7);
        });
        if (!m.Broken) m.Tube(dark, [new(-x * 0.7f, top + 0.02f, -z * 0.24f), new(-x * 0.92f, top + 0.01f, z * 0.1f), new(-x * 0.9f, top * 0.8f, front), new(-x * 0.7f, top * 0.15f, front + 0.012f)], 0.006f, 3);
        m.Lump("antenna", 0.3f, () => { m.Pillar(dark, x * 0.8f, top - 0.004f, -z * 0.7f, 0.014f, 0.03f, 6); m.Always(() => m.Rod(Maker.Steel, 0.004f, new(x * 0.8f, top + 0.02f, -z * 0.7f), new(x * 0.86f, h, -z * 0.7f))); });
        m.Weighs(9 * m.W * h * m.D / 0.042f, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, top, z));
    }, breaks: true);

    public static readonly PropType Searchlight = Type("searchlight", "Searchlight", Category.Military, V(0.8f, 1.5f, 0.8f), 330, "On a tripod. The fork turns, and the lamp tilts within it.", [Color, Setting.Number("tilt", "Tilt", 0.15f, 0, 1, 0.05f), Lit], m =>
    {
        float h = m.H, reach = MathF.Min(m.W, m.D) / 2, r = MathF.Min(reach * 0.62f, h * 0.18f), hub = h * 0.55f, axle = h - r * 1.12f, deep = r * 1.25f;
        Finish f = m.Painted(Bands.Paint), steel = Maker.Steel.Shade(0.8f);
        for (int i = 0; i < 3; i++) { float a = i * MathF.Tau / 3; Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a)); m.Lump("leg_" + (i + 1), 1, () => m.Always(() => m.Beam(f, way * 0.04f + V(0, hub * 0.96f, 0), way * (reach - 0.05f) + V(0, 0.008f, 0), Vector3.UnitY, 0.045f, 0.035f))); }
        m.Lump("hub", 1, () => m.Pillar(f, 0, hub * 0.90f, 0, 0.07f, hub * 0.14f, 8));
        m.Lump("lamp", 4, () =>
        {
            m.Hinged("fork", new(0, hub * 1.04f, 0), Vector3.UnitY, 360, 0, () =>
            {
                m.Always(() =>
                {
                    float w = r + 0.03f;
                    m.Pillar(f, 0, hub * 1.03f, 0, 0.045f, axle - r - 0.05f - hub * 1.03f, 7);
                    m.Bar(f, [(new(-w, axle + 0.03f, 0), 0.05f), (new(-w, axle - r * 0.75f, 0), 0.06f), (new(-w * 0.6f, axle - r - 0.04f, 0), 0.07f), (new(w * 0.6f, axle - r - 0.04f, 0), 0.07f), (new(w, axle - r * 0.75f, 0), 0.06f), (new(w, axle + 0.03f, 0), 0.05f)], Vector3.UnitZ, 0.016f);
                });
                m.Hinged("lamp", new(0, axle, 0), Vector3.UnitX, 70, m.Number("tilt"), () => m.Always(() =>
                {
                    m.Lying(false, 0, axle, 0, () => m.Lathe(f, [(0, -deep * 0.62f), (r * 0.6f, -deep * 0.55f), (r * 0.86f, -deep * 0.2f), (r * 0.94f, deep * 0.2f), (r * 0.94f, deep * 0.44f)], 14, crease: 40));
                    m.Lying(false, 0, axle, 0, () => m.Lathe(Maker.DarkGlass, [(r * 0.94f, deep * 0.44f), (r * 0.80f, deep * 0.44f), (0, deep * 0.42f)], 14, crease: 20));
                    if (m.On("lit")) m.Glowing("glow", new(0, axle, deep * 0.5f), () => m.Lying(false, 0, axle, 0, () => m.Lathe(new(Bands.Bulb, Vector3.One), [(r * 0.82f, deep * 0.48f), (r * 0.4f, deep * 0.53f), (0, deep * 0.54f)], 12, crease: 60)));
                    foreach (int s in (int[])[-1, 1]) m.Rod(steel, 0.02f, new(s * r * 0.9f, axle, 0), new(s * (r + 0.045f), axle, 0));
                }));
            });
        });
        float angle = m.Number("tilt") * 70 * MathF.PI / 180;
        Vector3 ahead = new(0, -MathF.Sin(angle), MathF.Cos(angle));
        m.Shine("light", V(0, axle, 0) + ahead * deep * 0.6f, m.On("lit") ? Bands.SignalColor(4) : default, m.On("lit") ? 40 : 0, ahead);
        m.Weighs(38 * h / 1.5f, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-reach * 0.5f, 0, -reach * 0.5f), new(reach * 0.5f, hub, reach * 0.5f));
        m.Bump(new(-r, axle - r, -r), new(r, h, r));
    }, breaks: true);

    public static readonly PropType Siren = Type("siren", "Siren", Category.Military, V(0.8f, 5, 0.8f), 400, "Horns on a pole that point in all directions.", [Setting.Choice("pole", "Pole", new("steel", "Steel"), new("wood", "Wood")), Setting.Choice("horns", "Horns", new("four", "Four"), new("two", "Two"))], m =>
    {
        float h = m.H, reach = MathF.Min(m.W, m.D) / 2, r = MathF.Min(0.07f, h * 0.014f) * m.Chunky, y = h * 0.93f, mouth = MathF.Min(reach * 0.48f, h * 0.05f);
        var pole = m.Choice("pole") == "wood" ? m.Wood : m.Coat("grey");
        var horn = m.Coat("yellow");
        m.Reach = 0.3f;
        m.Lump("pole_lower", 3, () => m.Pillar(pole, 0, 0, 0, r * 1.2f, h * 0.45f, 8));
        m.Lump("pole_upper", 3, () => m.Pillar(pole, 0, h * 0.45f, 0, r * 1.1f, h * 0.50f, 8, 0.85f));
        m.Lump("box", 1, () => m.Box(m.Coat("grey"), -0.11f, h * 0.30f, r, 0.11f, h * 0.30f + 0.34f, r + 0.13f));
        m.Lump("horns", 1, () =>
        {
            m.Always(() => m.Pillar(m.Coat("red"), 0, h * 0.94f, 0, r * 2, h * 0.06f, 8, 0.5f));
            int n = m.Choice("horns") == "four" ? 4 : 2;
            for (int i = 0; i < n; i++) m.At(Matrix4x4.CreateRotationY(i * MathF.Tau / n), () => m.Lying(false, 0, y, 0, () => m.Always(() =>
            {
                m.Lathe(horn, [(mouth * 0.25f, r), (mouth * 0.35f, reach * 0.55f), (mouth * 0.6f, reach * 0.8f), (mouth, reach * 0.985f)], 8, crease: 40, bottom: m.Broken, top: m.Broken);
                if (!m.Broken) m.Lathe(horn.Shade(0.4f), [(mouth, reach * 0.985f), (mouth * 0.3f, reach * 0.62f), (0, reach * 0.6f)], 8, crease: 40);
            })));
        });
        m.Weighs(70 * h / 5, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-r * 1.3f, 0, -r * 1.3f), new(r * 1.3f, h, r * 1.3f), true);
    }, breaks: true, bend: 0.9f);

    public static readonly PropType RadioMast = Type("radio_mast", "Radio mast", Category.Military, V(1, 6, 1), 640, "One section of lattice with a ladder inside. Sections stand on each other; the last one has antennas.", [Setting.Choice("part", "Part", new("section", "Section"), new("top", "Top, with antennas", 2)), Lit], m =>
    {
        float w = MathF.Min(m.W, m.D) / 2 - 0.02f, h = m.H, t = 0.03f;
        bool top = m.Choice("part") == "top";
        float high = top ? h * 0.72f : h;
        int bays = Math.Max(2, (int)MathF.Round(high / (w * 2.4f)));
        float sun = m.Random("sun").Between(0.88f, 1);
        Finish red = m.Coat("red").Shade(sun), white = m.Coat("white").Shade(sun);
        if (m.Broken)
        {
            float a = high * 0.34f, b = high * 0.68f;
            m.Piece("section_lower", 3, () => Lattice(0, a, 1, red));
            m.Piece("section_middle", 3, () => Lattice(a, b, 1, white));
            m.Piece("section_upper", 3, () => Lattice(b, high, 1, red));
            m.Piece("ladder", 1, () => Rungs());
        }
        else
        {
            float one = high / 3;
            for (int i = 0; i < 3; i++) Lattice(i * one, (i + 1) * one, Math.Max(1, (bays + i) / 3), i % 2 == 0 ? red : white);
            if (m.Level < 2) Rungs();
        }
        if (top && !m.Broken)
        {
            m.Always(() => m.Box(Maker.Steel.Shade(0.7f), -w, high, -w, w, high + 0.03f, w));
            m.Always(() => m.Rod(Maker.Steel, 0.02f, new(0, high, 0), new(0, h * 0.975f, 0)));
            for (int i = 0; i < 3; i++) { float a = i * MathF.Tau / 3 + 0.5f; m.Rod(Maker.Steel, 0.012f, new(MathF.Sin(a) * w * 0.8f, high, MathF.Cos(a) * w * 0.8f), new(MathF.Sin(a) * w * 0.8f, high + (h - high) * 0.7f, MathF.Cos(a) * w * 0.8f)); }
            m.Lying(false, 0, high * 0.86f, w, () => m.Lathe(white, [(w * 0.62f, 0), (w * 0.62f, 0.016f)], 10, top: true, bottom: true));
            m.Lamp("glow", V(-0.05f, h * 0.975f, -0.05f), V(0.05f, h, 0.05f), "red", m.On("lit"), 12);
        }
        m.Use("join", new(0, h, 0), Vector3.UnitY);
        m.Use("join", default, -Vector3.UnitY);
        m.Weighs(32 * high, Material.Metal, @fixed: true);
        m.Anchor(new(w, high * 0.9f, w), new(1, -0.4f, 1));
        m.Anchor(new(-w, high * 0.9f, w), new(-1, -0.4f, 1));
        m.Bump(new(-w, 0, -w), new(w, high, w));

        void Lattice(float y0, float y1, int n, Finish f) => m.Always(() =>
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = Corner(i), b = Corner(i + 1);
                m.Beam(f, a + V(0, y0, 0), a + V(0, y1, 0), Vector3.UnitZ, t * 1.6f, t * 1.6f);
                if (m.Level == 2) continue;
                m.Rod(f, t * 0.4f, a + V(0, y1 - t * 0.5f, 0), b + V(0, y1 - t * 0.5f, 0));
                for (int k = 0; k < n; k++) { float lo = Geo.Lerp(y0, y1, k / (float)n), hi = Geo.Lerp(y0, y1, (k + 1f) / n); m.Rod(f, t * 0.35f, (k + i) % 2 == 0 ? a + V(0, lo + t, 0) : b + V(0, lo + t, 0), (k + i) % 2 == 0 ? b + V(0, hi - t, 0) : a + V(0, hi - t, 0)); }
            }
        });
        void Rungs() => m.Always(() =>
        {
            foreach (int s in (int[])[-1, 1]) m.Rod(Maker.Steel, 0.014f, new(s * 0.17f, 0.02f, -w * 0.6f), new(s * 0.17f, high - 0.02f, -w * 0.6f));
            int n = (int)(high / (m.Close || m.Broken ? 0.4f : 0.8f));
            for (int i = 1; i < n; i++) m.Tube(Maker.Steel, [new(-0.17f, high * i / n, -w * 0.6f), new(0.17f, high * i / n, -w * 0.6f)], 0.011f, 3, ends: m.Broken);
        });
        Vector3 Corner(int i) => (i % 4) switch { 0 => new(-w, 0, -w), 1 => new(w, 0, -w), 2 => new(w, 0, w), _ => new(-w, 0, w) };
    }, breaks: true, joins: true);

    public static readonly PropType Dish = Type("satellite_dish", "Satellite dish", Category.Military, V(2.4f, 2.8f, 2), 270, "A small one for a roof in a place lower than 1.4 m. The head turns.", [Common.Paint(2, "white", "grey", "olive"), Setting.Number("tilt", "Looks up", 0.5f, 0, 1, 0.05f)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, up = Geo.Lerp(0.25f, 0.85f, m.Number("tilt"));
        bool small = h < 1.4f;
        Finish f = m.Painted(Bands.Paint).Shade(m.Random("sun").Between(0.88f, 1)), steel = Maker.Steel.Shade(m.Random("steel").Between(0.75f, 0.9f));
        // As large as fits whichever way it looks.
        float r = MathF.Min(MathF.Min(x, z / (MathF.Sin(up) + 0.45f)), h * 0.42f) * 0.96f, y = h - r * MathF.Cos(up) - r * 0.06f - r * 0.22f * MathF.Sin(up), t = small ? 0.025f : 0.07f;
        y = MathF.Min(y, h - r * 1.0f);
        float at = -MathF.Min(z * 0.2f, r * 0.2f);
        m.Lump("foot", 3, () =>
        {
            if (small) m.Box(steel, -0.12f, 0, at - 0.12f, 0.12f, 0.015f, at + 0.12f, 0, Faces.Bottom);
            else m.Box(Maker.Concrete, -MathF.Min(x, 0.6f), 0, at - 0.45f, MathF.Min(x, 0.6f), 0.12f, at + 0.45f, 0.02f, Faces.Bottom);
        });
        m.Lump("mast", 2, () => m.Always(() => m.Pillar(steel, 0, small ? 0.01f : 0.11f, at, t, y - r * 0.25f - 0.1f, 8)));
        m.Lump("dish", 3, () => m.Hinged("head", new(0, y - r * 0.25f, at), Vector3.UnitY, 360, 0, () => m.Always(() =>
        {
            m.Box(steel, -t * 1.6f, y - r * 0.32f, at - t * 1.6f, t * 1.6f, y + t, at + t * 1.6f);
            m.At(Matrix4x4.CreateRotationX(MathF.PI / 2 - up) * Matrix4x4.CreateTranslation(0, y, at + t), () =>
            {
                float deep = r * 0.28f;
                (float, float)[] bowl = [(0, 0), (r * 0.45f, deep * 0.2f), (r * 0.8f, deep * 0.64f), (r, deep)];
                m.Lathe(f, bowl, 14, crease: 60);
                m.Lathe(f.Shade(0.95f), [.. bowl.Select(p => (p.Item1, p.Item2 + 0.012f)).Reverse()], 14, crease: 60);
                m.Lathe(f, [(r, deep), (r, deep + 0.012f)], 14);
                for (int i = 0; i < 3; i++) { float a = i * MathF.Tau / 3 + MathF.PI; if (m.Level < 2) m.Rod(steel, t * 0.22f, new(MathF.Sin(a) * r * 0.78f, deep * 0.64f, MathF.Cos(a) * r * 0.78f), new(0, r * 0.72f, 0)); }
                m.Box(m.Coat("grey"), -t, r * 0.66f, -t, t, r * 0.82f, t);
            });
        })));
        m.Lump("box", 1, () => { if (!small) m.Box(m.Coat("grey"), -0.16f, h * 0.20f, at + t, 0.16f, h * 0.36f, at + t + 0.16f, 0.01f); else m.Box(m.Coat("grey"), -0.04f, h * 0.15f, at + t, 0.04f, h * 0.25f, at + t + 0.04f); });
        m.Weighs(small ? 9 : 240 * r, Material.Metal, @fixed: true);
        m.Bump(new(-t * 2, 0, at - t * 2), new(t * 2, y, at + t * 2), true);
        m.Bump(new(-r, y - r * 0.7f, at - r * 0.3f), new(r, h, MathF.Min(z, at + r * 0.8f)));
    }, breaks: true, min: V(0.5f, 0.6f, 0.5f));
}
