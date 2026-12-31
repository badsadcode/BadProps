using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What an outpost hides behind.</summary>
internal static class OutpostWalls
{
    private const float Post = 0.34f, Foot = 0.28f, Cap = 0.20f, Gap = 0.02f;

    public static readonly PropType Wall = Type("scifi_wall", "Outpost wall", Category.Military, V(4.9f, 2.6f, 0.7f), 930, "Plates between two posts, the same from both sides. It joins on the left and right, and one can stand on top.",
        [Setting.Choice("piece", "Piece", new("solid", "Solid"), new("gate", "Gate", 2), new("breach", "Shot to pieces, with a gap", 2)), Open, Lit, Sign], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        string piece = m.Choice("piece");
        Maker.Sides(s => m.Lump(s < 0 ? "post_left" : "post_right", 2, () => m.Always(() => m.Box(frame, s * x, 0, -z, s * (x - Post), h, z, 0.05f, Faces.Bottom))));
        if (!m.Broken) m.Lamp("glow", V(-x + Post * 0.35f, h * 0.62f, z), V(-x + Post * 0.65f, h * 0.82f, z + 0.008f), Light(m), m.On("lit"), 3);
        float a = -x + Post, b = x - Post;
        if (piece == "gate") Gate(); else if (piece == "breach") Breach(); else Solid();
        JoinsAtBothEnds(m);
        m.Weighs(620 * m.W * h * m.D * (piece == "solid" ? 1 : 0.7f), Material.Metal, @fixed: true);
        if (m.On("label") && piece == "solid") { float w = MathF.Min(0.9f, (b - a) * 0.3f), y = Foot + (h - Foot - Cap) * 0.22f; m.Blank("label", new(0, w * 0.5f, 0), new(-w / 2, y, z * 0.78f + 0.004f), new(w / 2, y, z * 0.78f + 0.004f)); }

        void Solid()
        {
            int n = m.Level == 2 ? 1 : Math.Clamp((int)MathF.Round((b - a) / 1.4f), 1, 4);
            m.Lump("base", 3, () => { Base(a, b); Core(a, b, h - Cap); });
            m.Lump("cap", 1, () => Top(a, b));
            for (int i = 0; i < n; i++) { float l = Geo.Lerp(a, b, i / (float)n), r = Geo.Lerp(a, b, (i + 1f) / n); m.Lump("plates_" + (i + 1), 2, () => Plates(l, r)); }
            m.Holds(new(0, h, 0), m.W * 0.9f, z * 1.3f, 2);
            m.Bump(new(-x, 0, -z), new(x, h, z));
        }

        void Gate()
        {
            // Both halves slide into the hollow walls beside them.
            float half = (b - a) * 0.27f, head = h >= 2.35f ? h - 0.34f : h;
            Maker.Sides(s => m.Lump(s < 0 ? "side_left" : "side_right", 2, () =>
            {
                float l = s < 0 ? a : half, r = s < 0 ? -half : b;
                Base(l, r);
                Maker.Sides(k => m.Always(() => m.Box(hull, l + (s > 0 ? 0 : Gap), Foot + Gap, k * z * 0.35f, r - (s > 0 ? Gap : 0), h - Cap - Gap, k * z * 0.78f, 0.05f)));
                Top(l, r);
                m.Box(frame.Shade(0.8f), s * (half + 0.10f), Foot, -z * 0.35f, s * (half + 0.16f), h - Cap, z * 0.35f);
            }));
            if (head < h) m.Lump("lintel", 1, () => { m.Always(() => m.Box(frame, -half, head, -z * 0.7f, half, h, z * 0.7f, 0.04f)); Maker.Sides(k => m.Picture(Warning(m), new(-k * half * 0.9f, head + 0.08f, k * (z * 0.7f + 0.003f)), new(k * half * 1.8f, 0, 0), new(0, h - head - 0.16f, 0), 0, half * 1.1f)); });
            Maker.Sides(s => m.Lump(s < 0 ? "door_left" : "door_right", 1, () => m.Sliding(s < 0 ? "door_left" : "door_right", new(s * half / 2, head / 2, 0), Vector3.UnitX * s, half * 0.92f, m.Number("open"), () =>
            {
                m.Always(() => m.Box(hull.Shade(0.86f), s * 0.006f, 0.03f, -z * 0.28f, s * (half + 0.08f), head - 0.02f, z * 0.28f, 0.04f));
                if (m.Level < 2) Maker.Sides(k => m.Always(() => m.Box(trim, s * 0.05f, head * 0.44f, k * z * 0.27f, s * half * 0.62f, head * 0.54f, k * z * 0.33f, 0, k > 0 ? Faces.Back : Faces.Front)));
                m.Bump(new(s < 0 ? -half : 0, 0, -z * 0.28f), new(s < 0 ? 0 : half, head, z * 0.28f), moves: true);
            })));
            m.Use("open", new(0, MathF.Min(1.1f, head * 0.5f), z), Vector3.UnitZ);
            Maker.Sides(s => m.Bump(new(s < 0 ? -x : half, 0, -z), new(s < 0 ? -half : x, h, z)));
            if (head < h) m.Bump(new(-half, head, -z), new(half, h, z));
        }

        void Breach()
        {
            // Whole at both ends, and lower and lower towards the middle.
            var random = m.Random("breach");
            float side = (b - a) * 0.30f;
            float[] torn = [random.Between(0.2f, 0.42f) * side, random.Between(0.2f, 0.42f) * side];
            var steel = frame.Shade(0.6f);
            m.Lump("base", 3, () => Base(a, b));
            Maker.Sides(s => m.Lump(s < 0 ? "rest_left" : "rest_right", 2, () =>
            {
                float l = s < 0 ? a : b - side, r = s < 0 ? a + side : b, cut = torn[s < 0 ? 0 : 1];
                Vector3 Torn(Vector3 p) => MathF.Abs(p.X - (s < 0 ? r : l)) < 0.12f && p.Y > h * 0.5f ? p with { X = p.X + s * cut } : p;
                m.Always(() => m.Box(steel, l, Foot, -z * 0.35f, r, h - Cap, z * 0.35f, 0, Faces.Bottom, Torn));
                Maker.Sides(k => m.Always(() => m.Box(hull, l + Gap, Foot + Gap, k * z * 0.35f, r - Gap, h - Cap - Gap, k * z * 0.78f, 0.05f, Faces.None, Torn)));
                m.Always(() => m.Box(frame, s < 0 ? a : b, h - Cap, -z * 0.7f, s < 0 ? r - cut * 1.2f : l + cut * 1.2f, h, z * 0.7f, 0.04f));
            }));
            // What is left of the plates in between: torn stubs, in two rows like the plates were.
            float from = a + side, step = (b - a - side * 2) / 4;
            m.Lump("stubs", 1, () => Maker.Sides(k => { if (m.Level < 2 || k > 0) for (int i = 0; i < 4; i++)
            {
                float l = from + i * step, middle = MathF.Abs(i - 1.5f) / 1.5f, up = (h - Foot) * (0.05f + 0.22f * middle), left = random.Between(0.02f, 0.26f), right = random.Between(0.02f, 0.26f), lean = random.Between(0, 0.16f) * z;
                m.Always(() => m.Box((i + k) % 4 == 0 ? steel : hull.Shade(0.8f), l, Foot - 0.02f, k * z * 0.42f, l + step * 0.98f, Foot + up, k * z * 0.74f, 0, Faces.Bottom, p => p.Y > Foot ? new(p.X, p.Y + (p.X < l + step / 2 ? left : right), p.Z + k * lean) : p));
            } }));
            // Bent bars stick out of both edges.
            if (m.Close && !m.Broken) for (int i = 0; i < 6; i++)
            {
                int s = i % 2 * 2 - 1;
                float up = 0.25f + 0.11f * i, y = Geo.Lerp(Foot, h - Cap, up), edge = (b - a) / 2 - side + torn[s < 0 ? 0 : 1] * up, way = random.Between(0.16f, 0.36f), drop = random.Between(0.02f, 0.16f);
                m.Always(() => m.Tube(steel, [new(s * (edge + 0.06f), y, 0), new(s * (edge - way * 0.5f), y + 0.01f, way * 0.15f * s), new(s * (edge - way), y - drop, way * 0.3f * s)], 0.016f, 3));
            }
            Maker.Sides(s => m.Bump(new(s < 0 ? -x : b - side, 0, -z), new(s < 0 ? a + side : x, h, z)));
            m.Bump(new(-x, 0, -z), new(x, Foot + 0.12f, z));
        }

        void Base(float l, float r) => m.Always(() => m.Box(frame, l, 0, -z * 0.94f, r, Foot, z * 0.94f, 0.05f, Faces.Bottom | Faces.Left | Faces.Right));
        void Core(float l, float r, float top) => m.Box(frame.Shade(0.55f), l, Foot, -z * 0.35f, r, top, z * 0.35f, 0, Faces.All & ~(Faces.Front | Faces.Back));
        void Top(float l, float r)
        {
            m.Always(() => m.Box(frame, l, h - Cap, -z * 0.7f, r, h, z * 0.7f, 0.04f));
            Maker.Sides(k => Stripe(l + (r - l) * 0.06f, r - (r - l) * 0.06f, h - Cap * 0.68f, h - Cap * 0.32f, k, z * 0.7f));
        }
        void Stripe(float l, float r, float low, float high, int k, float at) => m.Picture(trim, new(k > 0 ? l : r, low, k * (at + 0.003f)), new(k > 0 ? r - l : l - r, 0, 0), new(0, high - low, 0), 0, (r - l) / 1.6f);
        void Plates(float l, float r)
        {
            // A high wall has a second row, set back a little.
            float low = Foot + Gap, high = h - Cap - Gap, split = high - low > 1.7f ? low + (high - low) * 0.62f : high;
            Maker.Sides(k =>
            {
                m.Always(() => m.Box(hull, l + Gap, low, k * z * 0.35f, r - Gap, split, k * z * 0.78f, 0.06f));
                if (split < high) m.Always(() => m.Box(hull.Shade(0.94f), l + Gap, split + Gap, k * z * 0.35f, r - Gap, high, k * z * 0.66f, 0.05f));
            });
        }
    }, breaks: true, joins: true, min: V(2, 1.2f, 0.4f), max: V(6, 4, 1));

    public static readonly PropType Corner = Type("scifi_wall_corner", "Outpost wall corner", Category.Military, V(0.7f, 2.6f, 0.7f), 300, "A square post as thick as the wall. A corner joins on the right and at the front, an end on the left only, one between two walls on the left and right, a crossing on all sides.",
        [Setting.Choice("piece", "Piece", new("corner", "Corner"), new("end", "End", 2), new("between", "Between two walls", 2), new("crossing", "Crossing", 2)), Lit], m =>
    {
        float r = MathF.Min(m.W, m.D) / 2, h = m.H;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        int[] joins = m.Choice("piece") switch { "corner" => [0, 3], "end" => [2], "between" => [0, 2], _ => [0, 1, 2, 3] };
        m.Lump("base", 2, () => m.Always(() => m.Box(frame, -r, 0, -r, r, Foot, r, 0.05f, Faces.Bottom)));
        m.Lump("post", 3, () => m.Always(() => m.Box(frame.Shade(0.8f), -r * 0.86f, Foot, -r * 0.86f, r * 0.86f, h - Cap, r * 0.86f, 0, Faces.Top | Faces.Bottom)));
        m.Lump("cap", 1, () => { m.Always(() => m.Box(frame, -r, h - Cap, -r, r, h, r, 0.05f)); });
        // Sides 0 to 3 look to +X, -Z, -X and +Z.
        for (int i = 0; i < 4; i++)
        {
            float turn = MathF.PI / 2 * i;
            Vector3 way = new(MathF.Cos(turn), 0, -MathF.Sin(turn));
            if (joins.Contains(i)) { m.Use("join", way * r, way); continue; }
            m.Lump("plate_" + (i + 1), 1, () => m.At(Matrix4x4.CreateRotationY(turn + MathF.PI / 2), () =>
            {
                m.Always(() => m.Box(hull, -r * 0.8f, Foot + Gap, r * 0.86f, r * 0.8f, h - Cap - Gap, r, 0.04f));
                m.Picture(trim, new(-r * 0.7f, h - Cap * 0.68f, r + 0.003f), new(r * 1.4f, 0, 0), new(0, Cap * 0.36f, 0), 0, r * 0.9f);
            }));
        }
        if (!m.Broken) m.Lamp("glow", V(-r * 0.4f, h - 0.002f, -r * 0.4f), V(r * 0.4f, h, r * 0.4f), Light(m), false, 0);
        m.Weighs(700 * r * r * 4 * h, Material.Metal, @fixed: true);
        m.Bump(new(-r, 0, -r), new(r, h, r));
    }, breaks: true, joins: true, min: V(0.4f, 1.2f, 0.4f), max: V(1, 4, 1), @for: ("scifi_wall", "corner"));

    public static readonly PropType Barrier = Type("scifi_barrier", "Outpost barrier", Category.Military, V(3.2f, 1.05f, 0.6f), 420, "Cover to crouch behind. The solid one is flat on top. The folding one is a shield with two struts, and a trooper can carry it.",
        [Setting.Choice("kind", "Kind", new("solid", "Solid"), new("folding", "Folding", 2)), Lit, Sign], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        if (m.Choice("kind") == "solid") Solid(); else Folding();
        if (m.On("label")) { float w = MathF.Min(0.5f, x * 0.4f), y = h * 0.30f, at = m.Choice("kind") == "solid" && m.W > 2.6f ? -x * 0.42f : 0; m.Blank("label", new(0, w * 0.5f, 0), new(at - w / 2, y, z * 0.92f + 0.006f), new(at + w / 2, y, z * 0.92f + 0.006f)); }
        Maker.Sides(s => m.Use("join", new(s * x, 0, 0), Vector3.UnitX * s));

        void Solid()
        {
            float end = MathF.Min(0.30f, x * 0.2f), foot = h * 0.17f, top = h * 0.80f, deep = z * 0.72f;
            Maker.Sides(s => m.Lump(s < 0 ? "end_left" : "end_right", 1, () => m.Always(() => m.Box(frame, s * x, 0, -z, s * (x - end), h, z, 0.06f, Faces.Bottom, p => p.Y > h * 0.5f ? p with { Z = p.Z * deep / z } : p))));
            m.Lump("base", 2, () => m.Always(() => m.Box(frame.Shade(0.8f), -x + end, 0, -z * 0.8f, x - end, h * 0.9f, z * 0.8f, 0, Faces.Bottom | Faces.Left | Faces.Right, p => p.Y > h * 0.5f ? p with { Z = p.Z * 0.8f } : p)));
            int n = Math.Clamp((int)MathF.Round((m.W - end * 2) / 1.3f), 1, 3);
            for (int i = 0; i < n; i++)
            {
                float l = Geo.Lerp(-x + end, x - end, i / (float)n) + 0.012f, r = Geo.Lerp(-x + end, x - end, (i + 1f) / n) - 0.012f;
                // One closed plate goes around the whole barrier, thicker at the bottom.
                m.Lump("plate_" + (i + 1), 2, () => m.Always(() => m.Box(hull, l, foot, -z * 0.92f, r, top, z * 0.92f, 0.05f, Faces.Bottom, p => p.Y > h * 0.5f ? p with { Z = p.Z * 0.92f } : p)));
            }
            m.Lump("rail", 1, () => m.Always(() => m.Box(frame, -x + end, top + 0.03f, -deep, x - end, h, deep, 0.04f)));
            Maker.Sides(k => m.Picture(trim, new(-k * (x - end) * 0.9f, top + 0.03f + (h - top) * 0.25f, k * (deep + 0.003f)), new(k * (x - end) * 1.8f, 0, 0), new(0, (h - top) * 0.30f, 0), 0, x));
            if (!m.Broken) Maker.Sides(s => m.Lamp(s < 0 ? "glow_left" : "glow_right", V(s * (x - end / 2) - end * 0.16f, h * 0.86f, deep), V(s * (x - end / 2) + end * 0.16f, h * 0.93f, deep + 0.012f), Light(m), m.On("lit"), 2));
            m.Weighs(900 * m.W * h * m.D, Material.Metal);
            m.Bump(new(-x, 0, -z), new(x, h * 0.5f, z));
            m.Bump(new(-x, h * 0.5f, -z * 0.85f), new(x, h, z * 0.85f));
            m.Holds(new(0, h, 0), m.W * 0.9f, deep * 1.8f, 2);
        }

        void Folding()
        {
            // The shield stands near the front. Folded down it lies on its back, with the struts against it.
            float front = z * 0.92f, back = z * 0.55f, foot = 0.08f;
            m.Lump("foot", 1, () => m.Always(() => m.Box(frame, -x, 0, z * 0.2f, x, foot, z, 0.02f, Faces.Bottom)));
            m.Hinged("shield", new(0, foot, back), -Vector3.UnitX, 86, 0, () =>
            {
                float wing = x * 0.36f;
                m.Lump("plate_middle", 2, () => m.Always(() => m.Box(hull, -x + wing * 1.05f, foot + 0.01f, back, x - wing * 1.05f, h, front, 0.03f)));
                Maker.Sides(s => m.Lump(s < 0 ? "plate_left" : "plate_right", 1, () =>
                {
                    m.Always(() => m.Box(hull.Shade(0.93f), s * x, foot + 0.01f, back, s * (x - wing), h * 0.94f, front * 0.97f, 0.03f));
                    m.Always(() => m.Box(frame, s * (x - wing * 1.12f), foot + 0.06f, back - 0.03f, s * (x - wing * 0.92f), h * 0.88f, back + 0.02f));
                }));
                m.Picture(trim, new(-x + wing * 1.2f, h * 0.80f, front + 0.003f), new(m.W - wing * 2.4f, 0, 0), new(0, h * 0.07f, 0), 0, x);
                if (m.Level < 2 && !m.Broken) m.Always(() => m.Box(Maker.DarkGlass, -x * 0.22f, h * 0.90f, back - 0.004f, x * 0.22f, h * 0.96f, front + 0.004f));
                m.Bump(new(-x, 0, back), new(x, h, front), moves: true);
                Maker.Sides(s => m.Lump(s < 0 ? "strut_left" : "strut_right", 0.4f, () => m.Hinged(s < 0 ? "strut_left" : "strut_right", new(s * x * 0.5f, h * 0.74f, back - 0.02f), Vector3.UnitX, 55, 0, () =>
                    m.Always(() => { m.Beam(frame, new(s * x * 0.5f, h * 0.74f, back - 0.02f), new(s * x * 0.5f, 0.03f, -z + 0.05f), Vector3.UnitX, 0.05f, 0.05f); m.Box(frame, s * x * 0.5f - 0.06f, 0, -z, s * x * 0.5f + 0.06f, 0.03f, -z + 0.14f); }))));
            });
            m.Weighs(16 * m.W * h, Material.Metal);
            m.Bump(new(-x, 0, -z), new(x, foot, z));
        }
    }, breaks: true, joins: true, min: V(1.6f, 0.8f, 0.45f), max: V(4, 1.3f, 0.9f), @for: ("concrete_barrier", "scifi"));

    public static readonly PropType Container = Type("scifi_container", "Outpost container", Category.Cargo, V(6.1f, 2.6f, 2.45f), 900, "Its corners bear another one on top. The doors are at the right end. The passage is open at both ends, to walk through.",
        [Setting.Choice("kind", "Kind", new("closed", "With doors"), new("passage", "Open at both ends", 2)), Open, Lit, Sign], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H, post = 0.24f, rail = 0.20f, t = 0.10f, skirt = 0.16f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), inside = Coat(m, "grey").Shade(0.8f);
        bool passage = m.Choice("kind") == "passage";
        // Nobody should trip over the floor of a passage.
        float low = passage ? 0.02f : skirt;
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Always(() => m.Box(frame, s * x, 0, k * z, s * (x - post), h, k * (z - post), 0.05f));
        // Floor, roof and both long walls.
        m.Always(() => m.Box(frame.Shade(0.8f), -x + post, 0, -z + 0.02f, x - post, low, z - 0.02f, 0, Faces.Left | Faces.Right));
        m.Always(() => m.Box(frame.Shade(0.8f), -x + post, h - rail, -z + 0.02f, x - post, h - 0.03f, z - 0.02f, 0, Faces.Left | Faces.Right));
        Maker.Sides(k => m.Always(() => m.Box(frame.Shade(0.6f), -x + post, low, k * (z - t), x - post, h - rail, k * (z - 0.06f), 0, Faces.All & ~(k > 0 ? Faces.Front : Faces.Back))));
        // Both ends have a sill and a lintel between the posts.
        Maker.Sides(s =>
        {
            m.Always(() => m.Box(frame, s * x, 0, -z + post, s * (x - post), low, z - post, 0, Faces.Front | Faces.Back));
            m.Always(() => m.Box(frame, s * x, h - rail, -z + post, s * (x - post), h, z - post, 0, Faces.Front | Faces.Back));
        });
        int n = Math.Max(2, (int)MathF.Round((m.W - post * 2) / 1.4f));
        int marked = m.Random("mark").Next() < 0.5f ? 0 : n - 1;
        // From afar the plates that are not marked are one.
        (int From, int To)[] plates = m.Level < 2 ? [.. Enumerable.Range(0, n).Select(i => (i, i + 1))] : marked == 0 ? [(0, 1), (1, n)] : [(0, n - 1), (n - 1, n)];
        foreach (var (i, to) in plates)
        {
            float l = Geo.Lerp(-x + post, x - post, i / (float)n) + 0.03f, r = Geo.Lerp(-x + post, x - post, to / (float)n) - 0.03f;
            Maker.Sides(k => m.Always(() => m.Box(i == marked ? trim : hull, l, skirt + 0.03f, k * (z - 0.07f), r, h - rail - 0.03f, k * z, 0.05f, k > 0 ? Faces.Back : Faces.Front)));
            if (m.Level < 2) m.Always(() => m.Box(hull.Shade(0.9f), l, h - 0.04f, -z + 0.12f, r, h - 0.005f, z - 0.12f, 0, Faces.Bottom));
        }
        // The room inside.
        float end = passage ? -x : -x + t, hl = low + 0.005f, hh = h - rail - 0.005f, wall = z - t - 0.005f;
        m.Always(() =>
        {
            m.Face(Deck, new(end, hl, wall), new(x, hl, wall), new(x, hl, -wall), new(end, hl, -wall));
            m.Face(inside, new(end, hh, -wall), new(x, hh, -wall), new(x, hh, wall), new(end, hh, wall));
            m.Face(inside, new(end, hl, -wall), new(x, hl, -wall), new(x, hh, -wall), new(end, hh, -wall));
            m.Face(inside, new(x, hl, wall), new(end, hl, wall), new(end, hh, wall), new(x, hh, wall));
        });
        if (!passage)
        {
            m.Always(() => m.Face(inside, new(end, hl, wall), new(end, hl, -wall), new(end, hh, -wall), new(end, hh, wall)));
            m.Always(() => m.Box(hull, -x + 0.02f, low, -z + post, -x + t, h - rail, z - post, 0.04f, Faces.Right));
            Maker.Sides(k => m.Hinged(k < 0 ? "door_back" : "door_front", new(x - 0.02f, h / 2, k * (z - post)), Vector3.UnitY * -k, 110, m.Number("open"), () =>
            {
                m.Always(() => m.Box(hull, x - t, low + 0.01f, k * 0.006f, x - 0.02f, h - rail - 0.01f, k * (z - post - 0.006f), 0.03f));
                if (m.Level < 2) { m.Box(frame, x - 0.03f, h * 0.30f, k * 0.10f, x, h * 0.62f, k * 0.24f, 0.01f, Faces.Left); m.Box(trim, x - 0.03f, h * 0.76f, k * 0.10f, x - 0.008f, h * 0.82f, k * (z - post - 0.10f), 0, Faces.Left); }
                m.Bump(new(x - t, low, k < 0 ? -z + post : 0), new(x, h - rail, k < 0 ? 0 : z - post), moves: true);
            }));
            m.Use("open", new(x, 1.1f, 0), Vector3.UnitX);
            m.Bump(new(-x, 0, -z), new(-x + t, h, z));
        }
        if (m.Level < 2 || passage) m.Lamp("glow", V(-x * 0.5f, hh - 0.04f, -0.06f), V(x * 0.5f, hh - 0.01f, 0.06f), "white", m.On("lit"), 5);
        if (m.On("label")) { float w = MathF.Min(1, m.W / n * 0.7f), at = Geo.Lerp(-x + post, x - post, 1.5f / n); m.Blank("label", new(0, w * 0.6f, 0), new(at - w / 2, h * 0.5f, z + 0.004f), new(at + w / 2, h * 0.5f, z + 0.004f)); }
        m.Use("join", new(0, h, 0), Vector3.UnitY);
        foreach (int s in (int[])[-1, 1]) foreach (int k in (int[])[-1, 1]) m.Anchor(new(s * (x - post / 2), h, k * (z - post / 2)), Vector3.UnitY);
        m.Holds(new(0, h, 0), m.W * 0.95f, m.D * 0.95f, 3);
        m.Weighs(70 * m.W * h * m.D, Material.Metal);
        m.Bump(new(-x, 0, -z), new(x, low, z));
        m.Bump(new(-x, h - rail, -z), new(x, h, z));
        Maker.Sides(k => m.Bump(new(-x, 0, k < 0 ? -z : z - t), new(x, h, k < 0 ? -z + t : z)));
    }, min: V(3, 2.3f, 2), max: V(12.2f, 3, 3));
}
