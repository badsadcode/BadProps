using System.Numerics;
using static BadProps.Core.Types.Modern;

namespace BadProps.Core.Types;

/// <summary>Everything that brings electricity. The points where wires begin are marked, and a game hangs the wires.</summary>
internal static class PowerGrid
{
    public static readonly PropType Pole = Type("utility_pole", "Utility pole", Category.Street, V(2, 9, 0.3f), 410, "Of wood or concrete. Each insulator has a point where a wire begins.", [Setting.Choice("kind", "Kind", new("wood", "Wood"), new("concrete", "Concrete")), Setting.Number("arms", "Arms", 1, 1, 2, 1)], m =>
    {
        float x = m.W / 2, h = m.H, r = MathF.Min(MathF.Min(m.D * 0.42f, 0.17f), h * 0.02f), pin = MathF.Min(0.17f, h * 0.02f);
        bool wood = m.Choice("kind") == "wood";
        var f = wood ? m.Wood.Shade(0.85f) : Maker.Concrete;
        float R(float k) => r * Geo.Lerp(1, 0.68f, k);
        m.Lump("pole_lower", 4, () => Part(0, 0.36f));
        m.Lump("pole_middle", 3, () => Part(0.36f, 0.68f));
        m.Lump("pole_upper", 3, () => Part(0.68f, 1));
        int arms = (int)m.Number("arms");
        for (int i = 0; i < arms; i++)
        {
            float y = h * 0.955f - pin * 0.5f - i * h * 0.09f, reach = i == 0 ? x : x * 0.8f, at = MathF.Min(r * 0.72f + 0.045f, m.D / 2 - 0.052f);
            m.Lump("arm_" + (i + 1), 1, () =>
            {
                m.Always(() => m.Box(wood ? m.Wood : Maker.Steel, -reach, y - 0.05f, at - 0.04f, reach, y + 0.05f, at + 0.04f));
                if (m.Level < 2) foreach (int s in (int[])[-1, 1]) m.Beam(Maker.Steel, new(s * reach * 0.5f, y - 0.04f, at), new(0, y - reach * 0.45f, at - 0.02f), Vector3.UnitZ, 0.04f, 0.012f);
                foreach (float a in (float[])[-0.94f, -0.5f, 0.5f, 0.94f])
                {
                    m.At(a * reach, y + 0.05f, at, () => m.Lathe(new(Bands.Glaze, wood ? new(0.62f, 0.40f, 0.26f) : new(0.80f, 0.84f, 0.82f)), [(0.018f, 0), (0.05f, pin * 0.3f), (0.036f, pin * 0.7f), (0.02f, pin)], 6, crease: 50, top: true, bottom: m.Broken));
                    m.Use("wire", new(a * reach, y + 0.05f + pin, at), Vector3.UnitZ);
                }
            });
            m.Bump(new(-reach, y - 0.05f, at - 0.04f), new(reach, y + 0.05f, at + 0.04f));
        }
        m.Weighs((wood ? 650 : 2300) * MathF.PI * r * r * 0.72f * h, wood ? Material.Wood : Material.Concrete, @fixed: true);
        m.Anchor(new(0, h * 0.6f, r * 0.8f), Vector3.UnitZ);
        m.Anchor(new(0, h * 0.6f, -r * 0.8f), -Vector3.UnitZ);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);

        void Part(float a, float b) => m.Always(() => m.At(0, a * h, 0, () => m.Lathe(f, [(R(a), 0), (R(b), (b - a) * h)], 8, true, top: m.Broken || b == 1, bottom: m.Broken)));
    }, breaks: true, bend: 0.7f, min: V(1, 4, 0.2f), max: V(3, 13, 0.6f));

    public static readonly PropType Transformer = Type("transformer", "Transformer", Category.Street, V(1.6f, 1.6f, 1.2f), 560, "A box on the ground, or a can that hangs on a pole: its back is where the pole is.", [Setting.Choice("kind", "Kind", new("box", "On the ground"), new("can", "For a pole")), Common.Paint(3, "grey", "green", "olive"), Setting.Switch("label", "Place for a warning", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish f = m.Painted(Bands.Paint), glaze = new(Bands.Glaze, new(0.62f, 0.40f, 0.26f));
        float volume;
        m.Reach = 0.3f; // Its fins would darken the whole tank.
        if (m.Choice("kind") == "can")
        {
            float r = MathF.Min(MathF.Min(x, z) * 0.82f, h * 0.36f), body = h * 0.74f;
            m.Lump("tank", 4, () => m.Always(() => m.Lathe(f, [(r * 0.94f, 0), (r, h * 0.03f), (r, body - 0.05f), (r * 1.04f, body - 0.05f), (r * 1.04f, body), (r * 0.5f, body + h * 0.05f)], 14, true, crease: 40, top: true, bottom: true)));
            m.Lump("bracket", 1, () => m.Box(Maker.Steel, -0.08f, h * 0.12f, -z, 0.08f, body - 0.12f, -r * 0.94f));
            foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "bushing_left" : "bushing_right", 0.4f, () => m.At(s * r * 0.45f, body + h * 0.02f, 0, () => Bushing(h - body - h * 0.02f, r * 0.15f)));
            if (m.Level < 2) m.Lump("fins", 1, () => { for (int i = -2; i <= 2; i++) { float a = i * 0.32f; m.At(Matrix4x4.CreateRotationY(a), () => m.Box(f.Shade(0.9f), -0.012f, h * 0.12f, r * 0.97f, 0.012f, h * 0.58f, MathF.Min(r * 1.2f, z * 0.98f))); } });
            if (m.On("label")) m.Blank("label", new(0, r * 0.4f, 0), new(-r * 0.2f, h * 0.60f, r * 1.02f), new(r * 0.2f, h * 0.60f, r * 1.02f));
            foreach (int s in (int[])[-1, 1]) m.Use("wire", new(s * r * 0.45f, h, 0), Vector3.UnitY);
            m.Bump(new(-r, 0, -r), new(r, body, r), true);
            volume = r * r * 3 * body;
        }
        else
        {
            float low = h * 0.08f, body = h * 0.80f, bx = x * 0.72f, bz = z * 0.72f;
            m.Lump("slab", 2, () => m.Box(Maker.Concrete, -x, 0, -z, x, low, z, 0.02f, Faces.Bottom));
            m.Lump("tank", 4, () => m.Always(() => { m.Box(f, -bx, low, -bz, bx, body, bz, 0.03f, Faces.Bottom); m.Box(f, -bx - 0.03f, body - 0.04f, -bz - 0.03f, bx + 0.03f, body + 0.01f, bz + 0.03f); }));
            foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "cooler_left" : "cooler_right", 1, () =>
            {
                if (m.Level == 2) { m.Box(f.Shade(0.85f), s * bx, h * 0.18f, -bz * 0.85f, s * x * 0.95f, body - 0.12f, bz * 0.85f); return; }
                int n = m.Close ? 6 : 3;
                for (int i = 0; i < n; i++) { float a = Geo.Lerp(-bz * 0.85f, bz * 0.85f, i / (n - 1f)); m.Always(() => m.Box(f.Shade(0.9f), s * (bx - 0.004f), h * 0.18f, a - 0.018f, s * x * 0.95f, body - 0.12f, a + 0.018f)); }
            });
            for (int i = 0; i < 3; i++) { float a = (i - 1) * bx * 0.6f; m.Lump("bushing_" + (i + 1), 0.4f, () => m.At(a, body + 0.005f, 0, () => Bushing(h - body - 0.005f, 0.055f))); m.Use("wire", new(a, h, 0), Vector3.UnitY); }
            if (m.On("label")) { float w = bx * 0.6f; m.Blank("label", new(0, w * 0.8f, 0), new(-w / 2, h * 0.38f, bz + 0.004f), new(w / 2, h * 0.38f, bz + 0.004f)); }
            m.Bump(new(-x, 0, -z), new(x, body, z));
            volume = bx * bz * 4 * body;
        }
        m.Weighs(1500 * volume, Material.Metal, @fixed: true, hazard: Hazard.Explosive);

        void Bushing(float tall, float r) => m.Lathe(glaze, [(r, 0), (r * 0.55f, tall * 0.15f), (r, tall * 0.28f), (r * 0.5f, tall * 0.45f), (r * 0.9f, tall * 0.55f), (r * 0.4f, tall * 0.8f), (r * 0.4f, tall)], 7, crease: 60, top: true, bottom: true);
    }, breaks: true);

    public static readonly PropType Cabinet = Type("electrical_cabinet", "Electrical cabinet", Category.Street, V(0.9f, 1.3f, 0.4f), 430, "Two doors, with switches behind them.", [Common.Paint(2, "grey", "green", "sand", "white"), Open, Lit, Setting.Switch("label", "Place for a warning", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = h * 0.07f, front = z - 0.03f, t = 0.02f, e = 0.02f;
        var f = m.Painted(Bands.Paint);
        m.Box(Maker.Concrete, -x + e, 0, -z + e, x - e, low, front, 0, Faces.Bottom);
        m.Shell(f, f.Shade(0.6f), V(-x + e, low, -z + e), V(x - e, h - 0.03f, front), t);
        m.Always(() => m.Box(f, -x, h - 0.03f, -z, x, h, z, 0.008f));
        float back = -z + e + t;
        if (m.Level < 2)
        {
            m.Box(m.Coat("white").Shade(0.8f), -x * 0.8f, h * 0.30f, back, x * 0.8f, h * 0.88f, back + 0.04f, 0, Faces.Back);
            for (int row = 0; row < 2; row++)
            {
                float y = h * (0.40f + row * 0.25f);
                m.Box(Maker.Rubber, -x * 0.7f, y, back + 0.04f, x * 0.7f, y + h * 0.10f, back + 0.09f, 0, Faces.Back);
                if (m.Close) for (int i = 0; i < 5; i++) { float a = (i - 2) * x * 0.27f; m.Box(m.Coat(i == row * 3 ? "red" : "grey"), a - 0.012f, y + h * 0.03f, back + 0.09f, a + 0.012f, y + h * 0.07f, back + 0.11f, 0, Faces.Back); }
            }
            foreach (float a in (float[])[-0.4f, 0, 0.4f]) m.Tube(Maker.Rubber, [new(a * x, h * 0.32f, back + 0.05f), new(a * x * 1.2f, h * 0.18f, back + 0.08f), new(a * x * 0.6f, low + t, back + 0.08f)], 0.013f, 4);
        }
        foreach (int s in (int[])[-1, 1]) m.Hinged(s < 0 ? "door_left" : "door_right", new(s * (x - e), h / 2, front), Vector3.UnitY * s, 120, m.Number("open"), () =>
        {
            m.Always(() => m.Box(f, s * (x - e - 0.003f), low + 0.004f, front, s * 0.003f, h - 0.034f, front + 0.018f));
            if (m.Close) m.Front(Maker.Vent, s > 0 ? x * 0.2f : -x * 0.75f, h * 0.80f, s > 0 ? x * 0.75f : -x * 0.2f, h * 0.88f, front + 0.020f, 0, 0.2f);
            if (s > 0) m.Box(Maker.Rubber, 0.02f, h * 0.48f, front + 0.018f, 0.045f, h * 0.56f, front + 0.028f, 0, Faces.Back);
            if (s < 0 && m.On("label")) { float w = x * 0.5f; m.Blank("label", new(0, w * 0.9f, 0), new(-x * 0.72f, h * 0.52f, front + 0.020f), new(-x * 0.72f + w, h * 0.52f, front + 0.020f)); }
            m.Bump(new(s < 0 ? -x + e : 0, low, front), new(s < 0 ? 0 : x - e, h - 0.03f, front + 0.018f), moves: true);
        });
        m.Lamp("glow", V(x * 0.55f, h * 0.91f, back + 0.04f), V(x * 0.65f, h * 0.935f, back + 0.06f), "green", m.On("lit"), 1);
        m.Weighs(95 * m.W * h * m.D / 0.47f, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, h, front));
        m.Use("open", new(0, h * 0.5f, z), Vector3.UnitZ);
    });

    public static readonly PropType Generator = Type("generator", "Generator", Category.Street, V(2.2f, 1.4f, 1), 460, "In a housing, or a portable one in a place lower than 0.9 m.", [Setting.Choice("kind", "Kind", new("housing", "In a housing"), new("portable", "Portable", 2)), Common.Paint(4, "yellow", "red", "blue", "green", "white"), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish f = m.Painted(Bands.Paint), dark = Maker.Rubber.Shade(1.5f), steel = Maker.Steel;
        if (m.IsOpen("kind") ? h < 0.9f : m.Choice("kind") == "portable")
        {
            float t = MathF.Min(0.018f, h * 0.03f), low = h * 0.12f;
            foreach (int s in (int[])[-1, 1])
            {
                float a = s * (z - t);
                m.Always(() => m.Tube(m.Coat("black"), [new(-x + t, t, a), new(-x + t, h - t * 3, a), new(-x + t * 3, h - t, a), new(x - t * 3, h - t, a), new(x - t, h - t * 3, a), new(x - t, t, a)], t, 5, ends: true));
                m.Rod(m.Coat("black"), t, new(-x + t, low, a), new(x - t, low, a));
                m.Rod(m.Coat("black"), t, new(s * (x - t), h * 0.2f, -z + t), new(s * (x - t), h * 0.2f, z - t));
                if (m.Level < 2) m.Rod(m.Coat("black"), t, new(s * (x - t * 3), h - t, -z + t), new(s * (x - t * 3), h - t, z - t));
            }
            m.Always(() => m.Box(f, -x * 0.85f, h * 0.68f, -z * 0.8f, x * 0.85f, h * 0.93f, z * 0.8f, 0.03f));
            m.Pillar(m.Coat("black"), x * 0.3f, h * 0.93f, 0, 0.035f, h * 0.035f, 8);
            m.Always(() => m.Box(m.Coat("grey"), -x * 0.80f, low, -z * 0.65f, 0, h * 0.66f, z * 0.65f));
            m.Always(() => m.Lying(true, x * 0.42f, h * 0.38f, 0, () => m.Lathe(steel.Shade(0.8f), [(h * 0.24f, -x * 0.44f), (h * 0.24f, x * 0.36f), (h * 0.18f, x * 0.42f)], 10, crease: 40, top: true)));
            m.Box(dark, -x * 0.75f, h * 0.30f, z * 0.65f, -x * 0.1f, h * 0.62f, z * 0.88f);
            if (m.Close) for (int i = 0; i < 3; i++) m.Lying(false, -x * (0.63f - i * 0.2f), h * 0.42f, z * 0.88f, () => m.Lathe(i == 2 ? m.Coat("red") : steel, [(h * 0.045f, 0), (h * 0.045f, 0.008f)], 7, top: true));
            m.Lamp("glow", V(-x * 0.45f, h * 0.53f, z * 0.88f), V(-x * 0.38f, h * 0.57f, z * 0.90f), "green", m.On("lit"), 1);
        }
        else
        {
            float low = h * 0.12f, roof = h * 0.90f, bz = z - 0.03f;
            foreach (int s in (int[])[-1, 1]) m.Box(steel.Shade(0.7f), -x, 0, s * z, x, low, s * (z - 0.12f), 0, Faces.Bottom);
            m.Always(() => m.Box(f, -x, low, -bz, x, roof, bz, 0.04f, Faces.Bottom));
            foreach (int s in (int[])[-1, 1])
            {
                for (int i = 0; i < 2; i++)
                {
                    float a = -x * 0.55f + i * x * 0.75f, w = x * 0.5f;
                    m.Picture(Maker.Vent, new(s > 0 ? a - w / 2 : a + w / 2, low + (roof - low) * 0.18f, s * (bz + 0.003f)), new(s * w, 0, 0), new(0, (roof - low) * 0.5f, 0), 0, 0.5f);
                }
                m.Picture(Maker.Vent, new(s * (x + 0.002f), low + (roof - low) * 0.2f, s * bz * 0.7f), new(0, 0, -s * bz * 1.4f), new(0, (roof - low) * 0.6f, 0), 0, 0.6f);
            }
            m.Box(dark, x * 0.62f, low + (roof - low) * 0.40f, bz, x * 0.90f, roof - 0.12f, bz + 0.012f, 0, Faces.Back);
            m.Lamp("glow", V(x * 0.66f, roof - 0.20f, bz + 0.012f), V(x * 0.72f, roof - 0.16f, bz + 0.024f), "green", m.On("lit"), 2);
            m.Rod(Maker.Rust, 0.035f, new(-x * 0.7f, roof - 0.02f, 0), new(-x * 0.7f, h - 0.04f, 0), new(-x * 0.82f, h - 0.036f, 0));
            foreach (int s in (int[])[-1, 1]) m.Tube(steel, [new(s * x * 0.35f, roof - 0.005f, -0.06f), new(s * x * 0.35f, roof + 0.05f, -0.04f), new(s * x * 0.35f, roof + 0.05f, 0.04f), new(s * x * 0.35f, roof - 0.005f, 0.06f)], 0.012f, 4);
            m.Blank("label", new(0, (roof - low) * 0.18f, 0), new(-x * 0.78f, roof - (roof - low) * 0.26f, bz + 0.004f), new(-x * 0.78f + x * 0.9f, roof - (roof - low) * 0.26f, bz + 0.004f));
            m.Holds(new(0, roof, 0), m.W * 0.6f, m.D * 0.8f, 1);
        }
        m.Weighs(340 * m.W * h * m.D, Material.Metal, hazard: Hazard.Explosive);
        Freight.Corners(m, x * 0.98f, h * 0.12f, z * 0.9f);
        m.Use("wire", new(x * 0.7f, h * 0.45f, z), Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, h * 0.93f, z));
    }, min: V(0.5f, 0.4f, 0.4f), max: V(4, 2.2f, 1.6f));

    public static readonly PropType Solar = Type("solar_panel", "Solar panel", Category.Street, V(1.7f, 1, 1), 140, "On a stand, or on low rails for a roof.", [Setting.Choice("kind", "Kind", new("stand", "On a stand"), new("roof", "For a roof", 2))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = 0.035f;
        bool roof = m.IsOpen("kind") ? h < 0.3f : m.Choice("kind") == "roof";
        var frame = Maker.Steel;
        // From its low edge at the front to its high edge at the back.
        Vector3 low = new(0, roof ? 0.10f : MathF.Min(0.22f, h * 0.25f), z - 0.03f), high = roof ? new(0, 0.10f + (h > 0.3f ? 0.05f : 0), -z + 0.03f) : new(0, h - 0.03f, -z + 0.06f);
        var up = Vector3.Normalize(high - low);
        var n = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, up));
        Vector3 P(float a, float b, float lift) => Vector3.Lerp(low, high, b) + V(a, 0, 0) + n * lift;
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "panel_left" : "panel_right", 3, () => m.Always(() =>
        {
            float a0 = s < 0 ? -x : 0, a1 = s < 0 ? 0 : x;
            Slab(frame, a0, a1, 0, 1, -t, 0);
        }));
        if (!m.Broken) m.Always(() =>
        {
            float e = 0.03f / m.W;
            m.Patch(Maker.Pvc(0.07f, 0.11f, 0.24f).Shade(m.Random("cells").Between(0.85f, 1.15f)), P(-x + 0.03f, e, 0.002f), P(x - 0.03f, e, 0.002f), P(x - 0.03f, 1 - e, 0.002f), P(-x + 0.03f, 1 - e, 0.002f));
            if (!m.Close) return;
            for (int i = 1; i < 6; i++) { float a = -x + m.W * i / 6, w = i == 3 ? 0.007f : 0.003f; m.Patch(frame, P(a - w, e, 0.004f), P(a + w, e, 0.004f), P(a + w, 1 - e, 0.004f), P(a - w, 1 - e, 0.004f)); }
            for (int i = 1; i < 4; i++) { float b = i / 4f, w = 0.003f; m.Patch(frame, P(-x + 0.03f, b - w, 0.004f), P(x - 0.03f, b - w, 0.004f), P(x - 0.03f, b + w, 0.004f), P(-x + 0.03f, b + w, 0.004f)); }
        });
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "legs_left" : "legs_right", 1, () => m.Always(() =>
        {
            float a = s * x * 0.7f;
            Vector3 f = P(a, 0.04f, -t), b = P(a, 0.92f, -t);
            m.Beam(frame, f, f with { Y = 0 }, Vector3.UnitX, 0.04f, 0.04f);
            m.Beam(frame, b, b with { Y = 0 }, Vector3.UnitX, 0.04f, 0.04f);
            m.Beam(frame, f with { Y = 0.02f }, b with { Y = 0.02f }, Vector3.UnitX, 0.035f, 0.035f);
        }));
        m.Weighs(28 * m.W, Material.Glass, hazard: Hazard.Electric);
        m.Use("wire", P(0, 0.9f, -t), -Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, MathF.Max(high.Y * 0.75f, 0.1f), z));

        void Slab(Finish f, float a0, float a1, float b0, float b1, float l0, float l1)
        {
            Vector3 a = P(a0, b0, l0), b = P(a1, b0, l0), c = P(a1, b1, l0), d = P(a0, b1, l0), e = P(a0, b0, l1), g = P(a1, b0, l1), i = P(a1, b1, l1), j = P(a0, b1, l1);
            m.Patch(f, e, g, i, j); m.Patch(f, d, c, b, a); m.Patch(f, a, b, g, e); m.Patch(f, c, d, j, i); m.Patch(f, b, c, i, g); m.Patch(f, d, a, e, j);
        }
    }, breaks: true, min: V(0.8f, 0.18f, 0.6f), max: V(3.4f, 2, 2), bend: 0);
}
