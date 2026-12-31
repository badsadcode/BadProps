using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What keeps an outpost running, and what fills the space between the large things.</summary>
internal static class OutpostGear
{
    public static readonly PropType Generator = Type("scifi_generator", "Outpost generator", Category.Military, V(2.2f, 1.6f, 1.2f), 490, "A glowing core lies between two heavy blocks. Something to defend, to repair or to blow up.", [Lit, Sign], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, skid = h * 0.12f, block = x * 0.52f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("skid", 2, () => m.Always(() => m.Box(frame, -x, 0, -z, x, skid, z, 0.05f, Faces.Bottom)));
        // The block on the left has the controls, the smaller one on the right the fan.
        m.Lump("block_left", 3, () =>
        {
            m.Always(() => m.Box(hull, -x * 0.96f, skid, -z * 0.94f, -x * 0.96f + block, h * 0.92f, z * 0.94f, 0.09f, Faces.Bottom));
            m.Always(() => m.Box(frame, -x * 0.96f + block * 0.2f, h * 0.88f, -z * 0.6f, -x * 0.96f + block * 0.8f, h, z * 0.1f, 0.03f, Faces.Bottom));
            if (m.Level < 2) { m.Always(() => m.Box(frame, -x * 0.96f + block * 0.18f, h * 0.42f, z * 0.90f, -x * 0.96f + block * 0.82f, h * 0.80f, z * 0.97f, 0.02f, Faces.Back)); }
        });
        m.Lump("block_right", 2, () =>
        {
            m.Always(() => m.Box(hull.Shade(0.95f), x * 0.96f - block * 0.72f, skid, -z * 0.86f, x * 0.96f, h * 0.84f, z * 0.86f, 0.09f, Faces.Bottom));
            for (int i = 0; i < 2; i++) m.Front(Maker.Vent, x * 0.96f - block * 0.62f, h * (0.24f + i * 0.24f), x * 0.96f - block * 0.10f, h * (0.46f + i * 0.24f), z * 0.86f + 0.004f, 0, 0.7f);
        });
        // The core lies along X, with a collar at each end and a cage of three bars around it.
        float l = -x * 0.96f + block - 0.02f, r = x * 0.96f - block * 0.72f + 0.02f, y = h * 0.50f, wide = MathF.Min(h * 0.30f, z * 0.72f), collar = (r - l) * 0.16f;
        m.Lump("core", 2, () =>
        {
            m.Always(() => m.Lying(true, l, y, 0, () => m.Lathe(Coat(m, "graphite").Shade(0.6f), [(wide * 0.78f, 0), (wide * 0.78f, r - l)], 12, crease: 60, top: m.Broken, bottom: m.Broken)));
            foreach (float at in (float[])[l, r - collar]) m.Always(() => m.Lying(true, at, y, 0, () => m.Lathe(frame, [(wide, 0), (wide, collar)], 12, crease: 30, top: true, bottom: true)));
        });
        if (!m.Broken) for (int i = 0; i < 3; i++)
        {
            float a = MathF.PI * (0.02f + 0.36f * i);
            Vector3 off = new(0, MathF.Sin(a) * wide * 0.96f, MathF.Cos(a) * wide * 0.96f);
            m.Always(() => m.Beam(trim, new(l + collar * 0.9f, y + off.Y, off.Z), new(r - collar * 0.9f, y + off.Y, off.Z), Vector3.Normalize(off), 0.07f, 0.05f));
        }
        if (m.On("lit")) m.Glowing("glow", new((l + r) / 2, y, 0), () => m.Lying(true, l + collar, y, 0, () => GlowingDrum(m, wide * 0.87f, 0, r - l - collar * 2, 10)));
        m.Shine("light", new((l + r) / 2, y + wide * 0.3f, wide * 1.2f), m.On("lit") ? Bands.SignalColor(LightIndex(m)) : default, m.On("lit") ? 4 : 0);
        // Controls: a small screen and a lamp.
        if (m.Level < 2 && !m.Broken)
        {
            float c = -x * 0.96f + block * 0.5f;
            m.Front(Maker.DarkGlass, c - block * 0.22f, h * 0.58f, c + block * 0.22f, h * 0.75f, z * 0.97f + 0.004f);
            if (m.On("lit")) m.Glowing("screen", new(c, h * 0.66f, z), () => m.Front(new(Bands.Screen, Vector3.One), c - block * 0.20f, h * 0.59f, c + block * 0.20f, h * 0.74f, z * 0.97f + 0.008f, 0, 0.5f));
            m.Front(Warning(m), c - block * 0.26f, h * 0.45f, c + block * 0.26f, h * 0.51f, z * 0.97f + 0.004f, 0, 0.25f);
        }
        // A thick hose over the top from one block to the other.
        if (m.Level < 2 && !m.Broken) m.Always(() => m.Tube(Maker.Rubber, [new(l - 0.1f, h * 0.74f, -z * 0.55f), new(l + (r - l) * 0.3f, h * 0.80f, -z * 0.6f), new(l + (r - l) * 0.7f, h * 0.76f, -z * 0.6f), new(r + 0.1f, h * 0.62f, -z * 0.55f)], 0.055f, 6));
        if (m.On("label")) { float w = block * 0.6f, at = -x * 0.96f + block / 2; m.Blank("label", new(0, w * 0.4f, 0), new(at - w / 2, h * 0.20f, z * 0.94f + 0.004f), new(at + w / 2, h * 0.20f, z * 0.94f + 0.004f)); }
        m.Use("open", new(-x * 0.96f + block / 2, h * 0.66f, z), Vector3.UnitZ);
        m.Anchor(new(-x * 0.96f + block / 2, h, -z * 0.25f), Vector3.UnitY);
        m.Weighs(520 * m.W * h * m.D, Material.Metal, @fixed: true, hazard: Hazard.Explosive);
        m.Bump(new(-x, 0, -z), new(x, h * 0.86f, z));
    }, breaks: true, @for: ("generator", "scifi"));

    public static readonly PropType Floodlight = Type("floodlight", "Floodlight", Category.Military, V(0.8f, 2.6f, 0.8f), 300, "Two lamps on a stand. The head turns around, and the lamps tilt with it.", [Lit, Setting.Number("tilt", "Tilt", 12, 0, 60, 1)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.05f, neck = h * 0.76f, r = MathF.Min(x, z);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 3, () =>
        {
            m.Always(() => m.Box(frame, -r * 0.5f, 0, -r * 0.5f, r * 0.5f, foot * 2.4f, r * 0.5f, 0.04f, Faces.Bottom));
            for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 4 + MathF.PI / 2 * i), () => m.Always(() => m.Box(frame, -0.05f, 0, r * 0.4f, 0.05f, foot, r * 1.2f, 0.02f, Faces.Bottom | Faces.Back)));
        });
        m.Lump("post", 1, () =>
        {
            m.Always(() => m.Pillar(hull, 0, foot * 2, 0, 0.055f, neck - foot * 2, 8, 0.8f));
            m.Box(trim, -0.075f, h * 0.42f, -0.075f, 0.075f, h * 0.50f, 0.075f, 0.015f);
        });
        m.Hinged("head", new(0, neck, 0), Vector3.UnitY, 360, 0, () =>
        {
            m.Lump("fork", 1, () =>
            {
                m.Always(() => m.Box(frame, -x * 0.96f, neck, -0.05f, x * 0.96f, neck + 0.07f, 0.05f, 0.015f));
                Maker.Sides(s => m.Always(() => m.Box(frame, s * x * 0.96f, neck, -0.05f, s * (x * 0.96f - 0.05f), h * 0.90f, 0.05f)));
            });
            float y = h * 0.88f, w = x * 0.96f - 0.065f, tall = h - y - 0.012f, deep = MathF.Min(z * 0.5f, tall * 0.9f);
            m.Hinged("lamps", new(0, y, 0), Vector3.UnitX, 60, m.Number("tilt") / 60, () => Maker.Sides(s => m.Lump(s < 0 ? "lamp_left" : "lamp_right", 1, () =>
            {
                float a = s * 0.012f, b = s * w;
                m.Always(() => m.Box(hull, a, y - tall * 0.86f, -deep * 0.9f, b, y + tall * 0.86f, deep * 0.55f, 0.03f, Faces.None, p => p.Z < 0 ? p with { Y = y + (p.Y - y) * 0.7f } : p));
                float l = MathF.Min(a, b) + 0.02f, r = MathF.Max(a, b) - 0.02f, low = y - tall * 0.70f, high = y + tall * 0.70f, front = deep * 0.55f + 0.004f;
                m.Front(Maker.DarkGlass, l, low, r, high, front);
                if (m.On("lit")) m.Glowing(s < 0 ? "glow_left" : "glow_right", new((l + r) / 2, y, front), () => m.Front(new(Bands.Bulb, Vector3.One), l, low, r, high, front + 0.004f, 0.1f, 0.4f));
                if (!m.Broken && s > 0) m.Shine("light", new(0, y, deep), m.On("lit") ? new(1, 0.95f, 0.86f) : default, m.On("lit") ? 18 : 0, Vector3.TransformNormal(Vector3.UnitZ, Matrix4x4.CreateRotationX(Geo.Radians(m.Number("tilt")))));
            })));
        });
        m.Weighs(65 * h / 2.6f, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-r * 0.9f, 0, -r * 0.9f), new(r * 0.9f, foot * 2, r * 0.9f));
        m.Bump(new(-0.08f, 0, -0.08f), new(0.08f, h, 0.08f));
    }, breaks: true);

    public static readonly PropType TurretBase = Type("turret_base", "Turret base", Category.Military, V(1.2f, 1.1f, 1.2f), 640, "The mount only. Its ring turns, and the place on top to join says where the gun goes.", [Lit], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, foot = h * 0.16f, ring = h * 0.80f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // Four claws around an eight-sided body.
        for (int i = 0; i < 4; i++) m.Lump("claw_" + (i + 1), 1, () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 4 + MathF.PI / 2 * i), () =>
        {
            m.Always(() => m.Box(frame, -r * 0.24f, 0, r * 0.45f, r * 0.24f, foot, r * 1.14f, 0.03f, Faces.Bottom));
            m.Always(() => m.Box(hull, -r * 0.17f, foot * 0.9f, r * 0.48f, r * 0.17f, h * 0.56f, r * 0.98f, 0.04f, Faces.Bottom, p => p.Y > h * 0.3f ? p with { Z = p.Z > r * 0.7f ? r * 0.72f : p.Z } : p));
        }));
        m.Lump("body", 4, () =>
        {
            m.Always(() => Octagon(m, frame, [(r * 0.66f, 0), (r * 0.66f, h * 0.60f), (r * 0.78f, h * 0.66f), (r * 0.78f, ring)]));
        });
        if (!m.Broken) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () => { if (m.Level < 2) m.Front(Warning(m), -r * 0.26f, h * 0.68f, r * 0.26f, ring - h * 0.02f, r * 0.78f * MathF.Cos(MathF.PI / 8) + 0.004f, 0, 0.2f); });
        m.Hinged("ring", new(0, ring, 0), Vector3.UnitY, 360, 0, () => m.Lump("ring", 2, () =>
        {
            m.Always(() => m.Lathe(hull, [(r * 0.68f, ring + 0.01f), (r * 0.68f, h * 0.90f), (r * 0.56f, h * 0.95f)], 12, crease: 25, top: true, bottom: m.Broken));
            m.Always(() => m.Box(frame, -r * 0.36f, h * 0.94f, -r * 0.36f, r * 0.36f, h, r * 0.36f, 0.02f, Faces.Bottom));
            m.Always(() => m.Box(trim, -r * 0.10f, ring + 0.02f, r * 0.60f, r * 0.10f, h * 0.90f, r * 0.74f, 0, Faces.Back));
        }));
        if (!m.Broken) m.Lamp("glow", V(-r * 0.12f, h * 0.36f, r * 0.60f), V(r * 0.12f, h * 0.44f, r * 0.645f), Light(m), m.On("lit"), 1.5f);
        m.Use("join", new(0, h, 0), Vector3.UnitY);
        m.Holds(new(0, h, 0), r * 0.7f, r * 0.7f, 2);
        m.Weighs(480 * r * r * 4 * h, Material.Metal, @fixed: true);
        m.Bump(new(-r, 0, -r), new(r, foot, r));
        m.Bump(new(-r * 0.78f, 0, -r * 0.78f), new(r * 0.78f, h, r * 0.78f), true);
    }, breaks: true);

    public static readonly PropType PadLight = Type("landing_pad_light", "Landing pad light", Category.Airfield, V(0.36f, 0.14f, 0.36f), 110, "Low enough to roll over.", [Lit], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H;
        m.Always(() => Octagon(m, Frame(m), [(r, 0), (r, h * 0.25f), (r * 0.72f, h * 0.70f)]));
        m.Always(() => Octagon(m, Trim(m), [(r * 0.62f, h * 0.68f), (r * 0.58f, h * 0.84f)]));
        m.Lamp("glow", V(-r * 0.36f, h * 0.84f, -r * 0.36f), V(r * 0.36f, h - 0.004f, r * 0.36f), Light(m), m.On("lit"), 4);
        m.Weighs(8, Material.Metal, @fixed: true);
        m.Bump(new(-r, 0, -r), new(r, h, r), true);
    });

    public static readonly PropType Dish = Type("antenna_dish", "Antenna dish", Category.Military, V(2, 2.4f, 2), 350, "The mount turns around and the dish tilts on it.", [Lit, Setting.Number("tilt", "Tilt", 35, 0, 70, 1)], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, foot = h * 0.10f, axle = h * 0.52f, wide = MathF.Min(r * 0.86f, (h - axle) * 0.86f);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("foot", 3, () =>
        {
            for (int i = 0; i < 3; i++) m.At(Matrix4x4.CreateRotationY(MathF.Tau / 3 * i), () => m.Always(() => m.Box(frame, -r * 0.13f, 0, 0, r * 0.13f, foot, r * 0.96f, 0.03f, Faces.Bottom)));
            m.Always(() => m.Lathe(frame, [(r * 0.34f, 0), (r * 0.30f, h * 0.24f), (r * 0.20f, h * 0.28f)], 8, facets: true, top: true, bottom: m.Broken));
        });
        m.Hinged("mount", new(0, h * 0.28f, 0), Vector3.UnitY, 360, 0, () =>
        {
            m.Lump("fork", 2, () =>
            {
                m.Always(() => m.Box(hull, -r * 0.34f, h * 0.285f, -r * 0.22f, r * 0.34f, h * 0.37f, r * 0.22f, 0.03f));
                Maker.Sides(s => m.Always(() => m.Box(hull, s * r * 0.34f, h * 0.35f, -r * 0.14f, s * r * 0.24f, axle + r * 0.10f, r * 0.14f, 0.02f)));
            });
            // Built looking straight ahead; the axis runs through the back of the bowl.
            m.Hinged("dish", new(0, axle, 0), -Vector3.UnitX, 70, m.Number("tilt") / 70, () =>
            {
                m.Lump("back", 1, () => m.Always(() => m.Box(frame, -r * 0.22f, axle - r * 0.14f, -r * 0.16f, r * 0.22f, axle + r * 0.14f, r * 0.14f, 0.02f)));
                float from = r * 0.10f, deep = wide * 0.30f;
                m.Lump("bowl", 2, () => m.Always(() => m.Lying(false, 0, axle, from, () => m.Lathe(hull, [(wide * 0.18f, 0), (wide * 0.70f, deep * 0.38f), (wide, deep), (wide * 0.96f, deep + 0.03f), (wide * 0.66f, deep * 0.38f + 0.045f), (0, 0.04f)], 10, facets: true, bottom: true))));
                m.Lump("feed", 0.5f, () =>
                {
                    m.Always(() => m.Lying(false, 0, axle, from + 0.03f, () => m.Pillar(frame, 0, 0, 0, wide * 0.05f, deep * 1.9f, 6)));
                    m.Always(() => m.Lying(false, 0, axle, from + deep * 1.75f, () => m.Pillar(trim, 0, 0, 0, wide * 0.13f, deep * 0.4f, 8, 0.7f)));
                });
            });
        });
        if (!m.Broken) m.Lamp("glow", V(-r * 0.05f, foot, r * 0.62f), V(r * 0.05f, foot + 0.05f, r * 0.72f), Light(m), m.On("lit"), 1.5f);
        m.Weighs(120 * r * h / 2.4f, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-r * 0.4f, 0, -r * 0.4f), new(r * 0.4f, axle, r * 0.4f));
        m.Bump(new(-wide, axle - wide * 0.8f, -wide * 0.6f), new(wide, MathF.Min(h, axle + wide), wide * 0.6f));
    }, breaks: true, @for: ("satellite_dish", "scifi"));

    public static readonly PropType Sensor = Type("sensor_pole", "Sensor pole", Category.Military, V(0.6f, 3, 0.6f), 330, "It listens, sniffs and reports. The eye on top turns.", [Lit], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, foot = h * 0.04f, head = h * 0.90f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Always(() => m.Box(frame, -r * 0.8f, 0, -r * 0.8f, r * 0.8f, foot, r * 0.8f, 0.02f, Faces.Bottom));
        m.Always(() => m.Pillar(frame, 0, foot, 0, r * 0.22f, head - foot, 6, 0.7f));
        // Boxes at different heights, each on its own side.
        m.Always(() => m.Box(hull, -r * 0.55f, h * 0.30f, r * 0.12f, r * 0.55f, h * 0.46f, r * 0.75f, 0.03f));
        m.Always(() => m.Box(hull, r * 0.14f, h * 0.56f, -r * 0.4f, r * 0.8f, h * 0.66f, r * 0.4f, 0.025f));
        m.Always(() => m.Box(trim, -r * 0.8f, h * 0.70f, -r * 0.12f, r * 0.24f, h * 0.725f, r * 0.12f));
        for (int i = 0; i < 2; i++) m.Always(() => m.Pillar(hull, -r * (0.72f - i * 0.36f), h * 0.725f, 0, r * 0.09f, h * (0.11f - i * 0.03f), 5));
        m.Hinged("eye", new(0, head, 0), Vector3.UnitY, 360, 0, () =>
        {
            m.Always(() => m.Box(hull, -r * 0.5f, head + 0.005f, -r * 0.5f, r * 0.5f, h, r * 0.5f, 0.04f));
            m.Always(() => m.Front(Maker.DarkGlass, -r * 0.36f, head + (h - head) * 0.22f, r * 0.36f, head + (h - head) * 0.80f, r * 0.5f + 0.004f));
        });
        m.Lamp("glow", V(-r * 0.3f, h * 0.41f, r * 0.75f), V(r * 0.3f, h * 0.43f, r * 0.77f), Light(m), m.On("lit"), 1.5f);
        m.Weighs(35 * h / 3, Material.Metal, @fixed: true, hazard: Hazard.Electric);
        m.Bump(new(-r * 0.8f, 0, -r * 0.8f), new(r * 0.8f, foot, r * 0.8f));
        m.Bump(new(-r * 0.5f, 0, -r * 0.5f), new(r * 0.5f, h, r * 0.7f));
    });

    // ---------------------------------------------------------------- what joins

    public static readonly PropType Cables = Type("cable_run", "Cable run", Category.Military, V(2, 0.14f, 0.5f), 90, "Three cables under a cover that boots and wheels can cross. It joins on the left and right.", [], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, half = MathF.Min(0.3f, x * 0.3f);
        Run(m, z, h, 0, -x, x);
        // The cover lies across the middle.
        m.Always(() => m.Box(Frame(m), -half, 0, -z, half, h, z, 0, Faces.Bottom, p => p.Y > h / 2 ? p with { Z = p.Z * 0.62f } : p));
        m.Picture(Warning(m), new(-half * 0.92f, h + 0.0005f, z * 0.5f), new(half * 1.84f, 0, 0), new(0, 0, -z), 0, half * 1.2f);
        JoinsAtBothEnds(m);
        m.Weighs(24 * m.W, Material.Plastic, hazard: Hazard.Electric);
        m.Bump(new(-x, 0, -z), new(x, h * 0.8f, z));
    }, joins: true, max: V(6, 0.3f, 1));

    public static readonly PropType CableCorner = Type("cable_run_corner", "Cable run corner", Category.Military, V(0.6f, 0.14f, 0.6f), 260, "It joins on the right and at the front. The cables go around the corner.", [], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H;
        Around(m, r, (k, path) => m.Always(() => m.Tube(Cable(k), path(k * 0.075f, Thick(h) * 1.02f), Thick(h), 5, ends: true)));
        // A cover over the bend, slanted like that of the straight piece.
        float at = r * 0.76f * (1 - 0.7071f);
        m.At(Geo.Place(at, 0, at, -MathF.PI / 4), () => m.Always(() => m.Box(Frame(m), -r * 0.42f, 0, -r * 0.5f, r * 0.42f, h, r * 0.5f, 0, Faces.Bottom, p => p.Y > h / 2 ? p with { X = p.X * 0.62f } : p)));
        CornerJoins(m, r);
        m.Weighs(14 * r, Material.Plastic, hazard: Hazard.Electric);
        m.Bump(new(-r * 0.4f, 0, -r * 0.4f), new(r, h * 0.6f, r));
    }, joins: true, max: V(1.5f, 0.3f, 1.5f), @for: ("cable_run", "corner"));

    private static float Thick(float h) => MathF.Min(0.032f, h * 0.24f);
    private static Finish Cable(int k) => k == 0 ? new(Bands.Plastic, new(0.62f, 0.30f, 0.10f)) : Maker.Rubber.Shade(1.4f);
    /// <summary>Three cables, which meet those of the next piece.</summary>
    private static void Run(Maker m, float z, float h, float y, float from, float to)
    {
        float t = Thick(h);
        var random = m.Random("cables");
        for (int k = -1; k <= 1; k++)
        {
            float a = random.Around(0.03f), b = random.Around(0.03f), c = k * 0.075f;
            Vector3 P(float x, float aside) => new(x, y + t * 1.02f, c + aside);
            m.Always(() => m.Tube(Cable(k), [P(from, 0), P(from * 0.85f, 0), P(from * 0.5f, a), P(to * 0.5f, b), P(to * 0.85f, 0), P(to, 0)], t, 5, ends: true));
        }
    }

    /// <summary>Paths from the right edge to the front edge, side by side.</summary>
    private static void Around(Maker m, float r, Action<int, Func<float, float, Vector3[]>> each)
    {
        // A quarter circle, and a short straight end at both edges, so that it meets the next piece square. From afar just a corner.
        int steps = 4 >> m.Level;
        float c = r * 0.76f;
        Vector3[] Path(float off, float y) => m.Level == 2 ? [new(r, y, -off), new(-off, y, -off), new(-off, y, r)] : [new(r, y, -off), .. Enumerable.Range(0, steps + 1).Select(i => { float a = MathF.PI / 2 * i / steps; return new Vector3(c - MathF.Sin(a) * (c + off), y, c - MathF.Cos(a) * (c + off)); }), new(-off, y, r)];
        for (int k = -1; k <= 1; k++) each(k, Path);
    }
    private static void CornerJoins(Maker m, float r) { m.Use("join", new(r, 0, 0), Vector3.UnitX); m.Use("join", new(0, 0, r), Vector3.UnitZ); }

    public static readonly PropType Pipes = Type("pipe_run", "Pipe run", Category.Military, V(3, 0.7f, 0.7f), 340, "One large and two small pipes on feet. It joins on the left and right.", [Setting.Choice("valve", "Valve", new("none", "None"), new("wheel", "With a wheel to turn", 2))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        var (big, small, y, high) = Sizes(z, h);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Always(() => m.Lying(true, -x, y, -z * 0.25f, () => m.Lathe(hull, [(big, 0), (big, m.W)], 10, crease: 60)));
        for (int k = 0; k < 2; k++) m.Always(() => m.Lying(true, -x, y - big + small + k * (big - small) * 1.1f, z * 0.62f, () => m.Lathe(k == 0 ? trim : frame.Shade(1.4f), [(small, 0), (small, m.W)], 6, crease: 80, top: true, bottom: true)));
        // Collars at both ends, half on this piece and half on the next.
        foreach (int s in (int[])[-1, 1])
        {
            m.Always(() => m.Lying(true, s < 0 ? -x : x - 0.05f, y, -z * 0.25f, () => m.Lathe(frame, [(big * 1.16f, 0), (big * 1.16f, 0.05f)], 10, crease: 30, top: true, bottom: true)));
            m.Always(() => m.Box(frame, s * x * 0.55f - 0.06f, 0, -z * 0.92f, s * x * 0.55f + 0.06f, y - big * 0.7f, z * 0.92f, 0.015f, Faces.Bottom));
            m.Box(frame, s * x * 0.55f - 0.04f, 0, z * 0.62f - small * 0.6f, s * x * 0.55f + 0.04f, high, z * 0.62f + small * 0.6f, 0, Faces.Bottom);
        }
        if (m.Choice("valve") == "wheel")
        {
            m.Always(() => m.Lathe(frame, [(big * 1.2f, 0), (big * 1.2f, 0.26f)], 8, crease: 30, top: true, bottom: true, warp: p => new(p.Y - 0.13f, y + p.X, p.Z - z * 0.25f)));
            float stem = y + big * 1.1f, r = MathF.Min(z * 0.4f, (h - stem) * 1.6f);
            m.Hinged("wheel", new(0, h - 0.03f, -z * 0.25f), Vector3.UnitY, 360, 0, () => m.Always(() => m.At(0, 0, -z * 0.25f, () =>
            {
                m.Pillar(frame, 0, stem, 0, 0.02f, h - stem - 0.015f, 5);
                m.At(0, h - 0.035f, 0, () => m.Ring(Coat(m, "red"), r * 0.78f, r, 0.035f, 8));
                m.Beam(Coat(m, "red"), new(-r * 0.85f, h - 0.02f, 0), new(r * 0.85f, h - 0.02f, 0), Vector3.UnitY, 0.03f, 0.02f);
            })));
            m.Use("open", new(0, h, -z * 0.25f), Vector3.UnitY);
        }
        JoinsAtBothEnds(m);
        m.Weighs(55 * m.W, Material.Metal, @fixed: true, hazard: Hazard.Gas);
        m.Bump(new(-x, 0, -z), new(x, y + big, z));
        m.Holds(new(0, y + big, -z * 0.25f), m.W * 0.8f, big, 1);
    }, joins: true, max: V(6, 1.2f, 1.2f));

    /// <summary>Radii of the large and the small pipes, the middle of the large one, and the top of the small ones.</summary>
    private static (float Big, float Small, float Y, float High) Sizes(float z, float h) { float big = MathF.Min(z * 0.52f, h * 0.28f), y = h * 0.16f + big, small = big * 0.30f; return (big, small, y, y - big + small + (big - small) * 1.1f); }

    public static readonly PropType PipeCorner = Type("pipe_run_corner", "Pipe run corner", Category.Military, V(1, 0.7f, 1), 420, "It joins on the right and at the front. The pipe continues where a pipe run of the same height and 0.7 m depth begins.", [], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H, z = 0.35f;
        var (big, small, y, _) = Sizes(z, h);
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        // On the way from the right edge to the front one, what is at the back of a run is on the outside.
        Around(m, r, (k, path) =>
        {
            if (k == 0) m.Always(() => m.Tube(hull, path(z * 0.25f, y), big, 10));
            else m.Always(() => m.Tube(k < 0 ? trim : frame.Shade(1.4f), path(-z * 0.62f, y - big + small + (k < 0 ? 0 : 1) * (big - small) * 1.1f), small, 6, ends: true));
        });
        m.Always(() => m.Lying(true, r - 0.05f, y, -z * 0.25f, () => m.Lathe(frame, [(big * 1.16f, 0), (big * 1.16f, 0.05f)], 10, crease: 30, top: true, bottom: true)));
        m.Always(() => m.Lying(false, -z * 0.25f, y, r - 0.05f, () => m.Lathe(frame, [(big * 1.16f, 0), (big * 1.16f, 0.05f)], 10, crease: 30, top: true, bottom: true)));
        m.At(Geo.Place(r - (r + z * 0.25f) * 0.7071f, 0, r - (r + z * 0.25f) * 0.7071f, MathF.PI / 4), () => m.Always(() => m.Box(frame, -big, 0, -0.06f, big, y - big * 0.7f, 0.06f, 0.015f, Faces.Bottom)));
        CornerJoins(m, r);
        m.Weighs(60 * m.W, Material.Metal, @fixed: true, hazard: Hazard.Gas);
        m.Bump(new(-z * 0.25f - big, 0, -z * 0.25f - big), new(r, y + big, r));
    }, joins: true, min: V(0.8f, 0.42f, 0.8f), max: V(2, 1.05f, 2), @for: ("pipe_run", "corner"));

    public static readonly PropType Cells = Type("fuel_cell_rack", "Fuel cell rack", Category.Military, V(1.3f, 1.2f, 0.6f), 700, "Six cells in a frame. Each is a node of its own, so a game can take them out one by one.", [Setting.Number("cells", "Cells left", 6, 0, 6, 1), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, side = 0.09f, foot = h * 0.10f, shelf = h * 0.53f, t = h * 0.05f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        Maker.Sides(s => m.Lump(s < 0 ? "side_left" : "side_right", 1, () => m.Always(() => m.Box(hull, s * x, 0, -z, s * (x - side), h, z, 0.03f, Faces.Bottom))));
        m.Lump("shelves", 1, () =>
        {
            foreach (float y in (float[])[foot, shelf]) m.Always(() => m.Box(frame, -x + side, y - t, -z * 0.9f, x - side, y, z * 0.9f, 0, Faces.Left | Faces.Right));
            m.Always(() => m.Box(trim, -x + side, h - t * 1.4f, -z * 0.9f, x - side, h - 0.01f, z * 0.9f, 0, Faces.Left | Faces.Right));
        });
        m.Lump("back", 1, () => m.Always(() => m.Box(frame.Shade(0.6f), -x + side, foot, -z * 0.9f, x - side, h - t * 1.4f, -z * 0.8f, 0, Faces.All & ~(Faces.Front | Faces.Back))));
        float room = (m.W - side * 2) / 3, tall = shelf - t - foot, r = MathF.Min(room * 0.40f, MathF.Min(z * 0.72f, tall * 0.42f));
        if (!m.Broken) for (int i = 0; i < (int)m.Number("cells"); i++)
        {
            float cx = -x + side + room * (i % 3 + 0.5f), y = i < 3 ? foot : shelf, high = tall * 0.90f;
            m.Loose("cell_" + (i + 1), new(cx, y, 0), () => m.At(cx, y, z * 0.05f, () =>
            {
                if (m.Level == 2)
                {
                    m.Always(() => m.Lathe(hull, [(r * 0.9f, 0.004f), (r * 0.9f, high)], 8, top: true));
                    if (m.On("lit")) m.Glowing("glow_" + (i + 1), new(0, high / 2, 0), () => GlowingDrum(m, r * 0.94f, high * 0.20f, high * 0.76f, 4));
                    return;
                }
                // A cap below and above, and the glass between them.
                m.Always(() => m.Lathe(hull, [(r, 0.004f), (r, high * 0.20f)], 8, crease: 30, top: true));
                m.Always(() => m.Lathe(hull, [(r, high * 0.76f), (r, high * 0.90f), (r * 0.6f, high)], 8, crease: 30, top: true, bottom: true));
                m.Always(() => m.Lathe(Maker.DarkGlass, [(r * 0.80f, high * 0.20f), (r * 0.80f, high * 0.76f)], 8, crease: 60));
                if (m.On("lit")) m.Glowing("glow_" + (i + 1), new(0, high / 2, 0), () => GlowingDrum(m, r * 0.90f, high * 0.20f, high * 0.76f, 7));
            }));
        }
        bool shines = m.On("lit") && m.Number("cells") > 0;
        m.Shine("light", new(0, h * 0.5f, z), shines ? Bands.SignalColor(LightIndex(m)) : default, shines ? 2.5f : 0);
        m.Use("open", new(0, h * 0.6f, z), Vector3.UnitZ);
        m.Weighs(60 + 18 * m.Number("cells"), Material.Metal, hazard: Hazard.Explosive);
        m.Bump(new(-x, 0, -z), new(x, h, z));
        m.Holds(new(0, h, 0), m.W * 0.9f, m.D * 0.8f, 1);
    }, breaks: true);
}
