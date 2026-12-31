using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What people in an outpost sleep in and look out from.</summary>
internal static class OutpostBuildings
{
    public static readonly PropType Habitat = Type("habitat_module", "Habitat module", Category.Military, V(6, 3, 4), 1400, "A hut to walk into, with a door at the front. An open end joins the open end of the next module.",
        [Setting.Choice("ends", "Ends", new("closed", "Both closed"), new("right", "Right end open", 2), new("left", "Left end open", 2), new("through", "Both open", 2)), Open, Lit, Sign], m =>
    {
        const float rib = 0.24f, t = 0.13f, low = 0.18f;
        float x = m.W / 2, z = m.D / 2, h = m.H, wall = h * 0.78f, flat = z * 0.58f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), inside = Coat(m, "white").Shade(0.80f);
        string ends = m.Choice("ends");
        int bays = Math.Max(1, (int)MathF.Round(m.W / 2)), entry = bays / 2;
        float Edge(int i) => Geo.Lerp(-x, x, i / (float)bays);
        float door = 0.55f, head = MathF.Min(low + 2.05f, wall - 0.06f);

        if (m.Level == 2) { FromAfar(); return; }
        m.Always(() => m.Box(frame, -x, 0, -z + 0.06f, x, low - 0.004f, z - 0.06f));
        // Ribs all around, of which the outer ones close the ends.
        for (int i = 0; i <= bays; i++)
        {
            float a = i == 0 ? -x : i == bays ? x - rib : Edge(i) - rib / 2, b = a + rib;
            Maker.Sides(s =>
            {
                m.Always(() => m.Box(frame, a, 0, s * z, b, wall, s * (z - t - 0.03f), 0.05f, Faces.Bottom));
                Slab(frame, a, b, [new(s * z, wall), new(s * flat, h), new(s * (flat - 0.08f), h - t - 0.03f), new(s * (z - t - 0.03f), wall - 0.05f)]);
            });
            Slab(frame, a, b, [new(flat, h), new(-flat, h), new(-flat + 0.08f, h - t - 0.03f), new(flat - 0.08f, h - t - 0.03f)]);
        }
        for (int i = 0; i < bays; i++)
        {
            float a = i == 0 ? -x + rib : Edge(i) + rib / 2, b = i == bays - 1 ? x - rib : Edge(i + 1) - rib / 2, c = (a + b) / 2;
            // The back is one plate with a window. So is the front, but for the bay with the door.
            Maker.Sides(s =>
            {
                float face = s * (z - 0.06f), back = s * (z - t);
                if (s < 0 || i != entry)
                {
                    m.Always(() => m.Box(hull, a, low, back, b, wall, face, 0.05f, s > 0 ? Faces.Back : Faces.Front));
                    float w = (b - a) * 0.26f, y0 = h * 0.42f, y1 = h * 0.62f;
                    m.Always(() => m.Box(frame, c - w - 0.06f, y0 - 0.06f, s * (z - 0.07f), c + w + 0.06f, y1 + 0.06f, s * (z - 0.02f), 0.02f, s > 0 ? Faces.Back : Faces.Front));
                    m.At(Matrix4x4.CreateRotationY(s > 0 ? 0 : MathF.PI) * Matrix4x4.CreateTranslation(c, 0, 0), () =>
                    {
                        m.Always(() => m.Front(Maker.DarkGlass, -w, y0, w, y1, z - 0.016f));
                        if (m.On("lit")) m.Glowing((s > 0 ? "window_front_" : "window_back_") + (i + 1), new(0, (y0 + y1) / 2, z), () => m.Front(new(Bands.Bulb, new(0.85f, 0.75f, 0.60f)), -w * 0.94f, y0 + 0.03f, w * 0.94f, y1 - 0.03f, z - 0.012f, 0, 0.3f));
                    });
                    Inner(a, b, low, wall, s);
                }
                else
                {
                    foreach (var (l, r) in ((float, float)[])[(a, c - door), (c + door, b)]) { m.Always(() => m.Box(hull, l, low, z - t, r, wall, z - 0.05f, 0.03f, Faces.Back)); Inner(l, r, low, wall, s); }
                    m.Always(() => m.Box(frame, c - door, head, z - t, c + door, wall, z - 0.03f, 0, Faces.Back | Faces.Left | Faces.Right));
                    Inner(c - door, c + door, head, wall, s);
                    m.Picture(Warning(m), new(c - door, low * 0.25f, z - 0.056f), new(door * 2, 0, 0), new(0, low * 0.6f, 0), 0, 0.6f);
                    // The door slides to the right inside the wall.
                    m.Sliding("door", new(c, head / 2, z - 0.09f), Vector3.UnitX, door * 1.9f, m.Number("open"), () =>
                    {
                        m.Always(() => m.Box(trim, c - door - 0.02f, low + 0.005f, z - 0.115f, c + door + 0.02f, head + 0.02f, z - 0.07f));
                        m.Always(() => m.Front(Maker.DarkGlass, c - door * 0.4f, h * 0.46f, c + door * 0.4f, h * 0.62f, z - 0.066f));
                        m.Bump(new(c - door, low, z - 0.12f), new(c + door, head, z - 0.06f), moves: true);
                    });
                }
                // The slanted plate above, and what one sees of it from inside.
                Vector3 p = new(0, wall, s * (z - 0.06f)), q = new(0, h - 0.05f, s * flat), i0 = new(0, wall, s * (z - t)), i1 = new(0, h - t, s * (flat - 0.05f));
                Vector3 A(Vector3 v) => v with { X = s > 0 ? a : b };
                Vector3 B(Vector3 v) => v with { X = s > 0 ? b : a };
                m.Always(() => { m.Patch(hull.Shade(0.95f), A(p), B(p), B(q), A(q)); m.Patch(inside, B(i0), A(i0), A(i1), B(i1)); });
            });
            m.Always(() =>
            {
                m.Patch(hull.Shade(0.95f), new(a, h - 0.05f, flat), new(b, h - 0.05f, flat), new(b, h - 0.05f, -flat), new(a, h - 0.05f, -flat));
                m.Patch(inside, new(a, h - t, -flat + 0.05f), new(b, h - t, -flat + 0.05f), new(b, h - t, flat - 0.05f), new(a, h - t, flat - 0.05f));
            });
        }
        m.Always(() => m.Face(Deck, new(-x, low, z - t), new(x, low, z - t), new(x, low, -z + t), new(-x, low, -z + t)));

        // The ends: closed, or with a passage in the middle.
        float half = MathF.Min(0.75f, z * 0.45f), pass = MathF.Min(low + 2.1f, h - 0.3f);
        Maker.Sides(s =>
        {
            bool open = ends == "through" || ends == (s < 0 ? "left" : "right");
            float a = s < 0 ? -x + 0.02f : x - t, b = a + t - 0.02f, top = h - 0.06f, side = z - 0.05f;
            Vector2[] Outline(int k) => half < flat ? [new(k * half, low), new(k * side, low), new(k * side, wall - 0.03f), new(k * flat, top), new(k * half, top)] : [new(k * half, low), new(k * side, low), new(k * side, wall - 0.03f), new(k * half, top)];
            if (open)
            {
                Maker.Sides(k => Slab(inside, a, b, Outline(k)));
                Slab(inside, a, b, [new(half, pass), new(half, top), new(-half, top), new(-half, pass)]);
                m.Use("join", new(s * x, 0, 0), Vector3.UnitX * s);
                Maker.Sides(k => m.Bump(new(s < 0 ? -x : x - t, 0, k < 0 ? -z : half), new(s < 0 ? -x + t : x, h, k < 0 ? -half : z)));
            }
            else
            {
                Slab(inside, a, b, [new(side, low), new(side, wall - 0.03f), new(flat, top), new(-flat, top), new(-side, wall - 0.03f), new(-side, low)]);
                m.Always(() => m.Box(hull, s * x, low + 0.1f, -z * 0.72f, s * (x - 0.03f), wall * 0.96f, z * 0.72f, 0.02f, s > 0 ? Faces.Left : Faces.Right));
                m.Always(() => m.Box(trim, s * x, wall, -z * 0.5f, s * (x - 0.03f), wall + 0.12f, z * 0.5f, 0, s > 0 ? Faces.Left : Faces.Right));
                m.Bump(new(s < 0 ? -x : x - t, 0, -z), new(s < 0 ? -x + t : x, h, z));
            }
        });
        // Something on the roof, a lamp over the door and one inside.
        float dx = (Edge(entry) + Edge(entry + 1)) / 2;
        if (m.Level < 2 && bays > 1) m.Always(() => m.Box(frame, Edge(0) + rib + 0.2f, h - 0.06f, -flat * 0.7f, Edge(1) - rib, h, flat * 0.3f, 0, Faces.Bottom));
        m.Lamp("glow", V(dx - 0.3f, head + 0.05f, z - 0.03f), V(dx + 0.3f, head + 0.11f, z), Light(m), m.On("lit"), 3);
        m.Lamp("lamp", V(-x * 0.7f, h - t - 0.05f, -0.09f), V(x * 0.7f, h - t - 0.015f, 0.09f), "white", m.On("lit"), 6);
        if (m.On("label")) m.Blank("label", new(0, 0.4f, 0), new(dx + door + 0.02f, 1.3f, z - 0.044f), new(dx + door + 0.30f, 1.3f, z - 0.044f));
        m.Use("open", new(dx, low + 1, z), Vector3.UnitZ);
        m.Weighs(95 * m.W * h * m.D, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, -z), new(x, low, z));
        m.Bump(new(-x, 0, -z), new(x, wall, -z + t));
        m.Bump(new(-x, 0, z - t), new(dx - door, wall, z));
        m.Bump(new(dx + door, 0, z - t), new(x, wall, z));
        m.Bump(new(dx - door, head, z - t), new(dx + door, wall, z));
        m.Bump(new(-x, h - t, -z * 0.8f), new(x, h, z * 0.8f));

        // The outline with its ribs and the door, and nothing inside.
        void FromAfar()
        {
            Slab(hull, -x + 0.03f, x - 0.03f, Shape(0.06f, 0.1f));
            for (int i = 0; i <= bays; i++) { float a = i == 0 ? -x : i == bays ? x - rib : Edge(i) - rib / 2; if (i % 2 == 0 || i == bays) Slab(frame, a, a + rib, Shape(0, 0)); }
            float c = (Edge(entry) + Edge(entry + 1)) / 2;
            m.Picture(m.Number("open") > 0.5f ? frame.Shade(0.4f) : trim, new(c - door, low, z - 0.05f), new(door * 2, 0, 0), new(0, head - low, 0));
            Maker.Sides(s => m.Picture(ends == "through" || ends == (s < 0 ? "left" : "right") ? frame.Shade(0.4f) : hull, new(s * x, low, s * z * 0.45f), new(0, 0, -s * z * 0.9f), new(0, wall - low, 0)));
            if (m.On("lit")) for (int i = 0; i < bays; i++) if (i != entry)
            {
                float at = (Edge(i) + Edge(i + 1)) / 2;
                m.Glowing("window_front_" + (i + 1), new(at, h * 0.52f, z), () => m.Front(new(Bands.Bulb, new(0.85f, 0.75f, 0.60f)), at - 0.45f, h * 0.43f, at + 0.45f, h * 0.61f, z - 0.05f, 0, 0.3f));
            }

            Vector2[] Shape(float less, float up) => [new(z - less, up), new(z - less, wall), new(flat, h - less), new(-flat, h - less), new(-z + less, wall), new(-z + less, up)];
        }

        // A flat shape seen along X, as thick as from a to b. Its points are Z and Y.
        void Slab(Finish f, float a, float b, Vector2[] points)
        {
            float area = 0;
            for (int i = 0; i < points.Length; i++) { var (p, q) = (points[i], points[(i + 1) % points.Length]); area += p.X * q.Y - q.X * p.Y; }
            // Against the clock as seen from the right.
            Vector2[] line = area < 0 ? points : [.. points.Reverse()];
            m.Always(() =>
            {
                m.Face(f, [.. line.Select(p => new Vector3(b, p.Y, p.X))]);
                m.Face(f, [.. line.Reverse().Select(p => new Vector3(a, p.Y, p.X))]);
                for (int i = 0; i < line.Length; i++) { var (p, q) = (line[i], line[(i + 1) % line.Length]); m.Patch(f, new(b, p.Y, p.X), new(a, p.Y, p.X), new(a, q.Y, q.X), new(b, q.Y, q.X)); }
            });
        }
        void Inner(float l, float r, float y0, float y1, int s) => m.Always(() => { float at = s * (z - t); if (s > 0) (l, r) = (r, l); m.Face(inside, new(l, y0, at), new(r, y0, at), new(r, y1, at), new(l, y1, at)); });
    }, min: V(4, 2.7f, 3), max: V(12, 4, 6));

    public static readonly PropType Watchtower = Type("watchtower", "Watchtower", Category.Military, V(3, 7, 3), 900, "Four legs, a platform with armour around it, and a ladder at the front.", [Setting.Switch("roof", "Roof", true), Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, leg = 0.24f, floor = m.On("roof") ? h - 2.5f : h - 1.1f, thick = 0.18f, deck = z - 0.16f, gate = 0.36f, rail = floor + 1.06f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        Maker.Sides(s => m.Lump(s < 0 ? "legs_left" : "legs_right", 2, () =>
        {
            foreach (int k in (int[])[-1, 1])
            {
                float cz = k * (deck - leg / 2);
                m.Always(() => m.Box(frame, s * (x - 0.02f), m.Level < 2 ? 0.14f : 0, cz - leg / 2, s * (x - 0.02f - leg), floor - thick, cz + leg / 2, 0.04f, Faces.Top | Faces.Bottom));
                if (m.Level < 2) m.Always(() => m.Box(hull, s * x, 0, cz - leg / 2 - 0.04f, s * (x - leg - 0.08f), 0.30f, cz + leg / 2 + 0.04f, 0.04f, Faces.Bottom));
            }
        }));
        // A ring halfway up, and one slanted brace on each side below and above it.
        if (m.Level < 2) m.Lump("braces", 1, () =>
        {
            float mid = (floor - thick) * 0.5f, cx = x - 0.02f - leg / 2, cz = deck - leg / 2;
            for (int i = 0; i < 4; i++)
            {
                bool front = i % 2 == 0;
                float s = i < 2 ? 1 : -1;
                Vector3 P(float u, float y) => front ? new(u * (cx - leg * 0.45f), y, s * cz) : new(s * cx, y, u * (cz - leg * 0.45f));
                Vector3 side = front ? Vector3.UnitZ : Vector3.UnitX;
                m.Always(() => m.Beam(frame, P(-1, mid), P(1, mid), side, 0.14f, 0.10f));
                if (front && s > 0) continue; // the ladder is there
                m.Always(() => m.Beam(frame, P(-1, 0.4f), P(1, mid - 0.1f), side, 0.10f, 0.06f));
                m.Always(() => m.Beam(frame, P(1, mid + 0.1f), P(-1, floor - thick - 0.1f), side, 0.10f, 0.06f));
            }
        });
        m.Lump("platform", 2, () =>
        {
            m.Always(() => m.Box(frame, -x, floor - thick, -deck, x, floor - 0.004f, deck, 0.03f));
            if (!m.Broken) m.Always(() => m.Face(Deck, new(-x + 0.03f, floor, deck - 0.03f), new(x - 0.03f, floor, deck - 0.03f), new(x - 0.03f, floor, -deck + 0.03f), new(-x + 0.03f, floor, -deck + 0.03f)));
        });
        // Armour to stand behind, open where the ladder ends.
        m.Lump("armour", 2, () =>
        {
            const float t = 0.10f;
            m.Always(() => m.Box(hull, -x, floor + 0.05f, -deck, x, rail, -deck + t, 0.03f));
            Maker.Sides(s =>
            {
                m.Always(() => m.Box(hull, s * x, floor + 0.05f, -deck + t + 0.01f, s * (x - t), rail, deck - t - 0.01f, 0.03f));
                m.Always(() => m.Box(hull, s * x, floor + 0.05f, deck - t, s * gate, rail, deck, 0.03f));
                m.Picture(trim, s > 0 ? new(gate + 0.08f, rail - 0.24f, deck + 0.003f) : new(-x + 0.08f, rail - 0.24f, deck + 0.003f), new(x - gate - 0.16f, 0, 0), new(0, 0.12f, 0), 0, 0.6f);
                m.Picture(trim, new(s * (x + 0.0005f), rail - 0.24f, s * (deck - 0.2f)), new(0, 0, -s * (deck * 2 - 0.4f)), new(0, 0.12f, 0), 0, 1);
            });
        });
        m.Lump("ladder", 0.5f, () =>
        {
            float at = z - 0.04f, top = rail;
            Maker.Sides(s => m.Always(() => m.Box(trim, s * gate, 0, at - 0.03f, s * (gate - 0.05f), top, at + 0.04f, 0, Faces.Bottom)));
            int rungs = Math.Max(2, (int)((floor - 0.1f) / 0.32f));
            if (m.Level < 2 || m.Broken) for (int i = 0; i < rungs; i += m.Level + 1) { float y = floor * (i + 0.7f) / rungs; m.Always(() => m.Box(frame, -gate + 0.05f, y, at - 0.015f, gate - 0.05f, y + 0.03f, at + 0.015f, 0, Faces.Left | Faces.Right)); }
        });
        if (m.On("roof")) m.Lump("roof", 1, () =>
        {
            float eave = h - 0.26f;
            foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(frame, s * (x - 0.10f), rail - 0.3f, k * (deck - 0.10f), s * (x - 0.22f), eave, k * (deck - 0.22f), 0, Faces.Top | Faces.Bottom));
            m.Always(() => m.Box(hull, -x, eave, -z, x, h, z, 0.05f, Faces.None, p => p.Y > h - 0.1f ? new(p.X * 0.8f, p.Y, p.Z * 0.8f) : p));
        });
        if (m.On("roof") && !m.Broken) m.Lamp("lamp", V(-0.3f, h - 0.32f, -0.08f), V(0.3f, h - 0.262f, 0.08f), "white", m.On("lit"), 5);
        if (!m.Broken && m.Level < 2) Maker.Sides(s => m.Lamp(s < 0 ? "glow_left" : "glow_right", V(s * x * 0.62f - 0.1f, floor + 0.25f, deck), V(s * x * 0.62f + 0.1f, floor + 0.33f, deck + 0.015f), Light(m), m.On("lit"), 3));
        m.Use("climb", new(0, 0, z), -Vector3.UnitZ);
        m.Weighs(26 * m.W * h * m.D, Material.Metal, @fixed: true);
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Bump(new(s < 0 ? -x : x - leg - 0.02f, 0, k < 0 ? -deck : deck - leg), new(s < 0 ? -x + leg + 0.02f : x, floor, k < 0 ? -deck + leg : deck));
        m.Bump(new(-x, floor - thick, -deck), new(x, floor, deck));
        m.Bump(new(-x, floor, -deck), new(x, rail, -deck + 0.1f));
        Maker.Sides(s => { m.Bump(new(s < 0 ? -x : x - 0.1f, floor, -deck), new(s < 0 ? -x + 0.1f : x, rail, deck)); m.Bump(new(s < 0 ? -x : gate, floor, deck - 0.1f), new(s < 0 ? -gate : x, rail, deck)); });
        m.Bump(new(-gate, 0, z - 0.08f), new(gate, floor, z));
        if (m.On("roof")) m.Bump(new(-x, h - 0.26f, -z), new(x, h, z));
        m.Holds(new(0, floor, 0), m.W * 0.8f, m.D * 0.7f, 2);
    }, breaks: true, min: V(2.2f, 4.5f, 2.2f), max: V(5, 14, 5));
}
