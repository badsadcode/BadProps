using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>Where the crew of a ship works, is flown and is put together again.</summary>
internal static class ShipStations
{
    public static readonly PropType CrashSeat = Type("crash_seat", "Crash seat", Category.Furniture, V(0.84f, 1.75f, 0.66f), 340, "For the way down. The harness is a part that swings up over the head.", [Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, seat = h * 0.30f, back = -z + 0.07f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), soft = Padding(m, "dark");
        m.Always(() => m.Box(hull, -x, h * 0.20f, -z, x, h, back, m.Level < 2 ? 0.03f : 0));
        // Wings beside the head and arms beside the seat.
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(frame, s * x * 0.90f, h * 0.76f, back - 0.01f, s * x * 0.70f, h * 0.97f, back + z * 0.60f, 0, Faces.Back, p => p.Z > back ? p with { Y = p.Y - (p.Y - h * 0.86f) * 0.35f } : p));
            m.Always(() => m.Box(frame, s * x * 0.92f, h * 0.36f, back - 0.01f, s * x * 0.70f, h * 0.405f, z * 0.62f, 0, Faces.Back));
        });
        m.Always(() => m.Box(frame, -x * 0.55f, 0, -z, x * 0.55f, h * 0.22f, 0, 0, Faces.Back | Faces.Bottom));
        m.Always(() => m.Box(frame, -x * 0.66f, h * 0.21f, back - 0.01f, x * 0.66f, seat - 0.09f, z * 0.94f, 0, Faces.Back));
        m.Always(() => m.Box(soft, -x * 0.62f, seat - 0.09f, back, x * 0.62f, seat, z, m.Level < 2 ? 0.035f : 0, Faces.Back));
        m.Always(() => m.Box(soft, -x * 0.60f, seat + 0.03f, back - 0.01f, x * 0.60f, h * 0.78f, back + 0.11f, m.Level < 2 ? 0.035f : 0, Faces.Back));
        m.Always(() => m.Box(soft, -x * 0.36f, h * 0.80f, back - 0.01f, x * 0.36f, h * 0.95f, back + 0.10f, m.Level < 2 ? 0.03f : 0, Faces.Back));
        float top = h * 0.77f, chest = h * 0.50f, out0 = back + 0.12f, out1 = back + 0.12f + z * 0.52f, bar = 0.05f;
        m.Hinged("harness", new(0, top + 0.02f, out0), -Vector3.UnitX, 130, m.Number("open"), () =>
        {
            Maker.Sides(s =>
            {
                float at = s * x * 0.42f;
                m.Always(() => m.Box(trim, at - bar / 2, top, out0 - 0.03f, at + bar / 2, top + bar, out1, 0, Faces.Back));
                m.Always(() => m.Box(trim, at - bar / 2, chest, out1 - bar, at + bar / 2, top, out1, 0, Faces.Top));
            });
            m.Always(() => m.Box(frame, -x * 0.52f, chest - 0.05f, out1 - bar - 0.02f, x * 0.52f, chest + 0.07f, out1 + 0.02f, m.Level < 2 ? 0.02f : 0));
        });
        m.Use("sit", new(0, seat, z * 0.2f), Vector3.UnitZ);
        m.Weighs(38 * m.W * h * m.D, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, h, back + 0.1f));
        m.Bump(new(-x * 0.92f, 0, -z), new(x * 0.92f, seat, z));
    });

    public static readonly PropType Briefing = Type("briefing_table", "Briefing table", Category.Furniture, V(2.2f, 0.95f, 1.3f), 250, "Its top is a node 'map' with a glowing grid, for a map that a game projects above it.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, rim = h * 0.74f, edge = MathF.Min(0.13f, z * 0.2f);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 2, () => { m.Always(() => m.Box(frame, -x * 0.74f, 0, -z * 0.70f, x * 0.74f, h * 0.10f, z * 0.70f, m.Level < 2 ? 0.02f : 0, Faces.Bottom)); m.Always(() => m.Box(hull, -x * 0.52f, h * 0.10f, -z * 0.48f, x * 0.52f, rim, z * 0.48f, 0, Faces.Bottom | Faces.Top, p => p.Y > h * 0.4f ? p with { X = p.X * 1.35f, Z = p.Z * 1.35f } : p)); });
        // Four sides slope outwards; one piece each when it breaks.
        m.Lump("top", 2, () => m.Always(() => m.Box(frame, -x + edge * 0.6f, rim, -z + edge * 0.6f, x - edge * 0.6f, h - 0.012f, z - edge * 0.6f)));
        for (int i = 0; i < 4; i++)
        {
            bool wide = i % 2 == 0; float half = wide ? x : z, reach = wide ? z : x;
            m.Lump("edge_" + (i + 1), 1, () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () =>
            {
                m.Always(() => m.Box(hull, -half, rim + h * 0.03f, reach - edge, half, h, reach - 0.006f, 0, Faces.None, p => p.Z < reach - 0.02f ? p with { X = p.X * (half - edge) / half } : p.Y > h - 0.01f ? p with { Y = h - 0.035f } : p));
                if (!m.Broken && m.Level < 2) m.Always(() => m.Box(i % 2 == 0 ? trim : frame, -half * 0.35f, rim + h * 0.07f, reach - 0.01f, half * 0.35f, h - 0.07f, reach, 0, Faces.Back));
            }));
        }
        float mx = x - edge, mz = z - edge;
        Vector3 At(float u, float v, float lift) => new(u * mx, h - 0.012f + lift, -v * mz);
        void Flat(Finish f, float u0, float u1, float v0, float v1, float lift, float a, float b) => m.Always(() => m.Picture(f, At(u0, v0, lift), At(u1, v0, lift) - At(u0, v0, lift), At(u0, v1, lift) - At(u0, v0, lift), a, b));
        if (!m.Broken) Flat(frame.Shade(0.35f), -1, 1, -1, 1, 0.003f, 0, 0.7f);
        if (m.On("lit")) m.Glowing("map", new(0, h, 0), () =>
        {
            Finish glow = new(Bands.Signal, Vector3.One);
            float lift = 0.006f, line = m.Level == 2 ? 0.012f : 0.007f, u = LightIndex(m) / 5f + 0.04f; int nx = m.Level == 2 ? 4 : 10, nz = m.Level == 2 ? 3 : 6;
            for (int i = 0; i <= nx; i++) { float at = (i * 2f / nx - 1) * 0.95f; Flat(glow, at - line / mx, at + line / mx, -0.93f, 0.93f, lift, u, u + 0.12f); }
            for (int i = 0; i <= nz; i++) { float at = (i * 2f / nz - 1) * 0.92f; Flat(glow, -0.95f, 0.95f, at - line / mz, at + line / mz, lift + 0.0015f, u, u + 0.12f); }
            // Friends, foes and a place to go to.
            var random = m.Random("marks");
            for (int i = 0; i < 7; i++) { float a = random.Between(-0.8f, 0.8f), b = random.Between(-0.75f, 0.75f), s = 0.034f, c = (i < 3 ? 0 : i < 6 ? 1 : 4) / 5f + 0.04f; Flat(glow, a - s / mx, a + s / mx, b - s / mz, b + s / mz, lift + 0.003f, c, c + 0.12f); }
        });
        m.Shine("light", new(0, h + 0.15f, 0), m.On("lit") ? Bands.SignalColor(LightIndex(m)) : default, m.On("lit") ? 3 : 0, Vector3.UnitY);
        m.Holds(new(0, h, 0), mx * 2, mz * 2, 1);
        m.Weighs(85 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    }, breaks: true, aliases: ["holo_table"]);

    public static readonly PropType Console = Type("wall_console", "Wall console", Category.Furniture, V(1.6f, 1.75f, 0.65f), 250, "A desk against the wall with keys, and screens above it. Each screen is a node of its own.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, desk = h * 0.56f, nose = h * 0.45f, wall = -z + 0.10f;
        int screens = Math.Max(1, (int)(m.W / 0.75f));
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("body", 3, () => m.Always(() => m.Box(hull, -x, h * 0.05f, -z, x, h * 0.38f, z * 0.55f, 0, Faces.Bottom)));
        m.Lump("foot", 1, () => m.Always(() => m.Box(frame, -x * 0.97f, 0, -z, x * 0.97f, h * 0.05f, z * 0.40f, 0, Faces.Bottom | Faces.Back | Faces.Top)));
        m.Lump("desk", 2, () => m.Always(() => m.Box(frame, -x, h * 0.38f, -z, x, desk, z, m.Level < 2 ? 0.02f : 0, Faces.None, p => p.Z > 0 && p.Y > desk - 0.05f ? p with { Y = p.Y - (desk - nose) } : p)));
        m.Lump("wall", 2, () => { m.Always(() => m.Box(hull, -x, desk - 0.02f, -z, x, h, wall, m.Level < 2 ? 0.02f : 0, Faces.Bottom)); if (!m.Broken) m.Always(() => m.Box(trim, -x * 0.96f, h * 0.945f, wall - 0.004f, x * 0.96f, h * 0.975f, wall + 0.008f, 0, Faces.Back)); });
        float wide = m.W / screens, low = desk + h * 0.05f, high = h * 0.92f;
        for (int i = 0; i < screens; i++)
        {
            float l = -x + wide * (i + 0.06f), r = -x + wide * (i + 0.94f);
            if (m.Broken) continue;
            m.Always(() => m.Box(frame, l, low, wall - 0.004f, r, high, wall + 0.03f, 0, Faces.Back));
            m.Always(() => m.Front(Maker.DarkGlass, l + 0.02f, low + 0.02f, r - 0.02f, high - 0.02f, wall + 0.032f, 0, 0.3f));
            if (m.On("lit")) m.Glowing("screen_" + (i + 1), new((l + r) / 2, (low + high) / 2, wall + 0.035f), () => m.Front(new(Bands.Screen, Vector3.One), l + 0.03f, low + 0.03f, r - 0.03f, high - 0.03f, wall + 0.035f, i % 2 * 0.4f, i % 2 * 0.4f + 0.6f));
        }
        // Keys on the slope.
        float run = z * 2 - 0.04f, drop = desk - nose, from = z - 0.02f;
        Vector3 up = Vector3.Normalize(new(0, drop, -run)), off = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, up));
        float slope = new Vector2(run, drop).Length();
        void Flat(Finish f, float l, float r, float a, float b, float lift) => m.Always(() => m.Picture(f, new Vector3(l, nose, from) + up * slope * a + off * lift, new(r - l, 0, 0), up * slope * (b - a), 0, 0.08f));
        if (!m.Broken) for (int i = 0; i < screens; i++)
            {
                float l = -x + wide * (i + 0.10f), w = wide * 0.80f;
                Flat(Maker.DarkGlass, l, l + w, 0.12f, 0.62f, 0.004f);
                if (m.Close) for (int k = 0; k < 15; k++) { float a = l + w * (k % 5 * 0.13f + 0.03f), b = 0.16f + k / 5 * 0.15f; Flat(k == 3 || k == 11 ? trim : hull, a, a + w * 0.10f, b, b + 0.11f, 0.007f); }
                if (m.Level < 2) Flat(trim, l + w * 0.74f, l + w * 0.94f, 0.18f, 0.56f, 0.007f);
            }
        m.Shine("light", new(0, (low + high) / 2, wall + 0.15f), m.On("lit") ? new(0.45f, 0.95f, 0.85f) : default, m.On("lit") ? 2.5f : 0, Vector3.UnitZ);
        m.Use("work", new(0, 0, z + 0.4f), -Vector3.UnitZ);
        m.Weighs(120 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, desk, z));
        m.Bump(new(-x, desk, -z), new(x, h, wall));
    }, breaks: true, aliases: ["console"], max: V(3.2f, 2.4f, 1));

    public static readonly PropType Chair = Type("chair_swivel", "Swivel chair", Category.Furniture, V(0.62f, 1.1f, 0.62f), 290, "On four feet. Everything above the post is a node that turns.", [], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, seat = h * 0.44f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), soft = Padding(m, "dark");
        m.Lump("foot", 2, () =>
        {
            for (int i = 0; i < 4; i++) { bool deep = i % 2 == 0; m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () => { float reach = deep ? z : x; m.Always(() => m.Box(frame, -0.035f, 0, 0.03f, 0.035f, h * 0.10f, reach, 0, Faces.Back | Faces.Bottom, p => p.Z > reach - 0.01f && p.Y > 0.02f ? p with { Y = h * 0.045f } : p)); }); }
            m.Always(() => m.Box(frame.Shade(1.3f), -0.045f, 0.01f, -0.045f, 0.045f, seat - 0.12f, 0.045f, 0, m.Broken ? Faces.None : Faces.Top | Faces.Bottom));
        });
        m.Hinged("seat", new(0, seat - 0.12f, 0), Vector3.UnitY, 360, 0, () =>
        {
            m.Lump("seat", 2, () =>
            {
                m.Always(() => m.Box(frame, -x * 0.72f, seat - 0.13f, -z * 0.72f, x * 0.72f, seat - 0.07f, z * 0.80f));
                m.Always(() => m.Box(soft, -x * 0.70f, seat - 0.08f, -z * 0.66f, x * 0.70f, seat, z * 0.84f, m.Level < 2 ? 0.03f : 0, Faces.Bottom));
            });
            m.Lump("back", 2, () =>
            {
                Vector3 Lean(Vector3 p) => p with { Z = p.Z - (p.Y - seat) / (h - seat) * z * 0.22f };
                m.Always(() => m.Box(hull, -x * 0.66f, seat - 0.10f, -z * 0.78f, x * 0.66f, h, -z * 0.66f, m.Level < 2 ? 0.015f : 0, Faces.None, Lean));
                m.Always(() => m.Box(soft, -x * 0.56f, seat + 0.03f, -z * 0.67f, x * 0.56f, h * 0.93f, -z * 0.45f, m.Level < 2 ? 0.03f : 0, Faces.Back, Lean));
                m.Always(() => m.Box(trim, -x * 0.40f, h * 0.86f, -z * 0.80f, x * 0.40f, h * 0.91f, -z * 0.77f, 0, Faces.Front, Lean));
            });
            if (!m.Broken) Maker.Sides(s =>
            {
                m.Always(() => m.Box(frame, s * x * 0.72f, seat + h * 0.16f, -z * 0.55f, s * x * 0.94f, seat + h * 0.20f, z * 0.45f));
                if (m.Level < 2) m.Always(() => m.Box(frame, s * x * 0.70f, seat - 0.11f, -z * 0.20f, s * x * 0.80f, seat + h * 0.165f, z * 0.10f, 0, Faces.Top));
            });
        });
        m.Use("sit", new(0, seat, z * 0.1f), Vector3.UnitZ);
        m.Weighs(52 * m.W * h * m.D, Material.Metal);
        m.Bump(new(-x * 0.8f, 0, -z * 0.8f), new(x * 0.8f, seat, z * 0.8f));
        m.Bump(new(-x * 0.7f, seat, -z), new(x * 0.7f, h, -z * 0.45f));
    }, breaks: true);

    public static readonly PropType Clone = Type("clone_tank", "Clone tank", Category.Military, V(1.2f, 2.4f, 1.2f), 370, "Glowing liquid with somebody in it. The liquid and the clone are nodes of their own, so a game can switch one off and take the other out.", [Setting.Switch("clone", "Clone inside", true), Setting.Choice("liquid", "Liquid", new("green", "Green"), new("amber", "Amber", 2), new("blue", "Blue", 2)), Lit], m =>
    {
        float a = MathF.Min(m.W, m.D) / 2, h = m.H, r = a / 0.924f, low = h * 0.17f, high = h * 0.85f, glass = r * 0.80f, face = glass * 0.924f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 2, () =>
        {
            m.Always(() => Octagon(m, frame, [(r, 0), (r, h * 0.06f), (r * 0.92f, h * 0.08f)]));
            m.Always(() => m.Lathe(hull, [(r * 0.92f, h * 0.08f), (r * 0.86f, low)], 8, facets: true, top: true, bottom: m.Broken, turn: MathF.PI / 8, open: (_, _) => false));
        });
        m.Lump("glass", 2, () => m.Always(() => m.Lathe(Maker.DarkGlass, [(glass * 0.97f, low), (glass * 0.97f, high)], 8, facets: true, top: m.Broken, bottom: m.Broken, turn: MathF.PI / 8, open: (_, _) => false)));
        bool lit = m.On("lit");
        int light = Array.IndexOf(["red", "green", "blue", "amber", "white"], m.Choice("liquid"));
        if (lit) m.Glowing("liquid", new(0, (low + high) / 2, 0), () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 8), () => GlowingDrum(m, glass, low + 0.004f, high - 0.004f, 8, light)));
        // Somebody floats in it: only the outline can be seen, on the side to the front.
        if (m.On("clone") && !m.Broken) m.Loose("clone", new(0, (low + high) / 2, 0), () =>
        {
            Finish dark = Maker.Pvc(0.02f, 0.07f, 0.08f);
            float tall = (high - low) * 0.70f, y = low + (high - low) * 0.16f, w = MathF.Min(face * 0.41f, tall * 0.2f), f = face + 0.006f;
            void Shape(params (float X, float Y)[] p) => m.Always(() => m.Face(dark, [.. p.Select(q => new Vector3(q.X * w, y + q.Y * tall, f))]));
            // The head hangs forward, the arms drift, and one knee is drawn up.
            Shape((-0.30f, 0.88f), (-0.10f, 0.845f), (0.16f, 0.85f), (0.30f, 0.90f), (0.26f, 0.96f), (0.04f, 0.985f), (-0.20f, 0.965f));
            Shape((-0.40f, 0.60f), (0.36f, 0.60f), (0.62f, 0.78f), (0.52f, 0.83f), (-0.52f, 0.83f), (-0.64f, 0.78f));
            Shape((-0.42f, 0.46f), (0.40f, 0.46f), (0.36f, 0.604f), (-0.40f, 0.604f));
            Shape((-0.98f, 0.60f), (-0.74f, 0.585f), (-0.46f, 0.76f), (-0.60f, 0.81f)); Shape((-0.98f, 0.60f), (-0.94f, 0.43f), (-0.78f, 0.43f), (-0.74f, 0.585f));
            Shape((0.44f, 0.76f), (0.78f, 0.61f), (1, 0.63f), (0.58f, 0.81f)); Shape((0.72f, 0.45f), (0.88f, 0.44f), (1, 0.63f), (0.78f, 0.61f));
            Shape((-0.40f, 0.24f), (-0.12f, 0.24f), (-0.02f, 0.47f), (-0.42f, 0.47f)); Shape((-0.30f, 0.01f), (-0.14f, 0), (-0.12f, 0.24f), (-0.40f, 0.24f));
            Shape((0.32f, 0.27f), (0.60f, 0.29f), (0.40f, 0.47f), (0, 0.47f)); Shape((0.14f, 0.08f), (0.30f, 0.06f), (0.60f, 0.29f), (0.32f, 0.27f));
        });
        m.Lump("cap", 2, () =>
        {
            m.Always(() => m.Lathe(hull, [(r * 0.86f, high), (r * 0.92f, h * 0.90f)], 8, facets: true, top: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false));
            m.Always(() => Octagon(m, frame, [(r, h * 0.90f), (r, h * 0.95f), (r * 0.62f, h)]));
        });
        // Two struts at the back carry the lid, and pipes run beside them.
        Maker.Sides(s => m.Lump(s < 0 ? "strut_left" : "strut_right", 1, () => m.At(Matrix4x4.CreateRotationY(s * MathF.PI * 0.75f), () =>
        {
            m.Always(() => m.Box(trim, -a * 0.16f, h * 0.05f, face * 0.98f, a * 0.16f, h * 0.92f, a * 0.98f, 0, m.Broken ? Faces.None : Faces.Top | Faces.Bottom));
        })));
        if (m.Level < 2 && !m.Broken)
        {
            Maker.Sides(s => m.Always(() => m.Rod(frame.Shade(1.4f), a * 0.05f, new(s * a * 0.22f, low - 0.02f, -a * 0.88f), new(s * a * 0.22f, high + 0.03f, -a * 0.88f))));
            m.Always(() => m.Box(frame, -a * 0.34f, h * 0.075f, a * 0.80f, a * 0.34f, low * 1.04f, a * 0.97f, 0, Faces.Back | Faces.Bottom, p => p.Y > h * 0.12f ? p with { Z = p.Z - a * 0.03f } : p));
            if (lit) m.Glowing("screen", new(0, low * 0.75f, a), () => m.Picture(new(Bands.Screen, Vector3.One), new(-a * 0.28f, h * 0.09f, a * 0.974f), new(a * 0.56f, 0, 0), new(0, low * 0.94f - h * 0.09f, -a * 0.022f), 0, 0.5f));
        }
        m.Shine("light", new(0, h * 0.5f, a), lit ? Bands.SignalColor(light) : default, lit ? 4 : 0);
        m.Use("open", new(0, h * 0.5f, a), Vector3.UnitZ);
        m.Weighs(330 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-a, 0, -a), new(a, h, a), round: true);
    }, breaks: true);

    public static readonly PropType MedicalBed = Type("medical_bed", "Medical bed", Category.Furniture, V(0.95f, 1.9f, 2.1f), 560, "With its head to the wall, where a screen and a lamp on an arm hang. The upper half of the mattress can be raised.", [Setting.Number("raised", "Raised", 0, 0, 1, 0.05f), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, bed = h * 0.34f, top = h * 0.41f, wall = -z + 0.12f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), green = Coat(m, "green"), soft = Padding(m, "white"), cover = Padding(m, "accent");
        m.Lump("foot", 3, () =>
        {
            m.Always(() => m.Box(frame, -x * 0.66f, 0, -z * 0.60f, x * 0.66f, h * 0.05f, z * 0.80f, 0, Faces.Bottom));
            m.Always(() => m.Box(hull, -x * 0.50f, h * 0.05f, -z * 0.45f, x * 0.50f, bed - h * 0.03f, z * 0.62f, m.Level < 2 ? 0.04f : 0, Faces.Bottom | Faces.Top));
        });
        m.Lump("frame", 2, () => m.Always(() => m.Box(frame, -x, bed - h * 0.035f, wall, x, bed, z, m.Level < 2 ? 0.02f : 0)));
        float split = -z * 0.10f;
        m.Lump("mattress", 1, () =>
        {
            m.Always(() => m.Box(soft, -x * 0.90f, bed, split + 0.005f, x * 0.90f, top, z * 0.97f, m.Level < 2 ? 0.03f : 0, Faces.Bottom));
            m.Always(() => m.Box(cover, -x * 0.92f, bed + 0.01f, z * 0.30f, x * 0.92f, top + 0.015f, z * 0.90f, 0, Faces.Bottom));
        });
        m.Lump("backrest", 1, () => m.Hinged("backrest", new(0, bed, split), Vector3.UnitX, 60, m.Number("raised"), () =>
        {
            m.Always(() => m.Box(soft, -x * 0.90f, bed + 0.002f, wall + 0.05f, x * 0.90f, top, split - 0.005f, m.Level < 2 ? 0.03f : 0));
            if (m.Level < 2) m.Always(() => m.Box(soft, -x * 0.55f, top - 0.01f, wall + 0.10f, x * 0.55f, top + 0.06f, wall + 0.42f, 0.025f, Faces.Bottom));
        }));
        // What hangs on the wall behind it.
        m.Lump("wall", 2, () =>
        {
            m.Always(() => m.Box(hull, -x, h * 0.20f, -z, x, h, wall, m.Level < 2 ? 0.025f : 0));
            if (m.Broken) return;
            float c = -x * 0.62f, y = h * 0.86f, s = 0.07f, w = 0.026f, f = wall + 0.004f;
            m.Always(() => m.Front(green, c - w, y - s, c + w, y + s, f, 0, 0.05f));
            Maker.Sides(k => m.Always(() => m.Front(green, MathF.Min(c + k * w, c + k * s), y - w, MathF.Max(c + k * w, c + k * s), y + w, f, 0, 0.05f)));
            m.Always(() => m.Box(frame, -x * 0.20f, h * 0.68f, wall - 0.004f, x * 0.80f, h * 0.94f, wall + 0.04f, 0, Faces.Back));
        });
        if (m.On("lit")) m.Glowing("screen", new(x * 0.3f, h * 0.81f, wall + 0.045f), () => m.Front(new(Bands.Screen, Vector3.One), -x * 0.16f, h * 0.69f, x * 0.76f, h * 0.93f, wall + 0.043f, 0, 0.6f));
        if (!m.Broken)
        {
            float ly = h * 0.98f, reach = wall + z * 0.75f;
            m.Always(() => m.Box(frame, -x * 0.68f, ly - 0.05f, wall - 0.01f, -x * 0.56f, ly, reach, 0, Faces.Back));
            m.Always(() => m.Box(trim, -x * 0.86f, ly - 0.09f, reach - 0.02f, -x * 0.20f, ly - 0.03f, reach + 0.26f, m.Close ? 0.015f : 0));
            Downlight(m, "lamp", V(-x * 0.80f, ly - 0.105f, reach + 0.02f), V(-x * 0.26f, ly - 0.085f, reach + 0.22f), "white", m.On("lit"), 2.5f);
            if (m.Level < 2) Maker.Sides(s =>
            {
                m.Always(() => m.Box(trim, s * x * 0.93f, top + 0.07f, -z * 0.30f, s * x, top + 0.11f, z * 0.35f));
                foreach (float at in (float[])[-z * 0.27f, z * 0.32f]) m.Always(() => m.Box(frame, s * x * 0.94f, bed - 0.02f, at - 0.02f, s * x * 0.99f, top + 0.075f, at + 0.02f, 0, Faces.Top | Faces.Bottom));
            });
        }
        m.Use("sleep", new(0, top, 0), Vector3.UnitZ);
        m.Use("work", new(x + 0.35f, 0, 0), -Vector3.UnitX);
        m.Weighs(40 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, top, z));
        m.Bump(new(-x, h * 0.20f, -z), new(x, h, wall));
    }, breaks: true, aliases: ["med_bed"]);
}
