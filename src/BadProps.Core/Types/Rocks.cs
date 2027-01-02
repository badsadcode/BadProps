using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Broken stone and ore, loose or in something.</summary>
internal static class Rocks
{
    internal static readonly ChoiceSetting Ore = Setting.Choice("ore", "Ore", new("copper", "Copper"), new("tin", "Tin"), new("iron", "Iron"), new("silver", "Silver", 0.7f), new("gold", "Gold", 0.8f), new("coal", "Coal", 2), new("rock", "Plain rock", 2));

    /// <summary>The stone around an ore, and what shines in it.</summary>
    private static (Finish Dull, Finish Bright) Look(Maker m, string ore) => ore switch
    {
        "copper" => (new(Bands.Stone, new(0.62f, 0.48f, 0.38f)), new(Bands.Stone, new(0.27f, 0.47f, 0.38f))),
        "tin" => (new(Bands.Stone, new(0.52f, 0.50f, 0.52f)), new(Bands.Glaze, new(0.12f, 0.10f, 0.10f))),
        "iron" => (new(Bands.Stone, new(0.50f, 0.33f, 0.25f)), new(Bands.Stone, new(0.30f, 0.20f, 0.17f))),
        "silver" => (new(Bands.Stone, new(0.50f, 0.52f, 0.56f)), new(Bands.Metal, new(0.86f, 0.88f, 0.92f))),
        "gold" => (new(Bands.Stone, new(0.80f, 0.76f, 0.70f)), new(Bands.Metal, new(1, 0.72f, 0.22f))),
        "coal" => (new(Bands.Soot, new(1.0f, 1.0f, 1.1f)), new(Bands.Glaze, new(0.05f, 0.05f, 0.06f))),
        _ => (m.Stone, m.Stone.Shade(0.8f)),
    };

    /// <summary>One broken stone, about as high as <paramref name="r"/>.</summary>
    internal static void Rock(Maker m, Finish f, Vector3 at, float r, float turn, float high = 1)
        => m.At(Geo.Place(at, turn), () => m.Lathe(f, [(r, 0), (r * 0.80f, r * 0.62f * high), (0, r * 0.95f * high)], 5, crease: 5, facets: true, warp: p => new(p.X * (0.92f + 0.08f * MathF.Sin(p.Z * 9 / r)), p.Y * (1 + 0.16f * p.X / r), p.Z * 0.82f)));

    /// <summary>A heap with single stones on it, inside a box twice as wide and deep as <paramref name="half"/>.</summary>
    /// <param name="square">0 is round, 1 fills the corners, as in a crate.</param>
    /// <param name="full">How much of the height the heap fills at its rim.</param>
    internal static void Pile(Maker m, Vector3 at, Vector3 half, string ore, int stones, float square = 0, float full = 0)
    {
        var (dull, bright) = Look(m, ore);
        Pile(m, at, half, dull.Band == Bands.Soot ? dull : new Finish(Bands.Rubble, dull.Tint * 0.95f), dull, bright, stones, square, full);
    }

    /// <summary>The same of anything: <paramref name="ground"/> is the heap, and the stones on it are of the other two.</summary>
    internal static void Pile(Maker m, Vector3 at, Vector3 half, Finish ground, Finish dull, Finish bright, int stones, float square = 0, float full = 0)
    {
        var random = m.Random("pile" + at);
        float roll = random.Next() * 6, one = MathF.Min(half.X, half.Z), peak = half.Y * 0.86f;
        float High(float far) => Geo.Lerp(far < 0.55f ? Geo.Lerp(1, 0.68f, far / 0.55f) : Geo.Lerp(0.68f, 0, (far - 0.55f) / 0.45f), 1, full) * peak;
        Vector3 Out(float a, float far)
        {
            float corner = Geo.Lerp(1, 1 / MathF.Max(MathF.Abs(MathF.Sin(a)), MathF.Abs(MathF.Cos(a))), square), rough = square > 0.9f ? 1 : 0.94f + 0.05f * MathF.Sin(a * 3 + roll);
            return new(MathF.Sin(a) * far * corner * rough * half.X, High(far), MathF.Cos(a) * far * corner * rough * half.Z);
        }
        m.At(at.X, at.Y, at.Z, () =>
        {
            if (m.Level == 2 && square > 0.9f)
            {
                // From afar a pyramid that still reaches into the corners.
                for (int i = 0; i < 4; i++) { float a = MathF.PI * (i / 2f + 0.25f); m.Face(ground, Out(a, 1), Out(a + MathF.PI / 2, 1), new(0, peak, 0)); }
                return;
            }
            // Eight sides, always, have a point in every corner.
            m.Always(() => m.Lathe(ground, [(1, 0), (0.55f, 0.68f), (0, 1)], square > 0.9f ? 8 : 10, crease: 80, heap: true, open: square > 0.9f ? (_, _) => false : null, warp: p => Out(MathF.Atan2(p.X, p.Z), MathF.Sqrt(p.X * p.X + p.Z * p.Z))));
            if (m.Level == 2) return;
            for (int i = 0; i < stones; i++)
            {
                float size = one * random.Between(0.19f, 0.33f), a = i * 2.4f + random.Around(0.4f), far = MathF.Sqrt((i + 0.4f) / stones) * 0.92f, turn = random.Next() * 6;
                var f = (random.Next() < 0.42f ? bright : dull).Shade(random.Between(0.72f, 0.96f));
                if (m.Level == 1 && i % 2 == 1) continue;
                var p = Out(a, far);
                float y = Math.Clamp(p.Y - size * 0.3f, 0, MathF.Max(0, half.Y - size * 1.12f));
                m.Always(() => Rock(m, f, new(Math.Clamp(p.X, size - half.X, half.X - size), y, Math.Clamp(p.Z, size - half.Z, half.Z - size)), size, turn));
            }
        });
    }

    public static readonly PropType OreHeap = new("ore_heap", "Heap of ore", Category.Mining)
    {
        About = "Copper ore is green, tin black, iron rusty.",
        Size = new(1.5f, 0.75f, 1.3f), Min = new(0.4f, 0.2f, 0.4f), Max = new(5.0f, 2.5f, 5.0f), Budget = 360, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["ore_pile"], Settings = [Ore],
        Make = m =>
        {
            Pile(m, default, new(m.W / 2, m.H, m.D / 2), m.Choice("ore"), 22);
            m.Bump(new(-m.W * 0.4f, 0, -m.D * 0.4f), new(m.W * 0.4f, m.H * 0.6f, m.D * 0.4f));
        },
    };

    public static readonly PropType OreCrate = new("ore_crate", "Ore to carry", Category.Mining)
    {
        About = "In a crate, a basket or a tub, small enough for two hands.",
        Size = new(0.62f, 0.42f, 0.46f), Min = new(0.25f, 0.18f, 0.22f), Max = new(1.4f, 1.1f, 1.2f), Budget = 370, Eras = [Era.Medieval, Era.Fantasy], Mounts = [Mount.Floor, Mount.Surface], Aliases = ["ore_basket", "ore_bucket"],
        Settings = [Setting.Choice("style", "Kept in", new("crate", "Crate"), new("basket", "Basket"), new("tub", "Tub")), Ore, Common.Wood],
        Make = m =>
        {
            string style = m.Choice("style");
            float high = m.H * 0.80f, sunk = 0.012f, r = MathF.Min(m.W, m.D) / 2;
            if (style == "crate")
            {
                Storage.Case(m, new(m.W, high, m.D), true, false);
                Pile(m, new(0, high - sunk, 0), new(m.W / 2 - 0.03f, m.H - high + sunk, m.D / 2 - 0.03f), m.Choice("ore"), 12, 1);
                return;
            }
            if (style == "basket") Baskets.Basket(m, default, r * 0.94f, high, "empty", false, 0.3f);
            else
            {
                m.Always(() => m.Lathe(m.Boards, [(r * 0.84f, 0), (r * 0.98f, high), (r * 0.88f, high), (r * 0.86f, high - sunk)], 11, true, 50));
                foreach (float t in (float[])[0.18f, 0.74f]) m.Hoop(m.Iron, r * Geo.Lerp(0.84f, 0.98f, t), high * t, r * Geo.Lerp(0.84f, 0.98f, t + 0.1f), high * (t + 0.1f), 11);
            }
            Pile(m, new(0, high - sunk, 0), new(r * 0.90f, m.H - high + sunk, r * 0.90f), m.Choice("ore"), 9);
            m.Bump(new(-r, 0, -r), new(r, high, r), true);
        },
    };

    public static readonly PropType Rubble = new("rubble", "Rubble", Category.Mining)
    {
        About = "Broken rock: in a heap, scattered, or slid down against a wall at the back.",
        Size = new(1.8f, 0.45f, 1.5f), Min = new(0.4f, 0.12f, 0.4f), Max = new(5.0f, 2.2f, 5.0f), Budget = 395, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["debris"],
        Settings = [Setting.Choice("shape", "Shape", new("heap", "Heap"), new("scattered", "Scattered"), new("bank", "Against a wall"))],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, one = MathF.Min(x, z);
            string shape = m.Choice("shape");
            var random = m.Random("rubble");
            if (shape == "heap") { Pile(m, default, new(x, m.H, z), "rock", 24); m.Bump(new(-x * 0.7f, 0, -z * 0.7f), new(x * 0.7f, m.H * 0.6f, z * 0.7f)); return; }
            bool bank = shape == "bank";
            float Surface(float px, float pz) => bank ? m.H * 0.84f * MathF.Pow((z - pz) / m.D, 1.4f) * (1 - 0.55f * px * px / (x * x)) : 0;
            if (bank)
            {
                if (m.Level == 2)
                {
                    Vector3 a = new(-x * 0.8f, 0, z), b = new(x * 0.8f, 0, z), c = new(x * 0.45f, m.H * 0.75f, -z), d = new(-x * 0.45f, m.H * 0.75f, -z);
                    var far = new Finish(Bands.Rubble, m.Stone.Tint * 0.8f);
                    m.Face(far, a, b, c, d);
                    m.Face(far, b, new(x, 0, -z), c);
                    m.Face(far, new(-x, 0, -z), a, d);
                }
                else m.Always(() => m.Sheet(new(Bands.Rubble, m.Stone.Tint * 0.8f), 6, 4, new(m.W, m.D), (u, v) =>
                {
                    float pz = Geo.Lerp(z * (0.80f + 0.2f * MathF.Sin(u * 11 + 1) * MathF.Sin(u * MathF.PI)), -z, v), px = Geo.Lerp(-x, x, u) * (0.82f + 0.18f * MathF.Sin(v * 5 + 1.2f) * MathF.Sin(v * 5 + 1.2f));
                    return new(px, u is 0 or 1 ? 0 : Surface(px, pz), pz);
                }));
                m.Bump(new(-x * 0.8f, 0, -z), new(x * 0.8f, m.H * 0.5f, -z * 0.2f));
            }
            int count = bank ? 20 : 26;
            for (int i = 0; i < count; i++)
            {
                // A few big ones, many small ones.
                float t = (i + 0.5f) / count, r = MathF.Min(one * Geo.Lerp(0.30f, 0.07f, MathF.Sqrt(t)), m.H * (i == 0 ? 0.9f : 0.7f)), a = i * 2.4f + random.Around(0.5f), far = MathF.Sqrt(random.Next()), turn = random.Next() * 6, tall = i == 0 && !bank ? m.H / r : 1;
                var f = m.Stone.Shade(random.Between(0.74f, 1.08f));
                if (m.Level == 1 && i % 2 == 1 || m.Level == 2 && i > (bank ? -1 : 5)) continue;
                float px = MathF.Sin(a) * far * (x - r), pz = MathF.Cos(a) * far * (z - r);
                float y = Math.Clamp(Surface(px, pz) - r * 0.25f, 0, MathF.Max(0, m.H - r * 1.12f));
                m.Always(() => Rock(m, f, new(px, y, pz), r, turn, MathF.Min(tall * 0.92f, 1.3f)));
            }
        },
    };
}
