using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What lies about on decks and quays.</summary>
internal static class Harbour
{
    public static readonly PropType RopeCoil = new("rope_coil", "Coil of rope", Category.Harbour)
    {
        Size = new(0.44f, 0.16f, 0.44f), Min = new(0.15f, 0.05f, 0.15f), Max = new(1.2f, 0.6f, 1.2f), Budget = 460, Aliases = ["rope"], Mounts = [Mount.Floor, Mount.Surface],
        Settings = [Setting.Switch("end", "Loose end", true)],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2, top = m.On("end") ? m.H * 0.86f : m.H, hole = r * 0.46f;
            int layers = Math.Clamp((int)MathF.Round(top / (r * 0.17f)), 2, 5);
            float t = top / layers;
            var random = m.Random("coil");
            if (m.Close)
                for (int i = 0; i < layers; i++)
                {
                    // Every turn lies a little differently.
                    float out_ = r - random.Next() * t * 0.16f, y = i * t, slip = r - out_, a = random.Next() * 6;
                    m.Lathe(m.Rope.Shade(random.Between(0.88f, 1.08f)), [(out_ - t * 0.42f, i == 0 ? 0 : y - t * 0.12f), (out_, y + t * 0.5f), (out_ - t * 0.42f, y + t)], 13, crease: 90, warp: p => p + new Vector3(MathF.Sin(a) * slip, 0, MathF.Cos(a) * slip) * 0.7f);
                }
            else m.Lathe(m.Rope, [(r * 0.98f, 0), (r * 0.98f, top - t * 0.4f), (r - t * 0.5f, top)], 13);
            // The turns seen from above.
            int rings = m.Close ? Math.Clamp((int)MathF.Round((r - hole) / t), 1, 4) : 1;
            float wide = (r - t * 0.40f - hole) / rings;
            for (int i = 0; i < rings; i++)
            {
                float outer = r - t * 0.40f - i * wide;
                m.Lathe(m.Rope.Shade(random.Between(0.92f, 1.08f)), [(outer, top - t * 0.3f), (outer - wide * 0.5f, top), (outer - wide, top - t * 0.3f)], 13, crease: 90);
            }
            m.Lathe(m.Rope.Shade(0.75f), [(hole, top - t * 0.3f), (hole * 1.05f, 0.004f)], 13);
            m.Plate(new(Bands.Soot, new(2.4f, 2.1f, 1.8f)), hole * 1.06f, 0.004f, 9);
            if (m.On("end"))
            {
                float a = random.Next() * 6, thick = MathF.Min(t * 0.34f, (m.H - top) / 2);
                Vector3 P(float turn, float far, float y) => new(MathF.Sin(a + turn) * far, y, MathF.Cos(a + turn) * far);
                m.Tube(m.Rope, [P(0, r - thick - t * 0.3f, top + thick * 0.4f), P(0.5f, r * 0.80f, top + thick * 0.95f), P(1.1f, r * 0.62f, top + thick * 0.9f), P(1.9f, hole * 0.9f, top), P(2.6f, hole * 0.75f, top * 0.55f), P(3.3f, hole * 0.7f, thick)], thick, 5, ends: true);
            }
            m.Bump(new(-r, 0, -r), new(r, top, r), true);
        },
    };

    private static readonly Vector3[] Scales = [new(0.60f, 0.70f, 0.78f), new(0.72f, 0.76f, 0.76f), new(0.66f, 0.62f, 0.50f)];

    /// <summary>A fish on its side, its head at the back.</summary>
    private static void Fish(Maker m, Vector3 tint, float length)
        => m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, 0, -length / 2), () => m.Lathe(new(Bands.Glaze, tint),
            [(length * 0.02f, 0), (length * 0.10f, length * 0.20f), (length * 0.115f, length * 0.42f), (length * 0.022f, length * 0.84f), (length * 0.095f, length)], 6, crease: 80, warp: p => new(p.X, p.Y, p.Z * (p.Y > length * 0.9f ? 0.10f : 0.55f))));

    public static readonly PropType FishCrate = new("fish_crate", "Crate of fish", Category.Harbour)
    {
        About = "Shallow and open.",
        Size = new(0.64f, 0.2f, 0.42f), Min = new(0.3f, 0.1f, 0.2f), Max = new(1.2f, 0.45f, 0.9f), Budget = 560, Mounts = [Mount.Floor, Mount.Surface],
        Settings = [Setting.Switch("fish", "Fish in it", true), Common.Wood],
        Make = m =>
        {
            Box(m, m.Size, m.On("fish"));
            if (!m.On("fish")) m.Use("open", new(0, m.H, 0), Vector3.UnitZ);
        },
    };

    /// <param name="most">The number of fish at most.</param>
    /// <param name="covered">Another one stands on it, so there is no need to count the fish.</param>
    internal static void Box(Maker m, Vector3 size, bool fish, bool covered = false, int most = 9)
    {
        float x = size.X / 2, z = size.Z / 2, h = size.Y * 0.92f, thick = MathF.Min(0.018f, size.Z * 0.06f);
        Maker.Sides(s =>
        {
            m.Always(() => m.Block(m.Boards, new(s > 0 ? x - thick : -x, 0, -z), new(s > 0 ? x : -x + thick, size.Y, z), 0.004f, Edges.Top, Faces.Bottom, 2));
            // Two boards with a gap between them.
            float a = s > 0 ? z - thick : -z, b = s > 0 ? z : -z + thick;
            foreach (float t in (float[])[0, 0.54f]) m.Always(() => m.Block(m.Wood, new(-x + thick, h * t, a), new(x - thick, h * (t + 0.44f), b), 0.004f, Edges.Top, Faces.Left | Faces.Right | (t == 0 ? Faces.Bottom : Faces.None), 0));
        });
        float inX = x - thick, inZ = z - thick, bed = fish ? h * 0.52f : 0.014f;
        var random = m.Random("catch");
        var tint = random.Pick(Scales);
        m.Face(fish ? new(Bands.Glaze, tint * (m.Close ? 0.55f : 0.85f)) : m.Boards.Shade(0.7f), new(-inX, bed, inZ), new(inX, bed, inZ), new(inX, bed, -inZ), new(-inX, bed, -inZ));
        if (fish && !covered && m.Level < 2)
        {
            float length = inZ * 1.82f, room = length * 0.20f;
            int count = Math.Clamp((int)(inX * 2 / room), 2, most);
            for (int i = 0; i < count; i++)
            {
                float big = random.Between(0.84f, 1), px = Geo.Lerp(-inX + length * 0.12f, inX - length * 0.12f, i / (count - 1f)), turn = random.Around(0.10f) + (random.Chance(0.4f) ? MathF.PI : 0), up = MathF.Min(bed + length * (i % 2 == 0 ? 0.045f : 0.07f), size.Y - length * 0.066f);
                m.At(Geo.Place(px * 0.98f, up, random.Around(length * (1 - big) * 0.4f), turn), () => Fish(m, tint * random.Between(0.85f, 1.12f), length * big));
            }
        }
    }

    public static readonly PropType LobsterPot = new("lobster_pot", "Lobster pot", Category.Harbour)
    {
        About = "A trap of slats and net on bent hoops.",
        Size = new(0.6f, 0.34f, 0.42f), Min = new(0.3f, 0.18f, 0.22f), Max = new(1.2f, 0.7f, 0.9f), Budget = 400, Mounts = [Mount.Floor, Mount.Surface],
        Settings = [Setting.Switch("rope", "Rope", true, "A handle on top"), Common.Wood],
        Make = m => { Pot(m, m.Size, m.On("rope")); m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, m.H * 0.92f, m.D / 2)); },
    };

    /// <param name="simple">For one of several.</param>
    internal static void Pot(Maker m, Vector3 size, bool rope, bool simple = false)
    {
        float x = size.X / 2, slat = 0.010f, high = size.Y - (rope ? 0.035f : slat), half = size.Z / 2 - slat, floor = MathF.Min(0.03f, size.Y * 0.1f), end = x - 0.015f;
        int steps = m.Level switch { 0 => simple ? 4 : 8, 1 => simple ? 3 : 5, _ => 3 };
        // From the front over the top to the back: upright at the bottom, round above.
        Vector2 Arc(float t, float more = 0) { float a = t * MathF.PI, s = MathF.Max(0, MathF.Sin(a)), c = MathF.Cos(a); return new(MathF.Sign(c) * MathF.Pow(MathF.Abs(c), 0.8f) * (half + more), floor + MathF.Pow(s, 0.85f) * (high - floor + more)); }
        var line = Enumerable.Range(0, steps + 1).Select(i => Arc(i / (float)steps)).ToArray();
        var net = new Finish(Bands.Net, Vector3.One);
        for (int i = 0; i < steps; i++) m.Face(net, new(-end, line[i].Y, line[i].X), new(end, line[i].Y, line[i].X), new(end, line[i + 1].Y, line[i + 1].X), new(-end, line[i + 1].Y, line[i + 1].X));
        m.Face(net, [.. line.Reverse().Prepend(line[0]).SkipLast(1).Select(p => new Vector3(end, p.Y, p.X))]);
        m.Face(net, [.. line.Prepend(line[^1]).SkipLast(1).Select(p => new Vector3(-end, p.Y, p.X))]);

        m.Always(() => m.Block(m.Boards, new(-x, 0, -half - 0.004f), new(x, floor, half + 0.004f), 0.005f, Edges.Top, Faces.None, 0));
        foreach (float t in simple ? (float[])[-1, 1] : [-1, 0, 1])
            m.Strap(m.Wood.Shade(0.8f), [.. line.Select(p => new Vector3(t * (end - 0.014f), p.Y, p.X))], [.. line.Select(p => new Vector3(0, p.Y - floor, p.X))], 0.028f, slat * 0.8f);
        if (m.Level < (simple ? 1 : 2)) foreach (float t in simple ? (float[])[0.25f, 0.5f, 0.75f] : [0.12f, 0.27f, 0.42f, 0.58f, 0.73f, 0.88f])
            {
                Vector2 a = Arc(t, slat * 0.4f), way = Vector2.Normalize(a - new Vector2(0, floor));
                m.Always(() => m.Beam(m.Wood, new(-x + 0.004f, a.Y, a.X), new(x - 0.004f, a.Y, a.X), new(0, way.Y, way.X), 0.026f, slat, hide: Faces.Bottom));
            }
        // The way in, at one end.
        float r = MathF.Min(half * 0.44f, (high - floor) * 0.30f), middle = floor + (high - floor) * 0.46f;
        m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(end + 0.001f, middle, 0), () =>
        {
            m.Lathe(m.Wood.Shade(0.8f), [(r, 0), (r * 0.98f, 0.012f), (r * 0.80f, 0.012f), (r * 0.78f, 0.002f)], 9);
            m.Plate(new(Bands.Soot, new(0.6f)), r * 0.82f, 0.003f, 9);
        });
        if (rope) m.Tube(m.Rope, [new(-x * 0.42f, high - 0.012f, 0), new(-x * 0.22f, size.Y - 0.012f, 0.02f), new(x * 0.12f, size.Y - 0.011f, -0.015f), new(x * 0.38f, high - 0.012f, 0)], 0.010f, 4);
    }

    public static readonly PropType NetPile = new("net_pile", "Heap of nets", Category.Harbour)
    {
        Size = new(1.1f, 0.42f, 0.9f), Min = new(0.4f, 0.15f, 0.3f), Max = new(2.6f, 0.9f, 2.2f), Budget = 620, Aliases = ["nets"],
        Settings = [Setting.Number("floats", "Floats", 6, 0, 10, 1), Setting.Choice("net", "Net", new("hemp", "Hemp"), new("tarred", "Tarred", 2))],
        Make = m =>
        {
            var random = m.Random("heap");
            float a1 = random.Next() * 6, a2 = random.Next() * 6, x = m.W / 2 - 0.02f, z = m.D / 2 - 0.02f, h = m.H - 0.03f;
            var net = new Finish(Bands.Net, m.Choice("net") == "tarred" ? new(0.62f, 0.55f, 0.50f) : new(1, 0.95f, 0.84f));
            // The outline wanders and the folds run from the top to the edge.
            Vector3 Lie(Vector3 p)
            {
                float a = MathF.Atan2(p.X, p.Z), far = MathF.Sqrt(p.X * p.X + p.Z * p.Z), fold = MathF.Sin(a * 5 + a1 + far * 3), wander = 0.86f + 0.07f * MathF.Sin(a * 2 + a2) + 0.07f * fold;
                return new(p.X * x * wander, p.Y * h * (1 - 0.30f * far * (1 - fold) * (1 - far * 0.3f)), p.Z * z * wander);
            }
            (float R, float Y)[] shape = [(1, 0), (0.94f, 0.17f), (0.68f, 0.44f), (0.44f, 0.80f), (0.20f, 0.96f), (0, 1)];
            m.Lathe(net, shape, 17, crease: 90, warp: Lie, heap: true);
            // Two more armfuls beside the first.
            for (int i = 0; i < 2; i++)
            {
                float a = a2 + 1.2f + i * 2.6f, size = random.Between(0.40f, 0.50f), tall = h * random.Between(0.44f, 0.60f), wave = random.Next() * 6;
                Vector3 at = new(MathF.Sin(a) * x * (0.97f - size), 0, MathF.Cos(a) * z * (0.97f - size));
                m.Lathe(net.Shade(0.88f), [(1, 0), (0.90f, 0.45f), (0.50f, 0.92f), (0, 1)], 11, crease: 90, heap: true, warp: p =>
                {
                    float f = 0.90f + 0.10f * MathF.Sin(MathF.Atan2(p.X, p.Z) * 4 + wave);
                    return at + new Vector3(p.X * size * x * f, p.Y * tall * f, p.Z * size * z * f);
                });
            }

            // The rope along its edge, with floats of cork.
            float Height(float far) { for (int i = 1; i < shape.Length; i++) if (far >= shape[i].R) return Geo.Lerp(shape[i].Y, shape[i - 1].Y, (far - shape[i].R) / (shape[i - 1].R - shape[i].R)); return 1; }
            Vector3 On(float a, float far, float up) => Lie(new(MathF.Sin(a) * far, Height(far), MathF.Cos(a) * far)) + new Vector3(0, up, 0);
            m.Tube(m.Rope, [.. Enumerable.Range(0, 11).Select(i => { float t = i / 10f; return On(a2 + t * 7.5f, 0.86f - 0.5f * t + 0.05f * MathF.Sin(t * 14), 0.006f); })], 0.013f, 4);
            int floats = (int)m.Number("floats");
            float r = Math.Clamp(MathF.Min(m.W, m.D) * 0.05f, 0.022f, 0.05f);
            for (int i = 0; i < floats; i++)
            {
                float t = (i + 0.5f) / floats, a = a2 + t * 7.5f;
                var at = On(a, 0.86f - 0.5f * t, 0);
                at.Y = MathF.Min(at.Y + r * 0.4f, m.H - r);
                m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2) * Geo.Place(at, a + random.Around(0.5f)), () => m.Lathe(new(Bands.Wood, new(1, 0.80f, 0.58f), Bands.EndGrain), [(r * 0.75f, -r * 0.7f), (r, 0), (r * 0.75f, r * 0.7f)], 7, true, 80, top: true, bottom: true));
            }
            m.Bump(new(-x * 0.9f, 0, -z * 0.9f), new(x * 0.9f, h * 0.6f, z * 0.9f));
        },
    };

    public static readonly PropType Anchor = new("anchor", "Anchor", Category.Harbour)
    {
        About = "Ashore, lying on one arm. The one that is in use belongs to its ship.",
        Size = new(1.9f, 0.87f, 0.9f), Min = new(0.4f, 0.25f, 0.2f), Max = new(4.0f, 2.2f, 2.4f), Budget = 230,
        Settings = [Setting.Switch("rope", "Rope", true), Setting.Choice("stock", "Stock", new("wood", "Wood", 0, 0.7f), new("iron", "Iron", 0.5f)), Common.Wood],
        Make = m =>
        {
            // All as parts of the shank's length, before it falls over: the crown at the bottom, the ring at the top.
            const float tilt = 2.03f;
            bool rope = m.On("rope");
            float s = MathF.Min(m.H / 0.865f, MathF.Min(m.W / 1.09f, m.D / 0.5f)), stock = MathF.Min(m.D / 2, s * 0.46f), shift = -MathF.Min(m.W / 2 - s * 0.09f, rope ? m.W / 2 - s * 0.09f : s * 0.45f);
            float sin = MathF.Sin(tilt), cos = MathF.Cos(tilt);
            // The tip of the lower arm touches the ground, and so does the ring.
            Vector3 P(float x, float y, float z = 0) => new(shift + (x * cos + y * sin) * s, (0.575f - x * sin + y * cos) * s, z * s);
            Vector3 up = Vector3.UnitZ;
            m.Always(() => m.Beam(m.Iron, P(0, -0.03f), P(0, 1.0f), up, 0.075f * s, 0.075f * s, 0.012f * s, Edges.AlongX, Faces.None, 0.75f));
            (float X, float Y)[] arm = [(0, 0), (0.19f, 0.03f), (0.34f, 0.14f), (0.44f, 0.32f)];
            Maker.Sides(t =>
            {
                m.Always(() => m.Tube(m.Iron, [.. arm.Select(p => P(p.X * t, p.Y))], 0.046f * s, 5, 0.6f, true));
                // The palm sits on the inside of the arm, square to it.
                Vector3 a = P(0.31f * t, 0.115f), b = P(0.455f * t, 0.38f), n = Vector3.Normalize(Vector3.Cross(b - a, up)) * t;
                m.Always(() => m.Beam(m.Iron, a, b, n, 0.24f * s, 0.03f * s, 0.006f * s, Edges.None, Faces.None, 0.45f));
            });
            var bar = m.Choice("stock") == "iron" ? m.Iron : m.Wood;
            float wide = (m.Choice("stock") == "iron" ? 0.06f : 0.10f) * s;
            Maker.Sides(t => m.Always(() => m.Beam(bar, P(0, 0.86f), P(0, 0.86f) with { Z = t * stock }, Vector3.UnitY, wide, wide, wide * 0.12f, Edges.AlongX, Faces.Left, 0.65f)));
            var eye = P(0, 1.055f);
            float ring = 0.075f * s;
            if (m.Close) m.Tube(m.Iron, [.. Enumerable.Range(0, 8).Select(i => { float a = MathF.Tau * i / 7; return eye + new Vector3(MathF.Cos(a) * ring, MathF.Sin(a) * ring, 0); })], 0.014f * s, 4);
            if (rope)
            {
                float thick = MathF.Min(0.022f, 0.03f * s), from = eye.X + ring * 0.6f, room = m.W / 2 - from - thick, z = MathF.Min(m.D / 2 - thick, 0.2f);
                float wave = m.Random("rope").Around(0.5f);
                if (room > 0.08f) m.Tube(m.Rope, [eye + new Vector3(ring * 0.5f, thick, 0), .. Enumerable.Range(1, 7).Select(i => { float t = i / 7f; return new Vector3(from + room * (t * 0.99f), thick, z * MathF.Sin(t * 5.5f + wave * t)); })], thick, 5, ends: true);
            }
            m.Bump(new(shift - 0.06f * s, 0, -0.1f * s), new(shift + 0.52f * s, m.H, 0.1f * s));
            m.Bump(new(shift + 0.5f * s, 0, -stock), new(shift + 1.0f * s, 0.32f * s, stock));
        },
    };
}
