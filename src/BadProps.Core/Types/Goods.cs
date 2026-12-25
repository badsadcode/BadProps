using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Things standing on shelves, in a row that fills the width.</summary>
internal static class Goods
{
    private static readonly Vector3[] Glazes = [new(0.80f, 0.74f, 0.62f), new(0.42f, 0.55f, 0.46f), new(0.40f, 0.50f, 0.63f), new(0.72f, 0.48f, 0.28f)];

    public static void Pantry(Maker m, string where, Vector3 at, float width, float depth, float high, bool heavy)
    {
        var random = m.Random(where);
        for (float x = -width / 2; ;)
        {
            float r = Math.Clamp(depth * random.Between(0.30f, 0.42f), 0.045f, 0.13f), room = r * 2 + 0.02f;
            float roll = random.Next(), size = random.Between(0.72f, 0.95f), turn = random.Next() * 6;
            int glaze = (int)(random.Next() * Glazes.Length);
            if (x + room > width / 2) return;
            Vector3 place = at + new Vector3(x + r + 0.01f, 0, random.Around(0.02f));
            if (roll > 0.80f && !heavy) { x += room; continue; }
            float tall = MathF.Min(high, r * (heavy ? 2.2f : 2.6f)) * size;
            if (roll < 0.36f) m.Pot(new(Bands.Clay, Vector3.One * random.Between(0.8f, 1)), place, r * 0.94f, tall, Tableware.Jar, 8);
            else if (roll < 0.58f) m.Pot(new(Bands.Glaze, Glazes[glaze]), place, r * 0.75f, tall, Tableware.Pitcher, 8, 1, 0.3f, turn);
            else if (roll < 0.70f && m.Close) m.Loaf(place, r * 0.72f, 1.3f);
            else if (heavy) m.Block(m.Boards.Shade(0.95f), place + new Vector3(-r, 0, -r), place + new Vector3(r, tall * 0.75f, r), 0.006f, Edges.Top, Faces.Bottom);
            else m.Pot(m.Wood, place, r * 0.95f, tall * 0.5f, [(0.8f, 0), (0.9f, 0.5f), (0.96f, 1)], 8);
            x += room;
        }
    }

    public static void Dishes(Maker m, string where, Vector3 at, float width, float depth, float high)
    {
        var random = m.Random(where);
        var glaze = Glazes[(int)(random.Next() * Glazes.Length)];
        var ware = m.Wealth > 0.75f ? Maker.Steel : m.Wealth > 0.35f ? new Finish(Bands.Glaze, glaze) : m.Clay;
        for (float x = -width / 2; ;)
        {
            float r = MathF.Min(high * 0.44f, random.Between(0.085f, 0.115f)), roll = random.Next();
            int stack = 1 + (int)(random.Next() * 3);
            if (roll < 0.62f)
            {
                if (x + r * 2 > width / 2) return;
                float px = x + r;
                // A plate leaning against the back.
                m.At(Matrix4x4.CreateRotationX(MathF.PI / 2 - 0.2f) * Matrix4x4.CreateTranslation(at + new Vector3(px, r * 0.98f, -depth / 2 + r * 0.22f)), () =>
                    m.Lathe(ware, [(r, 0.012f), (r * 0.94f, 0.014f), (r * 0.62f, 0.004f), (0, 0.004f)], 9, crease: 30));
                x += r * 2 + 0.02f;
            }
            else
            {
                float b = MathF.Min(depth * 0.36f, 0.075f), tall = MathF.Min(0.045f, high / 4);
                if (x + b * 2 > width / 2) return;
                for (int i = 0; i < stack; i++) m.Bowl(ware, at + new Vector3(x + b, i * tall * 0.55f, 0.01f), b, tall, null, 8, i < stack - 1);
                x += b * 2 + 0.03f;
            }
        }
    }
}
