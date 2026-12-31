using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What is bolted to the floor, the walls and the ceiling of a ship, or rolls around in it.</summary>
internal static class ShipFittings
{
    public static readonly PropType Net = Type("cargo_net", "Cargo net", Category.Cargo, V(2, 1.4f, 0.9f), 770, "Belts from the floor to the wall that hold crates in place. The crates and the net are nodes of their own.", [Setting.Switch("load", "Crates below", true)], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, belt = 0.05f;
        Finish hull = Hull(m), frame = Frame(m), trim = m.Painted(Bands.Cloth, m.Choice("accent"));
        m.Always(() => m.Box(frame, -x, 0, z * 0.88f, x, 0.05f, z, 0, Faces.Bottom));
        m.Always(() => m.Box(frame, -x, h - 0.08f, -z, x, h, -z + 0.05f, 0, Faces.Back));
        // From the side: up from the floor, slanting back, and to the wall.
        Vector2[] line = [new(0.04f, z * 0.94f), new(h * 0.52f, z * 0.90f), new(h * 0.88f, z * 0.10f), new(h - 0.04f, -z + 0.04f)];
        m.Loose("net", new(0, h / 2, 0), () =>
        {
            int up = Math.Max(3, (int)MathF.Round(m.W / 0.42f)) + 1;
            for (int i = 0; i < up; i++)
            {
                float at = Geo.Lerp(-x + belt, x - belt, (float)i / (up - 1));
                for (int k = 0; k < 3; k++) { Vector3 a = new(at, line[k].X, line[k].Y), b = new(at, line[k + 1].X, line[k + 1].Y); Belt(a, b, Vector3.UnitX, 0); }
            }
            (int, float)[] rows = [(0, 0.42f), (0, 0.92f), (1, 0.5f), (2, 0.05f), (2, 0.55f)];
            foreach (var (k, t) in rows) { var p = Vector2.Lerp(line[k], line[k + 1], t); var way = Vector2.Normalize(line[k + 1] - line[k]); Belt(new(-x + belt * 0.5f, p.X, p.Y), new(x - belt * 0.5f, p.X, p.Y), new(0, way.X, way.Y), 0.006f); }
            if (m.Level < 2) for (int i = 0; i < up; i++) { float at = Geo.Lerp(-x + belt, x - belt, (float)i / (up - 1)); m.Always(() => m.Box(Maker.Steel, at - 0.035f, 0.05f, z * 0.90f, at + 0.035f, 0.11f, z * 0.98f, 0, Faces.Bottom)); }
        });
        void Belt(Vector3 a, Vector3 b, Vector3 side, float lift)
        {
            Vector3 way = b - a, off = Vector3.Normalize(Vector3.Cross(side, way)), half = side * belt / 2;
            if (off.Y + off.Z < 0) off = -off;
            a += off * lift; b += off * lift;
            m.Always(() => m.BothFaces(trim, a - half, a + half, b + half, b - half));
        }
        if (m.On("load"))
        {
            // Two rows of crates; the upper ones stand further back, where the net leaves room.
            float inner = z * 0.84f, low = h * 0.48f, gap = 0.03f;
            void Crate(int n, float l, float r, float y0, float y1, float front, Finish f) => m.Loose("crate_" + n, new((l + r) / 2, y0, (front - z) / 2), () =>
            {
                m.Always(() => m.Box(f, l, y0, -z * 0.86f, r, y1, front, m.Close ? 0.03f : 0, Faces.Bottom));
                if (m.Level < 2) m.Always(() => m.Box(frame, l + (r - l) * 0.38f, y0 + (y1 - y0) * 0.55f, front - 0.004f, r - (r - l) * 0.38f, y0 + (y1 - y0) * 0.72f, front + 0.012f, 0, Faces.Back));
            });
            Crate(1, -x * 0.94f, -x * 0.10f, 0, low, inner, hull); Crate(2, -x * 0.10f + gap, x * 0.42f, 0, low * 0.96f, inner * 0.92f, frame.Shade(1.5f)); Crate(3, x * 0.42f + gap, x * 0.94f, 0, low * 0.90f, inner, Coat(m, "olive"));
            Crate(4, -x * 0.62f, x * 0.28f, low + 0.002f, h * 0.80f, 0, Coat(m, "sand"));
        }
        m.Weighs(m.On("load") ? 160 * m.W * h * m.D : 9 * m.W, Material.Cloth, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, h * 0.52f, z));
        m.Bump(new(-x, h * 0.52f, -z), new(x, h, 0));
    });

    public static readonly PropType Cart = Type("tool_cart", "Tool cart", Category.Workshop, V(0.95f, 1, 0.5f), 760, "Three drawers on four wheels, with a tray on top and a bar to push it.", [Open], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, wheel = MathF.Min(h * 0.07f, z * 0.24f), foot = h * 0.17f, top = h * 0.82f, body = x * 0.86f, front = z * 0.92f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Lump("body", 3, () => m.Always(() => m.Box(trim, -body, foot, -z, body, top, front - 0.03f, 0, Faces.Bottom)));
        m.Lump("tray", 1, () => { if (m.Level < 2 && !m.Broken) m.Always(() => m.Tray(frame, V(-body - 0.02f, top, -z), V(body + 0.02f, top + h * 0.08f, z), 0.02f)); else m.Always(() => m.Box(frame, -body - 0.02f, top, -z, body + 0.02f, top + h * 0.08f, z, 0, Faces.Bottom)); });
        m.Lump("foot", 1, () =>
        {
            m.Always(() => m.Box(frame, -body - 0.02f, wheel * 1.7f, -z, body + 0.02f, foot, z));
            foreach (int s in (int[])[-1, 1]) foreach (int d in (int[])[-1, 1])
                {
                    float cx = s * body * 0.80f, cz = d * z * 0.76f;
                    if (m.Level < 2) m.Always(() => m.Lying(true, cx, wheel, cz, () => m.Lathe(Maker.Rubber, [(wheel, -0.02f), (wheel, 0.02f)], 8, crease: 60, top: true, bottom: true, open: (_, _) => false)));
                    else m.Always(() => m.Box(Maker.Rubber, cx - 0.02f, 0, cz - wheel, cx + 0.02f, wheel * 1.8f, cz + wheel, 0, Faces.Top | Faces.Bottom));
                    if (m.Close) m.Always(() => m.Box(frame, cx - 0.03f, wheel, cz - 0.02f, cx + 0.03f, wheel * 1.75f + 0.01f, cz + 0.02f, 0, Faces.Top));
                }
        });
        float room = (top - foot) / 3;
        for (int i = 0; i < 3; i++)
        {
            float y0 = foot + room * i + 0.012f, y1 = y0 + room - 0.018f;
            m.Lump("drawer_" + (i + 1), 0.7f, () => m.Sliding("drawer_" + (i + 1), new(0, (y0 + y1) / 2, front), Vector3.UnitZ, m.D * 0.7f, i == 2 ? m.Number("open") : m.Number("open") * (i * 0.35f), () =>
            {
                m.Always(() => m.Box(hull, -body * 0.94f, y0, front - 0.028f, body * 0.94f, y1, front, m.Close ? 0.008f : 0));
                m.Always(() => m.Box(frame, -body * 0.55f, y1 - 0.045f, front - 0.004f, body * 0.55f, y1 - 0.02f, z, 0, Faces.Back));
                if (m.Close && !m.Broken) m.Always(() => m.Tray(frame.Shade(1.3f), V(-body * 0.90f, y0 + 0.01f, -z * 0.86f), V(body * 0.90f, y1 - 0.05f, front - 0.028f), 0.012f));
            }));
        }
        m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(body + 0.015f, top - 0.04f, 0), () => { if (!m.Broken) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2), () => Handle(m, frame, z * 0.8f, x - body - 0.015f, 0.03f, Vector3.UnitY)); });
        // A wrench, a tester and a tin.
        if (m.Close && !m.Broken)
        {
            float y = top + 0.022f;
            m.Always(() => m.Box(Maker.Steel, -body * 0.80f, y, -z * 0.10f, -body * 0.18f, y + 0.014f, z * 0.02f, 0, Faces.Bottom));
            m.Always(() => m.Box(Maker.Steel, -body * 0.86f, y, -z * 0.22f, -body * 0.72f, y + 0.018f, z * 0.14f, 0, Faces.Bottom));
            m.Always(() => m.Box(trim, body * 0.05f, y, -z * 0.45f, body * 0.35f, y + h * 0.14f, z * 0.15f, 0.012f, Faces.Bottom));
            m.Always(() => m.Lathe(hull, [(0.05f, y), (0.05f, h)], 8, crease: 50, top: true, open: (_, _) => false, warp: p => p with { X = p.X + body * 0.68f }));
        }
        else if (!m.Broken) m.Always(() => m.Box(hull, body * 0.62f, top + h * 0.08f, -0.05f, body * 0.80f, h, 0.05f, 0, Faces.Bottom));
        m.Use("open", new(0, h * 0.6f, z), Vector3.UnitZ);
        m.Holds(new(0, top + 0.02f, 0), body * 1.9f, m.D * 0.9f, 1);
        m.Weighs(150 * m.W * h * m.D, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, top + h * 0.08f, z));
    }, breaks: true, @for: ("tool_trolley", "scifi"));

    public static readonly PropType Extinguisher = Type("fire_extinguisher", "Fire extinguisher", Category.Household, V(0.30f, 0.72f, 0.22f), 260, "It hangs on a wall. The bottle is a node of its own, so somebody can take it.", [], m =>
    {
        // On a wall the middle of its height is at 0.
        float x = m.W / 2, h = m.H, low = -h / 2, r = MathF.Min(x * 0.52f, m.D * 0.38f), cz = m.D - r - 0.03f, neck = low + h * 0.76f;
        int sides = m.Level == 0 ? 10 : 6;
        Finish frame = Frame(m), hull = Hull(m), red = Coat(m, "red");
        m.Always(() => m.Box(frame, -x, low, 0, x, h / 2, 0.025f, m.Level < 2 ? 0.01f : 0, Faces.Back));
        m.Always(() => m.Box(hull, -x * 0.80f, h * 0.36f, 0.02f, x * 0.80f, h * 0.47f, 0.034f, 0, Faces.Back));
        m.Always(() => m.Box(frame, -r * 1.05f, low + h * 0.02f, 0.02f, r * 1.05f, low + h * 0.06f, cz + r, 0, Faces.Back));
        m.Loose("bottle", new(0, low + h * 0.06f, cz), () =>
        {
            m.At(0, 0, cz, () =>
            {
                m.Always(() => m.Lathe(red, [(r * 0.94f, low + h * 0.062f), (r, low + h * 0.10f), (r, low + h * 0.60f), (r * 0.45f, neck - h * 0.04f)], sides, crease: 40, top: true, bottom: true, open: (_, _) => false));
                m.Always(() => m.Lathe(hull, [(r * 1.015f, low + h * 0.30f), (r * 1.015f, low + h * 0.46f)], sides, crease: 60, open: (_, _) => false));
                m.Always(() => m.Box(Maker.Steel, -r * 0.22f, neck - h * 0.045f, -r * 0.22f, r * 0.22f, neck + h * 0.03f, r * 0.22f, 0, Faces.Bottom));
                m.Always(() => m.Box(frame, -r * 0.16f, neck + h * 0.028f, -r * 0.4f, r * 0.16f, neck + h * 0.055f, r * 1.0f));
            });
            if (m.Close) m.Always(() => m.Rod(Maker.Rubber, 0.010f, new(r * 0.2f, neck, cz), new(r * 1.15f, neck - h * 0.03f, cz), new(r * 1.35f, low + h * 0.42f, cz), new(r * 1.20f, low + h * 0.22f, cz)));
        });
        if (m.Level < 2) m.Always(() => m.Box(frame, -r * 1.12f, low + h * 0.50f, 0.02f, r * 1.12f, low + h * 0.535f, cz + r * 1.1f, 0, Faces.Back));
        m.Grip("grip", new(0, neck + h * 0.04f, cz + r * 0.4f), Vector3.UnitZ, Vector3.UnitY);
        m.Weighs(260 * m.W * h * m.D, Material.Metal, hazard: Hazard.Gas);
    }, mounts: [Mount.Wall], aliases: ["extinguisher"]);

    public static readonly PropType Lamp = Type("ceiling_light", "Ceiling light", Category.Lighting, V(1.2f, 0.12f, 0.32f), 180, "A long lamp between two thick ends. Red or amber for when things go wrong.", [Setting.Choice("light", "Light", new("white", "White"), new("amber", "Amber", 2), new("red", "Red", 2), new("blue", "Blue", 2)), Lit], m =>
    {
        // Below a ceiling the top is at 0.
        float x = m.W / 2, z = m.D / 2, h = m.H, end = MathF.Min(0.10f, x * 0.2f);
        m.Always(() => m.Box(Hull(m), -x + end, -h * 0.55f, -z * 0.92f, x - end, 0, z * 0.92f, 0, Faces.Top | Faces.Left | Faces.Right, p => p.Y < -0.01f ? p with { Z = p.Z * 0.86f } : p));
        Maker.Sides(s => m.Always(() => m.Box(Frame(m), s * x, -h, -z, s * (x - end), 0, z, m.Level < 2 ? 0.015f : 0, Faces.Top)));
        Downlight(m, "lamp", V(-x + end, -h * 0.86f, -z * 0.52f), V(x - end, -h * 0.54f, z * 0.52f), m.Choice("light"), m.On("lit"), 5);
        if (m.Close) for (int i = 1; i < 4; i++) { float at = Geo.Lerp(-x + end, x - end, i / 4f); m.Always(() => m.Box(Frame(m), at - 0.012f, -h * 0.93f, -z * 0.60f, at + 0.012f, -h * 0.5f, z * 0.60f, 0, Faces.Top)); }
        m.Weighs(130 * m.W * h * m.D, Material.Metal, hazard: Hazard.Electric);
    }, mounts: [Mount.Ceiling]);

    public static readonly PropType Grate = Type("floor_grate", "Floor grate", Category.Cargo, V(1.2f, 0.06f, 1.2f), 180, "Bars in a frame above a dark duct, to walk on. Several side by side make a floor.", [], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, edge = 0.06f;
        Finish frame = Frame(m), bars = frame.Shade(1.7f);
        m.Always(() => m.Box(frame.Shade(0.35f), -x + edge, 0, -z + edge, x - edge, h * 0.12f, z - edge, 0, Faces.All & ~Faces.Top));
        Maker.Sides(s => m.Always(() => m.Box(frame, s * x, 0, -z, s * (x - edge), h, z, 0, Faces.Bottom)));
        Maker.Sides(s => m.Always(() => m.Box(frame, -x + edge, 0, s * z, x - edge, h, s * (z - edge), 0, Faces.Bottom | Faces.Left | Faces.Right)));
        int count = Math.Clamp((int)((m.D - edge * 2) / (m.Level == 2 ? 0.27f : 0.09f)), 2, 24);
        for (int i = 0; i < count; i++) { float at = Geo.Lerp(-z + edge, z - edge, (i + 0.5f) / count), w = m.Level == 2 ? 0.05f : 0.018f; m.Always(() => m.Box(bars, -x + edge, h * 0.3f, at - w, x - edge, h * 0.96f, at + w, 0, Faces.Left | Faces.Right | Faces.Bottom)); }
        if (m.Close) for (int i = 1; i < 4; i++) { float at = Geo.Lerp(-x + edge, x - edge, i / 4f); m.Always(() => m.Box(frame, at - 0.012f, h * 0.2f, -z + edge, at + 0.012f, h * 0.90f, z - edge, 0, Faces.Bottom | Faces.Front | Faces.Back)); }
        m.Weighs(420 * m.W * h * m.D, Material.Metal, @fixed: true);
    });

    public static readonly PropType Pipes = Type("wall_pipes", "Pipes on a wall", Category.Cargo, V(2, 0.8f, 0.24f), 300, "Three pipes and a bundle of cables on brackets, with a valve. It joins on the left and right.", [Setting.Switch("valve", "Valve", true)], m =>
    {
        // On a wall the middle of its height is at 0.
        float x = m.W / 2, h = m.H, d = m.D;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        (float Y, float R, Finish F)[] pipes = [(h * 0.30f, MathF.Min(h * 0.15f, d * 0.40f), hull), (-h * 0.03f, MathF.Min(h * 0.075f, d * 0.25f), trim), (-h * 0.22f, MathF.Min(h * 0.06f, d * 0.22f), frame.Shade(1.8f))];
        float gap = d * 0.14f;
        foreach (var (y, r, f) in pipes) m.Always(() => m.Lying(true, -x, y, gap + r, () => m.Lathe(f, [(r, 0), (r, m.W)], m.Level == 0 ? 10 : 6, crease: 60, top: true, bottom: true, open: (_, _) => false)));
        m.Always(() => m.Box(Maker.Rubber, -x, -h * 0.42f, gap * 0.6f, x, -h * 0.34f, gap * 0.6f + d * 0.2f));
        float big = pipes[0].R;
        Maker.Sides(s =>
        {
            float at = s * x * 0.62f;
            m.Always(() => m.Box(frame, at - 0.04f, -h / 2, 0, at + 0.04f, h / 2, gap, 0, Faces.Back));
            if (m.Level == 2) return;
            foreach (var (y, r, _) in pipes) m.Always(() => m.Box(frame, at - 0.03f, y - r * 1.12f, gap - 0.004f, at + 0.03f, y + r * 1.12f, MathF.Min(gap + r * 2.1f, d), 0, Faces.Back));
        });
        if (m.On("valve"))
        {
            float r = MathF.Min(h * 0.11f, 0.10f), y = -h * 0.03f, stem = gap + pipes[1].R * 1.6f;
            m.Hinged("wheel", new(0, y, d), Vector3.UnitZ, 360, 0, () => m.Lying(false, 0, y, 0, () =>
            {
                m.Always(() => m.Lathe(frame, [(0.018f, stem), (0.018f, d - 0.03f)], 5, open: (_, _) => false));
                m.Always(() => m.Lathe(Coat(m, "red"), [(r, d - 0.03f), (r, d)], 8, facets: true, top: true, bottom: true, open: (_, _) => false));
            }));
            m.Use("open", new(0, y, d), Vector3.UnitZ);
        }
        JoinsAtBothEnds(m);
        m.Weighs(24 * m.W, Material.Metal, @fixed: true, hazard: Hazard.Gas);
    }, joins: true, mounts: [Mount.Wall], max: V(5, 1.4f, 0.5f));
}
