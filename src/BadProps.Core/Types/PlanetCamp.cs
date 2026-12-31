using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What people take along when they stay on a planet, and to get around on it.</summary>
internal static class PlanetCamp
{
    public static readonly PropType Tent = Type("field_tent_scifi", "Field tent, sci-fi", Category.Camp, V(4, 2.5f, 3.4f), 630, "Cloth between thick frames, high enough to stand in. The door swings up and makes a roof in front.", [Open, Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2 - 0.03f, h = m.H, t = 0.12f, d = MathF.Min(0.62f, x * 0.40f), head = MathF.Min(2.02f, h * 0.84f);
        Finish cloth = m.Painted(Bands.Cloth), inside = cloth.Shade(0.62f), hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // The outline, from the right foot over the top to the left one, drawn in by a distance.
        Vector2[] Outline(float by) => [new(x - by, 0), new(x * 0.90f - by, h * 0.56f), new(x * 0.46f - by * 0.5f, h - by), new(-x * 0.46f + by * 0.5f, h - by), new(-x * 0.90f + by, h * 0.56f), new(-x + by, 0)];
        Vector2[] outer = Outline(0), mid = Outline(t * 0.40f), back = Outline(t * 0.48f), inner = Outline(t);
        static Vector3 P(Vector2 p, float z) => new(p, z);
        void Rib(Finish f, float z0, float z1)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector2 p = outer[i], q = outer[i + 1], a = inner[i], b = inner[i + 1];
                m.Always(() => { m.Face(f, P(p, z1), P(p, z0), P(q, z0), P(q, z1)); if (m.Level < 2) m.Face(f, P(b, z1), P(b, z0), P(a, z0), P(a, z1)); m.Face(f, P(a, z1), P(p, z1), P(q, z1), P(b, z1)); m.Face(f, P(b, z0), P(q, z0), P(p, z0), P(a, z0)); });
            }
        }
        float rib = 0.16f;
        Rib(frame, z - rib, z); if (m.Level < 2) Rib(trim, -rib / 2, rib / 2); Rib(frame, -z, -z + rib);
        foreach (var (z0, z1) in ((float, float)[])[(-z + rib, -rib / 2), (rib / 2, z - rib)])
            for (int i = 0; i < 5; i++) m.Always(() => { Canvas(m, cloth, P(mid[i], z1), P(mid[i], z0), P(mid[i + 1], z0), P(mid[i + 1], z1)); Canvas(m, inside, P(back[i + 1], z1), P(back[i + 1], z0), P(back[i], z0), P(back[i], z1)); });
        void Fan(Finish f, Vector3[] c) { for (int i = 1; i + 1 < c.Length; i++) Canvas(m, f, c[0], c[i], c[i + 1]); }
        // Both ends are cloth, the front one around the door.
        void Wall(Finish outside, float at, bool front, params Vector2[] c)
        {
            Vector3[] near = [.. c.Select(p => P(p, at))], far = [.. c.Reverse().Select(p => P(p, at - 0.01f))];
            m.Always(() => { Fan(front ? outside : inside, near); Fan(front ? inside : outside, far); });
        }
        Wall(cloth, -z + rib / 2, false, inner);
        float wall = z - rib / 2;
        Wall(cloth, wall, true, new(d, 0), inner[0], inner[1], inner[2], new(d, h - t));
        Wall(cloth, wall, true, new(-d, h - t), inner[3], inner[4], inner[5], new(-d, 0));
        Wall(cloth, wall, true, new(-d, head), new(d, head), new(d, h - t), new(-d, h - t));
        if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(frame, s * (d + 0.07f), 0, wall - 0.05f, s * d, head, wall + 0.05f, 0, Faces.Bottom | Faces.Top)));
        m.Always(() => m.Box(frame, -d - 0.07f, head, wall - 0.05f, d + 0.07f, head + 0.07f, wall + 0.05f));
        m.Hinged("door", new(0, head, wall + 0.06f), -Vector3.UnitX, 100, m.Number("open"), () =>
        {
            float f = wall + 0.055f;
            m.Always(() => m.Box(hull, -d - 0.05f, 0.03f, f, d + 0.05f, head, f + 0.02f));
            m.Always(() => m.Box(trim, -d - 0.05f, 0.03f, f - 0.004f, d + 0.05f, 0.09f, f + 0.03f));
            if (m.Level < 2) m.Always(() => m.Box(Maker.DarkGlass, -d * 0.55f, head * 0.66f, f + 0.01f, d * 0.55f, head * 0.84f, f + 0.024f, 0, Faces.Back));
            m.Bump(new(-d, 0, f), new(d, head, f + 0.03f), moves: true);
        });
        // A mat, a lamp below the ridge, and boxes that hold the frames down.
        m.Always(() => m.Box(frame.Shade(1.3f), -x + t, 0, -z + rib, x - t, 0.02f, z - rib, 0, Faces.Bottom));
        Downlight(m, "lamp", V(-0.35f, h - t - 0.10f, -0.07f), V(0.35f, h - t - 0.004f, 0.07f), "white", m.On("lit"), 5);
        if (m.Close) Maker.Sides(s => { foreach (float at in (float[])[-z + rib / 2, z - rib / 2]) m.Always(() => m.Box(frame.Shade(0.8f), s * x, 0, at - 0.12f, s * (x - 0.20f), 0.10f, at + 0.12f, 0, Faces.Bottom)); });
        // Light seen through the front.
        m.Always(() => m.Box(trim, d + 0.16f, h * 0.44f, wall - 0.002f, d + 0.42f, h * 0.54f, wall + 0.02f, 0, Faces.Back));
        m.Use("open", new(0, 1, z), Vector3.UnitZ);
        m.Holds(new(0, 0.02f, 0), m.W * 0.80f, m.D * 0.80f, h * 0.7f);
        m.Weighs(16 * m.W * m.D, Material.Cloth, @fixed: true);
        Maker.Sides(s => { m.Bump(new(MathF.Min(s * x, s * x * 0.86f), 0, -z), new(MathF.Max(s * x, s * x * 0.86f), h * 0.8f, z)); m.Bump(new(MathF.Min(s * x, s * d), 0, wall - 0.05f), new(MathF.Max(s * x, s * d), h * 0.8f, z)); });
        m.Bump(new(-x, 0, -z), new(x, h * 0.9f, -z + rib)); m.Bump(new(-x * 0.9f, h * 0.88f, -z), new(x * 0.9f, h, z));
    }, min: V(2.4f, 2.1f, 2), max: V(8, 4, 8));

    public static readonly PropType Light = Type("camp_light", "Camp light", Category.Lighting, V(0.26f, 0.42f, 0.26f), 240, "A lantern with a grip, for the ground or a crate.", [Setting.Choice("light", "Light", new("amber", "Amber"), new("white", "White", 2), new("red", "Red", 2), new("blue", "Blue", 2), new("green", "Green", 2)), Lit], m =>
    {
        float a = MathF.Min(m.W, m.D) / 2, r = a / 0.924f, h = m.H, low = h * 0.26f, high = h * 0.64f, cap = h * 0.76f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        int light = Array.IndexOf(["red", "green", "blue", "amber", "white"], m.Choice("light"));
        var color = Bands.SignalColor(light);
        m.Always(() => Octagon(m, frame, [(r, 0), (r, h * 0.14f), (r * 0.86f, low)]));
        m.Always(() => m.Lathe(Maker.Pvc(color.X * 0.45f + 0.05f, color.Y * 0.45f + 0.05f, color.Z * 0.45f + 0.05f), [(r * 0.66f, low), (r * 0.66f, high)], 8, facets: true, turn: MathF.PI / 8, open: (_, _) => false));
        if (m.On("lit")) m.Glowing("lamp", new(0, (low + high) / 2, 0), () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 8), () => GlowingDrum(m, r * 0.68f, low + 0.002f, high - 0.002f, 8, light)));
        // Posts in the corners guard the glass.
        for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i + MathF.PI / 4), () => m.Always(() => m.Box(frame, -a * 0.10f, low - 0.01f, a * 0.70f, a * 0.10f, high + 0.01f, a * 0.86f, 0, Faces.Top | Faces.Bottom)));
        m.Always(() => m.Lathe(hull, [(r * 0.90f, high), (r * 0.90f, high + h * 0.06f), (r * 0.52f, cap)], 8, facets: true, top: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false));
        if (m.Level < 2) m.Always(() => m.Box(trim, -a * 0.34f, h * 0.035f, a - 0.004f, a * 0.34f, h * 0.10f, a, 0, Faces.Back));
        m.At(0, cap - 0.006f, 0, () => Handle(m, trim, a * 0.52f, h - cap + 0.006f, a * 0.16f, Vector3.UnitY));
        m.Shine("light", new(0, (low + high) / 2, 0), m.On("lit") ? color : default, m.On("lit") ? 5 : 0);
        m.Grip("grip", new(0, h * 0.98f, 0), Vector3.UnitZ, Vector3.UnitY);
        m.Weighs(1.8f, Material.Metal);
        m.Bump(new(-a, 0, -a), new(a, cap, a), round: true);
    });

    public static readonly PropType Sled = Type("cargo_sled", "Cargo sled", Category.Cargo, V(1.3f, 1, 2.6f), 430, "On two runners, to be pulled by whoever has the strength. Its load is a node of its own.", [Setting.Switch("load", "Loaded", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, run = 0.09f, deck = h * 0.30f, up = z * 0.72f, w = 0.11f, thick = 0.05f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        Maker.Sides(s => m.Lump(s < 0 ? "runner_left" : "runner_right", 1.5f, () =>
        {
            float c = s * (x - w / 2);
            m.Always(() => m.Box(frame, s * x, 0, -z, s * (x - w), run, up, 0, m.Level < 2 ? Faces.None : Faces.Bottom));
            m.Always(() => m.Box(trim, s * x, 0, up - 0.004f, s * (x - w), run, z, 0, m.Broken ? Faces.None : Faces.Back, p => p.Z > up + 0.1f ? p with { Y = p.Y + deck * 1.0f } : p));
            if (m.Level < 2) foreach (float at in (float[])[-0.72f, 0, 0.62f]) m.Always(() => m.Box(frame, c - 0.03f, run - 0.004f, z * at - 0.06f, c + 0.03f, deck - thick + 0.004f, z * at + 0.06f, 0, Faces.Top | Faces.Bottom));
        }));
        m.Lump("deck", 3, () =>
        {
            m.Always(() => m.Box(Deck, -x * 0.93f, deck - thick, -z * 0.94f, x * 0.93f, deck, z * 0.80f, 0, Faces.None));
            Maker.Sides(s => m.Always(() => m.Box(hull, s * x * 0.985f, deck - thick * 1.2f, -z * 0.95f, s * x * 0.86f, deck + 0.07f, z * 0.81f, m.Close ? 0.015f : 0)));
        });
        // To push from behind, and to pull at the front.
        m.Lump("bar", 1, () =>
        {
            Maker.Sides(s => m.Always(() => m.Box(frame, s * x * 0.84f, deck - 0.02f, -z * 0.985f, s * x * 0.74f, h - 0.05f, -z * 0.945f, 0, Faces.Bottom)));
            m.Always(() => m.Box(trim, -x * 0.88f, h - 0.055f, -z * 0.995f, x * 0.88f, h, -z * 0.935f));
        });
        m.Lump("nose", 1, () =>
        {
            m.Always(() => m.Box(frame, -x + 0.02f, deck + 0.012f, z - 0.075f, x - 0.02f, deck + 0.072f, z - 0.012f));
            m.Always(() => m.Box(trim, -0.07f, deck - 0.02f, z - 0.085f, 0.07f, deck + 0.09f, z - 0.002f));
        });
        if (m.On("load") && !m.Broken) m.Loose("load", new(0, deck, 0), () =>
        {
            float top = h * 0.86f, y = deck + 0.002f;
            m.Always(() => m.Box(hull, -x * 0.80f, y, -z * 0.86f, x * 0.80f, top, -z * 0.12f, m.Level < 2 ? 0.035f : 0, Faces.Bottom));
            m.Always(() => m.Box(Coat(m, "olive"), -x * 0.78f, y, -z * 0.08f, x * 0.06f, top * 0.90f, z * 0.70f, m.Level < 2 ? 0.03f : 0, Faces.Bottom));
            m.Always(() => m.Box(frame.Shade(1.5f), x * 0.12f, y, -z * 0.08f, x * 0.78f, top * 0.72f, z * 0.66f, m.Level < 2 ? 0.03f : 0, Faces.Bottom));
            if (m.Level == 2) return;
            Finish belt = Padding(m, "accent");
            foreach (var (at, half, high) in ((float, float, float)[])[(-0.68f, 0.80f, top), (-0.30f, 0.80f, top)]) m.Always(() => m.Box(belt, -x * half - 0.008f, y, z * at - 0.03f, x * half + 0.008f, high + 0.008f, z * at + 0.03f, 0, Faces.Bottom));
            m.Always(() => m.Box(belt, -x * 0.78f - 0.008f, y, z * 0.28f, x * 0.06f + 0.008f, top * 0.90f + 0.008f, z * 0.33f, 0, Faces.Bottom));
            if (m.Close) m.Always(() => m.Box(frame, -x * 0.30f, deck + (top - deck) * 0.42f, -z * 0.125f, x * 0.30f, deck + (top - deck) * 0.60f, -z * 0.10f, 0, Faces.Back));
        });
        m.Anchor(new(0, deck + 0.04f, z), Vector3.UnitZ);
        m.Holds(new(0, deck, -z * 0.07f), x * 1.7f, z * 1.7f, 1.2f);
        m.Weighs(m.On("load") ? 260 : 60, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, m.On("load") ? h * 0.86f : deck + 0.07f, z * 0.8f)); m.Bump(new(-x, deck * 0.4f, z * 0.8f), new(x, deck + 0.09f, z)); m.Bump(new(-x * 0.88f, deck, -z), new(x * 0.88f, h, -z * 0.93f));
    }, breaks: true, max: V(2.6f, 2, 5));

    public static readonly PropType Bridge = Type("portable_bridge", "Portable bridge", Category.Military, V(6, 0.5f, 1.8f), 300, "Two halves with a hinge in the middle and a ramp at each end. The node of one half folds over onto the other.", [], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, ramp = MathF.Min(1.25f, x * 0.42f), thick = 0.07f, deck = h * 0.68f, kerb = 0.13f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // Built as the right half; the left one is the same, turned around.
        void Half(string name)
        {
            float a = 0.012f, b = x - ramp;
            m.Lump(name + "_deck", 2, () =>
            {
                m.Always(() => m.Box(Deck, a, deck - thick, -z + kerb, b, deck, z - kerb, 0, Faces.Right));
                m.Always(() => m.Box(Deck, b, deck - thick, -z + kerb, x, deck, z - kerb, 0, Faces.Left, p => p.X > b + 0.01f ? p with { Y = p.Y - deck + thick } : p));
                if (!m.Broken) m.Always(() => m.Box(Warning(m), x - 0.20f, thick * 0.5f, -z + kerb + 0.01f, x - 0.02f, thick + 0.004f, z - kerb - 0.01f, 0, Faces.Bottom | Faces.Left | Faces.Right, p => p with { Y = p.Y + (x - p.X) / ramp * (deck - thick) }));
                if (m.Level < 2) foreach (float at in (float[])[0.30f, 0.68f]) m.Always(() => m.Box(frame, b * at - 0.05f, deck * 0.36f, -z + kerb, b * at + 0.05f, deck - thick, z - kerb, 0, Faces.Top | Faces.Front | Faces.Back));
            });
            Maker.Sides(s => m.Lump(name + (s < 0 ? "_girder_back" : "_girder_front"), 1, () =>
            {
                m.Always(() => m.Box(hull, a, h * 0.22f, s * (z - 0.006f), b, h, s * (z - kerb), 0, m.Broken ? Faces.None : Faces.Right));
                m.Always(() => m.Box(hull, b, h * 0.22f, s * (z - 0.006f), x, h, s * (z - kerb), 0, m.Broken ? Faces.None : Faces.Left, p => p.X > b + 0.01f ? p with { Y = p.Y > h * 0.5f ? h * 0.30f : 0 } : p with { Y = p.Y }));
                if (m.Broken) return;
                if (m.Level < 2) m.Always(() => m.Box(trim, a + 0.25f, h * 0.44f, s * (z - 0.010f), b - 0.1f, h * 0.62f, s * z, 0, s > 0 ? Faces.Back : Faces.Front));
                // Eyes of the hinge at the top, where it folds.
                m.Always(() => m.Box(frame, 0.004f, h * 0.60f, s * (z - 0.03f), 0.16f, h - 0.002f, s * (z - kerb - 0.03f), 0));
            }));
        }
        m.At(Matrix4x4.CreateRotationY(MathF.PI), () => Half("left"));
        m.Hinged("half", new(0, h, 0), Vector3.UnitZ, 180, 0, () =>
        {
            Half("right");
            Walk(1, true);
        });
        Walk(-1, false);
        // Boxes only: the ramp becomes four low steps.
        void Walk(int s, bool moves)
        {
            void Block(float from, float to, float low, float high, float z0, float z1) => m.Bump(new(MathF.Min(s * from, s * to), low, z0), new(MathF.Max(s * from, s * to), high, z1), moves: moves);
            Block(0, x - ramp, deck - thick, deck, -z, z);
            for (int i = 0; i < 4; i++) Block(x - ramp * (1 - i / 4f), x - ramp * (1 - (i + 1) / 4f), 0, Geo.Lerp(deck, thick, (i + 0.5f) / 4), -z, z);
            foreach (int k in (int[])[-1, 1]) Block(0, x - ramp, deck, h, MathF.Min(k * z, k * (z - kerb)), MathF.Max(k * z, k * (z - kerb)));
        }
        m.Weighs(38 * m.W * m.D, Material.Metal, @fixed: true);
        Maker.Sides(s => m.Use("cross", new(s * x, 0, 0), new(-s, 0, 0)));
    }, breaks: true, min: V(3, 0.35f, 1), max: V(12, 0.9f, 3.5f));
}
