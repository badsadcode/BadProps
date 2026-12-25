using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Several of a kind on one heap. Each piece is plainer than when it stands alone.</summary>
internal static class Stacks
{
    public static readonly PropType Barrels = new("barrel_stack", "Stack of barrels", Category.Storage)
    {
        About = "Lying barrels, the upper ones between the lower ones, held by wedges.",
        Size = new(1.9f, 1.2f, 0.95f), Min = new(0.7f, 0.4f, 0.4f), Max = new(4.0f, 2.6f, 2.0f), Budget = 860,
        Settings = [Casks.Hoops, Common.Wood],
        Make = m =>
        {
            // The number below and the number of rows that make the most of the place.
            var (below, rows, d) = Enumerable.Range(2, 3).SelectMany(n => Enumerable.Range(1, n).Select(k => (N: n, K: k, D: MathF.Min(m.W / n, (m.H - 0.01f) / (1 + (k - 1) * 0.87f)))))
                .Where(o => Count(o.N, o.K) <= 6).MaxBy(o => o.D * o.D * MathF.Min(m.D, o.D * 1.45f) * Count(o.N, o.K));
            float r = d / 2, length = MathF.Min(m.D, d * 1.45f), end = r * 0.84f;
            var hoop = Casks.HoopFinish(m);
            var staves = new Finish(Bands.Boards, m.Boards.Tint);
            var random = m.Random("stack");
            for (int k = 0; k < rows; k++)
                for (int i = 0; i < below - k; i++)
                {
                    Vector3 at = new((i - (below - k - 1) / 2f) * d, r + k * d * 0.866f, random.Around((m.D - length) / 2));
                    float half = length / 2, turn = random.Next();
                    m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(at), () =>
                    {
                        float R(float t) => Geo.Lerp(r - 0.005f, end, t * t);
                        m.Always(() => m.Lathe(staves.Shade(0.9f + 0.2f * turn), [(R(1), -half), (R(0.45f), -half * 0.45f), (R(0.45f), half * 0.45f), (R(1), half)], 9, true, 60, top: true, bottom: true, turn: turn));
                        foreach (float t in (float[])[-0.90f, -0.42f, 0.32f, 0.80f])
                            m.Lathe(hoop, [(R(t) + 0.004f, t * half), (R(t + 0.10f) + 0.004f, (t + 0.10f) * half)], 9, turn: turn);
                    });
                }
            Maker.Sides(s => m.Block(m.Wood, new(s * below * r - 0.10f - s * 0.10f, 0, -length * 0.3f), new(s * below * r + 0.10f - s * 0.10f, 0.12f, length * 0.3f), 0, Edges.None, Faces.Bottom, 2, p => p.Y > 0.01f ? p with { X = s * below * r } : p));
            m.Bump(new(-below * r, 0, -length / 2), new(below * r, d, length / 2));
            if (rows > 1) m.Bump(new(-(below - 1) * r, d, -length / 2), new((below - 1) * r, r * 2 + (rows - 1) * d * 0.866f, length / 2));

            static int Count(int n, int k) => k * n - k * (k - 1) / 2;
        },
    };

    public static readonly PropType Crates = new("crate_stack", "Stack of crates", Category.Storage)
    {
        Size = new(1.7f, 1.2f, 1.1f), Min = new(0.7f, 0.45f, 0.45f), Max = new(3.6f, 2.8f, 2.2f), Budget = 620, Settings = [Common.Wood],
        Make = m =>
        {
            var random = m.Random("stack");
            float low = m.H * 0.52f, high = m.H - low, big = m.W * random.Between(0.52f, 0.58f), small = m.W - big - 0.03f, side = random.Chance(0.5f) ? 1 : -1;
            // Two on the ground, a third on the bigger one, and a flat one on the smaller.
            One(-side * (m.W - big) / 2, 0, new(big, low, m.D * 0.96f), 0);
            float second = low * random.Between(0.70f, 0.86f), deep = MathF.Min(m.D * 0.9f, small * 1.2f);
            One(side * (m.W - small) / 2, 0, new(small, second, deep), 0);
            One(-side * (m.W - big) / 2, low, new(big * 0.78f, high, m.D * 0.68f), side * random.Between(0.08f, 0.2f));
            One(side * (m.W - small) / 2, second, new(small * 0.8f, MathF.Min(low * 0.42f, m.H - second), deep * 0.8f), 0);

            void One(float x, float y, Vector3 size, float turn)
            {
                m.At(Geo.Place(x, y, 0, turn), () => Storage.Case(m, size, false, false, true));
                m.Bump(new(x - size.X / 2, y, -size.Z / 2), new(x + size.X / 2, y + size.Y, size.Z / 2));
            }
        },
    };

    public static readonly PropType SackStack = new("sack_stack", "Stack of sacks", Category.Storage)
    {
        About = "Full sacks lying in layers, like bricks.",
        Size = new(1.66f, 0.82f, 1.04f), Min = new(0.6f, 0.2f, 0.4f), Max = new(3.2f, 1.6f, 2.0f), Budget = 760, Settings = [],
        Make = m =>
        {
            int layers = Math.Clamp((int)MathF.Round(m.H / 0.27f), 1, 3), along = Math.Clamp((int)MathF.Round(m.W / 0.8f), 1, 2), deep = Math.Clamp((int)MathF.Round(m.D / 0.48f), 1, 2);
            float thick = m.H / layers, length = m.W / along, wide = m.D / deep;
            var random = m.Random("sacks");
            if (m.Level == 2)
            {
                for (int k = 0; k < layers; k++) { float part = 1 - k * 0.08f; m.Block(m.Burlap, new(-m.W / 2 * part, k * thick, -m.D / 2 * part), new(m.W / 2 * part, (k + 1) * thick, m.D / 2 * part), 0, Edges.None, Faces.Bottom, 0); }
                return;
            }
            for (int k = 0; k < layers; k++)
                for (int i = 0; i < along; i++)
                    for (int j = 0; j < deep; j++)
                    {
                        // The top is not full, and every layer is a little narrower.
                        if (k == layers - 1 && layers > 1 && (i + j) % 2 == 1) continue;
                        float shrink = 1 - k * 0.055f;
                        Vector3 at = new((i - (along - 1) / 2f) * length * shrink, k * thick, (j - (deep - 1) / 2f) * wide * shrink);
                        LyingSack(m, random, at, new(length * 0.475f * shrink, thick, wide * 0.465f * shrink), random.Chance(0.5f) ? 0 : MathF.PI);
                    }
            m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, thick * MathF.Max(1, layers - 1), m.D / 2));
        },
    };

    /// <summary>A full sack on its side, along X before it is turned.</summary>
    /// <remarks>From afar whoever stacks them shows one block instead.</remarks>
    /// <param name="half">Half its length, its whole height and half its width.</param>
    internal static void LyingSack(Maker m, Rng random, Vector3 at, Vector3 half, float turn)
    {
        if (m.Level == 2) return;
        float length = half.X * random.Between(0.94f, 1), phase = random.Next() * 6;
        var tint = m.Burlap with { Tint = Vector3.Lerp(new(1, 0.93f, 0.82f), new(0.80f, 0.76f, 0.70f), random.Next()) };
        m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateTranslation(at), () => m.Always(() => m.Lathe(tint,
            [(0.55f, -1), (0.98f, -0.70f), (1, 0.35f), (0.74f, 0.74f), (0.20f, 0.88f), (0.36f, 1)], 8, crease: 80, bottom: true, warp: p =>
            {
                // Broad and low, flat where it lies. In here X is up and down.
                float up = -p.X, high = 0.5f + 0.5f * MathF.Sign(up) * MathF.Pow(MathF.Abs(up), 0.75f), belly = 0.95f + 0.05f * MathF.Sin(p.Y * 4 + phase);
                return new(-Math.Clamp(high * half.Y * (up > 0 ? belly : 1), 0, half.Y), p.Y * length, p.Z * half.Z * belly);
            })));
    }

    public static readonly PropType ClayJars = new("clay_jars", "Clay jars", Category.Storage)
    {
        About = "A big one, smaller ones around it.",
        Size = new(1.17f, 0.8f, 0.92f), Min = new(0.35f, 0.25f, 0.25f), Max = new(2.4f, 1.6f, 2.0f), Budget = 760, Aliases = ["jars"], Mounts = [Mount.Floor, Mount.Surface],
        Settings = [Setting.Number("count", "How many", 4, 1, 5, 1), Setting.Choice("ware", "Made of", new("clay", "Bare clay", 0, 0.7f), new("green", "Green glaze", 0.6f), new("blue", "Blue glaze", 0.7f))],
        Make = m =>
        {
            var random = m.Random("jars");
            int count = (int)m.Number("count");
            float r = MathF.Min(MathF.Min(m.W * (count > 1 ? 0.27f : 0.48f), m.D * (count > 1 ? 0.33f : 0.48f)), m.H * 0.5f), side = random.Chance(0.5f) ? 1 : -1, x = m.W / 2, z = m.D / 2;
            var ware = m.Choice("ware") switch { "green" => new Finish(Bands.Glaze, new(0.36f, 0.52f, 0.36f)), "blue" => new(Bands.Glaze, new(0.33f, 0.46f, 0.64f)), _ => m.Clay };
            // The big one in a corner at the back, the others along the other side and in front.
            var places = new (float X, float Z, float R, bool Tall)[] { count > 1 ? (-side * (x - r), -z + r, 1, false) : (0, 0, 1, false), (side * (x - r * 0.84f), -z + r * 0.86f, 0.80f, true), (side * (x - r * 0.72f), z - r * 0.72f, 0.66f, false), (-side * (x - r * 1.25f), z - r * 0.56f, 0.52f, true), (side * r * 0.30f, z - r * 0.44f, 0.40f, false) };
            for (int i = 0; i < count; i++)
            {
                var (px, pz, size, tall) = places[i];
                float radius = r * size, high = MathF.Min(m.H * (i == 0 ? 1 : 0.94f), radius * (tall ? 3.0f : 2.3f)) * (i == 0 ? 1 : random.Between(0.9f, 1));
                m.Pot(ware.Shade(random.Between(0.82f, 1.05f)), new(px, 0, pz), radius * (tall ? 0.95f : 1), high, tall ? Tableware.Amphora : Tableware.Jar, 9, 0, 0, random.Next() * 6);
                m.Bump(new(px - radius, 0, pz - radius), new(px + radius, high, pz + radius), true);
            }
        },
    };

    public static readonly PropType FishCrates = new("fish_crates", "Crates of fish", Category.Harbour)
    {
        About = "A pile, with fish in the uppermost one.",
        Size = new(0.94f, 0.6f, 0.69f), Min = new(0.4f, 0.24f, 0.3f), Max = new(1.6f, 1.4f, 1.2f), Budget = 700, Settings = [Setting.Switch("fish", "Fish in it", true), Common.Wood],
        Make = m =>
        {
            int count = Math.Clamp((int)MathF.Round(m.H / 0.2f), 2, 4);
            var random = m.Random("pile");
            float high = m.H / count;
            Vector3 size = new(m.W * 0.90f, high, m.D * 0.88f);
            for (int i = 0; i < count; i++)
            {
                float turn = random.Around(0.05f), dx = random.Around(m.W * 0.02f), dz = random.Around(m.D * 0.02f);
                bool top = i == count - 1;
                m.At(Geo.Place(dx, i * high, dz, turn), () => Harbour.Box(m, size, m.On("fish"), !top));
            }
        },
    };

    public static readonly PropType LobsterPots = new("lobster_pots", "Lobster pots", Category.Harbour)
    {
        About = "Two beside each other and one on top of them.",
        Size = new(1.11f, 0.72f, 0.88f), Min = new(0.5f, 0.34f, 0.4f), Max = new(2.0f, 1.4f, 1.7f), Budget = 700, Settings = [Common.Wood],
        Make = m =>
        {
            var random = m.Random("pots");
            float high = m.H * 0.53f, deep = m.D * 0.485f, length = m.W * 0.90f;
            Maker.Sides(s => m.At(Geo.Place(s * m.W * 0.045f, 0, s * (m.D - deep) / 2), () => Harbour.Pot(m, new(length, high, deep), false, true)));
            m.At(Geo.Place(0, m.H - high, random.Around(m.D * 0.03f), random.Between(-0.12f, 0.12f)), () => Harbour.Pot(m, new(length * 0.96f, high, deep), true, true));
        },
    };

    public static readonly PropType Woodpile = new("woodpile", "Woodpile", Category.Yard)
    {
        About = "Firewood between two posts: round and split logs, their ends in front.",
        Size = new(2.1f, 1.1f, 0.85f), Min = new(0.6f, 0.4f, 0.3f), Max = new(5.0f, 2.0f, 1.4f), Budget = 680, Settings = [Setting.Number("full", "How full", 0.9f, 0.3f, 1, 0.05f), Common.Wood], Aliases = ["firewood"],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, post = MathF.Min(0.09f, m.W * 0.06f), inner = x - post, high = m.H * 0.94f * m.Number("full");
            Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s > 0 ? x - post : -x, 0, -post / 2), new(s > 0 ? x : -x + post, m.H, post / 2), 0.01f, Edges.Top, Faces.Bottom, 1)));
            m.Bump(new(-x, 0, -z), new(x, high, z));
            // As thick as they need to be for the pile to have some forty of them.
            float r = MathF.Max(0.045f, MathF.Sqrt(inner * 2 * high / (42 * 3.5f)));
            int across = Math.Max(2, (int)(inner / r)), rows = Math.Max(1, (int)((high - r * 2) / (r * 1.76f) + 1.02f));
            r = inner / across;
            if (m.Level > 0)
            {
                // From further away the ends are only painted.
                float top = r * 2 + (rows - 1) * r * 1.76f - r * 0.4f, end = z - 0.02f;
                m.Always(() => m.Block(new(Bands.Wood, new(0.62f, 0.54f, 0.48f)), new(-inner, 0, -end), new(inner, top, end), 0, Edges.None, Faces.Bottom | Faces.Front | Faces.Back, 2));
                var ends = new Finish(Bands.EndGrain, new(0.95f, 0.88f, 0.80f));
                m.Face(ends, new(-inner, 0, end), new(inner, 0, end), new(inner, top, end), new(-inner, top, end));
                m.Face(ends, new(inner, 0, -end), new(-inner, 0, -end), new(-inner, top, -end), new(inner, top, -end));
                return;
            }
            var random = m.Random("logs");
            var bark = new Finish(Bands.Wood, new(0.62f, 0.54f, 0.48f), Bands.EndGrain);
            var split = new Finish(Bands.Wood, m.Wood.Tint * 1.15f, Bands.EndGrain);
            for (int k = 0; k < rows; k++)
                for (int i = 0; i < across - k % 2; i++)
                {
                    float roll = random.Next(), turn = random.Next() * 6, half = z * random.Between(0.90f, 0.985f), slip = random.Around(z - half);
                    if (k == rows - 1 && rows > 1 && random.Chance(0.25f)) continue;
                    int sides = roll < 0.45f ? 6 : roll < 0.75f ? 4 : 3;
                    float px = -inner + r * (1 + 2 * i + k % 2), py = r + k * r * 1.76f;
                    // Split ones have corners, which reach into the gaps.
                    float size = r * (sides == 6 ? 1.0f : 1.06f);
                    m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(px, py, slip), () => m.Lathe((sides == 6 ? bark : split).Shade(0.85f + 0.3f * roll), [(size, -half), (size, half)], sides, true, facets: sides < 6, top: true, bottom: true, turn: turn,
                        warp: p => new(Math.Clamp(p.X, -inner - px, inner - px), p.Y, MathF.Min(p.Z, py))));
                }
        },
    };

    public static readonly PropType Timber = new("timber_stack", "Stack of timber", Category.Yard)
    {
        About = "Squared beams on two sleepers.",
        Size = new(4.1f, 0.86f, 1.1f), Min = new(0.8f, 0.25f, 0.4f), Max = new(8.0f, 2.0f, 2.4f), Budget = 180, Aliases = ["beams"], Settings = [Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, sleeper = MathF.Min(0.12f, m.H * 0.16f), room = m.H - sleeper;
            int rows = room < m.D * 0.35f ? 1 : room < m.D * 0.55f ? 2 : 3, below = rows + 1;
            float thick = MathF.Min(room / rows, m.D / below) * 0.985f, wide = m.D / below;
            var random = m.Random("beams");
            Maker.Sides(s => m.Block(m.Wood.Shade(0.75f), new(s * x * 0.6f - sleeper * 0.6f, 0, -m.D * 0.48f), new(s * x * 0.6f + sleeper * 0.6f, sleeper, m.D * 0.48f), 0, Edges.None, Faces.Bottom, 2));
            for (int k = 0; k < rows; k++)
                for (int i = 0; i < below - k; i++)
                {
                    float half = x * random.Between(0.93f, 1), slip = random.Around(x - half), z = (i - (below - k - 1) / 2f) * wide, y = sleeper + k * room / rows, w = wide * random.Between(0.44f, 0.485f);
                    m.Always(() => m.Block(m.Wood.Shade(0.9f + 0.2f * random.Next()), new(slip - half, y, z - w), new(slip + half, y + thick, z + w), 0.014f, Edges.AlongX, Faces.None, 0));
                }
            m.Bump(new(-x, 0, -m.D / 2), new(x, sleeper + room / rows, m.D / 2));
            if (rows > 1) m.Bump(new(-x, sleeper + room / rows, -m.D * 0.36f), new(x, m.H, m.D * 0.36f));
        },
    };
}
