using System.Numerics;

namespace BadProps.Core.Types;

internal static class Baskets
{
    public static readonly PropType Some = new("baskets", "Baskets", Category.Storage)
    {
        About = "Woven, with something to eat in them. Two of them can hang from a pole that is carried on the shoulder.",
        Mounts = [Mount.Floor, Mount.Surface],
        Size = new(0.9f, 0.6f, 0.68f), Min = new(0.22f, 0.14f, 0.22f), Max = new(2.0f, 1.2f, 1.6f), Budget = 1400, Aliases = ["basket"],
        Settings =
        [
            Setting.Choice("style", "Style", new("open", "Open"), new("lidded", "With lids", 0.3f), new("pole", "On a carrying pole", 0, 0.45f)), Setting.Number("count", "How many", 3, 1, 4, 1),
            Setting.Choice("inside", "Inside", new("mixed", "Something in each"), new("fruit", "Fruit", 2), new("rice", "Rice", 2), new("eggs", "Eggs", 2), new("empty", "Nothing", 2)),
        ],
        Make = m =>
        {
            string style = m.Choice("style"), inside = m.Choice("inside");
            float x = m.W / 2, z = m.D / 2;
            var random = m.Random("baskets");
            int first = (int)(random.Next() * 2.99f);
            // A pole needs room for a basket at both ends.
            if (style == "pole" && m.W > 0.6f && m.H > 0.3f)
            {
                float r = MathF.Min(MathF.Min(m.W * 0.22f, z * 0.94f), m.H * 0.42f), tall = MathF.Min(r * 1.05f, m.H * 0.42f), grip = m.H - 0.035f;
                Maker.Sides(s =>
                {
                    Basket(m, new(s * (x - r * 1.06f), 0, 0), r, tall, Inside(inside, s < 0 ? first : first + 1), false, random.Next() * 6);
                    // Two bent canes from rim to rim carry the basket.
                    foreach (float turn in (float[])[0.6f, 0.6f + MathF.PI / 2])
                        m.At(Geo.Place(s * (x - r * 1.06f), tall, 0, turn), () => m.Always(() => m.Bail(new(Bands.Rope, new(0.80f, 0.66f, 0.46f)), r * 0.96f, grip - tall - 0.012f, 0.009f, 6)));
                });
                m.Always(() => m.Block(m.Wood, new(-x, grip - 0.012f, -0.026f), new(x, grip + 0.012f, 0.026f), 0.006f, Edges.AlongX, Faces.None, 0, p => p with { Y = p.Y + 0.02f * (1 - 2 * MathF.Abs(p.X) / m.W) }));
                return;
            }
            int count = (int)m.Number("count");
            bool lids = style == "lidded", ears = m.H > 0.3f;
            float big = MathF.Min(count == 1 ? MathF.Min(x, z) * 0.94f : MathF.Min(m.W * 0.24f, m.D * 0.31f), m.H * 0.75f), side = random.Chance(0.5f) ? 1 : -1;
            (float X, float Z, float R)[] places = count == 1 ? [(0, 0, 1)] : [(-side * (x - big * 1.07f), -z + big * 1.07f, 1), (side * (x - big * 0.96f), -z + big * 0.98f, 0.90f), (side * x * 0.12f, z - big * 0.68f, 0.63f), (-side * (x - big * 0.58f), z - big * 0.58f, 0.52f)];
            for (int i = 0; i < count; i++)
            {
                var (px, pz, size) = places[i];
                float r = big * size, room = m.H * (i == 0 ? 1 : 0.92f), top = lids ? 0.30f * r + 0.02f : ears ? 0.05f + r * 0.12f : 0.05f, tall = MathF.Min(room - top, r * (i == 1 ? 1.3f : 1.9f));
                Basket(m, new(px, 0, pz), r, tall, Inside(inside, first + i), lids, random.Next() * 6);
                if (ears && !lids && m.Level < 2) foreach (int s in (int[])[-1, 1]) m.At(Geo.Place(px, 0, pz, size * 2), () => m.At(Matrix4x4.CreateRotationY(MathF.PI / 2) * Matrix4x4.CreateTranslation(s * r * 0.97f, tall, 0), () => m.Bail(m.Rope, r * 0.24f, top - 0.012f, 0.009f, 4)));
                m.Bump(new(px - r, 0, pz - r), new(px + r, tall, pz + r), true);
            }
        },
    };

    private static string Inside(string wish, int number) => wish == "mixed" ? (number % 3) switch { 0 => "fruit", 1 => "rice", _ => "eggs" } : wish;

    /// <summary>One basket of cane, with a thick rim.</summary>
    internal static void Basket(Maker m, Vector3 at, float r, float h, string inside, bool lid, float turn) => m.At(Geo.Place(at, turn), () =>
    {
        var cane = new Finish(Bands.Burlap, m.Random("cane").Pick<Vector3>([new(1, 0.86f, 0.60f), new(0.86f, 0.66f, 0.44f), new(0.98f, 0.92f, 0.76f)]));
        // Without an inner side it has to be full to the brim, or one would see through it.
        float full = h * (m.Close ? 0.80f : 1), bulge = m.Close ? h * 0.2f : r * 0.12f;
        Woven([(r * 0.76f, 0), (r * 0.96f, h * 0.42f), (r, h * 0.72f), (r * 0.95f, h)]);
        m.Always(() => m.Lathe(new(Bands.Rope, cane.Tint * 0.72f), [(r * 0.98f, h - 0.022f), (r * 1.05f, h - 0.002f), (r * 0.90f, h + 0.004f)], 11, crease: 90));
        if (lid)
        {
            Woven([(r * 1.05f, h + 0.006f), (r * 0.98f, h + r * 0.07f), (r * 0.52f, h + r * 0.21f), (0, h + r * 0.25f)]);
            if (m.Close) m.Lathe(m.Rope.Shade(0.8f), [(r * 0.10f, h + r * 0.23f), (r * 0.13f, h + r * 0.30f), (0, h + r * 0.34f)], 6, crease: 80);
            return;
        }
        // The inner side down to what lies in it. From afar that alone is enough.
        if (inside == "empty") full = h * 0.12f;
        if (m.Close) m.Lathe(cane.Shade(0.62f), [(r * 0.90f, h), (r * (inside == "empty" ? 0.72f : 0.90f), full)], 11);
        if (inside == "empty") { m.Always(() => m.Plate(cane.Shade(0.45f), r * (m.Close ? 0.76f : 0.94f), m.Close ? full : h, 11)); return; }
        var random = m.Random("goods" + at);
        var food = inside switch
        {
            "rice" => new Finish(Bands.Plaster, new(1, 0.95f, 0.82f)), "eggs" => new(Bands.Plaster, new(0.98f, 0.88f, 0.76f)),
            _ => new(Bands.Glaze, random.Pick<Vector3>([new(0.70f, 0.13f, 0.08f), new(0.88f, 0.52f, 0.12f), new(0.44f, 0.56f, 0.15f)])),
        };
        bool heap = inside == "rice";
        m.Always(() => m.Lathe(heap || !m.Close ? food : food.Shade(0.55f), [(r * (m.Close ? 0.92f : 0.94f), full), (r * 0.5f, full + bulge * (heap ? 0.85f : 0.3f)), (0, full + bulge * (heap ? 1.15f : 0.4f))], 11, crease: 80, heap: true));
        if (heap || !m.Close) return;
        // A ring of them, and one in the middle on top.
        float one = inside == "eggs" ? r * 0.23f : r * 0.33f, tip = inside == "eggs" ? 1.25f : 0.95f;
        int around = inside == "eggs" ? 6 : 5;
        for (int i = 0; i <= around; i++)
        {
            float a = MathF.Tau * i / around, far = i == around ? 0 : r * 0.87f - one, y = full - one * 0.35f + (i == around ? (h - full) * 0.5f : 0);
            m.At(MathF.Sin(a) * far, y, MathF.Cos(a) * far, () => m.Lathe(food.Shade(0.84f + 0.2f * random.Next()), [(one * 0.94f, one * 0.35f), (one * 0.84f, one * tip * 0.85f), (one * 0.42f, one * (tip + 0.24f)), (0, one * (tip + 0.33f))], 5, crease: 90));
        }

        // Built at a third of its size and enlarged, so that the threads of the cloth are as thick as cane.
        void Woven((float R, float Y)[] profile) => m.Enlarged(3, () => m.Always(() => m.Lathe(cane, [.. profile.Select(p => (p.R / 3, p.Y / 3))], 11, crease: 60)));
    });
}
