using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>For a night in the wild.</summary>
internal static class Camp
{
    private static readonly Era[] Eras = [Era.Fantasy, Era.Medieval];
    private static Finish Strapping => new(Bands.Leather, new(0.48f, 0.44f, 0.42f));

    /// <summary>A rolled blanket along X, tied twice.</summary>
    private static void Roll(Maker m, Finish cloth, Vector3 at, float half, float r, bool tied = true)
        => m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(at), () =>
        {
            float strap = tied ? r * 0.05f : 0, body = r - strap;
            m.Always(() => m.Lathe(cloth, [(body * 0.94f, -half), (body, -half * 0.93f), (body, half * 0.93f), (body * 0.94f, half)], 10, crease: 60, top: true, bottom: true));
            // The layers show at its ends.
            if (m.Close)
                Maker.Sides(s =>
                {
                    foreach (var (size, shade, k) in ((float, float, int)[])[(0.76f, 0.55f, 1), (0.60f, 1.1f, 2), (0.40f, 0.55f, 3), (0.24f, 1.1f, 4)])
                        m.Face(cloth.Shade(shade), [.. Enumerable.Range(0, 7).Select(i => { float a = s * MathF.Tau * i / 7; return new Vector3(MathF.Sin(a) * body * size, s * (half + 0.0006f * k), MathF.Cos(a) * body * size); })]);
                });
            if (tied) Maker.Sides(s => m.Lathe(Strapping, [(r, s * half * 0.52f - r * 0.16f), (r, s * half * 0.52f + r * 0.16f)], 10));
        });

    public static readonly PropType Bedroll = new("bedroll", "Bedroll", Category.Camp)
    {
        About = "Laid out, with the head at the back, or rolled up and tied. If nobody chooses, a place that is not much deeper than wide gets the roll.",
        Size = new(0.75f, 0.16f, 1.9f), Min = new(0.3f, 0.08f, 0.1f), Max = new(1.6f, 0.6f, 2.4f), Budget = 230, Eras = Eras, Aliases = ["sleeping_bag"], Mounts = [Mount.Floor, Mount.Surface],
        Settings = [Setting.Choice("pose", "It is", new("laid", "Laid out"), new("rolled", "Rolled up")), Common.Cloth],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2;
            if (m.IsOpen("pose") ? m.D < m.W * 1.3f : m.Choice("pose") == "rolled")
            {
                float r = MathF.Min(m.H, m.D) / 2;
                Roll(m, m.Cloth, new(0, r, 0), x, r);
                return;
            }
            float pad = m.H * 0.34f, inner = x - 0.014f, pillow = m.H * 0.40f;
            m.Always(() => m.Block(m.Burlap, new(-inner, 0, -z), new(inner, pad, z - 0.012f), pad * 0.4f, Edges.Top | Edges.AlongY, Faces.Bottom, 2));
            // Whatever is at hand makes a pillow.
            Roll(m, m.Linen, new(0, pad + pillow * 0.72f, -z + pillow * 1.1f), inner * 0.84f, pillow * 0.75f, false);
            Beds.Cover(m, x, -z + m.D * 0.24f, z, pad, 0.01f);
            m.Use("sleep", new(0, pad, 0), Vector3.UnitZ);
        },
    };

    /// <summary>Both sides of one thin sheet.</summary>
    internal static void Double(Maker m, Finish f, int across, int up, Vector2 size, Func<float, float, Vector3> shape, bool hay = false)
        => m.Always(() => { m.Sheet(f, across, up, size, shape, mesh: hay); m.Sheet(f.Shade(0.78f), across, up, size, (u, v) => shape(1 - u, v), mesh: hay); });

    internal static void Double(Maker m, Finish f, params Vector3[] corners) { m.Face(f, corners); m.Face(f.Shade(0.78f), [.. corners.Reverse()]); }

    public static readonly PropType LeanTo = new("lean_to", "Lean-to", Category.Camp)
    {
        About = "A roof on the ground, high in front and open there. A bedroll fits below it.",
        Size = new(2.6f, 1.75f, 2.1f), Min = new(1.4f, 1.0f, 1.1f), Max = new(5.0f, 2.8f, 4.0f), Budget = 380, Eras = Eras, Aliases = ["shelter", "lean_shack"],
        Settings =
        [
            Setting.Choice("roof", "Roof", new("boughs", "Green boughs"), new("thatch", "Straw"), new("canvas", "Cloth"), new("planks", "Boards", 0.3f)), Setting.Switch("sides", "Closed sides", true), Common.Cloth, Common.Wood,
        ],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, pole = 0.05f, front = z - m.D * 0.10f, ridge = m.H - 0.10f, px = x - 0.16f;
            string kind = m.Choice("roof");
            var bark = new Finish(Bands.Wood, new(0.66f, 0.58f, 0.51f), Bands.EndGrain);
            var cover = kind switch { "thatch" => Farm.Hay(m), "canvas" => m.Cloth, "planks" => m.Boards, _ => new Finish(Bands.Hay, Vector3.Lerp(new(0.60f, 0.84f, 0.42f), new(0.80f, 0.68f, 0.40f), m.Wear * 0.8f)) };
            // The roof as a plane: from the ground at the back up over the pole and a little beyond.
            Vector3 low = new(0, 0.03f, -z + 0.04f), high = new(0, m.H - 0.035f, z - 0.02f), way = high - low, up = Geo.Normal(Vector3.Cross(Vector3.UnitX, -way));
            if (up.Y < 0) up = -up;
            float On(float at) => Geo.Lerp(low.Y, high.Y, (at - low.Z) / way.Z);
            Vector3 P(float across, float t, float over = 0) => low + way * t + up * over + new Vector3(across, 0, 0);

            float under = On(front) - 0.05f;
            Maker.Sides(s =>
            {
                m.Always(() => m.Tube(bark, [new(s * px, 0, front), new(s * (px - 0.03f), under - pole, front)], pole, 6, 0.85f));
                // The fork that the pole lies in.
                if (m.Close) Maker.Sides(t => m.Beam(bark, new(s * (px - 0.03f), under - pole * 2.4f, front), new(s * (px - 0.03f), under + pole * 0.6f, front + t * 0.075f), Vector3.UnitX, 0.045f, 0.04f));
                m.Bump(new(s * px - pole, 0, front - pole), new(s * px + pole, under, front + pole));
            });
            m.Always(() => m.Tube(bark, [new(-x, under, front), new(x, under + 0.01f, front)], pole * 0.85f, 6, 0.85f, true));
            int rafters = Math.Clamp((int)(m.W / 0.65f), 2, 5);
            for (int i = 0; i <= rafters; i++) { float at = Geo.Lerp(-px, px, i / (float)rafters); m.Tube(bark, [P(at, 0, -0.024f), P(at, 0.99f, -0.024f)], 0.026f, 4, 0.8f); }

            if (kind == "planks")
            {
                var random = m.Random("roof");
                const int boards = 7;
                for (int i = 0; i < boards; i++)
                {
                    // Each lies on the one below it.
                    float t0 = i / (float)boards, t1 = (i + 1.16f) / boards, l = random.Next() * 0.06f, r = random.Next() * 0.06f;
                    m.Always(() => m.Beam(m.Wood.Shade(random.Between(0.82f, 1.05f)), P(-x + l, (t0 + MathF.Min(t1, 1)) / 2, 0.012f), P(x - r, (t0 + MathF.Min(t1, 1)) / 2, 0.012f), up, way.Length() * (MathF.Min(t1, 1) - t0), 0.022f, 0, Edges.None, Faces.None));
                }
            }
            else if (kind == "canvas") Double(m, cover, 5, 4, new(m.W, way.Length()), (u, v) => P(Geo.Lerp(x, -x, u) * 0.98f, v, 0.012f - 0.05f * MathF.Sin(v * MathF.PI) * MathF.Pow(MathF.Sin(u * rafters * MathF.PI), 2)));
            else
            {
                // Rows from the ground up, ragged at their lower edge.
                const int rows = 4;
                for (int i = 0; i < rows; i++)
                {
                    float t0 = i / (float)rows, t1 = MathF.Min(1, (i + 1.25f) / rows);
                    int k = i;
                    Double(m, cover.Shade(0.86f + 0.07f * (i % 3)), 8, 1, new(m.W, way.Length() * (t1 - t0)), (u, v) =>
                    {
                        float ragged = v < 0.5f ? Rng.At(new(MathF.Round(u * 8), k, 0), 5) : 0;
                        return P(Geo.Lerp(x, -x, u), Geo.Lerp(t0 + (k == 0 ? 0 : (ragged - 0.6f) * 0.10f), t1, v), v < 0.5f ? 0.045f - (k == 0 ? 0.03f : 0) : 0.006f);
                    }, true);
                }
            }
            if (m.On("sides"))
                Maker.Sides(s =>
                {
                    Vector3 a = new(s * (px + 0.03f), 0.005f, low.Z + 0.03f), b = new(s * (px + 0.03f), 0.005f, front), c = b with { Y = On(front) - 0.03f };
                    if (s < 0) Double(m, cover, a, b, c); else Double(m, cover, b, a, c);
                });
            m.Holds(new(0, 0, -z * 0.05f), px * 1.8f, m.D * 0.62f, m.H * 0.35f);
            for (int i = 0; i < 3; i++) { float t = i / 3f; m.Bump(new(-x, low.Y + way.Y * t, low.Z + way.Z * t), new(x, low.Y + way.Y * (t + 0.334f), low.Z + way.Z * (t + 0.334f))); }
        },
    };

    public static readonly PropType Tent = new("tent", "Tent", Category.Camp)
    {
        About = "Cloth over two poles, held by ropes. Its door is in front.",
        Size = new(2.0f, 1.55f, 2.7f), Min = new(1.2f, 0.9f, 1.6f), Max = new(4.0f, 2.8f, 5.0f), Budget = 410, Eras = Eras, Settings = [Setting.Choice("door", "Door", new("open", "Open"), new("closed", "Closed")), Common.Cloth, Common.Wood],
        Make = m =>
        {
            float x = m.W / 2 - 0.05f, z = m.D / 2 - m.D * 0.13f, top = m.H - 0.10f, pole = 0.03f;
            Vector2 slope = new(m.D, MathF.Sqrt(top * top + x * x));
            Maker.Sides(s => Double(m, m.Cloth, 4, 4, slope, (u, v) =>
            {
                float sag = 0.05f * MathF.Sin(v * MathF.PI) * (0.4f + 0.6f * MathF.Sin(u * MathF.PI)) * m.H;
                return new(s * (Geo.Lerp(x, 0.012f, v) - sag), top * v - (v > 0.99f ? 0.03f * MathF.Sin(u * MathF.PI) : 0), s * Geo.Lerp(z, -z, u));
            }));
            // Its ends follow the sagging sides.
            Vector3 Side(int s, float v, float at) => new(s * (Geo.Lerp(x, 0.012f, v) - 0.02f * MathF.Sin(v * MathF.PI) * m.H), top * v, at);
            foreach (float v in (float[])[0, 0.5f]) Double(m, m.Cloth.Shade(0.95f), Side(1, v, -z), Side(-1, v, -z), Side(-1, v + 0.5f, -z), Side(1, v + 0.5f, -z));
            bool open = m.Choice("door") == "open";
            Maker.Sides(s =>
            {
                Vector3 hem = open ? new(s * x * 0.50f, 0.01f, z + m.D * 0.05f) : new(s * 0.006f, 0.01f, z + 0.012f);
                // Two flat halves, because the edge along the side is hollow.
                foreach (Vector3[] half in (Vector3[][])[[Side(s, 0.5f, z), Side(s, 1, z), hem], [Side(s, 0, z), Side(s, 0.5f, z), hem]])
                    Double(m, m.Cloth.Shade(0.95f), s < 0 ? [half[0], half[2], half[1]] : half);
                // Poles, ropes and pegs.
                float at = s * (z + pole * 0.6f), peg = s * (m.D / 2 - 0.03f);
                m.Always(() => m.Beam(m.Wood, new(0, 0, at), new(0, m.H, at), Vector3.UnitZ, pole * 1.4f, pole * 1.4f, 0.006f, Edges.AlongX, Faces.Left, 0.8f));
                m.Tube(m.Rope, [new(0, m.H - 0.05f, at + s * pole * 0.8f), new(0, 0.10f, peg)], 0.010f, 4);
                m.Beam(m.Wood, new(0, 0, peg), new(0, 0.12f, peg + s * 0.012f), Vector3.UnitZ, 0.03f, 0.03f, 0, Edges.None, Faces.Left);
                foreach (float t in (float[])[-0.94f, 0.94f]) m.Beam(m.Wood, new(s * (x + 0.02f), 0, t * z), new(s * (x + 0.032f), 0.09f, t * z), Vector3.UnitZ, 0.028f, 0.028f, 0, Edges.None, Faces.Left);
            });
            m.Face(m.Burlap.Shade(0.7f), new(-x * 0.97f, 0.006f, z), new(x * 0.97f, 0.006f, z), new(x * 0.97f, 0.006f, -z), new(-x * 0.97f, 0.006f, -z));
            m.Holds(new(0, 0.006f, 0), x * 1.4f, z * 1.8f, top * 0.4f);
            Maker.Sides(s => m.Bump(new(s > 0 ? x * 0.55f : -x, 0, -z), new(s > 0 ? x : -x * 0.55f, top * 0.5f, z)));
            m.Bump(new(-x * 0.55f, top * 0.5f, -z), new(x * 0.55f, top, z));
            m.Bump(new(-x, 0, -z - 0.03f), new(x, top * 0.5f, -z + 0.03f));
        },
    };

    public static readonly PropType Backpack = new("backpack", "Backpack", Category.Camp)
    {
        About = "Standing on its own. Its straps are at the back.",
        Size = new(0.44f, 0.62f, 0.34f), Min = new(0.22f, 0.3f, 0.16f), Max = new(0.8f, 1.1f, 0.6f), Budget = 510, Eras = Eras, Aliases = ["rucksack", "pack"], Mounts = [Mount.Floor, Mount.Surface],
        Settings = [Setting.Choice("made", "Made of", new("leather", "Leather", 0.2f), new("sackcloth", "Sackcloth", 0, 0.6f)), Setting.Switch("bedroll", "Bedroll on top", true), Common.Cloth, Common.Metal],
        Make = m =>
        {
            bool roll = m.On("bedroll");
            float r = MathF.Min(m.H * 0.13f, m.D * 0.24f), high = m.H - (roll ? r * 1.85f : 0), x = m.W * 0.40f, back = -m.D * 0.36f, front = m.D * 0.38f, middle = (back + front) / 2, deep = (front - back) / 2;
            var bag = m.Choice("made") == "leather" ? new Finish(Bands.Leather, new(0.72f, 0.68f, 0.62f)) : m.Burlap;
            // Between round and square, and full at the bottom.
            Vector3 Fat(Vector3 p)
            {
                float a = MathF.Atan2(p.X, p.Z), corner = MathF.Pow(MathF.Pow(MathF.Abs(MathF.Sin(a)), 4) + MathF.Pow(MathF.Abs(MathF.Cos(a)), 4), -0.25f);
                return new(p.X * corner * x, p.Y * high, middle + p.Z * corner * deep);
            }
            m.Always(() => m.Lathe(bag, [(0.80f, 0), (1, 0.10f), (0.99f, 0.45f), (0.88f, 0.86f), (0.66f, 0.97f), (0, 0.975f)], 12, true, 70, warp: Fat));
            // The flap comes over from the back and hangs down in front.
            Vector3[] over = [new(0, high * 0.56f, front + 0.012f), new(0, high * 0.80f, front * 0.98f + 0.004f), new(0, high * 0.96f, front * 0.70f), new(0, high, middle), new(0, high * 0.90f, back * 0.97f)];
            var flap = bag.Shade(0.82f);
            m.Always(() => m.Sheet(flap, 3, 4, new(x * 2, high * 0.9f), (u, v) =>
            {
                float side = u * 2 - 1, wide = x * (v < 0.1f ? 0.80f : 0.94f);
                var p = over[(int)MathF.Round(v * 4)];
                return new(side * wide, p.Y - (MathF.Abs(side) > 0.9f ? high * 0.03f : 0), p.Z - (MathF.Abs(side) > 0.9f && p.Z > 0 ? deep * 0.16f : 0));
            }));
            Maker.Sides(s =>
            {
                float sx = s * x * 0.42f;
                m.Strap(Strapping, [new(sx, high * 0.90f, front * 0.92f), new(sx, high * 0.78f, front + 0.012f), new(sx, high * 0.36f, front + 0.016f)], [new(0, 0.6f, 0.8f), Vector3.UnitZ, Vector3.UnitZ], x * 0.16f, 0.004f);
                if (m.Close) m.Block(m.Metal, new(sx - x * 0.12f, high * 0.46f, front + 0.018f), new(sx + x * 0.12f, high * 0.53f, front + 0.026f), 0, Edges.None, Faces.Back);
                // Side pockets and the straps for the shoulders.
                float w = m.W / 2 - 0.004f;
                m.Block(bag.Shade(0.92f), new(s > 0 ? x * 0.9f : -w, high * 0.10f, middle - deep * 0.55f), new(s > 0 ? w : -x * 0.9f, high * 0.44f, middle + deep * 0.55f), 0.012f, Edges.All, s > 0 ? Faces.Left : Faces.Right, 1);
                m.Strap(Strapping, [new(s * x * 0.30f, high * 0.88f, back * 0.9f), new(s * x * 0.46f, high * 0.72f, -m.D * 0.48f), new(s * x * 0.62f, high * 0.36f, -m.D * 0.47f), new(s * x * 0.66f, high * 0.10f, back)], [new(0, 0.5f, -1), -Vector3.UnitZ, -Vector3.UnitZ, new(0, -0.5f, -1)], x * 0.22f, 0.005f);
            });
            m.Block(bag.Shade(0.9f), new(-x * 0.62f, high * 0.10f, front - 0.01f), new(x * 0.62f, high * 0.38f, m.D / 2 - 0.004f), 0.014f, Edges.All, Faces.Back, 0);
            if (roll) Roll(m, m.Cloth, new(0, m.H - r, middle), m.W / 2, r);
        },
    };

    public static readonly PropType Waterskin = new("waterskin", "Waterskin", Category.Camp)
    {
        About = "Lies on its side, or hangs from its strap.",
        Mounts = [Mount.Surface, Mount.Floor, Mount.Wall], Size = new(0.19f, 0.10f, 0.32f), OtherSizes = [(Mount.Wall, new(0.20f, 0.46f, 0.10f))], Min = new(0.09f, 0.045f, 0.045f), Max = new(0.4f, 0.8f, 0.7f), Budget = 170, Eras = Eras, Aliases = ["water_skin", "wineskin", "canteen"],
        Settings = [Setting.Choice("skin", "Skin", new("brown", "Brown"), new("dark", "Dark"), new("pale", "Pale"))],
        Make = m =>
        {
            bool hangs = m.Mount == Mount.Wall;
            float x = m.W / 2, length = hangs ? m.H * 0.66f : m.D, thick = (hangs ? m.D : m.H) / 2, cord = MathF.Min(0.006f, thick * 0.2f);
            var skin = new Finish(Bands.Leather, m.Choice("skin") switch { "dark" => new(0.50f, 0.46f, 0.45f), "pale" => new(0.94f, 1, 0.98f), _ => new(0.66f, 0.62f, 0.58f) });
            m.At(hangs ? Matrix4x4.CreateTranslation(0, -m.H / 2, thick) : Matrix4x4.CreateRotationX(-MathF.PI / 2) * Matrix4x4.CreateTranslation(0, thick, m.D / 2), () =>
            {
                // A bag that hangs to one side of its neck.
                m.Always(() => m.Lathe(skin, [(0, 0), (0.62f, 0.05f), (0.98f, 0.22f), (0.94f, 0.42f), (0.60f, 0.66f), (0.26f, 0.80f), (0.19f, 0.86f), (0.27f, 0.90f)], 10, true, 80,
                    warp: p => new(p.X * x + (p.Y < 0.7f ? MathF.Sin(p.Y / 0.7f * MathF.PI) * -0.02f * x : 0), p.Y * length, p.Z * thick)));
                m.Lathe(Strapping, [(0.24f * x, length * 0.83f), (0.25f * x, length * 0.88f)], 7);
                m.Always(() => m.Lathe(new(Bands.Wood, new(0.85f, 0.74f, 0.62f), Bands.EndGrain), [(0.17f * x, length * 0.89f), (0.20f * x, length * 0.94f), (0.14f * x, length)], 6, true, top: true));
                // Its strap: up to the nail, or fallen beside it.
                if (hangs) m.Tube(Strapping, [new(-x * 0.55f, length * 0.62f, 0), new(-x * 0.42f, length * 1.05f, 0), new(0, m.H - cord, 0), new(x * 0.42f, length * 1.05f, 0), new(x * 0.55f, length * 0.62f, 0)], cord, 4);
                else m.Tube(Strapping, [new(-x * 0.62f, length * 0.62f, thick * 0.1f - thick * 0.5f), new(-x * 0.88f, length * 0.80f, cord - thick), new(-x * 0.55f, length * 0.95f, cord - thick), new(-x * 0.2f, length * 0.86f, 0)], cord, 4);
            });
        },
    };

    public static readonly PropType Spit = new("cooking_spit", "Cooking spit", Category.Camp)
    {
        About = "Two forked posts and a spit that turns. It belongs over a fire, so put a fire_pit tagged campfire below it.",
        Size = new(1.35f, 0.95f, 0.36f), Min = new(0.7f, 0.5f, 0.2f), Max = new(3.0f, 1.6f, 0.8f), Budget = 430, Eras = Eras, Aliases = ["spit"],
        Settings = [Setting.Choice("meat", "On it", new("roast", "A roast"), new("birds", "Birds", 0, 0.7f), new("nothing", "Nothing", 2)), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, post = 0.026f, px = x - 0.18f * m.W / 1.35f, bar = m.H * 0.84f, r = 0.012f;
            var bark = new Finish(Bands.Wood, new(0.66f, 0.58f, 0.51f), Bands.EndGrain);
            Maker.Sides(s =>
            {
                // Nobody rams two posts in alike.
                float foot = m.Random("posts" + s).Around(m.D * 0.14f);
                m.Always(() => m.Tube(bark, [new(s * (px + 0.03f), 0, foot), new(s * px, bar - 0.05f, 0)], post, 5, 0.85f));
                Maker.Sides(t => m.Always(() => m.Beam(bark, new(s * px, bar - 0.08f, 0), new(s * px, m.H - 0.008f, t * m.D * 0.24f), Vector3.UnitX, 0.032f, 0.030f, 0, Edges.None, Faces.Left)));
            });
            m.Hinged("spit", new(0, bar, 0), Vector3.UnitX, 360, 0, () =>
            {
                m.Always(() => m.Tube(m.Iron, [new(-x, bar, 0), new(x * 0.93f, bar, 0), new(x * 0.93f, bar - 0.10f, 0), new(x, bar - 0.10f, 0)], r, 4, ends: true));
                var meat = new Finish(Bands.Clay, new(0.60f, 0.46f, 0.34f));
                string on = m.Choice("meat");
                var random = m.Random("roast");
                float fat = MathF.Min(m.D * 0.36f, m.H * 0.14f), turned = random.Next() * 6;
                void Joint(float at, float half, float thick, float turn) => m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateRotationX(turn) * Matrix4x4.CreateTranslation(at, bar, 0), () =>
                {
                    m.Always(() => m.Lathe(meat, [(thick * 0.30f, -half), (thick * 0.88f, -half * 0.72f), (thick, -half * 0.1f), (thick * 0.80f, half * 0.55f), (thick * 0.34f, half)], 8, crease: 80, top: true, bottom: true, warp: p => new(p.X, p.Y, p.Z * 0.88f)));
                    // Legs, tied to it.
                    Maker.Sides(s => m.Lathe(meat.Shade(0.9f), [(thick * 0.16f, half * 1.05f), (thick * 0.36f, half * 0.45f), (thick * 0.30f, half * 0.1f), (0, 0)], 5, crease: 80, warp: p => new(p.X + s * thick * 0.72f, half * 1.05f - p.Y + half * 0.0f, p.Z + thick * 0.30f)));
                });
                if (on == "roast") Joint(random.Around(px * 0.12f), MathF.Min(px * 0.52f, 0.32f) * random.Between(0.85f, 1), fat, turned);
                if (on == "birds") foreach (int i in (int[])[-1, 0, 1]) Joint(i * px * 0.52f, px * 0.21f, fat * 0.72f * random.Between(0.85f, 1), turned + i * 1.3f);
            });
            m.Bump(new(-x, 0, -m.D * 0.2f), new(x, m.H, m.D * 0.2f));
        },
    };
}
