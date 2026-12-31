using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What supplies come in. Each is known by its outline: long and low, upright with a cross, a rack of round heads, a can with a handle, a capsule from orbit.</summary>
internal static class OutpostCrates
{
    public static readonly PropType Weapons = Type("weapon_crate", "Weapon crate", Category.Military, V(1.4f, 0.6f, 0.6f), 500, "Long and low, with a roof-shaped lid. Two rifles lie side by side in rubber cradles, but the rifles come from elsewhere.", [Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, grip = MathF.Min(0.05f, x * 0.1f), body = x - grip, end = body - x * 0.14f, rim = h * 0.56f, deep = z * 0.90f, t = 0.035f, floor = h * 0.22f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        Maker.Sides(s => m.Lump(s < 0 ? "end_left" : "end_right", 1, () =>
        {
            m.Always(() => m.Box(frame, s * body, 0, -z, s * end, rim, z, 0.03f, Faces.Bottom));
            if (m.Level < 2) m.At(Matrix4x4.CreateRotationY(s * MathF.PI / 2) * Matrix4x4.CreateTranslation(s * (body - 0.005f), rim * 0.62f, 0), () => Handle(m, trim, z * 0.45f, grip + 0.005f, 0.035f, Vector3.UnitZ));
            else m.Always(() => m.Box(trim, s * (body - 0.01f), rim * 0.55f, -z * 0.45f, s * x, rim * 0.69f, z * 0.45f, 0, s > 0 ? Faces.Left : Faces.Right));
        }));
        m.Lump("chest", 3, () =>
        {
            if (m.Broken) m.Box(hull, -end, 0.04f, -deep, end, rim, deep); else m.Always(() => m.Tray(hull, V(-end, 0.04f, -deep), V(end, rim, deep), t, floor - 0.04f));
            // A rifle on a dark plate: stock, body, magazine, barrel.
            m.Always(() => m.Box(frame, -x * 0.46f, rim * 0.20f, deep - 0.01f, x * 0.46f, rim * 0.86f, deep + 0.010f, 0, Faces.Back));
            Finish white = Coat(m, "white");
            void Sign(float l, float b, float r, float o) => m.Always(() => m.Front(white, l * x, b * rim, r * x, o * rim, deep + 0.014f, 0, 0.1f));
            if (m.Broken) return;
            Sign(-0.38f, 0.40f, -0.20f, 0.66f); Sign(-0.20f, 0.50f, 0.12f, 0.74f); Sign(-0.15f, 0.30f, -0.09f, 0.50f); Sign(-0.01f, 0.28f, 0.06f, 0.50f); Sign(0.12f, 0.57f, 0.38f, 0.67f);
        });
        m.Lump("lid", 2, () => m.Hinged("lid", new(0, rim, -deep), -Vector3.UnitX, 105, m.Number("open"), () =>
        {
            Vector3 Roof(Vector3 p) => p.Y > rim + h * 0.2f ? p with { Z = p.Z * 0.62f } : p;
            m.Always(() => m.Box(hull, -body, rim + 0.006f, -z, body, h - 0.010f, z, 0.035f, Faces.None, Roof));
            Maker.Sides(s => m.Always(() => m.Box(trim, s * x * 0.52f, rim + 0.03f, -z, s * x * 0.70f, h, z, 0, Faces.Bottom, Roof)));
            if (m.Level < 2 && !m.Broken) Maker.Sides(s => m.Always(() => m.Box(frame, s * x * 0.30f - 0.04f, rim - 0.05f, deep - 0.005f, s * x * 0.30f + 0.04f, rim + 0.05f, z, 0, Faces.Back)));
            m.Bump(new(-body, rim, -z), new(body, h, z), moves: true);
        }));
        if (m.Close && !m.Broken)
        {
            // Two cradles, each with three teeth and so two notches.
            Maker.Sides(s =>
            {
                for (int i = -1; i <= 1; i++) m.Always(() => m.Box(Maker.Rubber, s * end * 0.5f - 0.04f, floor, i * deep * 0.62f - deep * 0.17f, s * end * 0.5f + 0.04f, rim - 0.03f, i * deep * 0.62f + deep * 0.17f, 0, Faces.Bottom, p => p.Y > floor + 0.02f ? p with { Z = i * deep * 0.62f + (p.Z - i * deep * 0.62f) * 0.6f } : p));
            });
        }
        Maker.Sides(s => m.Holds(new(0, floor, s * deep * 0.31f), end * 1.9f, deep * 0.5f, h - floor - 0.05f));
        m.Use("open", new(0, rim, z), Vector3.UnitZ);
        m.Weighs(130 * m.W * h * m.D, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, rim, z));
    }, breaks: true);

    public static readonly PropType Medical = Type("medical_crate", "Medical crate", Category.Military, V(0.55f, 0.65f, 0.32f), 360, "An upright case with a large cross on its door and a handle on top. The cross is green, because the red one belongs to the Red Cross.", [Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, foot = h * 0.05f, top = h * 0.86f, t = 0.03f, relief = 0.012f, face = z - relief, door = face - 0.035f, mid = (foot + top) / 2;
        Finish hull = Hull(m), frame = Frame(m), white = Coat(m, "white"), green = Coat(m, "green");
        m.Lump("case", 3, () =>
        {
            if (m.Level == 2 && !m.Broken && m.Number("open") == 0) m.Always(() => m.Box(hull, -x + 0.01f, foot, -z + 0.008f, x - 0.01f, top, door));
            else m.Always(() => m.Shell(hull, white, V(-x + 0.01f, foot, -z + 0.008f), V(x - 0.01f, top, door), t));
        });
        // Dark corners below and above.
        m.Lump("foot", 1, () => m.Always(() => m.Box(frame, -x, 0, -z, x, h * 0.12f, door + 0.002f)));
        m.Lump("top", 1, () =>
        {
            m.Always(() => m.Box(frame, -x, top - h * 0.05f, -z, x, top + 0.01f, door + 0.002f, 0.01f));
            m.At(Matrix4x4.CreateTranslation(0, top, 0), () => Handle(m, frame, x * 0.55f, h - top, MathF.Min(0.035f, z * 0.3f), Vector3.UnitY));
        });
        m.Lump("door", 1.5f, () => m.Hinged("door", new(-x, mid, door), -Vector3.UnitY, 115, m.Number("open"), () =>
        {
            m.Always(() => m.Box(hull, -x, 0.004f, door + 0.003f, x, top + 0.01f, face, 0.02f));
            float size = MathF.Min(x, (top - foot) / 2) * 0.80f, arm = size * 0.36f, plate = size * 1.16f, f = face + relief;
            m.Always(() => m.Box(white, -plate, mid - plate, face - 0.004f, plate, mid + plate, face + 0.003f, 0, Faces.Back));
            m.Always(() => m.Box(green, -arm, mid - size, face, arm, mid + size, f, 0, Faces.Back));
            Maker.Sides(s => m.Always(() => m.Box(green, s * arm, mid - arm, face, s * size, mid + arm, f, 0, Faces.Back | (s > 0 ? Faces.Left : Faces.Right))));
            if (m.Level < 2 && !m.Broken) m.Always(() => m.Box(frame, x - 0.012f, mid - 0.05f, door - 0.02f, x, mid + 0.05f, face + 0.004f));
            m.Bump(new(-x, 0, door), new(x, top, z), moves: true);
        }));
        // Two shelves with little boxes and bottles.
        if (m.Close && !m.Broken)
        {
            float shelf = Geo.Lerp(foot + t, top - t, 0.5f), inside = x - 0.01f - t;
            m.Always(() => m.Box(frame, -inside, shelf - 0.012f, -z + t, inside, shelf, door - 0.03f, 0, Faces.Left | Faces.Right | Faces.Back));
            for (int row = 0; row < 2; row++) for (int i = 0; i < 4; i++)
                {
                    float y = row == 0 ? foot + t : shelf, at = Geo.Lerp(-inside, inside, (i + 0.5f) / 4), w = inside / 4 * 0.72f, tall = h * (0.16f + 0.05f * ((i * 2 + row) % 3));
                    m.Always(() => m.Box((i + row) % 3 == 0 ? green : (i + row) % 3 == 1 ? hull.Shade(0.9f) : frame, at - w, y, -z * 0.55f, at + w, y + tall, z * 0.30f, 0, Faces.Bottom | Faces.Back));
                }
        }
        m.Use("open", new(0, mid, z), Vector3.UnitZ);
        m.Weighs(150 * m.W * h * m.D, Material.Plastic, floats: true);
        m.Bump(new(-x, 0, -z), new(x, top, door));
    }, breaks: true);

    public static readonly PropType Grenades = Type("grenade_crate", "Grenade crate", Category.Military, V(0.72f, 0.34f, 0.46f), 850, "An open rack from which the heads of eight grenades stand out. Each is a node of its own, so a game can take them out one by one.", [Setting.Number("grenades", "Grenades left", 8, 0, 8, 1)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, body = x - 0.045f, rim = h * 0.60f, t = 0.03f, bed = h * 0.50f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), shell = Coat(m, "olive");
        m.Always(() => m.Tray(frame, V(-body, 0, -z + 0.008f), V(body, rim, z - 0.008f), t, bed));
        // A stripe around it, and a bar over each end to carry it by.
        Maker.Sides(s => m.Always(() => m.Box(hull, -body * 0.86f, rim * 0.16f, s * (z - 0.01f), body * 0.86f, rim * 0.80f, s * (z - 0.003f), 0, s > 0 ? Faces.Back : Faces.Front)));
        Maker.Sides(s => m.Always(() => m.Box(trim, s * x, rim * 0.60f, -z * 0.62f, s * (body - 0.004f), rim * 0.86f, z * 0.62f, m.Level < 2 ? 0.012f : 0, s > 0 ? Faces.Left : Faces.Right)));
        if (m.Level < 2) foreach (int s in (int[])[-1, 1]) foreach (int d in (int[])[-1, 1])
                    m.Always(() => m.Box(trim, s * (body - 0.05f), 0.02f, d * (z - 0.02f), s * (body + 0.006f), rim + 0.012f, d * z, 0, Faces.Bottom));
        float room = (body - t) / 2, r = MathF.Min(room * 0.44f, (z - t) * 0.44f), tall = h - bed;
        for (int i = 0; i < (int)m.Number("grenades"); i++)
        {
            float cx = (i % 4 - 1.5f) * room, cz = (i < 4 ? 0.5f : -0.5f) * (z - t);
            m.Loose("grenade_" + (i + 1), new(cx, bed, cz), () => m.At(cx, bed, cz, () =>
            {
                if (m.Level == 2) { m.Always(() => m.Box(shell, -r * 0.85f, 0, -r * 0.85f, r * 0.85f, tall, r * 0.85f, 0, Faces.Bottom, p => p.Y > 0.01f ? p with { X = p.X * 0.6f, Z = p.Z * 0.6f } : p)); return; }
                m.Always(() => m.Lathe(shell, m.Close ? [(r * 0.8f, 0), (r, tall * 0.18f), (r, tall * 0.42f), (r * 0.62f, tall * 0.66f)] : [(r, 0), (r, tall * 0.42f), (r * 0.62f, tall * 0.66f)], 6, facets: true, top: true, bottom: m.Close, open: (_, _) => false));
                m.Always(() => m.Lathe(trim, [(r * 0.50f, tall * 0.66f), (r * 0.50f, tall)], 6, facets: true, top: true, open: (_, _) => false));
                if (m.Close) m.Always(() => m.Box(frame, -r * 0.18f, tall * 0.36f, r * 0.6f, r * 0.18f, tall * 0.92f, r * 1.10f, 0, Faces.None, p => p.Y > tall * 0.6f ? p with { Z = p.Z - r * 0.42f } : p));
            }));
        }
        m.Use("open", new(0, rim, z), Vector3.UnitZ);
        m.Weighs(80 * m.W * h * m.D + 0.6f * m.Number("grenades"), Material.Metal, hazard: m.Number("grenades") > 0 ? Hazard.Explosive : Hazard.None);
        m.Bump(new(-x, 0, -z), new(x, rim, z));
    });

    public static readonly PropType AmmoBox = Type("ammo_box", "Ammunition box", Category.Military, V(0.32f, 0.26f, 0.16f), 300, "A narrow can with a handle, to be carried in one hand.", [Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, body = x - 0.012f, deep = z - 0.012f, rim = h * 0.62f, top = h * 0.76f, t = 0.012f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Always(() => m.Tray(hull, V(-body, 0, -deep), V(body, rim, deep), t, h * 0.08f));
        // Cartridges in a row, as one block with their tips up.
        if (m.Close) for (int i = 0; i < 6; i++) { float at = Geo.Lerp(-body + t, body - t, (i + 0.5f) / 6), w = (body - t) / 6 * 0.7f; m.Always(() => m.Box(Maker.Brass, at - w, h * 0.08f, -deep * 0.6f, at + w, rim - 0.012f, deep * 0.6f, 0, Faces.Bottom, p => p.Y > rim * 0.5f ? p with { X = at + (p.X - at) * 0.3f, Z = p.Z * 0.75f } : p)); }
        Maker.Sides(s =>
        {
            float f = s * (deep + 0.004f);
            for (int i = -1; i <= 1; i++)
            {
                float at = i * h * 0.17f, w = h * 0.055f, low = rim * 0.18f, neck = rim * 0.60f, tip = rim * 0.86f;
                m.Always(() => m.Picture(trim, new(at - s * w, low, f), new(s * w * 2, 0, 0), new(0, neck - low, 0), 0, 0.05f));
                m.Always(() => m.Face(frame, new(at - s * w, neck + 0.004f, f), new(at + s * w, neck + 0.004f, f), new(at, tip, f)));
            }
        });
        m.Hinged("lid", new(-x, rim, 0), Vector3.UnitZ, 110, m.Number("open"), () =>
        {
            m.Always(() => m.Box(frame, -x, rim - 0.004f, -z, x, top, z, m.Level < 2 ? 0.012f : 0));
            m.At(Matrix4x4.CreateTranslation(0, top - 0.004f, 0), () => Handle(m, trim, x * 0.62f, h - top + 0.004f, MathF.Min(0.026f, z * 0.4f), Vector3.UnitY));
            if (m.Level < 2) m.Always(() => m.Box(trim, x - 0.012f, rim * 0.62f, -z * 0.4f, x, rim + 0.02f, z * 0.4f));
        });
        m.Grip("grip", new(0, h - 0.013f, 0), Vector3.UnitZ, Vector3.UnitX);
        m.Use("open", new(0, rim, z), Vector3.UnitZ);
        m.Weighs(680 * m.W * h * m.D, Material.Metal, hazard: Hazard.Explosive);
        m.Bump(new(-x, 0, -z), new(x, top, z));
    });

    public static readonly PropType Pod = Type("supply_pod", "Supply pod", Category.Military, V(1.6f, 3, 1.6f), 900, "Dropped from orbit. Its four doors fall open to the ground, and behind each are two shelves.", [Open, Lit, Sign], m =>
    {
        // Eight sides: a door in each of the four straight ones, a rib on each of the slanted ones.
        float a = MathF.Min(m.W, m.D) / 2, h = m.H, half = a * 0.414f, r = a / 0.924f, low = h * 0.22f, high = h * 0.76f, thick = a * 0.09f, deep = a * 0.24f;
        // From afar nobody sees the sides that ribs and closed doors turn to each other.
        bool far = m.Level == 2 && !m.Broken, shut = far && m.Number("open") == 0;
        if (far) low = h * 0.17f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("base", 3, () =>
        {
            // The heat shield, burnt by the way down, on four feet.
            m.Always(() => Octagon(m, frame.Shade(0.75f), far ? [(r * 0.45f, h * 0.05f), (r, h * 0.17f)] : [(r * 0.45f, h * 0.05f), (r * 0.94f, h * 0.15f), (r, h * 0.17f), (r, low)]));
            if (!m.Broken && m.Level < 2) m.Always(() => m.Face(frame.Shade(0.6f), [.. Enumerable.Range(0, 8).Select(i => { float w = -MathF.Tau * i / 8 + MathF.PI / 8; return new Vector3(MathF.Sin(w) * r * 0.45f, h * 0.05f, MathF.Cos(w) * r * 0.45f); })]));
            for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 4 + MathF.PI / 2 * i), () =>
            {
                m.Always(() => m.Box(frame, -a * 0.12f, 0, a * 0.72f, a * 0.12f, h * 0.19f, a * 1.12f, 0, far ? Faces.Top | Faces.Bottom : Faces.None, p => p.Y > h * 0.1f ? p with { Z = p.Z - a * 0.14f } : p));
                if (m.Level < 2) m.Always(() => m.Box(trim, -a * 0.17f, 0, a * 0.72f, a * 0.17f, 0.035f, a * 1.2f, 0, Faces.Bottom));
            });
        });
        m.Lump("column", 2, () =>
        {
            if (!shut) m.Always(() => m.Box(frame.Shade(0.7f), -a * 0.34f, low, -a * 0.34f, a * 0.34f, high, a * 0.34f, 0, Faces.Top | Faces.Bottom));
            if (m.Level < 2 && !m.Broken) { float y = (low + high) / 2; m.Always(() => m.Lathe(frame, [(r * 0.90f, y - 0.03f), (r * 0.90f, y)], 8, facets: true, top: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false)); }
        });
        // Ribs and doors get narrower towards the middle, so that they meet along the corners.
        for (int i = 0; i < (m.Broken ? 2 : 4); i++) m.Lump("rib_" + (i + 1), 1, () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 4 + MathF.PI / 2 * i), () =>
        {
            m.Always(() => m.Box(frame, -half, low, a - deep, half, high, a, 0, Faces.Top | Faces.Bottom | (shut ? Faces.Left | Faces.Right | Faces.Back : Faces.None), p => p.Z < a - 0.01f ? p with { X = p.X * (a - deep) / a } : p));
            if (m.Level < 2) m.Always(() => m.Box(trim, -half * 0.42f, low + h * 0.04f, a - 0.01f, half * 0.42f, high - h * 0.04f, a + 0.012f, 0, Faces.Back));
        }));
        string[] doors = ["door_front", "door_right", "door_back", "door_left"];
        for (int i = 0; i < (m.Broken ? 2 : 4); i++) m.Lump(doors[i], 0.8f, () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () =>
        {
            float w = half * 0.90f, y0 = low + 0.01f, y1 = high - 0.01f, face = a - 0.014f;
            // Open, its upper edge lies on the ground.
            float way = 90 + MathF.Asin(MathF.Min(low / (y1 - y0), 0.9f)) * 180 / MathF.PI;
            m.Hinged(doors[i], new(0, y0, face), Vector3.UnitX, MathF.Floor(way), m.Number("open"), () =>
            {
                m.Always(() => m.Box(hull, -w, y0, a - thick, w, y1, face, m.Level < 2 ? 0.02f : 0, shut ? Faces.All & ~Faces.Front : Faces.None));
                if (far) m.Always(() => m.Front(trim, -w * 0.72f, Geo.Lerp(y0, y1, 0.80f), w * 0.72f, Geo.Lerp(y0, y1, 0.92f), a, 0, 0.2f));
                else m.Always(() => m.Box(trim, -w * 0.72f, Geo.Lerp(y0, y1, 0.80f), face - 0.01f, w * 0.72f, Geo.Lerp(y0, y1, 0.92f), a, 0, Faces.Back));
                if (m.Level < 2) m.Always(() => m.Box(frame, -w * 0.30f, Geo.Lerp(y0, y1, 0.62f), face - 0.01f, w * 0.30f, Geo.Lerp(y0, y1, 0.68f), a, 0, Faces.Back));
                if (i == 0 && m.On("label")) m.Blank("label", new(0, w * 0.8f, 0), new(-w * 0.8f, Geo.Lerp(y0, y1, 0.2f), face + 0.004f), new(w * 0.8f, Geo.Lerp(y0, y1, 0.2f), face + 0.004f));
                m.Bump(new(-w, y0, a - thick), new(w, y1, a), moves: true);
            });
        }));
        // What it brings: two crates behind each door.
        if (m.Close && !m.Broken) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () =>
        {
            float shelf = (low + high) / 2, w = half * 0.72f, tall = (high - low) / 2 * 0.62f;
            m.Always(() => m.Box(i % 2 == 0 ? hull : trim, -w, low, a * 0.34f, w, low + tall, a * 0.80f, 0, Faces.Bottom | Faces.Back));
            m.Always(() => m.Box(i % 2 == 0 ? trim : hull, -w * 0.8f, shelf, a * 0.34f, w * 0.8f, shelf + tall * 0.8f, a * 0.76f, 0, Faces.Bottom | Faces.Back));
        });
        float lamp = h * 0.975f;
        m.Lump("nose", 2, () =>
        {
            m.Always(() => Octagon(m, hull, far ? [(r, high), (r, h * 0.82f), (r * 0.5f, h * 0.94f)] : [(r, high), (r, h * 0.82f), (r * 0.62f, h * 0.93f), (r * 0.34f, h * 0.945f)]));
            if (m.Level < 2) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 4 + MathF.PI / 2 * i), () => m.Always(() => m.Box(frame, -a * 0.10f, h * 0.79f, a * 0.60f, a * 0.10f, h * 0.90f, a * 1.02f, 0, Faces.None, p => p.Y > h * 0.85f ? p with { Z = p.Z - a * 0.16f } : p)));
            m.Always(() => m.Box(frame, -a * 0.13f, lamp, -a * 0.13f, a * 0.13f, h, a * 0.13f));
        });
        if (!m.Broken) m.Lamp("lamp", V(-a * 0.10f, h * 0.94f, -a * 0.10f), V(a * 0.10f, lamp, a * 0.10f), Light(m), m.On("lit"), 6);
        m.Use("open", new(0, h * 0.5f, a), Vector3.UnitZ);
        m.Anchor(new(0, h, 0), Vector3.UnitY);
        m.Weighs(105 * m.W * h * m.D, Material.Metal, @fixed: true);
        m.Bump(new(-a * 0.92f, 0, -a * 0.92f), new(a * 0.92f, h * 0.9f, a * 0.92f), round: true);
    }, breaks: true);

    public static readonly PropType DropPod = Type("drop_pod", "Drop pod", Category.Military, V(1.8f, 3.2f, 1.8f), 920, "Brings one trooper down from orbit. Inside is a seat with a harness, and the front falls open as a ramp.", [Open, Lit, Sign], m =>
    {
        // A square with cut corners, so that the front is wide enough for somebody in armour.
        float a = MathF.Min(m.W, m.D) / 2, h = m.H, half = a * 0.62f, cut = (a - half) / MathF.Sqrt(2), corner = (a + half) / MathF.Sqrt(2), r = a / 0.924f, t = a * 0.09f, low = h * 0.165f, high = h * 0.77f;
        bool far = m.Level == 2 && !m.Broken, shut = far && m.Number("open") == 0;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), inside = Coat(m, "grey"), soft = Padding(m, "dark");
        static Vector3 Square(Vector3 p) => MathF.Abs(p.X) < MathF.Abs(p.Z) ? p with { X = p.X * 0.62f / 0.4142f } : p with { Z = p.Z * 0.62f / 0.4142f };
        void Body(Finish f, bool bottom, params (float R, float Y)[] profile) => m.Always(() => m.Lathe(f, profile, 8, facets: true, top: true, bottom: bottom || m.Broken, turn: MathF.PI / 8, open: (_, _) => false, warp: Square));
        void Turned(float angle, Action build) => m.At(Matrix4x4.CreateRotationY(MathF.PI / 180 * angle), build);
        // One plate of the wall, cut at an angle where it meets the next.
        void Wall(Finish f, float w, float face) => m.Always(() => m.Box(f, -w, low, face - t, w, high, face, 0, Faces.Top | Faces.Bottom | Faces.Left | Faces.Right | (shut ? Faces.Back : 0), p => p.Z < face - 0.01f ? p with { X = p.X - MathF.Sign(p.X) * t * 0.4142f } : p));

        m.Lump("base", 3, () =>
        {
            Body(frame.Shade(0.75f), true, far ? [(r * 0.5f, h * 0.04f), (r, h * 0.13f), (r, low)] : [(r * 0.5f, h * 0.04f), (r * 0.94f, h * 0.11f), (r, h * 0.13f), (r, low)]);
            for (int i = 0; i < 4; i++) Turned(45 + 90 * i, () =>
            {
                m.Always(() => m.Box(frame, -a * 0.13f, 0, corner - a * 0.30f, a * 0.13f, h * 0.155f, corner + a * 0.09f, 0, far ? Faces.Top | Faces.Bottom | Faces.Back : Faces.None, p => p.Y > h * 0.1f ? p with { Z = p.Z - a * 0.06f } : p));
                if (m.Level < 2) m.Always(() => m.Box(trim, -a * 0.17f, 0, corner - a * 0.30f, a * 0.17f, 0.035f, corner + a * 0.09f, 0, Faces.Bottom));
            });
            if (m.Level < 2 && !m.Broken) m.Always(() => m.Box(Deck, -half * 0.92f, low - 0.01f, -a * 0.5f, half * 0.92f, low + 0.012f, a * 0.90f, 0, Faces.Bottom));
        });
        string[] sides = ["wall_right", "wall_back", "wall_left"];
        for (int i = 0; i < 3; i++) m.Lump(sides[i], 1.2f, () => Turned(90 + 90 * i, () =>
        {
            Wall(hull, half, a);
            if (m.Level < 2 && !m.Broken) m.Always(() => m.Box(frame, -half * 0.55f, h * 0.52f, a - 0.01f, half * 0.55f, h * 0.66f, a + 0.008f, 0, Faces.Back));
            if (i != 1 && m.Close && !m.Broken) m.Always(() => m.Box(inside, -half * 0.70f, h * 0.32f, a - t - 0.03f, half * 0.70f, h * 0.70f, a - t + 0.004f, 0, Faces.Front));
        }));
        for (int i = 0; i < 4; i++) if (!m.Broken) Turned(45 + 90 * i, () =>
        {
            Wall(frame, cut, corner);
            if (m.Level < 2) m.Always(() => m.Box(trim, -cut * 0.42f, low + h * 0.04f, corner - 0.01f, cut * 0.42f, high - h * 0.04f, corner + 0.012f, 0, Faces.Back));
        });

        // The front is one door, with a window for whoever wants to see it coming.
        m.Lump("door_front", 1, () =>
        {
            float w = half * 0.95f, y0 = low + 0.012f, y1 = high - 0.012f, face = a - 0.014f, l0 = Geo.Lerp(y0, y1, 0.62f), l1 = Geo.Lerp(y0, y1, 0.82f);
            float way = 90 + MathF.Asin(MathF.Min(low / (y1 - y0), 0.9f)) * 180 / MathF.PI;
            m.Hinged("door_front", new(0, y0, face), Vector3.UnitX, MathF.Floor(way), m.Number("open"), () =>
            {
                m.Always(() => m.Box(hull, -w, y0, a - t, w, y1, face, m.Level < 2 ? 0.02f : 0, shut ? Faces.All & ~Faces.Front : Faces.None, p => p.Z < a - t * 0.5f ? p with { X = p.X * 0.95f } : p));
                m.Always(() => m.Box(frame, -w * 0.62f, l0, face - 0.01f, w * 0.62f, l1, a - 0.004f, 0, Faces.Back));
                if (m.Broken) return;
                m.Always(() => m.Front(Maker.DarkGlass, -w * 0.52f, l0 + 0.04f, w * 0.52f, l1 - 0.04f, a, 0, 0.3f));
                m.Always(() => m.Front(trim, -w * 0.62f, Geo.Lerp(y0, y1, 0.87f), w * 0.62f, Geo.Lerp(y0, y1, 0.94f), face + 0.004f, 0, 0.2f));
                if (m.Level < 2)
                {
                    m.Always(() => m.Front(Warning(m), -w * 0.80f, Geo.Lerp(y0, y1, 0.03f), w * 0.80f, Geo.Lerp(y0, y1, 0.09f), face + 0.004f, 0, 0.5f));
                    // Seen from inside: treads for the way out, and the window.
                    for (int i = 0; i < 4; i++) { float y = Geo.Lerp(y0, y1, 0.12f + i * 0.13f); m.Always(() => m.Box(frame, -w * 0.72f, y, a - t - 0.018f, w * 0.72f, y + 0.045f, a - t + 0.002f, 0, Faces.Front)); }
                    m.Always(() => m.Picture(Maker.DarkGlass, new(w * 0.52f, l0 + 0.04f, a - t - 0.004f), new(-w * 1.04f, 0, 0), new(0, l1 - l0 - 0.08f, 0), 0, 0.3f));
                }
                if (m.On("label")) m.Blank("label", new(0, w * 0.6f, 0), new(-w * 0.7f, Geo.Lerp(y0, y1, 0.22f), face + 0.004f), new(w * 0.7f, Geo.Lerp(y0, y1, 0.22f), face + 0.004f));
                m.Bump(new(-w, y0, a - t), new(w, y1, a), moves: true);
            });
        });

        // The seat, against the back wall.
        float back = -a + t, seat = low + 0.46f, s0 = half * 0.70f, front = back + a * 0.72f, top = MathF.Min(seat + 0.98f, high - 0.10f), chest = seat + 0.38f;
        if (!shut) m.Lump("seat", 1.5f, () =>
        {
            m.Always(() => m.Box(frame, -s0 * 0.80f, low + 0.01f, back + 0.01f, s0 * 0.80f, seat - 0.09f, front - 0.08f, 0, m.Broken ? Faces.None : Faces.Bottom | Faces.Back));
            m.Always(() => m.Box(soft, -s0 * 0.86f, seat - 0.09f, back + 0.10f, s0 * 0.86f, seat, front, m.Level < 2 ? 0.03f : 0, Faces.Back));
            m.Always(() => m.Box(frame, -s0, seat - 0.05f, back + 0.004f, s0, top + 0.05f, back + 0.06f, 0, Faces.Back));
            m.Always(() => m.Box(soft, -s0 * 0.82f, seat + 0.02f, back + 0.05f, s0 * 0.82f, top - 0.30f, back + 0.15f, m.Level < 2 ? 0.03f : 0, Faces.Back));
            m.Always(() => m.Box(soft, -s0 * 0.48f, top - 0.27f, back + 0.05f, s0 * 0.48f, top, back + 0.14f, m.Level < 2 ? 0.03f : 0, Faces.Back));
            if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(frame, s * s0 * 1.12f, seat + 0.17f, back + 0.02f, s * s0 * 0.90f, seat + 0.23f, front - 0.12f)));
        });
        if (!shut && !m.Broken) m.Hinged("harness", new(0, top - 0.24f, back + 0.16f), -Vector3.UnitX, 125, m.Number("open"), () =>
        {
            // Two bars over the shoulders, wide enough apart for a thick chest, and a block that joins them.
            float bar = 0.05f, high1 = top - 0.26f, reach = back + 0.55f;
            Maker.Sides(s =>
            {
                float at = s * s0 * 0.62f;
                m.Always(() => m.Box(trim, at - bar / 2, high1, back + 0.13f, at + bar / 2, high1 + bar, reach, 0, Faces.Back));
                m.Always(() => m.Box(trim, at - bar / 2, chest, reach - bar, at + bar / 2, high1, reach, 0, Faces.Top));
            });
            m.Always(() => m.Box(frame, -s0 * 0.74f, chest - 0.06f, reach - bar - 0.02f, s0 * 0.74f, chest + 0.06f, reach + 0.02f, m.Level < 2 ? 0.02f : 0));
        });
        if (m.Level < 2 && !m.Broken)
        {
            // A screen on the wall to the right of whoever sits there, and light from above.
            if (m.On("lit")) Turned(90, () => m.Glowing("screen", new(0, h * 0.52f, a - t - 0.04f), () => m.Picture(new(Bands.Screen, Vector3.One), new(half * 0.45f, h * 0.45f, a - t - 0.035f), new(-half * 0.9f, 0, 0), new(0, h * 0.10f, 0), 0, 0.5f)));
            Downlight(m, "cabin", V(-half * 0.55f, high - 0.05f, a * 0.10f), V(half * 0.55f, high - 0.002f, a * 0.28f), "white", m.On("lit"), 2.5f);
        }

        float lamp = h * 0.978f;
        m.Lump("nose", 2, () =>
        {
            Body(trim, !shut, (r, high), (r, h * 0.80f));
            Body(hull, false, far ? [(r * 0.985f, h * 0.80f), (r * 0.5f, h * 0.95f)] : [(r * 0.985f, h * 0.80f), (r * 0.96f, h * 0.835f), (r * 0.62f, h * 0.935f), (r * 0.34f, h * 0.95f)]);
            // Rockets above the corners brake the fall.
            if (m.Level < 2) for (int i = 0; i < 4; i++) Turned(45 + 90 * i, () => m.Always(() => m.Box(frame, -a * 0.14f, h * 0.795f, corner - a * 0.42f, a * 0.14f, h * 0.88f, corner + a * 0.03f, 0, Faces.None, p => p.Y > h * 0.85f ? p with { Z = p.Z - a * 0.08f } : p)));
            m.Always(() => m.Box(frame, -a * 0.13f, lamp, -a * 0.13f, a * 0.13f, h, a * 0.13f));
        });
        if (!m.Broken) m.Lamp("lamp", V(-a * 0.10f, h * 0.945f, -a * 0.10f), V(a * 0.10f, lamp, a * 0.10f), Light(m), m.On("lit"), 6);
        m.Use("open", new(0, h * 0.5f, a), Vector3.UnitZ);
        m.Use("sit", new(0, seat, back + a * 0.42f), Vector3.UnitZ);
        m.Anchor(new(0, h, 0), Vector3.UnitY);
        m.Weighs(85 * m.W * h * m.D, Material.Metal, @fixed: true);
        // Hollow, so that whoever sits inside can walk out.
        m.Bump(new(-a, 0, -a), new(a, low, a)); m.Bump(new(-a, high, -a), new(a, h * 0.93f, a)); m.Bump(new(-a, low, -a), new(a, high, back));
        Maker.Sides(s => { m.Bump(new(MathF.Min(s * a, s * (a - t)), low, -a), new(MathF.Max(s * a, s * (a - t)), high, half)); m.Bump(new(MathF.Min(s * a, s * half), low, half), new(MathF.Max(s * a, s * half), high, a)); });
        m.Bump(new(-s0, low, back), new(s0, seat, front));
    }, breaks: true, min: V(1.6f, 2.8f, 1.6f), max: V(2.6f, 4.4f, 2.6f));
}
