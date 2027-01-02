using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What leads down into a mine: the portal at its mouth, and the ladder, lift, head frame and railing of a shaft.</summary>
internal static class SpaceShaft
{
    public static readonly PropType Ladder = Type("scifi_ladder", "Shaft ladder, sci-fi", Category.Mining, V(0.84f, 3, 0.24f), 190, "An upright ladder in sections that stand on each other. The climber is in front of it and looks at the wall behind. The head stands on the edge above: two hand rails, and one steps off between them.",
        [Setting.Choice("piece", "Piece", new("section", "Section"), new("head", "Head, for the edge above", 2))], m =>
    {
        float x = m.W / 2, h = m.H, front = m.D / 2, back = -m.D / 2, deep = MathF.Min(0.09f, m.D * 0.5f), wide = 0.05f, middle = front - deep / 2;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        if (m.Choice("piece") == "head")
        {
            Maker.Sides(s =>
            {
                float a = s * x, b = s * (x - wide);
                m.Always(() => m.Box(trim, a, 0, front - deep, b, h, front, m.Close ? 0.012f : 0, Faces.Bottom));
                m.Always(() => m.Box(trim, a, h - 0.06f, back + 0.05f, b, h, front - deep, 0, Faces.Front | Faces.Back));
                m.Always(() => m.Box(trim, a, 0, back, b, h, back + 0.05f, m.Close ? 0.012f : 0, Faces.Bottom));
                if (m.Level < 2) m.Always(() => m.Box(hull, a, h * 0.48f, back + 0.05f, b, h * 0.48f + 0.04f, front - deep, 0, Faces.Front | Faces.Back));
                m.Bump(new(MathF.Min(a, b), 0, back), new(MathF.Max(a, b), h, front));
            });
            m.Use("join", new(0, 0, middle), -Vector3.UnitY);
            m.Weighs(22, Material.Metal, @fixed: true);
            return;
        }
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(hull, s * x, 0, front - deep, s * (x - wide), h, front));
            // Arms that hold it off the wall.
            int arms = Math.Max(1, (int)MathF.Round(h / 1.5f));
            if (m.Level < 2) for (int i = 0; i < arms; i++) { float y = h * (i + 0.5f) / arms; m.Always(() => m.Box(frame, s * (x - 0.005f), y - 0.025f, back, s * (x - wide + 0.005f), y + 0.025f, front - deep, 0, Faces.Front)); }
        });
        // 0.3 m from one to the next, also over the joint between two sections.
        int rungs = Math.Max(1, (int)MathF.Round(h / 0.3f));
        for (int i = 0; i < rungs; i++) { if (m.Level == 2 && i % 2 == 1) continue; float y = h * (i + 0.5f) / rungs; m.Always(() => m.Box(frame.Shade(1.5f), -x + wide, y - 0.018f, middle - 0.018f, x - wide, y + 0.018f, middle + 0.018f, 0, Faces.Left | Faces.Right)); }
        m.Use("climb", new(0, 0, front + 0.5f), -Vector3.UnitZ);
        Maker.Sides(s => m.Use("join", new(0, s < 0 ? 0 : h, middle), Vector3.UnitY * s));
        m.Weighs(16 * h, Material.Metal, @fixed: true);
        m.Bump(new(-x, 0, front - deep), new(x, h, front));
    }, min: V(0.5f, 0.6f, 0.12f), max: V(1.2f, 6, 1.2f), aliases: ["shaft_ladder"], @for: ("ladder", "scifi"));

    /// <summary>One side of a cage along X, at +Z: plates below, a hand rail, and bars up to the roof.</summary>
    private static void Side(Maker m, float a, float b, float z, float low, float high)
    {
        float rail = low + 1.0f;
        m.Always(() => m.Box(Hull(m), a, low, z - 0.055f, b, rail, z - 0.02f, 0, Faces.Left | Faces.Right | Faces.Bottom));
        if (m.Level < 2) m.Always(() => m.Box(Trim(m), a, rail, z - 0.075f, b, rail + 0.06f, z, 0, Faces.Left | Faces.Right));
        if (m.Level < 2)
        {
            int n = Math.Max(1, (int)MathF.Round((b - a) / (m.Close ? 0.3f : 0.6f)));
            for (int i = 1; i < n; i++) { float x = Geo.Lerp(a, b, i / (float)n); m.Always(() => m.Box(Frame(m), x - 0.016f, rail + 0.06f, z - 0.054f, x + 0.016f, high, z - 0.022f, 0, Faces.Top | Faces.Bottom)); }
        }
        m.Bump(new(a, low, z - 0.075f), new(b, high, z));
    }

    public static readonly PropType Lift = Type("mine_lift", "Mine lift", Category.Mining, V(2.55f, 2.7f, 2.55f), 720, "The cage that hangs in a shaft. The whole prop goes up and down. One gets on at the front, or also at the back, through a gate that slides to the left.",
        [Setting.Choice("gates", "Gates", new("one", "At the front"), new("two", "Front and back", 2)), Open, Lit], m =>
    {
        const float floor = 0.08f, post = 0.10f;
        float x = m.W / 2, z = m.D / 2, h = m.H, roof = h - 0.24f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        bool two = m.Choice("gates") == "two";
        m.Always(() => m.Box(frame, -x, 0, -z, x, floor - 0.012f, z));
        m.Always(() => m.Box(Deck, -x + 0.03f, floor - 0.012f, -z + 0.03f, x - 0.03f, floor, z - 0.03f, 0, Faces.Bottom));
        m.Bump(new(-x, 0, -z), new(x, floor, z));
        Maker.Sides(s => Maker.Sides(d => m.Always(() => m.Box(frame, s * (x - 0.004f), floor - 0.012f, d * (z - 0.004f), s * (x - post), roof, d * (z - post), 0, Faces.Top | Faces.Bottom))));
        // The roof, and on it the beam from which everything hangs.
        m.Always(() => m.Box(hull, -x, roof, -z, x, roof + 0.10f, z, m.Level < 2 ? 0.02f : 0));
        m.Always(() => m.Box(frame, -x * 0.96f, roof + 0.10f, -0.09f, x * 0.96f, h - 0.05f, 0.09f, 0, Faces.Bottom));
        if (m.Level < 2) m.Always(() => m.Box(trim, -0.14f, roof + 0.10f, -0.13f, 0.14f, h, 0.13f, m.Close ? 0.015f : 0, Faces.Bottom));
        if (m.Close) m.Always(() => m.Box(Warning(m), x * 0.35f, roof + 0.09f, z * 0.3f, x * 0.8f, roof + 0.13f, z * 0.8f, 0, Faces.Bottom));
        m.Bump(new(-x, roof, -z), new(x, roof + 0.10f, z));
        m.Anchor(new(0, h, 0), Vector3.UnitY);
        // Two closed sides, and a back.
        foreach (int s in (int[])[-1, 1]) m.At(Matrix4x4.CreateRotationY(s * MathF.PI / 2), () => Side(m, -z + post, z - post, x - 0.006f, floor, roof));
        if (!two) m.At(Matrix4x4.CreateRotationY(MathF.PI), () => Side(m, -x + post, x - post, z - 0.006f, floor, roof));
        void Gate(string name, float turn) => m.At(Matrix4x4.CreateRotationY(turn), () =>
        {
            // The left half stands, and the right half slides in front of it, inside the cage.
            float a = -x + post, b = x - post, half = (a + b) / 2, behind = z - 0.085f, top = roof - 0.10f;
            Side(m, a, half, z - 0.006f, floor, roof);
            if (m.Level < 2) m.Always(() => m.Box(frame, half - 0.05f, floor, z - 0.085f, half, roof, z - 0.008f, 0, Faces.Top | Faces.Bottom));
            if (m.Level < 2) m.Always(() => m.Box(frame, a, roof - 0.07f, behind - 0.05f, b, roof, behind, 0, Faces.Top | Faces.Left | Faces.Right));
            m.Sliding(name, new((half + b) / 2, floor, behind), -Vector3.UnitX, half - a - 0.06f, m.Number("open"), () =>
            {
                float l = half + 0.012f, r = b - 0.012f, low = floor + 0.02f, y = low + 0.62f;
                foreach (float at in (float[])[l, r - 0.05f]) m.Always(() => m.Box(trim, at, low, behind - 0.045f, at + 0.05f, top, behind - 0.005f));
                m.Always(() => m.Box(trim, l + 0.05f, top - 0.05f, behind - 0.045f, r - 0.05f, top, behind - 0.005f, 0, Faces.Left | Faces.Right));
                m.Always(() => m.Box(Warning(m), l + 0.05f, low, behind - 0.04f, r - 0.05f, y, behind - 0.01f, 0, Faces.Left | Faces.Right));
                int n = m.Level switch { 0 => 4, 1 => 2, _ => 0 };
                for (int i = 1; i <= n; i++) { float up = Geo.Lerp(y, top - 0.05f, i / (n + 1f)); m.Always(() => m.Box(frame, l + 0.05f, up - 0.016f, behind - 0.04f, r - 0.05f, up + 0.016f, behind - 0.01f, 0, Faces.Left | Faces.Right)); }
                m.Bump(new(l, low, behind - 0.045f), new(r, top, behind - 0.005f), moves: true);
            });
            m.Use("open", new((half + b) / 2, floor, z), Vector3.UnitZ);
        });
        Gate("gate_front", 0);
        if (two) Gate("gate_back", MathF.PI);
        // The controls are on the right side, next to the front gate.
        float cz = z - MathF.Min(0.55f, z * 0.45f), cx = x - 0.08f;
        if (m.Level < 2) m.Always(() => m.Box(hull, cx - 0.12f, floor + 0.95f, cz - 0.17f, cx, floor + 1.45f, cz + 0.17f, m.Level < 2 ? 0.015f : 0, Faces.Right));
        if (m.Level < 2)
        {
            m.Lamp("button", new(cx - 0.145f, floor + 1.05f, cz - 0.05f), new(cx - 0.115f, floor + 1.15f, cz + 0.05f), "green", m.On("lit"), 0.5f);
            m.Always(() => m.Box(trim, cx - 0.135f, floor + 1.24f, cz - 0.10f, cx - 0.115f, floor + 1.36f, cz + 0.10f, 0, Faces.Right));
        }
        m.Use("work", new(cx - 0.55f, floor, cz), Vector3.UnitX);
        Downlight(m, "lamp", new(-x * 0.45f, roof - 0.06f, -0.12f), new(x * 0.45f, roof, 0.12f), "white", m.On("lit"), 5);
        m.Weighs(1100 * m.W * m.D / 6.5f, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    }, min: V(1.6f, 2.3f, 1.6f), max: V(5, 3.6f, 5), aliases: ["lift_cage"]);

    public static readonly PropType HeadFrame = Type("mine_headframe", "Head frame over a shaft", Category.Mining, V(5.2f, 6.5f, 6.6f), 700, "Four legs over a hole that the mine has to have, a wheel for the cable, and a winch at the back. The cable comes down in the middle of the hole, which may be 1.2 m narrower and 2.4 m less deep than the frame.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, t = Math.Clamp(m.W * 0.045f, 0.16f, 0.32f), deck = h * 0.80f, tx = MathF.Max(x * 0.50f, 0.8f), tz = MathF.Max(z * 0.50f, 0.8f);
        Finish hull = Hull(m), frame = Frame(m).Shade(1.25f), trim = Trim(m);
        float fx = x - t * 1.1f, fz = z - t * 1.1f;
        Vector3 Leg(int s, int d, float up) => new(s * Geo.Lerp(fx, tx, up), Geo.Lerp(0.05f + t * 0.3f, deck, up), d * Geo.Lerp(fz, tz, up));
        foreach (int s in (int[])[-1, 1]) foreach (int d in (int[])[-1, 1])
        {
            m.Always(() => m.Beam(frame, Leg(s, d, 0), Leg(s, d, 1), Vector3.UnitZ, t, t, 0, Edges.None, Faces.Left | Faces.Right));
            m.Always(() => m.Box(hull.Shade(0.8f), s * x, 0, d * z, s * (x - t * 2.2f), t * 0.9f, d * (z - t * 2.2f), 0, Faces.Bottom));
            if (m.Level < 2) m.Always(() => m.Beam(Warning(m), Leg(s, d, 0.16f), Leg(s, d, 0.16f + 0.7f / deck), Vector3.UnitZ, t + 0.02f, t + 0.02f));
            // What slants gets several boxes.
            for (int i = 0; i < 4; i++) { Vector3 a = Leg(s, d, i / 4f), b = Leg(s, d, (i + 1) / 4f), e = new(t / 2, 0, t / 2); m.Bump(Vector3.Min(a, b) - e, Vector3.Max(a, b) + e); }
        }
        // Braces on both sides, above the heads of people. The front is free, and the back too, up to the winch.
        if (m.Level < 2) Maker.Sides(s => Maker.Sides(d => m.Always(() => m.Beam(frame.Shade(0.8f), Leg(s, d, MathF.Max(0.48f, 2.4f / deck)), Leg(s, -d, 0.97f), Vector3.UnitX, t * 0.5f, t * 0.4f))));
        float ox = tx + t * 0.6f, oz = tz + t * 0.6f, thick = t * 1.1f, r = MathF.Min((h - deck - 0.10f) / 2, 0.9f), cy = h - r - 0.02f;
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(hull, -ox, deck - thick, s * oz, ox, deck, s * (oz - t), m.Close ? 0.015f : 0));
            m.Always(() => m.Box(hull, s * ox, deck - thick + 0.004f, -oz + t, s * (ox - t), deck - 0.004f, oz - t, 0, Faces.Front | Faces.Back));
            // Two beams carry the bearings of the wheel.
            m.Always(() => m.Box(frame, s * 0.14f, deck - thick * 0.8f, -oz + t, s * 0.26f, deck - 0.01f, oz - t, 0, Faces.Front | Faces.Back));
            if (m.Level < 2) m.Always(() => m.Box(trim, s * 0.14f, deck - 0.01f, -r - r * 0.55f, s * 0.22f, cy + 0.10f, -r + r * 0.55f, 0, Faces.Bottom, p => p.Y > cy ? p with { Z = -r + (p.Z + r) * 0.35f } : p));
        });
        m.Bump(new(-ox, deck - thick, -oz), new(ox, deck, -oz + t)); m.Bump(new(-ox, deck - thick, oz - t), new(ox, deck, oz));
        m.Bump(new(-ox, deck - thick, -oz + t), new(-ox + t, deck, oz - t)); m.Bump(new(ox - t, deck - thick, -oz + t), new(ox, deck, oz - t));
        m.Bump(new(-0.26f, deck - thick, -r * 2), new(0.26f, h, 0));
        void Wheel(Finish side, float at, float y, float radius, float half, int sides) => m.Always(() => m.Lying(true, 0, y, at, () => m.Lathe(side, [(radius, -half), (radius * 0.90f, -half * 0.3f), (radius * 0.90f, half * 0.3f), (radius, half)], sides, crease: 30, top: true, bottom: true)));
        m.Hinged("wheel", new(0, cy, -r), Vector3.UnitX, 360, 0, () =>
        {
            Wheel(frame.Shade(1.1f), -r, cy, r, 0.07f, m.Level switch { 0 => 16, 1 => 12, _ => 8 });
            if (m.Level < 2) for (int i = 0; i < 3; i++) { float a = MathF.PI * i / 3; Vector3 way = new(0, MathF.Cos(a) * r * 0.86f, MathF.Sin(a) * r * 0.86f), c = new(0, cy, -r); m.Always(() => m.Beam(hull, c - way, c + way, Vector3.UnitX, 0.10f, 0.17f)); }
        });
        // The winch.
        float w = MathF.Min(x * 0.42f, 1.1f), wz = -z + 0.62f, dr = 0.30f, dy = 0.62f;
        m.Always(() => m.Box(frame, -w - 0.45f, 0, wz - 0.5f, w, 0.22f, wz + 0.5f, 0, Faces.Bottom));
        if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(hull, s * w, 0.22f, wz - 0.34f, s * (w - 0.12f), dy + 0.20f, wz + 0.34f, m.Close ? 0.02f : 0, Faces.Bottom)));
        m.Always(() => m.Box(hull, -w - 0.42f, 0.22f, wz - 0.42f, -w + 0.02f, dy + 0.42f, wz + 0.42f, m.Level < 2 ? 0.03f : 0, Faces.Bottom));
        if (m.Close) m.Always(() => m.Box(Warning(m), -w - 0.36f, 0.34f, wz + 0.41f, -w - 0.06f, dy + 0.2f, wz + 0.435f, 0, Faces.Back));
        m.Hinged("drum", new(0, dy, wz), Vector3.UnitX, 360, 0, () => m.Always(() => m.Lying(true, 0, dy, wz, () => m.Lathe(Maker.Rust, [(dr, -w + 0.13f), (dr, -w + 0.18f), (dr * 0.72f, -w + 0.18f), (dr * 0.72f, w - 0.18f), (dr, w - 0.18f), (dr, w - 0.13f)], m.Level == 0 ? 12 : 8, crease: 30, top: true, bottom: true))));
        m.Bump(new(-w - 0.45f, 0, wz - 0.5f), new(w, dy + 0.42f, wz + 0.5f));
        // From the drum over the wheel and down. Where it ends, a game goes on.
        if (m.Level < 2) m.Always(() => m.Rod(Maker.Rubber, 0.022f, new(0, dy + 0.1f, wz + dr * 0.66f), new(0, cy + r * 0.25f, -r * 1.90f)));
        if (m.Level < 2) m.Always(() => m.Rod(Maker.Rubber, 0.022f, new(0, cy, -0.05f * r), new(0, deck - thick - 0.15f, -0.05f * r)));
        m.Anchor(new(0, deck - thick - 0.15f, -0.05f * r), -Vector3.UnitY);
        Downlight(m, "lamp", new(-ox * 0.5f, deck - thick - 0.08f, oz - t), new(ox * 0.5f, deck - thick, oz), "white", m.On("lit"), 9);
        m.Weighs(900 * m.W * m.H / 33, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    }, min: V(3.4f, 4.6f, 4.4f), max: V(9, 14, 11), aliases: ["head_frame"]);

    public static readonly PropType Railing = Type("scifi_railing", "Railing, sci-fi", Category.Mining, V(2, 1.1f, 0.14f), 190, "Goes on to the left and right: half a post at each end. With a gate, a part in the middle swings to the front.",
        [Setting.Choice("piece", "Piece", new("straight", "Straight"), new("gate", "With a gate", 2)), Open], m =>
    {
        float x = m.W / 2, h = m.H, z = MathF.Min(m.D / 2, 0.07f), p = 0.045f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        bool gate = m.Choice("piece") == "gate";
        void Part(float a, float b)
        {
            m.Always(() => m.Box(trim, a, h - 0.07f, -0.035f, b, h, 0.035f, 0, Faces.Left | Faces.Right));
            m.Always(() => m.Box(frame, a, h * 0.52f, -0.02f, b, h * 0.52f + 0.04f, 0.02f, 0, Faces.Left | Faces.Right));
            m.Always(() => m.Box(Warning(m), a, 0.03f, -0.015f, b, 0.21f, 0.015f, 0, Faces.Left | Faces.Right));
        }
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(hull, s * x, 0, -0.045f, s * (x - p), h - 0.012f, 0.045f, 0, (s > 0 ? Faces.Right : Faces.Left) | Faces.Bottom));
            if (m.Level < 2) m.Always(() => m.Box(frame, s * x, 0, -z, s * (x - p * 1.9f), 0.025f, z, 0, (s > 0 ? Faces.Right : Faces.Left) | Faces.Bottom));
        });
        JoinsAtBothEnds(m);
        if (!gate) { Part(-x + p, x - p); m.Bump(new(-x, 0, -0.045f), new(x, h, 0.045f)); }
        else
        {
            float g = MathF.Min(0.5f, x - p - 0.10f);
            Maker.Sides(s =>
            {
                m.Always(() => m.Box(hull, s * g, 0, -0.045f, s * (g + 0.08f), h - 0.012f, 0.045f, 0, Faces.Bottom));
                if (x - p - g - 0.08f > 0.05f) Part(MathF.Min(s * (g + 0.08f), s * (x - p)), MathF.Max(s * (g + 0.08f), s * (x - p)));
                m.Bump(new(s < 0 ? -x : g, 0, -0.045f), new(s < 0 ? -g : x, h, 0.045f));
            });
            m.Hinged("gate", new(-g, 0, 0), -Vector3.UnitY, 100, m.Number("open"), () => { Part(-g + 0.012f, g - 0.012f); m.Bump(new(-g + 0.012f, 0.03f, -0.035f), new(g - 0.012f, h, 0.035f), moves: true); });
            m.Use("open", new(0, h * 0.9f, 0.05f), Vector3.UnitZ);
        }
        m.Weighs(20 * m.W, Material.Metal, @fixed: true);
    }, joins: true, min: V(0.6f, 0.8f, 0.1f), max: V(4, 1.4f, 0.4f), @for: ("railing", "scifi"));

    public static readonly PropType Portal = Type("mine_portal", "Mine portal", Category.Mining, V(6, 5, 1.4f), 400, "A heavy frame around the mouth of a mine, with a plate for its name and lamps. One walks through along Z, and the front looks outside.", [Lit, Sign], m =>
    {
        float x = m.W / 2, h = m.H, z = m.D / 2, leg = Math.Clamp(m.W * 0.085f, 0.28f, 0.7f), head = Math.Clamp(h * 0.17f, 0.45f, 1.1f), under = h - head, inner = x - leg, body = z - 0.10f;
        Finish hull = Hull(m), frame = Frame(m).Shade(1.15f), trim = Trim(m);
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(frame, s * (x - 0.05f), 0, -z, s * inner, under, body, 0, Faces.Bottom | Faces.Top));
            // Plates on the front of each leg, the lowest one striped.
            float foot = 0.34f, band = MathF.Min(1.5f, under * 0.38f);
            m.Always(() => m.Box(frame.Shade(0.8f), s * x, 0, -z + 0.03f, s * (inner - 0.06f), foot, z, m.Level < 2 ? 0.03f : 0, Faces.Bottom));
            m.Always(() => m.Box(Warning(m), s * (x - 0.02f), foot + 0.03f, body - 0.3f, s * (inner + 0.03f), band, body + 0.05f, m.Close ? 0.02f : 0));
            m.Always(() => m.Box(hull, s * (x - 0.02f), band + 0.04f, body - 0.3f, s * (inner + 0.03f), under - 0.04f, body + 0.07f, m.Close ? 0.025f : 0));
            // Knees.
            float knee = MathF.Min(under * 0.22f, inner * 0.4f);
            if (m.Level < 2) m.Always(() => m.Box(hull.Shade(0.9f), s * inner, under - knee, -z + 0.12f, s * (inner - knee), under, body - 0.12f, 0, Faces.Top, p => s * p.X < inner - knee / 2 && p.Y < under - knee / 2 ? p with { X = s * (inner - 0.02f) } : p));
            m.Bump(new(s < 0 ? -x : inner, 0, -z), new(s < 0 ? -inner : x, h, body + 0.05f));
        });
        // The beam over it, with a hood that keeps the rain off the sign.
        m.Always(() => m.Box(frame, -x + 0.02f, under, -z, x - 0.02f, h - 0.10f, body, m.Level < 2 ? 0.02f : 0));
        m.Always(() => m.Box(hull, -x, h - 0.12f, -z, x, h, z, m.Level < 2 ? 0.025f : 0));
        m.Bump(new(-inner, under, -z), new(inner, h, z));
        float wide = m.W * 0.27f, low = under + head * 0.14f, high = h - 0.12f - head * 0.08f;
        m.Always(() => m.Box(hull, -wide, low, body - 0.01f, wide, high, body + 0.04f, 0, Faces.Back));
        if (m.On("label")) m.Blank("label", new(0, high - low - 0.06f, 0), new(-wide + 0.03f, low + 0.03f, body + 0.044f), new(wide - 0.03f, low + 0.03f, body + 0.044f));
        if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(trim, s * (wide + 0.10f), low, body - 0.01f, s * (wide + 0.24f), high, body + 0.03f, 0, Faces.Back)));
        Maker.Sides(s => m.Lamp(s < 0 ? "beacon_left" : "beacon_right", new(s * (x - leg / 2) - 0.09f, low, body - 0.01f), new(s * (x - leg / 2) + 0.09f, high, body + 0.07f), Light(m), m.On("lit"), 4));
        Maker.Sides(s => Downlight(m, s < 0 ? "lamp_left" : "lamp_right", new(s * inner * 0.42f - 0.35f, under - 0.09f, -0.12f), new(s * inner * 0.42f + 0.35f, under, 0.12f), "white", m.On("lit"), 7));
        m.Weighs(900 * (m.W + h * 2) / 16, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    }, min: V(2.6f, 2.8f, 0.8f), max: V(10, 8, 3));
}
