using System.Numerics;

namespace BadProps.Core.Types;

internal static class Farm
{
    /// <summary>Hay turns grey-green when it gets old.</summary>
    internal static Finish Hay(Maker m) => new(Bands.Hay, Vector3.Lerp(new(1, 0.97f, 0.86f), new(0.82f, 0.80f, 0.70f), m.Wear * 0.8f));

    /// <summary>A heap of hay on a round or square ground, its stalks hanging down all around.</summary>
    /// <param name="square">0 is round, 1 fills the corners.</param>
    internal static void Heap(Maker m, Vector3 at, Vector3 half, float square = 0, int sides = 12, params (float R, float Y)[] shape)
    {
        var random = m.Random("hay" + at);
        float a1 = random.Next() * 6, a2 = random.Next() * 6;
        m.Always(() => m.Lathe(Hay(m), shape, sides, true, 80, warp: p =>
        {
            float a = MathF.Atan2(p.X, p.Z), far = MathF.Sqrt(p.X * p.X + p.Z * p.Z), corner = Geo.Lerp(1, 1 / MathF.Max(MathF.Abs(MathF.Sin(a)), MathF.Abs(MathF.Cos(a))), square * MathF.Min(1, far * 1.3f));
            float rough = 0.955f + (0.030f * MathF.Sin(a * 3 + a1) + 0.015f * MathF.Sin(a * 7 + a2 + p.Y * 9)) * MathF.Min(1, far * 2);
            return at + new Vector3(p.X * corner * rough * half.X, p.Y * half.Y * (1 - 0.05f * far * (1 + MathF.Sin(a * 2 + a2))), p.Z * corner * rough * half.Z);
        }));
    }

    public static readonly PropType HayPile = new("hay_pile", "Heap of hay", Category.Yard)
    {
        Size = new(2.4f, 1.45f, 2.0f), Min = new(0.5f, 0.3f, 0.5f), Max = new(5.0f, 3.0f, 5.0f), Budget = 170, Aliases = ["hay"], Settings = [Setting.Switch("fork", "Fork in it", true), Common.Wood],
        Make = m =>
        {
            var random = m.Random("heap");
            float x = m.W / 2, z = m.D / 2;
            bool fork = m.On("fork") && m.H > 0.9f;
            float high = fork ? m.H * 0.86f : m.H;
            Heap(m, default, new(x, high, z), 0, 13, (1, 0), (0.95f, 0.14f), (0.78f, 0.46f), (0.50f, 0.80f), (0.20f, 0.97f), (0, 1));
            if (fork)
            {
                // Upside down, its tines in the hay.
                float lean = random.Between(0.25f, 0.4f), length = MathF.Min(1.5f, m.H * 0.72f);
                m.At(Matrix4x4.CreateRotationZ(-lean) * Geo.Place(x * 0.18f, m.H - MathF.Cos(lean) * length - 0.012f, z * 0.24f, random.Between(-0.9f, 0.2f)), () => Tools.Standing(m, "fork", length, 0.13f));
            }
            m.Bump(new(-x * 0.8f, 0, -z * 0.8f), new(x * 0.8f, high * 0.7f, z * 0.8f));
        },
    };

    public static readonly PropType Haystack = new("haystack", "Haystack", Category.Yard)
    {
        About = "As tall as two men, built around a pole.",
        Size = new(3.1f, 3.1f, 3.1f), Min = new(1.0f, 1.0f, 1.0f), Max = new(6.0f, 6.0f, 6.0f), Budget = 280, Settings = [Setting.Switch("ropes", "Tied down", true, "Ropes with stones over the top"), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, high = m.H * 0.90f;
            // Narrower at the foot, where the animals eat from it.
            (float R, float Y)[] shape = [(0.84f, 0), (0.93f, 0.14f), (1, 0.32f), (0.90f, 0.56f), (0.62f, 0.80f), (0.26f, 0.95f), (0.05f, 1)];
            Heap(m, default, new(x, high, z), 0, 14, shape);
            m.Always(() => m.Beam(m.Wood, new(0, high * 0.94f, 0), new(0.02f, m.H, 0), Vector3.UnitZ, 0.075f, 0.075f, 0, Edges.None, Faces.Left, 0.7f));
            if (m.On("ropes") && m.Close)
                for (int i = 0; i < 4; i++)
                {
                    float a = MathF.PI / 2 * i + 0.4f;
                    Vector3 way = new(MathF.Sin(a) * x, 0, MathF.Cos(a) * z);
                    m.Tube(m.Rope, [.. shape.Skip(2).Reverse().Select(p => way * MathF.Min(p.R * 0.955f, 0.95f) + new Vector3(0, p.Y * high + 0.02f, 0))], 0.022f, 3);
                    m.Block(m.Stone.Shade(0.9f), way * 0.93f + new Vector3(-0.09f, high * 0.20f, -0.09f), way * 0.93f + new Vector3(0.09f, high * 0.31f, 0.09f));
                }
            m.Bump(new(-x * 0.9f, 0, -z * 0.9f), new(x * 0.9f, high * 0.8f, z * 0.9f), true);
        },
    };

    public static readonly PropType LooseStraw = new("loose_straw", "Loose straw", Category.Yard)
    {
        About = "Lies flat on the floor of a barn and in front of its door, from a few stalks to a thin patch. Nothing bumps into it.",
        Size = new(1.6f, 0.05f, 1.3f), Min = new(0.3f, 0.02f, 0.3f), Max = new(4.0f, 0.15f, 4.0f), Budget = 420, Aliases = ["straw", "loose_hay", "straw_litter"],
        Settings = [Setting.Choice("amount", "How much", new("few", "A few stalks"), new("scattered", "Scattered"), new("patch", "A thin patch")), Setting.Number("width", "Stalks in mm", 9, 5, 16, 1, "How thick a stalk is. Thicker ones flicker less from far away")],
        Make = m =>
        {
            string amount = m.Choice("amount");
            float x = m.W / 2, z = m.D / 2;
            var random = m.Random("straw");
            Vector3 In(Vector3 p, float y) => new(Math.Clamp(p.X, -x, x), Math.Clamp(y, 0, m.H), Math.Clamp(p.Z, -z, z));
            if (amount == "patch")
            {
                // Narrow tufts, pointed at both ends, crosswise over each other. The outer ones lie on the ground.
                const int tufts = 75;
                float reach = Math.Clamp(MathF.Sqrt(m.W * m.D) * 0.17f, 0.08f, 0.42f);
                for (int i = 0; i < tufts; i++)
                {
                    float t = (i + 0.5f) / tufts, a = i * 2.4f + random.Around(0.5f), far = MathF.Sqrt(1 - t) * 0.76f, turn = random.Next() * MathF.Tau, half = reach * random.Between(0.7f, 1.1f), wide1 = half * random.Between(0.06f, 0.135f), shade = random.Between(0.72f, 1.08f), bend = random.Around(0.22f), y = 0.003f + m.H * 0.85f * t;
                    if (m.Level == 1 && i % 5 > 2 || m.Level == 2 && i % 3 > 0) continue;
                    if (m.Level > 0) wide1 *= m.Level == 1 ? 1.5f : 2.2f;
                    Vector3 middle = new(MathF.Sin(a) * far * x, 0, MathF.Cos(a) * far * z), way = new(MathF.Sin(turn), 0, MathF.Cos(turn)), side = new(way.Z, 0, -way.X);
                    Vector3 P(float along, float across) => In(middle + way * half * along + side * (wide1 * across + half * bend * along * along), y * (1 - 0.75f * along * along));
                    m.Always(() => m.Strand(Hay(m).Shade(shade), [(P(-1, 0), P(-1, 0)), (P(-0.35f, -1), P(-0.45f, 1)), (P(0.45f, -0.9f), P(0.3f, 0.9f)), (P(1, 0), P(1, 0))]));
                }
            }

            // From further away there are fewer of them, but thicker ones.
            int all = Math.Clamp((int)(m.W * m.D * (amount == "few" ? 9 : 30)), amount == "few" ? 7 : 16, amount == "few" ? 40 : amount == "patch" ? 35 : 75), step = m.Level switch { 0 => 1, 1 => 2, _ => 5 };
            float wide = m.Number("width") / 2000 * (m.Level switch { 0 => 1, 1 => 1.5f, _ => 2.6f }), longest = MathF.Min(0.42f, MathF.Min(m.W, m.D) * 0.6f);
            for (int i = 0; i < all; i++)
            {
                // Denser in the middle. Always the same numbers, so that the stalks that stay do not move.
                float a = random.Next() * MathF.Tau, far = MathF.Pow(random.Next(), 0.7f), turn = random.Next() * MathF.Tau, length = longest * random.Between(0.45f, 1), bend = random.Around(0.5f), shade = random.Between(0.75f, 1.15f), lift = random.Next();
                // The first ones mark the four sides of the place.
                if (i < 4) (a, far) = (i * MathF.PI / 2 + (a - MathF.PI) * 0.15f, 1);
                if (i % step != 0 && i >= 4) continue;
                Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn)), side = new(way.Z, 0, -way.X), middle = new(MathF.Sin(a) * far * x, 0, MathF.Cos(a) * far * z);
                float low = 0.004f + (amount == "patch" ? m.H * 0.85f * MathF.Max(0, 1 - far * 1.1f) : 0);
                Vector3 from = middle - way * length / 2, to = middle + way * length / 2 + side * bend * length * 0.35f;
                float mid = low + lift * 0.012f;
                m.Always(() => m.Strand(Hay(m).Shade(shade), [(In(from - side * wide, low), In(from + side * wide, low)), (In(middle - side * wide, mid), In(middle + side * wide, mid)), (In(to, low), In(to, low))]));
            }
        },
    };

    public static readonly PropType Manger = new("manger", "Manger", Category.Yard)
    {
        About = "A trough of boards on crossed legs, with hay.",
        Size = new(1.6f, 0.88f, 0.8f), Min = new(0.6f, 0.45f, 0.35f), Max = new(3.2f, 1.3f, 1.2f), Budget = 230, Settings = [Setting.Switch("hay", "Hay in it", true), Common.Wood],
        Make = m =>
        {
            bool hay = m.On("hay");
            float x = m.W / 2, z = m.D / 2, rim = m.H * (hay ? 0.84f : 0.98f), floor = m.H * 0.40f, foot = z * 0.42f, leg = 0.065f, px = x - 0.10f, thick = 0.028f;
            // The legs cross under the floor and carry the sides.
            Maker.Sides(s => Maker.Sides(t => m.Always(() => m.Beam(m.Wood, new(s * px + t * leg * 0.27f, 0.018f, -t * (z - 0.05f)), new(s * px + t * leg * 0.27f, rim * 0.985f, t * (z - 0.035f)), Vector3.UnitX, leg, leg * 0.54f, 0.006f))));
            Maker.Sides(s => m.Always(() => m.Block(m.Boards, new(-x, floor, -thick / 2), new(x, rim, thick / 2), 0.006f, Edges.Top, Faces.None, 0, p => p with { Z = s * Geo.Lerp(foot, z - 0.02f, (p.Y - floor) / (rim - floor)) + p.Z })));
            m.Block(m.Boards.Shade(0.8f), new(-x + 0.01f, floor, -foot), new(x - 0.01f, floor + thick, foot), 0, Edges.None, Faces.None, 0);
            Maker.Sides(s => m.Always(() => m.Block(m.Boards, new(s * (x - 0.05f) - 0.012f, floor, -1), new(s * (x - 0.05f) + 0.012f, rim * 0.985f, 1), 0, Edges.None, Faces.None, 2, p => p with { Z = p.Z * (p.Y > floor + 0.01f ? z - 0.03f : foot) })));
            if (hay) Heap(m, new(0, floor + 0.03f, 0), new(x - 0.055f, m.H - floor - 0.03f, z - 0.03f), 1, 12, (1, 0.70f), (0.80f, 0.87f), (0.42f, 0.97f), (0, 1));
            m.Bump(new(-x, 0, -z), new(x, rim, z));
        },
    };

    public static readonly PropType GrainBin = new("grain_bin", "Grain bin", Category.Storage)
    {
        About = "A big box of boards between corner posts, open at the top.",
        Size = new(1.4f, 0.88f, 0.8f), Min = new(0.5f, 0.4f, 0.35f), Max = new(2.8f, 1.5f, 1.6f), Budget = 170,
        Settings = [Setting.Choice("inside", "Inside", new("grain", "Grain"), new("flour", "Flour", 2), new("empty", "Nothing", 2)), Setting.Number("full", "How full", 0.7f, 0.1f, 0.9f, 0.05f), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, h = m.H, post = 0.07f, board = 0.03f, rim = h - 0.02f;
            foreach (int s in (int[])[-1, 1]) foreach (int t in (int[])[-1, 1])
                    m.Always(() => m.Block(m.Wood, new(s > 0 ? x - post : -x, 0, t > 0 ? z - post : -z), new(s > 0 ? x : -x + post, h, t > 0 ? z : -z + post), 0.009f, Edges.AlongY | Edges.Top, Faces.Bottom, 1));
            int count = Math.Clamp((int)MathF.Round(h / 0.18f), 2, 6);
            Maker.Sides(s =>
            {
                m.Planking(new(-x + post, 0.05f, s > 0 ? z - 0.012f - board : -z + 0.012f), new(x - post, rim, s > 0 ? z - 0.012f : -z + 0.012f + board), 0, 1, count, 0.006f, Edges.None, Faces.Left | Faces.Right);
                m.Planking(new(s > 0 ? x - 0.012f - board : -x + 0.012f, 0.05f, -z + post), new(s > 0 ? x - 0.012f : -x + 0.012f + board, rim, z - post), 2, 1, count, 0.006f, Edges.None, Faces.Front | Faces.Back);
            });
            float ix = x - 0.012f - board, iz = z - 0.012f - board;
            string inside = m.Choice("inside");
            float full = inside == "empty" ? 0.08f : Geo.Lerp(0.08f, rim, m.Number("full"));
            var what = inside switch { "flour" => new Finish(Bands.Plaster, Vector3.One), "grain" => new(Bands.Burlap, new(1, 0.86f, 0.58f)), _ => m.Boards.Shade(0.55f) };
            m.Face(what, new(-ix, full, iz), new(ix, full, iz), new(ix, full, -iz), new(-ix, full, -iz));
            if (inside != "empty")
            {
                float up = MathF.Min(iz * 0.35f, rim - full), at = m.Random("grain").Around(ix * 0.3f);
                m.Lathe(what, [(1, 0), (0.45f, 0.62f), (0, 1)], 9, crease: 90, heap: true, warp: p => new(at + p.X * ix * 0.68f, full + p.Y * up, p.Z * iz * 0.96f));
                if (m.Close)
                {
                    // A wooden scoop.
                    m.At(Matrix4x4.CreateRotationX(-0.45f) * Geo.Place(at - ix * 0.28f, MathF.Min(full + up * 0.92f, h - 0.13f), iz * 0.18f, 0.5f), () =>
                    {
                        m.Block(m.Wood.Shade(1.1f), new(-0.05f, 0, -0.16f), new(0.05f, 0.05f, 0), 0, Edges.None, Faces.Bottom, 2, p => p.Z < -0.1f ? new(p.X * 0.8f, p.Y * 0.2f, p.Z) : p);
                        m.Beam(m.Wood.Shade(1.1f), new(0, 0.03f, 0), new(0, 0.045f, MathF.Min(0.13f, iz * 0.5f)), Vector3.UnitY, 0.024f, 0.024f);
                    });
                }
            }
            m.Use("open", new(0, h, z), Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, h, z));
        },
    };

    public static readonly PropType Ladder = new("ladder", "Ladder", Category.Yard)
    {
        About = "It leans to the back as far as its place is deep.",
        Size = new(0.5f, 2.6f, 0.9f), Min = new(0.28f, 0.8f, 0.1f), Max = new(0.9f, 6.0f, 2.4f), Budget = 110, Settings = [Common.Wood],
        Make = m =>
        {
            float rail = 0.055f, thick = 0.07f, x = m.W / 2 - rail / 2, lean = MathF.Atan2(MathF.Max(0, m.D - thick * 1.05f), m.H), sin = MathF.Sin(lean), cos = MathF.Cos(lean);
            // The corners of the slanted ends stay inside the place.
            Vector3 foot = new(0, thick / 2 * sin, m.D / 2 - thick / 2 * cos), top = new(0, m.H - thick / 2 * sin, -m.D / 2 + thick / 2 * cos);
            var random = m.Random("rungs");
            Maker.Sides(s => m.Always(() => m.Beam(m.Wood, foot + new Vector3(s * x, 0, 0), top + new Vector3(s * x * 0.90f, 0, 0), Vector3.UnitX, thick, rail, 0.009f)));
            int count = Math.Clamp((int)MathF.Round(m.H / 0.30f) - 1, 2, 14);
            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.8f) / (count + 0.6f), half = x * Geo.Lerp(1, 0.90f, t);
                var at = Vector3.Lerp(foot, top, t);
                float crooked = random.Around(0.012f);
                m.Always(() => m.Tube(m.Wood.Shade(1.1f), [at + new Vector3(-half, crooked, 0), at + new Vector3(half, -crooked, 0)], 0.019f, m.Close ? 5 : 3));
            }
        },
    };

    public static readonly PropType Beehives = new("beehives", "Beehives", Category.Yard)
    {
        About = "Hives of coiled straw on a bench. The way in is in front.",
        Size = new(2.0f, 0.94f, 0.5f), Min = new(0.4f, 0.55f, 0.35f), Max = new(4.0f, 1.4f, 0.9f), Budget = 660, Aliases = ["beehive", "skeps"],
        Settings = [Setting.Choice("hive", "Hives", new("straw", "Straw baskets", 0, 0.7f), new("box", "Wooden boxes", 0.4f)), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, seat = m.H * 0.40f, thick = 0.045f, high = m.H - seat;
            m.Planking(new(-x, seat - thick, -z), new(x, seat, z), 0, 2, 3, 0.008f, Edges.Top, Faces.None);
            Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s * x * 0.78f - 0.03f, 0, -z * 0.86f), new(s * x * 0.78f + 0.03f, seat - thick, z * 0.86f), 0.006f, Edges.None, Faces.Top | Faces.Bottom, 1)));
            if (m.Close) m.Block(m.Wood, new(-x * 0.78f, seat * 0.35f, -0.02f), new(x * 0.78f, seat * 0.35f + 0.09f, 0.02f), 0, Edges.None, Faces.Left | Faces.Right, 0);
            m.Bump(new(-x, 0, -z), new(x, seat, z));

            bool box = m.Choice("hive") == "box";
            float r = MathF.Min(z * 0.92f, high * 0.52f);
            int count = Math.Clamp((int)(m.W / (r * 2.35f)), 1, 4);
            r = MathF.Min(r, x / count * 0.96f);
            var random = m.Random("hives");
            for (int i = 0; i < count; i++)
            {
                float px = (i + 0.5f) * m.W / count - x, tall = high * (i == 0 ? 1 : random.Between(0.88f, 1)), shade = random.Between(0.88f, 1.05f);
                m.At(Geo.Place(px, seat, 0, box ? 0 : random.Around(0.15f)), () => { if (box) Box(r * 0.86f, tall, shade); else Skep(r, tall, shade); });
                m.Bump(new(px - r, seat, -r), new(px + r, seat + tall, r), !box);
            }

            void Skep(float r, float tall, float shade)
            {
                var straw = new Finish(Bands.Rope, new Vector3(1.05f, 0.90f, 0.58f) * shade);
                int coils = m.Level switch { 0 => 7, 1 => 4, _ => 2 };
                float R(float t) => r * MathF.Pow(MathF.Max(0, 1 - MathF.Pow(t, 2.6f)), 0.55f) * (0.95f + 0.05f * MathF.Sin(t * 3));
                // Every coil has the rope once from its lower to its upper edge.
                for (int k = 0; k < coils; k++)
                {
                    float a = k / (float)coils, b = (k + 1f) / coils, top = tall - 0.05f;
                    m.Always(() => m.Lathe(straw, [(R(a), a * top), (k == coils - 1 ? 0.028f : R(b), b * top)], 10));
                }
                m.Lathe(straw.Shade(0.9f), [(0.028f, tall - 0.055f), (0.034f, tall - 0.02f), (0, tall)], 6, crease: 90);
                // The way in, with a little board to land on.
                float w = r * 0.17f, h = tall * 0.11f, at = R(0.1f) * 1.0f + 0.004f;
                m.Face(new(Bands.Soot, Vector3.One * 0.7f), new(-w, 0.004f, at), new(w, 0.004f, at), new(w * 0.7f, h, at), new(-w * 0.7f, h, at));
            }

            void Box(float half, float tall, float shade)
            {
                float roof = 0.035f, body = tall - roof - 0.05f;
                m.Always(() => m.Block(m.Boards.Shade(shade), new(-half, 0, -half), new(half, body, half), 0.008f, Edges.AlongY, Faces.Bottom, 0));
                m.Always(() => m.Block(m.Boards.Shade(shade * 0.8f), new(-half * 1.12f, body, -half * 1.12f), new(half * 1.12f, body + roof, half * 1.12f), 0.006f, Edges.Top, Faces.None, 0, p => p with { Y = p.Y + 0.05f * (1 - p.Z / (half * 1.12f)) / 2 }));
                m.Block(m.Wood.Shade(shade), new(-half * 1.02f, body * 0.5f, -half * 1.02f), new(half * 1.02f, body * 0.5f + 0.022f, half * 1.02f), 0, Edges.None, Faces.None, 0);
                float w = half * 0.45f;
                m.Face(new(Bands.Soot, Vector3.One * 0.7f), new(-w, 0.006f, half + 0.002f), new(w, 0.006f, half + 0.002f), new(w, 0.026f, half + 0.002f), new(-w, 0.026f, half + 0.002f));
            }
        },
    };
}
