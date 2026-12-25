using System.Numerics;

namespace BadProps.Core.Types;

internal static class Market
{
    /// <summary>Cloth that hangs through a little between its edges, seen from above and from below.</summary>
    /// <param name="low">Height of the front edge, and <paramref name="high"/> of the back edge.</param>
    private static void Canopy(Maker m, Finish cloth, float x0, float x1, float z0, float z1, float low, float high, int across, int along, Func<float, float, float> sag)
    {
        Vector3 At(float u, float v) => new(Geo.Lerp(x0, x1, u), Geo.Lerp(low, high, v) - sag(Geo.Lerp(x0, x1, u), v), Geo.Lerp(z1, z0, v));
        Vector2 size = new(x1 - x0, z1 - z0);
        m.Always(() => m.Sheet(cloth, across, along, size, At));
        m.Always(() => m.Sheet(cloth.Shade(0.62f), across, along, size, (u, v) => At(1 - u, v) - new Vector3(0, 0.006f, 0)));
    }

    public static readonly PropType Stall = new("market_stall", "Market stall", Category.Yard)
    {
        About = "A counter under a striped roof of cloth. The seller stands behind it.",
        Size = new(2.7f, 2.45f, 2.0f), Min = new(1.2f, 1.8f, 0.9f), Max = new(5.0f, 3.2f, 3.2f), Budget = 980, Aliases = ["stall"],
        Settings = [Setting.Choice("goods", "For sale", new("fruit", "Fruit"), new("bread", "Bread"), new("fish", "Fish"), new("pots", "Pots"), new("empty", "Nothing", 0.3f)), Common.Cloth, Setting.Switch("stripes", "Striped", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, post = 0.075f, px = x - 0.14f, back = -z + 0.14f, front = z - 0.24f, high = m.H - 0.02f, low = m.H * 0.84f, hem = 0.17f;
            float Roof(float at) => Geo.Lerp(low, high, (z - at) / m.D);
            Maker.Sides(s =>
            {
                foreach (float pz in (float[])[back, front]) m.Always(() => m.Block(m.Wood, new(s * px - post / 2, 0, pz - post / 2), new(s * px + post / 2, Roof(pz) - 0.035f, pz + post / 2), 0.009f, Edges.AlongY, Faces.Bottom, 1));
                m.Beam(m.Wood, new(s * px, Roof(back) - 0.10f, back), new(s * px, Roof(front) - 0.10f, front), Vector3.UnitY, 0.05f, 0.05f, 0, Edges.None, Faces.Left | Faces.Right);
            });
            foreach (float pz in (float[])[back, front]) m.Beam(m.Wood, new(-px, Roof(pz) - 0.10f, pz), new(px, Roof(pz) - 0.10f, pz), Vector3.UnitY, 0.05f, 0.05f, 0, Edges.None, Faces.Left | Faces.Right);

            // The colour of the cloth and linen take turns, and the front edge ends in points.
            bool striped = m.On("stripes");
            int stripes = striped ? Math.Clamp((int)MathF.Round(m.W / 0.42f), 3, 8) | 1 : 1;
            float Sag(float at, float v) => 0.055f * MathF.Sin(MathF.PI * v) * (1 - 0.5f * MathF.Abs(at) / x);
            for (int i = 0; i < stripes; i++)
            {
                var cloth = i % 2 == 0 ? m.Cloth : m.Linen;
                float a = Geo.Lerp(-x, x, i / (float)stripes), b = Geo.Lerp(-x, x, (i + 1f) / stripes);
                Canopy(m, cloth, a, b, -z, z, low, high, striped ? 1 : 4, 3, Sag);
                int points = striped ? 1 : 6;
                if (m.Level < 2) for (int k = 0; k < points; k++)
                    {
                        float c = Geo.Lerp(a, b, k / (float)points), d = Geo.Lerp(a, b, (k + 1f) / points);
                        Vector3 p = new(c, low, z), q = new(d, low, z), r = new(d, low - hem * 0.6f, z), t = new((c + d) / 2, low - hem, z), u = new(c, low - hem * 0.6f, z);
                        m.Face(cloth, p, u, t, r, q);
                        m.Face(cloth.Shade(0.62f), q, r, t, u, p);
                    }
            }

            // The counter, boarded up in front.
            float top = MathF.Min(0.86f, m.H * 0.4f), cz0 = Geo.Lerp(back, front, 0.38f), cz1 = front + post / 2 + 0.05f, cx = px - post / 2 - 0.01f, thick = 0.04f;
            m.Planking(new(-cx, top - thick, cz0), new(cx, top, cz1), 0, 2, 4, 0.008f, Edges.Top, Faces.None);
            m.Planking(new(-cx, 0.14f, front - 0.02f), new(cx, top - thick, front + 0.012f), 0, 1, 4, 0.006f, Edges.None, Faces.Top | Faces.Left | Faces.Right);
            Maker.Sides(s => m.Block(m.Wood, new(s * (cx - 0.05f) - 0.03f, 0, cz0 + 0.03f), new(s * (cx - 0.05f) + 0.03f, top - thick, cz0 + 0.09f), 0, Edges.None, Faces.Top | Faces.Bottom, 1));
            if (m.Level < 2) Goods(m, m.Choice("goods"), top, cx, (cz0 + cz1) / 2, (cz1 - cz0) / 2);
            if (m.Choice("goods") == "empty") m.Holds(new(0, top, (cz0 + cz1) / 2), cx * 2, cz1 - cz0, low - top - hem);
            m.Use("work", new(0, 0, back + 0.2f), Vector3.UnitZ);
            m.Bump(new(-cx, 0, cz0), new(cx, top, cz1));
            Maker.Sides(s => { foreach (float pz in (float[])[back, front]) m.Bump(new(s * px - post / 2, 0, pz - post / 2), new(s * px + post / 2, Roof(pz), pz + post / 2)); });
        },
    };

    private static void Goods(Maker m, string goods, float top, float x, float z, float deep)
    {
        if (goods == "empty") return;
        var random = m.Random("goods");
        int count = Math.Clamp((int)(x * 2 / 0.68f), 1, 3);
        float room = x * 2 / count, half = MathF.Min(room * 0.42f, 0.40f), d = MathF.Min(deep * 0.80f, 0.27f);
        Vector3[] fruit = [new(0.70f, 0.13f, 0.08f), new(0.88f, 0.52f, 0.12f), new(0.44f, 0.56f, 0.15f), new(0.36f, 0.13f, 0.24f)];
        int first = (int)(random.Next() * 3.99f);
        for (int i = 0; i < count; i++)
        {
            float px = (i + 0.5f) * room - x;
            m.At(Geo.Place(px, top, z, random.Around(0.07f)), () =>
            {
                if (goods == "pots")
                {
                    // One bigger and one smaller, never the same twice in a row.
                    float r = MathF.Min(half * 0.5f, 0.12f);
                    m.Pot(m.Clay.Shade(random.Between(0.85f, 1.05f)), new(-half * 0.42f, 0, -d * 0.2f), r, r * (i % 2 == 0 ? 2.4f : 2.9f), i % 2 == 0 ? Tableware.Jar : Tableware.Amphora, 8, i % 2 == 0 ? 0 : 2);
                    m.Bowl(m.Clay.Shade(random.Between(0.8f, 1.05f)), new(half * 0.52f, 0, d * 0.25f), r * 0.95f, r * 0.8f);
                    return;
                }
                if (goods == "bread")
                {
                    for (int k = 0; k < 3; k++) m.Loaf(new((k - 1) * half * 0.66f, k == 1 ? 0.035f : 0, k == 1 ? -d * 0.1f : d * 0.12f), MathF.Min(half * 0.42f, 0.13f), MathF.PI / 2 + random.Around(0.25f));
                    return;
                }
                float high = 0.13f;
                Harbour.Box(m, new(half * 2, high, d * 2), goods == "fish", !m.Close, 3);
                if (goods != "fruit") return;
                var tint = fruit[(first + i) % fruit.Length];
                float fr = 0.042f, fx = half - 0.03f, fz = d - 0.03f, wave = random.Next() * 6;
                m.Lathe(new(Bands.Glaze, tint * 0.72f), [(1, high * 0.62f), (0.62f, high * 1.12f), (0, high * 1.3f)], 12, crease: 90, warp: p =>
                {
                    // Round in the middle, and filling the corners of the box at its edge.
                    float far = MathF.Sqrt(p.X * p.X + p.Z * p.Z), corner = far < 0.01f ? 1 : Geo.Lerp(1, far / MathF.Max(MathF.Abs(p.X), MathF.Abs(p.Z)), 0.75f * far);
                    return new(p.X * fx * corner * 0.98f, p.Y, p.Z * fz * corner * 0.98f);
                });
                if (m.Close) for (int k = 0; k < 6; k++)
                    {
                        float a = k * 1.05f + wave, far = k == 5 ? 0 : 0.52f;
                        m.At(MathF.Sin(a) * fx * far, high * (k == 5 ? 1.08f : 0.86f), MathF.Cos(a) * fz * far, () => m.Always(() => m.Lathe(new(Bands.Glaze, tint * random.Between(0.85f, 1.15f)), [(fr * 0.9f, 0), (fr, fr * 0.9f), (0, fr * 1.8f)], 5, crease: 90)));
                    }
            });
        }
    }

    public static readonly PropType Awning = new("awning", "Awning", Category.Yard)
    {
        About = "A sheet of cloth on four poles against the sun, held by ropes. One can walk under it.",
        Size = new(3.1f, 2.35f, 2.5f), Min = new(1.4f, 1.6f, 1.2f), Max = new(6.0f, 3.5f, 5.0f), Budget = 330, Aliases = ["sun_sail"], Settings = [Common.Cloth, Common.Wood],
        Make = m =>
        {
            float x = m.W / 2 - 0.40f, z = m.D / 2 - 0.36f, back = m.H * 0.97f, front = m.H * 0.86f, pole = 0.06f;
            float deep = m.H * 0.09f;
            // Tight between the poles, and hanging through in the middle and along the edges.
            Canopy(m, m.Cloth, -x, x, -z, z, front, back, 6, 4, (at, v) => { float u = at / x, w = v * 2 - 1; return deep * (0.62f * (1 - u * u) * (1 - w * w) + 0.38f * ((1 - u * u) + (1 - w * w)) / 2 * 1.2f); });
            Maker.Sides(s => Maker.Sides(t =>
            {
                float high = (t < 0 ? back : front) + 0.03f;
                Vector3 foot = new(s * (x + 0.03f), 0, t * (z + 0.03f)), peg = new(s * (m.W / 2 - 0.03f), 0, t * (m.D / 2 - 0.03f));
                m.Always(() => m.Beam(m.Wood, foot, foot with { Y = high }, Vector3.UnitZ, pole, pole, 0.008f, Edges.AlongX, Faces.Left, 0.8f));
                // From top to top: an end inside the wood would be shaded as covered, and with it the whole rope.
                m.Tube(m.Rope, [foot with { Y = high + 0.010f }, peg with { Y = 0.150f }], 0.014f, 4);
                m.Beam(m.Wood, peg, peg + new Vector3(0, 0.14f, 0), Vector3.UnitZ, 0.035f, 0.035f, 0, Edges.None, Faces.Left);
                m.Bump(foot + new Vector3(-pole / 2, 0, -pole / 2), foot + new Vector3(pole / 2, high, pole / 2));
            }));
        },
    };
}
