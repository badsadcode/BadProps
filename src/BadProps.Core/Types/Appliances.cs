using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>Kitchens, bathrooms and shops with a plug.</summary>
internal static class Appliances
{
    private static readonly Setting Color = Common.Paint(2, "white", "turquoise", "sand", "red", "grey");

    public static readonly PropType Fridge = Type("fridge", "Fridge", Category.Household, V(0.65f, 1.7f, 0.65f), 410, "Standing, or dumped on its back. The doors open.", [Color, Open, Setting.Choice("state", "State", new("standing", "Standing"), new("dumped", "Dumped", 2))], m =>
    {
        // Dumped, it lies on its back and its place is as long as it was high.
        bool dumped = m.Choice("state") == "dumped";
        float w = m.W, h = dumped ? m.D : m.H, d = dumped ? m.H : m.D;
        m.At(dumped ? Matrix4x4.CreateRotationX(-MathF.PI / 2) * Matrix4x4.CreateTranslation(0, d / 2, h / 2) : Matrix4x4.Identity, () =>
        {
            float x = w / 2, z = d / 2, t = MathF.Min(0.05f, w * 0.08f), front = z - MathF.Min(0.07f, d * 0.14f), foot = MathF.Min(0.05f, h * 0.05f), split = h * 0.70f, lid = z - 0.022f;
            Finish f = m.Painted(Bands.Paint), inside = m.Molded("white");
            m.Box(Maker.Rubber, -x * 0.9f, 0, -z * 0.9f, x * 0.9f, foot, front * 0.9f, 0, Faces.Top);
            m.Shell(f, inside, V(-x, foot, -z), V(x, h, front), t);
            m.Always(() => m.Box(inside, -x + t, split - 0.02f, -z + t, x - t, split + 0.02f, front, 0, Faces.Left | Faces.Right | Faces.Back));
            if (m.Level < 2) for (int i = 1; i < 4; i++) m.Box(Maker.Steel, -x + t, Geo.Lerp(foot + t, split, i / 4f), -z + t, x - t, Geo.Lerp(foot + t, split, i / 4f) + 0.008f, front - 0.06f, 0, Faces.Left | Faces.Right | Faces.Back);
            foreach (var (name, y0, y1) in ((string, float, float)[])[("door", foot, split - 0.004f), ("door_freezer", split + 0.004f, h)])
                m.Hinged(name, new(x, (y0 + y1) / 2, front), Vector3.UnitY, 115, name == "door" ? m.Number("open") : m.Number("open") * 0.4f, () =>
                {
                    m.Always(() => m.Box(f, -x, y0, front + 0.004f, x, y1, lid, 0.012f));
                    float a = name == "door" ? y1 - 0.30f * h / 1.7f : y0 + 0.04f, b = name == "door" ? y1 - 0.05f : y0 + 0.04f + 0.18f * h / 1.7f;
                    if (m.Level < 2) m.Box(Maker.Steel, -x + 0.04f, a, lid, -x + 0.065f, b, z, 0, Faces.Back);
                    if (m.Close && name == "door") foreach (float y in (float[])[0.3f, 0.65f]) m.Box(inside, -x + t * 1.2f, Geo.Lerp(y0, y1, y), front - 0.05f, x - t * 1.2f, Geo.Lerp(y0, y1, y) + 0.06f, front + 0.004f, 0, Faces.Front);
                });
            m.Weighs(62 * w * h * d / 0.72f, Material.Metal, hazard: Hazard.Electric);
            m.Bump(new(-x, 0, -z), new(x, h, z));
            m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
            if (!dumped) { m.Holds(new(0, foot + t, -0.03f), w * 0.8f, d * 0.7f, (split - foot) / 4); m.Holds(new(0, h, 0), w * 0.9f, d * 0.8f, 0.4f); }
        });
    }, min: V(0.45f, 0.45f, 0.45f), max: V(1, 2.2f, 2));

    public static readonly PropType Cooker = Type("gas_cooker", "Gas cooker", Category.Household, V(0.6f, 0.9f, 0.6f), 630, "Four burners and an oven, with a hose for a gas bottle.", [Color, Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.93f, foot = h * 0.05f, front = z - 0.05f, t = 0.03f;
        Finish f = m.Painted(Bands.Paint), dark = Maker.Rubber;
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Box(dark, s * x * 0.95f, 0, k * z * 0.85f, s * x * 0.8f, foot, k * z * 0.7f, 0, Faces.Top | Faces.Bottom);
        m.Shell(f, dark.Shade(1.6f), V(-x, foot, -z), V(x, h * 0.80f, front), t);
        m.Always(() => m.Box(f, -x, h * 0.80f, -z, x, top, front, 0, Faces.Bottom));
        m.Always(() => m.Box(m.Coat("grey"), -x, h * 0.81f, front, x, top - 0.012f, front + 0.022f, 0, Faces.Back));
        m.Box(f, -x, top, -z, x, h, -z + 0.03f, 0, Faces.Bottom);
        if (m.Close) for (int i = 0; i < 5; i++) m.Lying(false, (i - 2) * x * 0.36f, h * 0.865f, front + 0.022f, () => m.Lathe(dark, [(0.02f, 0), (0.016f, 0.025f)], 7, top: true));
        if (m.Level < 2) m.Box(Maker.Steel, -x + 0.04f, h * 0.45f, -z + t, x - 0.04f, h * 0.455f, front - 0.02f, 0, Faces.Left | Faces.Right | Faces.Back);
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1])
        {
            float a = s * x * 0.48f, b = k * z * 0.42f, r = x * (s == k ? 0.20f : 0.15f);
            m.Pillar(dark, a, top, b, r, 0.012f, 9, 0.8f);
            if (m.Level < 2) { m.Box(dark, a - r * 1.7f, top + 0.018f, b - 0.005f, a + r * 1.7f, top + 0.028f, b + 0.005f); m.Box(dark, a - 0.005f, top + 0.018f, b - r * 1.7f, a + 0.005f, top + 0.028f, b + r * 1.7f); }
            m.Holds(new(a, top + 0.028f, b), r * 3, r * 3, 0.5f);
        }
        m.Hinged("door", new(0, foot + 0.02f, front), Vector3.UnitX, 85, m.Number("open"), () =>
        {
            m.Always(() => m.Box(f, -x + 0.004f, foot + 0.005f, front, x - 0.004f, h * 0.795f, front + 0.025f));
            m.Always(() => m.Box(Maker.DarkGlass.Shade(0.7f), -x * 0.65f, h * 0.30f, front + 0.02f, x * 0.65f, h * 0.60f, front + 0.028f, 0, Faces.Back));
            m.Tube(Maker.Steel, [new(-x * 0.75f, h * 0.70f, front + 0.022f), new(-x * 0.72f, h * 0.70f, front + 0.042f), new(x * 0.72f, h * 0.70f, front + 0.042f), new(x * 0.75f, h * 0.70f, front + 0.022f)], 0.007f, 4);
        });
        m.Tube(Maker.Pvc(0.75f, 0.35f, 0.15f), [new(x * 0.75f, h * 0.70f, -z + 0.012f), new(x * 0.9f, h * 0.40f, -z + 0.014f), new(x * 0.93f, 0.02f, -z + 0.014f)], 0.011f, 4);
        m.Use("gas", new(x * 0.93f, 0.02f, -z), Vector3.UnitX);
        m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
        m.Weighs(42 * m.W * h * m.D / 0.32f, Material.Metal, hazard: Hazard.Gas);
        m.Bump(new(-x, 0, -z), new(x, top, z));
    });

    public static readonly PropType Sink = Type("sink_unit", "Sink", Category.Household, V(1.4f, 0.9f, 0.6f), 420, "A steel sink on a cupboard, with a tap. The space for a drainer is flat.", [Color, Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.93f - (m.H > 0.5f ? 0.12f : 0), foot = h * 0.08f, front = z - 0.04f, t = 0.02f, slab = 0.035f;
        Finish f = m.Painted(Bands.Paint), steel = Maker.Steel;
        float a0 = -x * 0.88f, a1 = -x * 0.05f, b0 = -z * 0.55f, b1 = z * 0.72f, deep = MathF.Min(0.16f, h * 0.2f);
        m.Box(Maker.Rubber, -x * 0.98f, 0, -z, x * 0.98f, foot, front - 0.05f, 0, Faces.Top | Faces.Bottom);
        m.Shell(f, f.Shade(0.5f), V(-x + 0.01f, foot, -z), V(x - 0.01f, top - deep - 0.01f, front), t);
        m.Always(() => m.Box(f, -x + 0.01f, top - deep - 0.01f, -z, x - 0.01f, top - slab, front, 0, Faces.Top | Faces.Bottom));
        // The top goes around the basin.
        m.Always(() =>
        {
            m.Box(steel, -x, top - slab, -z, a0, top, z);
            m.Box(steel, a1, top - slab, -z, x, top, z);
            m.Box(steel, a0, top - slab, -z, a1, top, b0, 0, Faces.Left | Faces.Right);
            m.Box(steel, a0, top - slab, b1, a1, top, z, 0, Faces.Left | Faces.Right);
            Vector3 P(int i, int k, float y) => new(i < 0 ? a0 : a1, y, k < 0 ? b0 : b1);
            float lo = top - deep;
            m.Face(steel.Shade(0.75f), P(-1, 1, lo), P(1, 1, lo), P(1, -1, lo), P(-1, -1, lo));
            if (m.Level == 2) return;
            m.Face(steel.Shade(0.85f), P(-1, -1, lo), P(1, -1, lo), P(1, -1, top), P(-1, -1, top));
            m.Face(steel.Shade(0.85f), P(1, 1, lo), P(-1, 1, lo), P(-1, 1, top), P(1, 1, top));
            m.Face(steel.Shade(0.85f), P(-1, 1, lo), P(-1, -1, lo), P(-1, -1, top), P(-1, 1, top));
            m.Face(steel.Shade(0.85f), P(1, -1, lo), P(1, 1, lo), P(1, 1, top), P(1, -1, top));
        });
        if (m.Close) { m.Pillar(Maker.Rubber, (a0 + a1) / 2, top - deep, (b0 + b1) / 2, 0.025f, 0.004f, 7); for (int i = 0; i < 6; i++) m.Box(steel.Shade(0.85f), x * (0.12f + i * 0.13f), top, b0, x * (0.12f + i * 0.13f) + 0.012f, top + 0.005f, b1, 0, Faces.Bottom); }
        float tap = (a0 + a1) / 2, tz = -z + (b0 + z) * 0.45f;
        m.Tube(steel, [new(tap, top, tz), new(tap, h - 0.03f, tz), new(tap, h - 0.012f, tz + 0.05f), new(tap, h - 0.012f, tz + 0.14f), new(tap, h - 0.05f, tz + 0.17f)], 0.012f, 5, ends: true);
        foreach (int s in (int[])[-1, 1]) m.Pillar(s < 0 ? m.Coat("red") : m.Coat("blue"), tap + s * 0.09f, top, tz, 0.02f, 0.045f, 6, 0.8f);
        foreach (int s in (int[])[-1, 1]) m.Hinged(s < 0 ? "door_left" : "door_right", new(s * (x - 0.01f), h * 0.45f, front), Vector3.UnitY * s, 110, m.Number("open"), () =>
        {
            m.Always(() => m.Box(f, s * (x - 0.013f), foot + 0.005f, front, s * 0.003f, top - slab - 0.005f, front + 0.02f));
            m.Box(steel, s * 0.05f - 0.007f, h * 0.52f, front + 0.02f, s * 0.05f + 0.007f, h * 0.66f, front + 0.036f, 0, Faces.Back);
        });
        m.Use("water", new(tap, h - 0.05f, tz + 0.17f), -Vector3.UnitY);
        m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
        m.Weighs(48 * m.W * m.D / 0.84f, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, top, z));
        m.Holds(new(x * 0.48f, top + 0.005f, 0), x * 0.9f, m.D * 0.8f, 0.6f);
        m.Holds(new(0, foot + t, 0), m.W * 0.9f, m.D * 0.8f, top - deep - foot - 0.05f);
    }, min: V(1, 0.7f, 0.45f));

    public static readonly PropType Washer = Type("washing_machine", "Washing machine", Category.Household, V(0.6f, 0.85f, 0.6f), 330, "With a round door and a drum behind it. As junk it has lost the door.", [Color, Open, Setting.Choice("state", "State", new("good", "Works"), new("junk", "Junk", 2)), Setting.Switch("lit", "Running", false)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, front = z - 0.045f, y = h * 0.44f, r = MathF.Min(x * 0.62f, h * 0.27f), foot = 0.02f, ply = 0.02f;
        bool junk = m.Choice("state") == "junk";
        Finish f = m.Painted(Bands.Paint), dark = Maker.Rubber;
        int sides = m.Level == 0 ? 16 : 8;
        foreach (int s in (int[])[-1, 1]) m.Box(dark, s * x * 0.9f, 0, -z * 0.85f, s * x * 0.7f, foot, z * 0.7f, 0, Faces.Top);
        m.Always(() => m.Box(f, -x, foot, -z, x, h - ply, front, 0, Faces.Front));
        m.Always(() => m.Box(m.Molded("white"), -x, h - ply, -z, x, h, front + 0.004f, 0, Faces.Bottom));
        // The front has a round hole: a strip from its edge to the rim.
        Vector2 Rim(int i) { float a = (i + 0.5f) * MathF.Tau / sides; return new(MathF.Sin(a) * r, y + MathF.Cos(a) * r); }
        Vector2 Edge(int i) { float a = (i + 0.5f) * MathF.Tau / sides, s = MathF.Sin(a), c = MathF.Cos(a); float k = MathF.Min(x / MathF.Max(MathF.Abs(s), 1e-4f), (c > 0 ? h * 0.82f - y : y - foot) / MathF.Max(MathF.Abs(c), 1e-4f)); return new(s * k, y + c * k); }
        m.Always(() =>
        {
            for (int i = 0; i < sides; i++)
            {
                Vector2 a = Rim(i), b = Rim(i + 1), c = Edge(i + 1), d = Edge(i);
                m.Patch(f, new(a, front), new(b, front), new(c, front), new(d, front));
                // The corner between two edges.
                if (MathF.Abs(MathF.Abs(c.X) - x) < 1e-3f != MathF.Abs(MathF.Abs(d.X) - x) < 1e-3f)
                {
                    Vector2 corner = new(MathF.Sign(c.X + d.X) * x, c.Y + d.Y > 2 * y ? h * 0.82f : foot);
                    m.Patch(f, new(d, front), new(c, front), new(corner, front));
                }
            }
            m.Box(f, -x, h * 0.82f, front - 0.01f, x, h - ply, front + 0.004f, 0, Faces.Back | Faces.Top);
        });
        m.Always(() => m.Lying(false, 0, y, front, () => m.Lathe(Maker.Steel.Shade(0.6f), [(r, 0), (r * 0.98f, -0.05f), (r * 0.98f, -m.D * 0.6f), (0, -m.D * 0.6f)], sides, crease: 40, turn: 0.5f)));
        if (m.Level < 2)
        {
            m.Box(m.Molded("grey"), -x * 0.88f, h * 0.85f, front + 0.004f, -x * 0.35f, h * 0.94f, front + 0.010f, 0, Faces.Back);
            m.Lying(false, x * 0.15f, h * 0.895f, front + 0.004f, () => m.Lathe(m.Molded("grey"), [(0.032f, 0), (0.026f, 0.022f)], 9, top: true));
        }
        m.Lamp("glow", V(x * 0.62f, h * 0.875f, front + 0.004f), V(x * 0.78f, h * 0.90f, front + 0.010f), "green", m.On("lit") && !junk, 0.8f);
        if (!junk) m.Hinged("door", new(-r * 1.12f, y, front + 0.01f), -Vector3.UnitY, 130, m.Number("open"), () =>
        {
            m.Always(() => m.Lying(false, 0, y, front + 0.003f, () => m.Lathe(m.Molded("grey"), [(r * 1.12f, 0), (r * 1.10f, 0.022f), (r * 0.80f, 0.030f)], sides, crease: 40)));
            m.Always(() => m.Lying(false, 0, y, front + 0.003f, () => m.Lathe(Maker.DarkGlass, [(r * 0.80f, 0.030f), (r * 0.4f, 0.020f), (0, 0.014f)], sides, crease: 60)));
            m.Always(() => m.Lying(false, 0, y, front + 0.003f, () => m.Lathe(m.Molded("grey").Shade(0.7f), [(0, 0), (r * 1.12f, 0)], sides)));
        });
        m.Weighs(68 * m.W * h * m.D / 0.31f, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Use("open", new(0, y, z), Vector3.UnitZ);
        m.Holds(new(0, h, 0), m.W * 0.9f, m.D * 0.8f, 0.6f);
    });

    public static readonly PropType Television = Type("television", "Television", Category.Household, V(0.7f, 0.55f, 0.45f), 190, "An old one with a tube, or a flat one. Its screen can be hidden to turn it off.", [Setting.Choice("kind", "Kind", new("tube", "Old, with a tube"), new("flat", "Flat")), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish dark = Maker.Rubber.Shade(1.4f);
        if (m.Choice("kind") == "flat")
        {
            float low = h * 0.13f, t = MathF.Min(0.05f, m.D * 0.2f);
            m.Lump("frame", 3, () => m.Always(() => m.Box(dark, -x, low, -t / 2, x, h, t / 2, 0.006f)));
            m.Lump("stand", 1, () => { m.Box(dark, -x * 0.12f, 0.012f, -t / 2, x * 0.12f, low, t / 2); m.Box(dark, -x * 0.45f, 0, -MathF.Min(z, 0.14f), x * 0.45f, 0.014f, MathF.Min(z, 0.14f), 0, Faces.Bottom); });
            m.Lump("back", 1, () => m.Box(dark, -x * 0.6f, low + 0.04f, -t, x * 0.6f, h * 0.7f, -t / 2, 0, Faces.Front));
            Screen(-x * 0.96f, low + h * 0.03f, x * 0.96f, h * 0.97f, t / 2 + 0.002f);
            m.Bump(new(-x, 0, -t), new(x, h, t));
            m.Weighs(12 * m.W * h / 0.38f, Material.Plastic, hazard: Hazard.Electric);
            return;
        }
        float front = z - 0.03f, mid = z * 0.15f, foot = 0.015f, face = x * 0.62f;
        var wood = new Finish(Bands.Wood, new(0.55f, 0.36f, 0.24f));
        m.Lump("case", 3, () => { m.Always(() => m.Box(wood, -x, foot, mid, x, h, front, 0.012f)); foreach (int s in (int[])[-1, 1]) m.Box(dark, s * x * 0.85f, 0, mid + 0.02f, s * x * 0.7f, foot, front - 0.03f, 0, Faces.Top); });
        // The tube makes the back narrow.
        m.Lump("back", 2, () => m.Always(() => m.Box(dark, -x * 0.9f, foot + 0.02f, -z, x * 0.9f, h * 0.95f, mid, 0, Faces.Front, p => p.Z < 0 ? new(p.X * 0.55f, Geo.Lerp(h * 0.45f, p.Y, 0.6f), p.Z) : p)));
        m.Lump("panel", 1, () =>
        {
            m.Always(() => m.Box(dark, -x * 0.96f, foot + h * 0.04f, front, x * 0.96f, h * 0.96f, z - 0.012f, 0, Faces.Back));
            if (m.Broken) return;
            m.Front(Maker.Vent, face + x * 0.06f, h * 0.10f, x * 0.9f, h * 0.45f, z - 0.010f, 0, 0.1f);
            if (m.Close) for (int i = 0; i < 2; i++) m.Lying(false, (face + x * 0.96f) / 2, h * (0.82f - i * 0.18f), z - 0.012f, () => m.Lathe(Maker.Steel, [(x * 0.10f, 0), (x * 0.08f, 0.012f)], 9, top: true));
        });
        m.Lump("tube", 2, () => m.Always(() => m.Box(Maker.DarkGlass.Shade(0.6f), -x * 0.90f, h * 0.10f, z - 0.013f, face, h * 0.90f, z - 0.006f, 0, Faces.Back)));
        Screen(-x * 0.86f, h * 0.14f, face - x * 0.04f, h * 0.86f, z - 0.003f);
        if (!m.Broken) foreach (int s in (int[])[-1, 1]) if (m.Close && h < 0.4f) m.Rod(Maker.Steel, 0.003f, new(0, h - 0.004f, 0), new(s * x * 0.1f, h, 0));
        m.Weighs(26 * m.W * h * m.D / 0.17f, Material.Glass, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Holds(new(0, h, (mid + front) / 2), m.W * 0.8f, front - mid, 0.3f);

        void Screen(float x0, float y0, float x1, float y1, float at)
        {
            if (m.Choice("kind") == "flat") m.Always(() => m.Front(Maker.DarkGlass.Shade(0.4f), x0, y0, x1, y1, at));
            if (m.On("lit")) m.Glowing("glow", new((x0 + x1) / 2, (y0 + y1) / 2, at), () => m.Front(new(Bands.Signal, new(0.75f)), x0, y0, x1, y1, at + 0.002f, 0.45f, 0.55f));
            m.Shine("light", new((x0 + x1) / 2, (y0 + y1) / 2, at + 0.05f), m.On("lit") ? new Vector3(0.45f, 0.65f, 1) : default, m.On("lit") ? 2.5f : 0, Vector3.UnitZ);
        }
    }, breaks: true, max: V(1.5f, 0.95f, 0.6f));

    public static readonly PropType Radio = Type("radio", "Radio", Category.Household, V(0.35f, 0.2f, 0.12f), 260, "Portable, with a handle and an antenna.", [Common.Paint(3, "red", "grey", "blue", "black", "yellow"), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, top = h * 0.80f, front = z * 0.86f;
        Finish f = m.Painted(Bands.Plastic), dark = Maker.Rubber;
        m.Lump("case", 3, () => m.Always(() => m.Box(f, -x, 0, -z, x, top, front, 0.008f, Faces.Bottom)));
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "speaker_left" : "speaker_right", 1, () => m.Lying(false, s * x * 0.62f, top * 0.46f, front, () =>
        {
            float r = MathF.Min(x * 0.30f, top * 0.38f);
            m.Always(() => m.Lathe(dark, m.Broken ? [(r, 0), (r, z * 0.12f)] : [(r, 0), (r, z * 0.12f), (r * 0.85f, z * 0.12f), (r * 0.25f, z * 0.03f), (0, z * 0.08f)], 10, crease: 40, top: m.Broken, bottom: m.Broken));
        }));
        m.Lump("dial", 1, () => m.Box(Maker.DarkGlass, -x * 0.26f, top * 0.60f, front, x * 0.26f, top * 0.86f, front + z * 0.06f, 0, Faces.Back));
        if (m.On("lit")) m.Glowing("glow", new(0, top * 0.73f, front), () => m.Front(new(Bands.Signal, new(0.75f)), -x * 0.23f, top * 0.64f, x * 0.23f, top * 0.82f, front + z * 0.075f, 0.65f, 0.75f));
        if (m.Close && !m.Broken) for (int i = 0; i < 4; i++) m.Box(Maker.Steel, x * (-0.22f + i * 0.13f), top * 0.18f, front, x * (-0.14f + i * 0.13f), top * 0.34f, front + z * 0.1f, 0, Faces.Back);
        m.Lump("handle", 0.6f, () => m.Tube(dark, [new(-x * 0.8f, top - 0.004f, 0), new(-x * 0.76f, h - 0.007f, 0), new(x * 0.76f, h - 0.007f, 0), new(x * 0.8f, top - 0.004f, 0)], 0.006f, 4, ends: m.Broken));
        if (!m.Broken) m.Rod(Maker.Steel, 0.0025f, new(x * 0.9f, top, -z * 0.7f), new(-x * 0.5f, h * 0.97f, -z * 0.7f));
        m.Weighs(1.8f * m.W * h * m.D / 0.0084f, Material.Plastic, floats: true, hazard: Hazard.Electric);
    }, breaks: true);

    public static readonly PropType Fan = Type("fan", "Fan", Category.Household, V(0.45f, 1.2f, 0.45f), 660, "Standing, on a table, or below a ceiling. Its blades are a node that turns.", [Setting.Choice("kind", "Kind", new("standing", "Standing"), new("ceiling", "Ceiling", 2)), Common.Paint(3, "white", "turquoise", "grey", "black")], m =>
    {
        float h = m.H, reach = MathF.Min(m.W, m.D) / 2;
        var f = m.Painted(Bands.Plastic);
        if (m.Choice("kind") == "ceiling")
        {
            // Hangs from the top of its place.
            float y = MathF.Max(0.05f, h * 0.16f);
            m.Lump("mount", 1, () => { m.Always(() => m.Pillar(f, 0, h - 0.05f, 0, 0.06f, 0.05f, 9)); m.Always(() => m.Rod(Maker.Steel, 0.012f, new(0, y, 0), new(0, h - 0.04f, 0))); });
            m.Lump("motor", 2, () => m.Always(() => m.Pillar(f, 0, 0, 0, MathF.Min(0.11f, reach * 0.3f), y + 0.02f, 12, 0.8f)));
            m.Lump("blades", 1, () => m.Hinged("blades", new(0, y * 0.5f, 0), Vector3.UnitY, 360, 0, () => { for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationX(0.18f) * Matrix4x4.CreateRotationY(i * MathF.PI / 2) * Matrix4x4.CreateTranslation(0, y * 0.55f, 0), () => m.Always(() => m.Box(m.Wood, MathF.Min(0.09f, reach * 0.25f), -0.005f, -MathF.Min(0.065f, reach * 0.14f), reach * 0.985f, 0.005f, MathF.Min(0.065f, reach * 0.14f)))); }));
            m.Weighs(6, Material.Metal, @fixed: true, hazard: Hazard.Electric);
            return;
        }
        float r = MathF.Min(reach * 0.96f, h * 0.36f), mid = h - r, foot = MathF.Min(reach * 0.8f, h * 0.3f), deep = r * 0.28f;
        m.Lump("foot", 3, () => m.Always(() => m.Lathe(f, [(foot, 0), (foot, 0.018f), (foot * 0.25f, 0.05f)], 12, crease: 40, top: true, bottom: m.Broken)));
        if (mid - r * 0.3f > 0.06f) m.Lump("pole", 1, () => m.Always(() => m.Pillar(Maker.Steel, 0, 0.045f, -deep, 0.013f, mid - 0.045f, 7)));
        m.Lump("motor", 2, () => m.Lying(false, 0, mid, -deep * 1.6f, () => m.Lathe(f, [(r * 0.16f, 0), (r * 0.24f, deep * 0.3f), (r * 0.24f, deep * 1.2f)], 10, crease: 40, top: true, bottom: true)));
        m.Lump("cage", 1, () => m.Always(() =>
        {
            foreach (var (k, z0) in ((float, float)[])[(1, -deep * 0.1f), (0.62f, deep * 0.72f)]) m.Lying(false, 0, mid, z0, () => m.Lathe(Maker.Steel, [(r * k - 0.006f, 0), (r * k, 0), (r * k, 0.008f), (r * k - 0.006f, 0.008f), (r * k - 0.006f, 0)], 14));
            int n = m.Close ? 10 : 5;
            if (m.Level < 2) for (int i = 0; i < n; i++)
            {
                float a = i * MathF.Tau / n;
                Vector3 way = new(MathF.Sin(a), MathF.Cos(a), 0);
                m.Tube(Maker.Steel, [V(0, mid, deep * 0.80f) + way * r * 0.12f, V(0, mid, deep * 0.76f) + way * r * 0.62f, V(0, mid, 0) + way * (r - 0.004f)], 0.003f, 3, ends: m.Broken);
                if (i % 2 == 0) m.Tube(Maker.Steel, [V(0, mid, 0) + way * (r - 0.004f), V(0, mid, -deep * 0.5f) + way * r * 0.24f], 0.003f, 3, ends: m.Broken);
            }
            m.Lying(false, 0, mid, deep * 0.76f, () => m.Lathe(f, [(r * 0.14f, 0), (r * 0.14f, 0.008f)], 9, top: true, bottom: true));
        }));
        m.Lump("blades", 1, () => m.Hinged("blades", new(0, mid, deep * 0.2f), Vector3.UnitZ, 360, 0, () =>
        {
            m.Lying(false, 0, mid, -deep * 0.1f, () => m.Lathe(f, [(r * 0.15f, 0), (r * 0.12f, deep * 0.5f)], 8, top: true, bottom: true));
            for (int i = 0; i < 3; i++) m.At(Matrix4x4.CreateRotationY(0.45f) * Matrix4x4.CreateRotationZ(i * MathF.Tau / 3) * Matrix4x4.CreateTranslation(0, mid, deep * 0.15f), () => m.Always(() => m.Box(Maker.Pvc(0.45f, 0.62f, 0.68f), -r * 0.24f, r * 0.12f, -0.003f, r * 0.24f, r * 0.84f, 0.003f, 0, Faces.None, p => p.Y < r * 0.4f ? p with { X = p.X * 0.4f } : p)));
        }));
        m.Weighs(5.5f * h / 1.2f, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-foot, 0, -foot), new(foot, 0.05f, foot));
        m.Bump(new(-r, mid - r, -deep), new(r, h, deep));
    }, breaks: true, min: V(0.25f, 0.3f, 0.25f), max: V(1.4f, 1.6f, 1.4f));

    public static readonly PropType AirConditioner = Type("air_conditioner", "Air conditioner", Category.Household, V(0.8f, 0.6f, 0.3f), 330, "Hangs on a wall and drips. The origin is on the wall.", [Common.Paint(1, "white", "sand", "grey"), Setting.Switch("drips", "Drips", true)], m =>
    {
        float x = m.W / 2, h = m.H / 2, d = m.D, low = -h + m.H * 0.12f, front = d - 0.02f, back = d * 0.22f, r = MathF.Min(x * 0.48f, m.H * 0.36f), cx = -x * 0.35f, cy = low + (h - low) / 2;
        Finish f = m.Painted(Bands.Paint).Shade(m.Random("sun").Between(0.88f, 1.02f)), dark = Maker.Rubber;
        m.Lump("case", 4, () => m.Always(() => m.Box(f, -x, low, back, x, h, front, 0.012f)));
        m.Lump("bracket", 1, () => { foreach (int s in (int[])[-1, 1]) { m.Box(Maker.Rust, s * x * 0.65f - 0.018f, low - 0.03f, 0, s * x * 0.65f + 0.018f, low, front); m.Box(Maker.Rust, s * x * 0.65f - 0.018f, -h, 0, s * x * 0.65f + 0.018f, h * 0.5f, 0.02f); } });
        m.Lump("fan", 1, () => m.Lying(false, cx, cy, front, () => m.Always(() => m.Lathe(dark, m.Broken ? [(r, 0), (r, 0.016f)] : [(r, 0), (r, 0.018f), (r * 0.9f, 0.018f), (r * 0.88f, 0.002f), (0, 0.002f)], 14, crease: 40, top: m.Broken, bottom: m.Broken))));
        if (!m.Broken)
        {
            if (m.Level < 2) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationZ(i * MathF.PI / 4) * Matrix4x4.CreateTranslation(cx, cy, front), () => m.Box(Maker.Steel, -r * 0.94f, -0.004f, 0.013f, r * 0.94f, 0.004f, 0.018f, 0, Faces.Back | Faces.Left | Faces.Right));
            m.Hinged("fan", new(cx, cy, front + 0.008f), Vector3.UnitZ, 360, 0, () => { for (int i = 0; i < 3; i++) m.At(Matrix4x4.CreateRotationZ(i * MathF.Tau / 3) * Matrix4x4.CreateTranslation(cx, cy, front), () => m.Box(m.Molded("grey"), -r * 0.2f, r * 0.08f, 0.005f, r * 0.2f, r * 0.80f, 0.010f, 0, Faces.Back, p => p.Y < r * 0.3f ? p with { X = p.X * 0.5f } : p)); });
            m.Front(Maker.Vent, x * 0.30f, low + (h - low) * 0.15f, x * 0.90f, low + (h - low) * 0.80f, front + 0.002f, 0, 0.18f);
            m.Tube(m.Molded("white"), [new(x * 0.8f, low + 0.06f, back + 0.01f), new(x * 0.8f, low + 0.03f, 0.03f), new(x * 0.8f, -h + 0.005f, 0.025f)], 0.014f, 4);
            // What has run down from it.
            if (m.On("drips") && m.Level < 2) m.Box(new(Bands.Rust, new(0.75f)), x * 0.1f, low + 0.02f, front, x * 0.16f, low + (h - low) * 0.14f, front + 0.002f, 0, Faces.Back);
        }
        if (m.On("drips")) m.Use("drip", new(x * 0.8f, -h, 0.025f), -Vector3.UnitY);
        m.Weighs(36 * m.W * m.H * d / 0.144f, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x, low, 0), new(x, h, d));
        m.Holds(new(0, h, d * 0.55f), m.W * 0.9f, d * 0.7f, 0.5f);
    }, breaks: true, mounts: [Mount.Wall]);

    public static readonly PropType Toilet = Type("toilet", "Bathroom", Category.Household, V(0.4f, 0.8f, 0.65f), 420, "A toilet, a washbasin or a shower.", [Setting.Choice("kind", "Kind", new("toilet", "Toilet"), new("basin", "Washbasin"), new("shower", "Shower", 2)), Setting.Switch("lid", "Lid is down", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var white = new Finish(Bands.Glaze, new(0.93f, 0.93f, 0.90f));
        string kind = m.Choice("kind");
        if (kind == "toilet")
        {
            float seat = h * 0.50f, tank = -z + m.D * 0.28f, r = MathF.Min(x * 0.92f, (z - tank) / 2), mid = z - (z - tank) / 2, stretch = (z - tank) / 2 / r;
            Vector3 Long(Vector3 p) => new(p.X, p.Y, p.Z * stretch);
            m.Lump("bowl", 3, () => m.At(0, 0, mid, () =>
            {
                m.Always(() => m.Lathe(white, [(r * 0.62f, 0), (r * 0.52f, seat * 0.35f), (r * 0.95f, seat * 0.85f), (r, seat * 0.94f)], 12, crease: 45, warp: Long, top: m.Broken, bottom: m.Broken));
                if (!m.Broken && !m.On("lid")) m.Lathe(white.Shade(0.8f), [(r * 0.62f, seat * 0.94f), (r * 0.3f, seat * 0.55f), (0, seat * 0.5f)], 12, crease: 60, warp: Long);
            }));
            m.Lump("seat", 1, () => m.At(0, 0, mid, () => m.Always(() => { if (m.On("lid") || m.Broken) m.Lathe(m.Molded("white"), [(r, seat * 0.94f), (r, seat)], 12, warp: Long, top: true, bottom: m.Broken); else m.Lathe(m.Molded("white"), [(r * 0.62f, seat * 0.94f), (r, seat * 0.94f), (r, seat), (r * 0.62f, seat), (r * 0.62f, seat * 0.94f)], 12, warp: Long); })));
            if (!m.On("lid") && !m.Broken) m.Always(() => m.Box(m.Molded("white"), -r * 0.95f, seat, tank + 0.01f, r * 0.95f, h * 0.96f, tank + 0.03f, 0.01f, Faces.None, p => p.Y > h * 0.8f ? p with { X = p.X * 0.7f } : p));
            m.Lump("tank", 2, () => { m.Always(() => m.Box(white, -x, seat * 0.96f, -z, x, h * 0.95f, tank, 0.02f)); m.Always(() => m.Box(white, -x, h * 0.95f, -z, x, h, tank, 0.008f)); });
            m.Lump("neck", 1, () => m.Box(white, -r * 0.45f, 0, -z * 0.95f, r * 0.45f, seat * 0.96f, mid, 0, m.Broken ? Faces.None : Faces.Front | Faces.Top | Faces.Bottom));
            m.Use("sit", new(0, seat, mid), Vector3.UnitZ);
            m.Weighs(32 * m.W * h * m.D / 0.21f, Material.Glass, @fixed: true);
        }
        else if (kind == "basin")
        {
            float top = h * 0.88f, r = MathF.Min(x, z) * 0.96f, sx = x * 0.98f / r, sz = z * 0.98f / r;
            Vector3 Wide(Vector3 p) => new(p.X * sx, p.Y, p.Z * sz);
            m.Lump("foot", 2, () => m.Always(() => m.Lathe(white, [(r * 0.45f, 0), (r * 0.32f, h * 0.10f), (r * 0.30f, h * 0.62f)], 9, crease: 40, top: m.Broken, bottom: m.Broken)));
            m.Lump("basin", 3, () => m.Always(() => m.Lathe(white, m.Broken ? [(r * 0.36f, h * 0.60f), (r * 0.94f, h * 0.80f), (r, top)] : [(r * 0.30f, h * 0.60f), (r * 0.94f, h * 0.80f), (r, top), (r * 0.86f, top), (r * 0.60f, h * 0.74f), (0, h * 0.70f)], 14, crease: 45, warp: Wide, top: m.Broken, bottom: m.Broken)));
            m.Lump("tap", 0.4f, () => m.Rod(Maker.Steel, 0.011f, new(0, top - 0.01f, -z * 0.86f), new(0, h - 0.02f, -z * 0.86f), new(0, h - 0.012f, -z * 0.72f), new(0, h - 0.03f, -z * 0.42f)));
            m.Use("water", new(0, h - 0.03f, -z * 0.42f), -Vector3.UnitY);
            m.Weighs(18, Material.Glass, @fixed: true);
        }
        else
        {
            float tray = h * 0.07f, px = 0, pz = -z + 0.04f;
            m.Lump("tray", 4, () => { if (m.Broken) m.Box(white, -x, 0, -z, x, tray, z); else m.Tray(white, V(-x, 0, -z), V(x, tray, z), 0.035f, tray * 0.4f); });
            m.Lump("pipe", 1, () => m.Always(() => m.Rod(Maker.Steel, 0.012f, new(px, tray * 0.5f, pz), new(px, h * 0.96f, pz), new(px, h - 0.013f, pz + 0.06f), new(px, h - 0.013f, 0))));
            m.Lump("head", 0.5f, () => m.Always(() => m.Pillar(Maker.Steel, px, h - 0.05f, 0, MathF.Min(0.07f, x * 0.4f), 0.025f, 10, 0.4f)));
            m.Lump("taps", 0.5f, () => { foreach (int s in (int[])[-1, 1]) m.Lying(false, s * MathF.Min(0.09f, x * 0.5f), h * 0.52f, pz, () => m.Lathe(m.Coat(s < 0 ? "red" : "blue"), [(0.026f, 0), (0.022f, 0.045f)], 7, top: true, bottom: true)); m.Box(Maker.Steel, -MathF.Min(0.12f, x * 0.65f), h * 0.51f, pz - 0.012f, MathF.Min(0.12f, x * 0.65f), h * 0.53f, pz + 0.012f); });
            m.Use("water", new(px, h - 0.05f, 0), -Vector3.UnitY);
            m.Weighs(24, Material.Metal, @fixed: true);
        }
        m.Bump(new(-x, 0, -z), new(x, kind == "shower" ? h * 0.07f : h * 0.9f, z));
    }, breaks: true, max: V(1, 2.3f, 1));

    public static readonly PropType DrinksCooler = Type("drinks_cooler", "Drinks cooler", Category.Household, V(0.6f, 1.9f, 0.6f), 330, "A lit fridge with a glass door, full of bottles without a brand.", [Common.Paint(3, "red", "blue", "green", "white"), Open, Lit, Setting.Choice("contents", "Contents", new("full", "Drinks"), new("empty", "Nothing")), Setting.Switch("label", "Place for a sign", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.04f, front = z - 0.04f, foot = h * 0.10f, head = h * 0.86f;
        Finish f = m.Painted(Bands.Paint), inside = m.Molded("white");
        m.Lump("foot", 2, () => { m.Box(Maker.Rubber.Shade(1.4f), -x, 0, -z, x, foot, front, 0, Faces.Bottom | Faces.Top); if (!m.Broken) m.Front(Maker.Vent, -x * 0.8f, foot * 0.2f, x * 0.8f, foot * 0.8f, front + 0.002f, 0, 0.3f); });
        m.Lump("case", 5, () => m.Shell(f, inside, V(-x, foot, -z), V(x, head, front), t));
        m.Lump("head", 2, () => m.Always(() => m.Box(f, -x, head, -z, x, h, z, 0.012f)));
        for (int i = 0; i < 4; i++)
        {
            float y0 = Geo.Lerp(foot + t, head - t, i / 4f), y1 = Geo.Lerp(foot + t, head - t, (i + 1) / 4f);
            if (i > 0 && !m.Broken && m.Level < 2) m.Box(Maker.Steel, -x + t, y0 - 0.008f, -z + t, x - t, y0, front - 0.04f, 0, Faces.Left | Faces.Right | Faces.Back);
            // Rows of bottles as one picture that stands a little back.
            if (m.Choice("contents") == "full" && !m.Broken && m.Level < 2) m.Front(new(Bands.Goods, Vector3.One), -x + t, y0, x - t, y0 + (y1 - y0) * 0.82f, front - 0.06f - 0.02f * (i % 2), i * 0.25f, i * 0.25f + 0.25f);
            m.Holds(new(0, y0, -0.03f), m.W * 0.8f, m.D * 0.7f, y1 - y0);
        }
        if (m.On("lit")) m.Glowing("glow", new(0, head - t, front), () => { m.Front(new(Bands.Signal, Vector3.One), -x + t, head - t - 0.03f, x - t, head - t, front - 0.02f, 0.85f, 0.95f); if (m.On("label")) m.Front(new(Bands.Signal, new(0.85f)), -x * 0.90f, head + (h - head) * 0.12f, x * 0.90f, h - (h - head) * 0.12f, z + 0.001f, 0.85f, 0.95f); });
        m.Shine("light", new(0, h * 0.6f, front), m.On("lit") ? Bands.SignalColor(4) : default, m.On("lit") ? 3 : 0, Vector3.UnitZ);
        if (m.On("label")) m.Blank("label", new(0, (h - head) * 0.6f, 0), new(-x * 0.80f, head + (h - head) * 0.2f, z + 0.003f), new(x * 0.80f, head + (h - head) * 0.2f, z + 0.003f));
        m.Lump("door", 2, () => m.Hinged("door", new(x, (foot + head) / 2, front), Vector3.UnitY, 110, m.Number("open"), () => m.Always(() =>
        {
            float b = 0.04f, a = -x + 0.003f, c = x - 0.003f, y0 = foot + 0.003f, y1 = head - 0.003f;
            // No pane: one opaque material cannot show what is behind it.
            m.Box(Maker.Steel, a, y0, front, a + b, y1, z - 0.012f);
            m.Box(Maker.Steel, c - b, y0, front, c, y1, z - 0.012f);
            m.Box(Maker.Steel, a + b, y0, front, c - b, y0 + b, z - 0.012f, 0, Faces.Left | Faces.Right);
            m.Box(Maker.Steel, a + b, y1 - b, front, c - b, y1, z - 0.012f, 0, Faces.Left | Faces.Right);
            if (m.Level < 2) m.Box(Maker.Rubber, a + 0.008f, h * 0.42f, z - 0.012f, a + 0.03f, h * 0.58f, z, 0, Faces.Back);
        })));
        m.Weighs(85 * m.W * h * m.D / 0.68f, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
    }, breaks: true);

    public static readonly PropType Register = Type("cash_register", "Cash register", Category.Household, V(0.4f, 0.35f, 0.45f), 420, "With a drawer, or a small safe with a door.", [Setting.Choice("kind", "Kind", new("register", "Cash register"), new("safe", "Safe")), Common.Paint(2, "grey", "sand", "black", "green"), Open, Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish dark = Maker.Rubber.Shade(1.4f);
        if (m.Choice("kind") == "safe")
        {
            var f = m.Painted(Bands.Paint);
            float front = z - 0.045f, t = MathF.Min(0.035f, m.W * 0.1f);
            m.Shell(f, f.Shade(0.5f), V(-x, 0, -z), V(x, h, front), t);
            m.Hinged("door", new(x, h / 2, front), Vector3.UnitY, 120, m.Number("open"), () =>
            {
                m.Always(() => m.Box(f, -x + 0.002f, 0.004f, front, x - 0.002f, h - 0.004f, front + 0.022f));
                m.Lying(false, -x * 0.25f, h * 0.56f, front + 0.022f, () => m.Lathe(Maker.Steel, [(h * 0.10f, 0), (h * 0.09f, 0.008f), (h * 0.045f, 0.01f), (h * 0.04f, 0.02f)], 10, crease: 40, top: true));
                m.Box(Maker.Steel, -x * 0.72f, h * 0.36f, front + 0.022f, -x * 0.60f, h * 0.66f, front + 0.036f, 0, Faces.Back);
            });
            m.Weighs(420 * m.W * h * m.D, Material.Metal);
            m.Holds(new(0, t, -0.02f), m.W * 0.75f, m.D * 0.7f, h * 0.7f);
        }
        else
        {
            var f = m.Painted(Bands.Plastic);
            float tray = h * 0.30f, front = z - 0.02f, back = h * 0.70f;
            m.Shell(f.Shade(0.7f), dark, V(-x, 0, -z), V(x, tray, front), 0.012f);
            m.Sliding("drawer", new(0, tray / 2, front), Vector3.UnitZ, m.D * 0.6f, m.Number("open"), () =>
            {
                m.Always(() => m.Box(f.Shade(0.7f), -x, 0.004f, front, x, tray - 0.003f, z));
                if (m.Level == 2) return;
                m.Tray(dark, V(-x + 0.016f, 0.014f, -z * 0.5f), V(x - 0.016f, tray * 0.75f, front), 0.006f);
                if (m.Close) for (int i = -1; i <= 1; i++) m.Box(dark, i * x * 0.45f - 0.003f, 0.02f, -z * 0.45f, i * x * 0.45f + 0.003f, tray * 0.7f, front - 0.006f, 0, Faces.Bottom);
            });
            // The body slopes down to the keys.
            m.Always(() => m.Box(f, -x * 0.94f, tray, -z * 0.95f, x * 0.94f, back, z * 0.85f, 0, Faces.Bottom, p => p.Y > tray + 0.01f ? p.Z > 0 ? new(p.X, tray + h * 0.10f, p.Z) : p : p));
            float slope = MathF.Atan2(back - tray - h * 0.10f, m.D * 0.9f);
            if (m.Close) for (int i = 0; i < 4; i++) for (int k = 0; k < 4; k++)
                m.At(Matrix4x4.CreateRotationX(slope) * Matrix4x4.CreateTranslation((i - 2.2f) * x * 0.30f, tray + h * 0.10f + (0.12f + k * 0.17f) * (back - tray - h * 0.10f), Geo.Lerp(z * 0.85f, -z * 0.95f, 0.12f + k * 0.17f)), () => m.Box(i == 3 && k == 0 ? m.Molded("red") : m.Molded("white"), -x * 0.11f, -0.004f, -z * 0.11f, x * 0.11f, 0.010f, z * 0.11f, 0, Faces.Bottom));
            m.Rod(dark, 0.014f, new(x * 0.45f, back - 0.03f, -z * 0.7f), new(x * 0.45f, h * 0.84f, -z * 0.7f));
            m.Always(() => m.Box(dark, -x * 0.1f, h * 0.80f, -z * 0.80f, x * 0.94f, h, -z * 0.58f));
            if (m.On("lit")) m.Glowing("glow", new(x * 0.42f, h * 0.9f, -z * 0.58f), () => m.Front(new(Bands.Signal, new(0.8f)), 0, h * 0.84f, x * 0.84f, h * 0.96f, -z * 0.58f + 0.002f, 0.25f, 0.35f));
            m.Weighs(9 * m.W * h * m.D / 0.063f, Material.Plastic, hazard: Hazard.Electric);
        }
        m.Bump(new(-x, 0, -z), new(x, h * 0.8f, z));
        m.Use("open", new(0, h * 0.4f, z), Vector3.UnitZ);
    });
}
