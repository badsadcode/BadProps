using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What people put up on a planet to find out what is there.</summary>
internal static class PlanetField
{
    /// <summary>Four legs to the corners of the place, each with a pad. They start at <paramref name="high"/>, <paramref name="near"/> of the way to the corner.</summary>
    static void Legs(Maker m, Finish leg, Finish pad, float high, float near, float thick, float foot)
    {
        float x = m.W / 2, z = m.D / 2;
        foreach (int s in (int[])[-1, 1]) m.Lump(s < 0 ? "legs_left" : "legs_right", 1, () =>
        {
            foreach (int d in (int[])[-1, 1])
            {
                Vector3 to = new(s * (x - foot), foot * 0.3f, d * (z - foot)), from = new(s * (x - foot) * near, high, d * (z - foot) * near);
                if (m.Level < 2 || m.Broken) m.Always(() => m.Box(pad, s * x, 0, d * z, s * (x - foot * 2), foot * 0.45f, d * (z - foot * 2), 0, Faces.Bottom));
                m.Always(() => m.Beam(leg, to, from, Vector3.Normalize(new(s * z, 0, -d * x)), thick, thick));
            }
        });
    }

    public static readonly PropType Marker = Type("survey_marker", "Survey marker", Category.Mining, V(0.3f, 1.4f, 0.3f), 160, "Somebody measured here. A post with stripes, a number plate and a lamp.", [Lit, Sign], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, w = r * 0.36f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 2, () => m.Always(() => m.Box(frame, -r, 0, -r, r, h * 0.07f, r, 0, m.Broken ? Faces.None : Faces.Bottom, p => p.Y > 0.01f ? new(p.X * 0.6f, p.Y, p.Z * 0.6f) : p)));
        m.Lump("post", 2, () => m.Always(() => m.Box(hull, -w, h * 0.06f, -w, w, h * 0.62f, w, 0, Faces.Top | Faces.Bottom)));
        m.Lump("stripes", 1, () => m.Always(() => m.Box(Warning(m), -w * 1.15f, h * 0.62f, -w * 1.15f, w * 1.15f, h * 0.80f, w * 1.15f, 0, m.Level < 2 ? Faces.None : Faces.Top | Faces.Bottom)));
        m.Lump("head", 1, () =>
        {
            m.Always(() => m.Box(trim, -w * 1.6f, h * 0.80f, -w * 1.6f, w * 1.6f, h * 0.88f, w * 1.6f, m.Close ? 0.008f : 0));
            m.Always(() => m.Box(frame, -w * 1.5f, h * 0.97f, -w * 1.5f, w * 1.5f, h, w * 1.5f));
        });
        if (!m.Broken)
        {
            m.Lamp("lamp", V(-w * 1.1f, h * 0.88f, -w * 1.1f), V(w * 1.1f, h * 0.97f, w * 1.1f), Light(m), m.On("lit"), 3);
            m.Always(() => m.Box(frame, -r * 0.72f, h * 0.44f, w - 0.004f, r * 0.72f, h * 0.58f, w + 0.02f, 0, Faces.Back));
            if (m.On("label")) m.Blank("label", new(0, h * 0.12f, 0), new(-r * 0.66f, h * 0.45f, w + 0.023f), new(r * 0.66f, h * 0.45f, w + 0.023f));
            else if (m.Level < 2) m.Always(() => m.Box(hull, -r * 0.60f, h * 0.46f, w + 0.015f, r * 0.60f, h * 0.56f, w + 0.026f, 0, Faces.Back));
        }
        m.Weighs(9, Material.Metal, @fixed: true);
        m.Bump(new(-r, 0, -r), new(r, h * 0.07f, r)); m.Bump(new(-w, 0, -w), new(w, h, w));
    }, breaks: true);

    public static readonly PropType Drill = Type("drill_rig", "Drill rig", Category.Mining, V(2.4f, 4.6f, 2.4f), 1110, "Takes samples from deep below. The drive slides down the mast, and the drill that hangs from it turns.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, low = h * 0.15f, deck = h * 0.21f, mast = x * 0.15f, bz = -z * 0.38f, fz = -z * 0.12f, dz = z * 0.18f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), steel = frame.Shade(1.9f);
        Legs(m, frame, frame, deck, 0.40f, 0.13f, 0.17f);
        // The base leaves room for the drill between its two arms.
        m.Lump("base", 3, () =>
        {
            m.Always(() => m.Box(frame, -x * 0.56f, low, -z * 0.60f, x * 0.56f, deck, fz, m.Level < 2 ? 0.03f : 0));
            Maker.Sides(s => m.Always(() => m.Box(hull, s * x * 0.56f, low, fz, s * x * 0.28f, deck, z * 0.56f, m.Level < 2 ? 0.03f : 0, Faces.Back)));
            if (!m.Broken && m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(Warning(m), s * x * 0.54f, low + 0.03f, z * 0.55f, s * x * 0.30f, deck - 0.03f, z * 0.575f, 0, Faces.Back)));
        });
        m.Lump("mast", 3, () =>
        {
            m.Always(() => m.Box(hull, -mast, deck - 0.02f, bz, mast, h * 0.95f, fz - 0.05f, m.Level < 2 ? 0.03f : 0, Faces.Bottom | Faces.Top));
            // Two rails for the drive.
            if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(steel, s * mast * 0.80f, deck, fz - 0.06f, s * mast * 0.40f, h * 0.94f, fz, 0, Faces.Back | Faces.Top | Faces.Bottom)));
        });
        m.Lump("head", 1, () =>
        {
            m.Always(() => m.Box(frame, -mast * 1.5f, h * 0.93f, bz - 0.05f, mast * 1.5f, h - 0.12f, z * 0.10f, m.Level < 2 ? 0.03f : 0));
            m.Always(() => m.Box(frame, -0.09f, h - 0.03f, -z * 0.24f - 0.09f, 0.09f, h, -z * 0.24f + 0.09f));
        });
        if (!m.Broken) m.Lamp("lamp", V(-0.07f, h - 0.12f, -z * 0.24f - 0.07f), V(0.07f, h - 0.03f, -z * 0.24f + 0.07f), Light(m), m.On("lit"), 6);
        float d0 = h * 0.60f, d1 = h * 0.73f;
        m.Sliding("drive", new(0, d0, dz), -Vector3.UnitY, h * 0.34f, 0, () =>
        {
            m.Lump("drive", 2, () =>
            {
                m.Always(() => m.Box(trim, -mast * 1.35f, d0, fz + 0.006f, mast * 1.35f, d1, dz + 0.17f, m.Level < 2 ? 0.035f : 0));
                if (m.Level < 2) m.Always(() => m.At(0, 0, dz, () => m.Lathe(frame, [(0.15f, d1 - 0.01f), (0.15f, d1 + 0.16f), (0.10f, d1 + 0.22f)], 8, facets: true, top: true, bottom: m.Broken, open: (_, _) => false)));
            });
            m.Hinged("drill", new(0, d0, dz), Vector3.UnitY, 360, 0, () => m.Lump("drill", 1, () => m.At(0, 0, dz, () =>
            {
                // A plain rod above, the screw below, and a point.
                float bit = h * 0.035f, screw = h * 0.36f; int turns = m.Level == 0 ? 8 : m.Level == 1 ? 5 : 0, sides = m.Level == 0 ? 7 : 5;
                List<(float, float)> p = [(0.012f, bit), (0.10f, bit + 0.12f)];
                for (int i = 0; i < turns; i++) { float y = Geo.Lerp(bit + 0.13f, screw, i / (float)turns), step = (screw - bit - 0.13f) / turns; p.Add((0.052f, y + step * 0.30f)); p.Add((0.115f, y + step * 0.92f)); p.Add((0.052f, y + step)); }
                m.Always(() => m.Lathe(steel, [.. p, (0.050f, screw + 0.01f), (0.050f, d0 + 0.01f)], sides, top: m.Broken, bottom: true, open: (_, _) => false));
            })));
        });
        // Around the hole.
        if (m.Level < 2 && !m.Broken) m.Always(() => m.At(0, 0, dz, () => m.Lathe(frame, [(0.30f, 0), (0.26f, 0.10f), (0.16f, 0.10f), (0.15f, 0.01f)], 8, facets: true, top: true, open: (_, _) => false)));
        m.Lump("motor", 2, () =>
        {
            m.Always(() => m.Box(hull, -x * 0.50f, deck, -z * 0.98f, x * 0.50f, h * 0.40f, bz - 0.02f, m.Level < 2 ? 0.05f : 0));
            if (m.Broken || m.Level == 2) return;
            m.Always(() => m.Box(trim, -x * 0.503f, h * 0.345f, -z * 0.985f, x * 0.503f, h * 0.365f, bz - 0.05f, 0, Faces.Top | Faces.Bottom | Faces.Front));
            m.Always(() => m.Picture(Maker.Vent, new(x * 0.34f, deck + 0.10f, -z * 0.98f - 0.004f), new(-x * 0.68f, 0, 0), new(0, h * 0.09f, 0), 0, 0.6f));
        });
        if (m.Broken) return;
        // Somebody works here: a screen on an arm, and what came up from below in tubes.
        m.Always(() => m.Box(frame, x * 0.38f, deck, z * 0.10f, x * 0.46f, h * 0.29f, z * 0.17f, 0, Faces.Bottom | Faces.Top));
        m.Always(() => m.Box(frame, x * 0.24f, h * 0.275f, z * 0.06f, x * 0.60f, h * 0.36f, z * 0.17f, 0, Faces.None, p => p.Y > h * 0.3f ? p with { Z = p.Z - z * 0.05f } : p));
        if (m.On("lit")) m.Glowing("screen", new(x * 0.42f, h * 0.32f, z * 0.17f), () => m.Picture(new(Bands.Screen, Vector3.One), new(x * 0.26f, h * 0.28f, z * 0.17f + 0.002f), new(x * 0.32f, 0, 0), new(0, h * 0.075f, -z * 0.044f), 0, 0.6f));
        if (m.Level < 2) for (int i = 0; i < 3; i++) m.Always(() => m.Pillar(i == 1 ? trim : hull, -x * 0.42f, deck, z * (0.02f + i * 0.17f), 0.065f, h * 0.10f, 6));
        if (m.Close) m.Always(() => m.Rod(Maker.Rubber, 0.03f, new(-mast * 1.2f, h * 0.38f, -z * 0.60f), new(-mast * 2.0f, h * 0.62f, -z * 0.34f), new(-mast * 1.5f, h * 0.90f, -z * 0.20f)));
        m.Shine("light", new(x * 0.42f, h * 0.32f, z * 0.3f), m.On("lit") ? new(0.45f, 0.95f, 0.85f) : default, m.On("lit") ? 2 : 0, Vector3.UnitZ);
        m.Use("work", new(x * 0.42f, 0, z * 0.9f), -Vector3.UnitZ);
        m.Weighs(110 * m.W * h * m.D / 3, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x * 0.9f, 0, -z), new(x * 0.9f, deck, z * 0.6f)); m.Bump(new(-x * 0.5f, deck, -z), new(x * 0.5f, h * 0.40f, bz)); m.Bump(new(-mast * 1.4f, deck, bz), new(mast * 1.4f, h, dz + 0.17f));
    }, breaks: true, min: V(1.6f, 3, 1.6f), max: V(4, 8, 4));

    public static readonly PropType Weather = Type("weather_station", "Weather station", Category.Mining, V(1.3f, 3, 1.3f), 710, "The cups turn with the wind and the vane points into it: both are nodes of their own.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, w = 0.045f, arm = h * 0.84f, reach = x * 0.72f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        Legs(m, frame, frame, h * 0.34f, 0.06f, 0.06f, 0.08f);
        m.Lump("post", 2, () =>
        {
            m.Always(() => m.Box(hull, -w, h * 0.20f, -w, w, h * 0.93f, w, 0, Faces.None));
            m.Always(() => m.Box(frame, -w * 0.35f, h * 0.93f, -w * 0.35f, w * 0.35f, h, w * 0.35f, 0, Faces.Bottom));
        });
        m.Lump("arm", 1, () => m.Always(() => m.Box(frame, -reach - 0.03f, arm - 0.03f, -0.03f, reach + 0.03f, arm + 0.03f, 0.03f)));
        m.Hinged("cups", new(-reach, arm, 0), Vector3.UnitY, 360, 0, () => m.Lump("cups", 1, () => m.At(-reach, arm + 0.03f, 0, () =>
        {
            m.Always(() => m.Box(frame, -0.02f, 0, -0.02f, 0.02f, 0.16f, 0.02f, 0, Faces.Bottom));
            if (m.Level == 2) m.Always(() => m.Box(trim, -0.12f, 0.10f, -0.12f, 0.12f, 0.16f, 0.12f, 0, Faces.Bottom));
            else for (int i = 0; i < 3; i++) m.At(Matrix4x4.CreateRotationY(MathF.Tau / 3 * i), () =>
            {
                float o = MathF.Min(x * 0.26f, 0.17f), c = 0.042f;
                m.Always(() => m.Box(frame, -0.008f, 0.125f, 0, 0.008f, 0.141f, o - c, 0, m.Broken ? Faces.None : Faces.Front | Faces.Back));
                m.Always(() => m.Box(trim, -c, 0.133f - c, o - c, c, 0.133f + c, o + c, 0, Faces.None, p => p.X > 0 ? new(p.X, 0.133f + (p.Y - 0.133f) * 0.4f, o + (p.Z - o) * 0.4f) : p));
            });
        })));
        m.Hinged("vane", new(reach, arm, 0), Vector3.UnitY, 360, 0, () => m.Lump("vane", 1, () => m.At(reach, arm + 0.03f, 0, () =>
        {
            m.Always(() => m.Box(frame, -0.02f, 0, -0.02f, 0.02f, 0.13f, 0.02f, 0, Faces.Bottom));
            m.Always(() => m.Box(frame, -0.010f, 0.13f, -0.20f, 0.010f, 0.15f, 0.20f));
            m.Always(() => m.Box(trim, -0.008f, 0.06f, -0.30f, 0.008f, 0.24f, -0.14f, 0, Faces.None, p => p.Z > -0.2f ? p with { Y = 0.14f + (p.Y - 0.14f) * 0.5f } : p));
            if (m.Level < 2) m.Always(() => m.Box(trim, -0.025f, 0.115f, 0.18f, 0.025f, 0.165f, 0.26f, 0, Faces.None, p => p.Z > 0.2f ? p with { X = 0, Y = 0.14f } : p));
        })));
        // Plates that keep the sun off the thermometer.
        if (m.Level < 2 && !m.Broken) m.At(0, 0, -z * 0.42f, () =>
        {
            int n = m.Level == 0 ? 5 : 3; float y0 = h * 0.60f, tall = h * 0.12f;
            m.Always(() => m.Box(frame, -0.02f, y0 + tall, -0.02f, 0.02f, y0 + tall + 0.04f, z * 0.42f - w * 0.5f, 0));
            for (int i = 0; i < n; i++) { float a = y0 + tall * i / n, t = tall / n; m.Always(() => m.Lathe(hull, [(0.05f, a), (0.105f, a + t * 0.12f), (0.075f, a + t)], 8, facets: true, top: true, bottom: true, open: (_, _) => false)); }
        });
        m.Lump("box", 2, () =>
        {
            m.Always(() => m.Box(hull, -0.17f, h * 0.40f, w - 0.004f, 0.17f, h * 0.555f, w + 0.17f, m.Level < 2 ? 0.02f : 0));
            if (m.Level < 2) m.Always(() => m.Box(frame, -0.12f, h * 0.425f, w + 0.16f, 0.12f, h * 0.53f, w + 0.18f, 0, Faces.Back));
        });
        if (!m.Broken && m.On("lit")) m.Glowing("screen", new(0, h * 0.48f, w + 0.18f), () => m.Front(new(Bands.Screen, Vector3.One), -0.105f, h * 0.45f, 0.105f, h * 0.522f, w + 0.183f, 0, 0.4f));
        // A panel for its power looks up at the sky.
        m.Lump("panel", 1, () =>
        {
            Vector3 Lean(Vector3 p) => p with { Y = p.Y - (p.Z - w) * 0.75f };
            float y = h * 0.735f, wide = MathF.Min(x * 0.60f, 0.40f), deep = MathF.Min(z * 0.62f, 0.42f);
            m.Always(() => m.Box(frame, -wide, y, w - 0.01f, wide, y + 0.03f, w + deep, 0, Faces.None, Lean));
            if (m.Broken) return;
            if (m.Level == 2) { m.Always(() => m.Box(Maker.Pvc(0.05f, 0.10f, 0.24f), -wide + 0.02f, y + 0.02f, w + 0.03f, wide - 0.02f, y + 0.036f, w + deep - 0.02f, 0, Faces.All & ~Faces.Top, Lean)); return; }
            foreach (int s in (int[])[-1, 1]) m.Always(() => m.Box(Maker.Pvc(0.05f, 0.10f, 0.24f), s * 0.012f, y + 0.02f, w + 0.03f, s * (wide - 0.02f), y + 0.036f, w + deep - 0.02f, 0, Faces.Bottom, Lean));
        });
        if (!m.Broken && m.Level < 2) m.Lamp("lamp", V(-0.035f, h * 0.555f, w + 0.05f), V(0.035f, h * 0.575f, w + 0.12f), Light(m), m.On("lit"), 2);
        m.Shine("light", new(0, h * 0.48f, w + 0.3f), m.On("lit") ? new(0.45f, 0.95f, 0.85f) : default, m.On("lit") ? 1.5f : 0, Vector3.UnitZ);
        m.Use("work", new(0, 0, z), -Vector3.UnitZ);
        m.Weighs(45, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x * 0.6f, 0, -z * 0.6f), new(x * 0.6f, h * 0.2f, z * 0.6f)); m.Bump(new(-0.17f, h * 0.2f, -0.1f), new(0.17f, h * 0.8f, 0.22f));
    }, breaks: true);

    public static readonly PropType Probe = Type("probe", "Probe", Category.Mining, V(1.3f, 1.4f, 1.3f), 480, "Landed here on its own four legs. Its head is a node that looks around.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, a = MathF.Min(x, z) * 0.56f, r = a / 0.924f, low = h * 0.24f, high = h * 0.52f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), blue = Maker.Pvc(0.05f, 0.10f, 0.24f);
        Legs(m, frame, frame, high * 0.92f, 0.52f, 0.07f, 0.10f);
        m.Lump("body", 4, () =>
        {
            m.Always(() => m.Lathe(frame, [(r * 0.55f, low - h * 0.06f), (r * 0.94f, low)], 8, facets: true, bottom: true, top: m.Broken, turn: MathF.PI / 8, open: (_, _) => false));
            m.Always(() => m.Lathe(hull, [(r, low), (r, high), (r * 0.84f, high + h * 0.05f)], 8, facets: true, top: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false));
            if (!m.Broken && m.Level < 2) m.Always(() => m.Lathe(trim, [(r * 1.012f, high - h * 0.055f), (r * 1.012f, high - h * 0.02f)], 8, facets: true, turn: MathF.PI / 8, open: (_, _) => false));
        });
        if (m.Level < 2 && !m.Broken) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () =>
        {
            float w = a * 0.32f;
            if (i == 0) { m.Always(() => m.Box(frame, -w, low + h * 0.03f, a - 0.004f, w, high - h * 0.075f, a + 0.02f, 0, Faces.Back)); if (m.On("lit")) m.Glowing("screen", new(0, (low + high) / 2, a), () => m.Front(new(Bands.Screen, Vector3.One), -w * 0.86f, low + h * 0.045f, w * 0.86f, high - h * 0.09f, a + 0.023f, 0.2f, 0.7f)); }
            else m.Always(() => m.Front(i == 2 ? Maker.Vent : blue, -w, low + h * 0.03f, w, high - h * 0.075f, a + 0.004f, 0, 0.4f));
        });
        float neck = high + h * 0.05f, top = h * 0.80f;
        m.Hinged("head", new(0, neck, 0), Vector3.UnitY, 360, 0, () => m.Lump("head", 2, () =>
        {
            float w = a * 0.44f;
            m.Always(() => m.Box(frame, -w * 0.5f, neck - 0.004f, -w * 0.5f, w * 0.5f, neck + h * 0.05f, w * 0.5f, 0, m.Broken ? Faces.None : Faces.Top | Faces.Bottom));
            m.Always(() => m.Box(hull, -w, neck + h * 0.045f, -w, w, top, w, m.Level < 2 ? 0.03f : 0));
            if (m.Broken || m.Level == 2) return;
            m.Always(() => m.Box(frame, -w * 0.72f, neck + h * 0.075f, w - 0.004f, w * 0.72f, top - h * 0.03f, w + 0.06f, 0, Faces.Back));
            m.Always(() => m.Box(Maker.DarkGlass, -w * 0.56f, neck + h * 0.09f, w + 0.05f, w * 0.56f, top - h * 0.045f, w + 0.066f, 0, Faces.Back));
            float ey = (neck + h * 0.045f + top) / 2 + 0.012f, e = w * 0.24f;
            m.Lamp("eye", V(-e, ey - e, w + 0.06f), V(e, ey + e, w + 0.085f), Light(m), m.On("lit"), 2.5f);
        }));
        // Aerials on the body, and an arm that has dug into the ground.
        m.Lump("aerial", 0.5f, () =>
        {
            m.Always(() => m.Box(frame, -a * 0.70f, high, -a * 0.62f, -a * 0.46f, high + h * 0.10f, -a * 0.38f));
            m.Always(() => m.Box(frame.Shade(1.7f), -a * 0.60f, high + h * 0.10f, -a * 0.52f, -a * 0.56f, h, -a * 0.48f, 0, Faces.Bottom));
            if (m.Level < 2) m.Always(() => m.Box(trim, -a * 0.64f, h * 0.93f, -a * 0.56f, -a * 0.52f, h * 0.96f, -a * 0.44f));
        });
        if (!m.Broken && m.Level < 2)
        {
            m.Always(() => m.Beam(hull, new(a * 0.66f, low + h * 0.06f, a * 0.80f), new(a * 0.72f, h * 0.34f, z * 0.86f), Vector3.UnitX, 0.05f, 0.05f));
            m.Always(() => m.Beam(hull, new(a * 0.72f, h * 0.35f, z * 0.85f), new(a * 0.72f, 0.05f, z * 0.90f), Vector3.UnitX, 0.05f, 0.05f));
            m.Always(() => m.Box(trim, a * 0.56f, 0, z * 0.80f, a * 0.88f, 0.08f, z * 0.985f, 0, Faces.Bottom));
        }
        m.Use("work", new(0, 0, z), -Vector3.UnitZ);
        m.Weighs(110, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-x * 0.85f, 0, -z * 0.85f), new(x * 0.85f, low, z * 0.85f)); m.Bump(new(-a, low, -a), new(a, top, a), round: true);
    }, breaks: true);
}
