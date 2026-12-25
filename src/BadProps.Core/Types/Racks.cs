using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Frames of poles in the open air, for what has to dry.</summary>
internal static class Racks
{
    /// <summary>A trestle at each end with one pole over the top and one along each side. Gives where the poles are.</summary>
    private static (float Y, float Z)[] Frame(Maker m, float foot)
    {
        float x = m.W / 2, post = Math.Clamp(m.H * 0.045f, 0.045f, 0.09f), end = x - m.W * 0.055f, ridge = m.H * 0.92f, cross = m.H * 0.50f, z = foot - post * 0.6f;
        float At(float y) => z * (1 - y / ridge);
        Maker.Sides(s =>
        {
            // The two legs cross just under the pole.
            Maker.Sides(t => m.Always(() => m.Beam(m.Wood, new(s * end + t * post * 0.42f, 0.012f, t * z), new(s * end + t * post * 0.42f, m.H - 0.012f, -t * z * (m.H / ridge - 1)), Vector3.UnitX, post, post * 0.8f, 0.008f)));
            m.Beam(m.Wood, new(s * (end - post * 0.9f), cross - post * 0.6f, -At(cross) - post), new(s * (end - post * 0.9f), cross - post * 0.6f, At(cross) + post), Vector3.UnitY, post * 0.7f, post * 0.7f);
            m.Bump(new(s * end - post, 0, -z), new(s * end + post, ridge, z));
        });
        (float Y, float Z)[] poles = [(ridge + post * 0.35f, 0), (cross + post * 0.1f, At(cross)), (cross + post * 0.1f, -At(cross))];
        foreach (var (y, pz) in poles) m.Always(() => m.Tube(m.Wood, [new(-x, y, pz), new(0, y - 0.012f, pz), new(x, y, pz)], post * 0.36f, 5, ends: true));
        return poles;
    }

    public static readonly PropType Fish = new("fish_rack", "Rack of drying fish", Category.Harbour)
    {
        About = "Split fish hang over three poles.",
        Size = new(3.8f, 1.87f, 1.58f), Min = new(1.2f, 1.0f, 0.6f), Max = new(6.0f, 2.6f, 2.4f), Budget = 960, Aliases = ["stockfish"], Settings = [Setting.Number("full", "How full", 0.9f, 0, 1, 0.1f), Common.Wood],
        Make = m =>
        {
            var poles = Frame(m, m.D / 2);
            var random = m.Random("fish");
            float length = MathF.Min(m.H * 0.30f, 0.62f), wide = length * 0.17f, room = m.W * 0.82f, gap = MathF.Max(room / 11, wide * 2.3f);
            int count = Math.Max(2, (int)(room / gap));
            foreach (var (y, z) in poles)
                for (int i = 0; i < count; i++)
                {
                    bool there = random.Next() < m.Number("full");
                    float size = random.Between(0.82f, 1.05f), x = (i - (count - 1) / 2f) * gap + random.Around(gap * 0.12f), turn = random.Around(0.35f), dry = random.Next();
                    var skin = new Finish(Bands.Glaze, Vector3.Lerp(new(0.70f, 0.56f, 0.38f), new(0.66f, 0.68f, 0.66f), dry * 0.8f) * random.Between(0.8f, 1.1f));
                    if (!there) continue;
                    if (m.Level == 2 && i % 4 != 1) continue;
                    float w = wide * size * (m.Level == 2 ? 1.8f : 1), l = length * size;
                    m.At(Geo.Place(x, y, z, turn), () =>
                    {
                        // From the tail, which is tied to the pole, down to the head.
                        if (m.Level > 0) { m.Always(() => m.Lathe(skin, [(w * 0.3f, -l), (w, -l * 0.66f), (w * 0.2f, 0)], 3, crease: 80, turn: MathF.PI, warp: p => p with { Z = p.Z * 0.4f })); return; }
                        m.Always(() => m.Lathe(skin, [(w * 0.30f, -l), (w, -l * 0.66f), (w * 0.24f, -l * 0.14f), (w * 0.75f, l * 0.045f)], 4, crease: 80, bottom: true, turn: 0, warp: p => new(p.X, p.Y, p.Z * (p.Y > -l * 0.2f ? 0.25f : 0.45f))));
                    });
                }
        },
    };

    public static readonly PropType Drying = new("drying_rack", "Drying rack", Category.Yard)
    {
        About = "Hay, rice straw or cloths over three poles.",
        Size = new(2.4f, 1.58f, 0.9f), Min = new(0.9f, 0.8f, 0.45f), Max = new(5.0f, 2.4f, 1.8f), Budget = 520, Settings = [Setting.Choice("drying", "Drying", new("hay", "Hay"), new("cloth", "Cloths", 2), new("nothing", "Nothing", 2)), Common.Cloth, Common.Wood],
        Make = m =>
        {
            string what = m.Choice("drying");
            var poles = Frame(m, m.D / 2);
            var random = m.Random("drying");
            float half = m.W * 0.41f, down = m.H * 0.38f;
            if (what == "nothing") return;
            foreach (var (y, z) in poles)
            {
                float wave = random.Next() * 6;
                if (what == "hay")
                {
                    float thick = MathF.Min(0.13f, m.D * 0.15f), up = MathF.Min(0.05f, m.H - y - 0.004f);
                    if (z != 0) thick *= 0.8f;
                    // Out of the way of the edge of the place.
                    float cz = z == 0 ? 0 : MathF.Sign(z) * MathF.Min(MathF.Abs(z), m.D / 2 - thick - 0.03f);
                    Drape(Farm.Hay(m).Shade(random.Between(0.88f, 1.02f)), new(-half, y, cz), half * 2, down, thick, up, 9, (u, side) => 0.86f + 0.14f * MathF.Sin(u * 31 + wave + side * 2));
                }
                else
                {
                    int cloths = Math.Clamp((int)(half * 2 / 0.75f), 1, 5);
                    float room = half * 2 / cloths;
                    for (int i = 0; i < cloths; i++)
                    {
                        float w = room * random.Between(0.62f, 0.88f), l = down * random.Between(0.7f, 1.05f), phase = random.Next() * 6;
                        var cloth = random.Next() < 0.5f ? m.Cloth : m.Linen;
                        if (random.Chance(0.15f)) continue;
                        Drape(cloth, new(-half + room * i + (room - w) / 2, y, z), w, l, 0.030f, 0.030f, 3, (u, side) => 1 - 0.12f * MathF.Max(0, side) + 0.02f * MathF.Sin(u * 6 + phase));
                    }
                }
            }

            // Over a pole and down on both sides, with closed ends.
            void Drape(Finish f, Vector3 at, float width, float down, float thick, float up, int across, Func<float, int, float> length)
            {
                Vector3 P(float u, float v)
                {
                    float t = v * 2 - 1, far = MathF.Abs(t);
                    int side = t <= 0 ? 1 : -1;
                    // The shoulder lies just beside the pole.
                    far = far < 0.75f ? far * 0.2f : far;
                    float y = far < 0.01f ? up : up * (1 - far) - down * far * length(u, side), bulge = far < 0.01f ? 0 : side * thick * (far < 0.6f ? 0.72f : 1);
                    return at + new Vector3(u * width, y, bulge);
                }
                // Two sheets, so that the light on one side has nothing to do with the other.
                foreach (float v0 in (float[])[0, 0.5f]) m.Always(() => m.Sheet(f, across, 2, new(width, down), (u, v) => P(u, v0 + v / 2)));
                // Cloth is too thin for that.
                if (thick > 0.05f) foreach (float u in (float[])[0, 1])
                {
                    Vector3[] loop = [P(u, 0), P(u, 0.25f), P(u, 0.5f), P(u, 0.75f), P(u, 1)];
                    m.Always(() => m.Face(f.Shade(0.7f), u == 0 ? [.. loop.Reverse()] : loop));
                }
            }
        },
    };

    public static readonly PropType Nets = new("net_rack", "Net on a rack", Category.Harbour)
    {
        About = "A fishing net over a rail, to dry and to be mended.",
        Size = new(4.4f, 1.85f, 0.42f), Min = new(1.2f, 0.9f, 0.2f), Max = new(8.0f, 2.6f, 1.0f), Budget = 860,
        Settings = [Setting.Number("floats", "Floats", 6, 0, 12, 1), Setting.Choice("net", "Net", new("hemp", "Hemp"), new("tarred", "Tarred", 2)), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, post = 0.09f, px = x - 0.22f, rail = m.H - 0.10f, half = px - 0.07f, deep = MathF.Min(m.D / 2 - 0.035f, 0.17f);
            var random = m.Random("net");
            int posts = Math.Clamp((int)MathF.Round(m.W / 2.1f), 1, 3) + 1;
            for (int i = 0; i < posts; i++)
            {
                float at = Geo.Lerp(-px, px, i / (posts - 1f)), lean = random.Around(0.02f);
                m.Always(() => m.Beam(m.Wood, new(at, 0, 0), new(at + lean, m.H, 0), Vector3.UnitZ, post, post, 0.012f, Edges.AlongX, Faces.Left));
                m.Bump(new(at - post / 2, 0, -post / 2), new(at + post / 2, m.H, post / 2));
            }
            m.Always(() => m.Tube(m.Wood, [new(-x, rail, 0), new(0, rail - 0.02f, 0), new(x, rail, 0)], 0.038f, 5, ends: true));

            // Two falls, one on each side of the rail, gathered where it was thrown over.
            var net = new Finish(Bands.Net, m.Choice("net") == "tarred" ? new(0.62f, 0.55f, 0.50f) : new(1, 0.95f, 0.84f));
            float phase = random.Next() * 6, bows = MathF.Max(2, MathF.Round(m.W / 1.5f));
            Vector3 Net(float u, float v, int side)
            {
                float bow = MathF.Abs(MathF.Sin(u * bows * MathF.PI + (side > 0 ? 0 : 0.7f))), low = m.H * (0.42f - 0.24f * bow), fold = MathF.Sin(u * bows * 9 + phase), y = Geo.Lerp(rail + 0.045f, low, v);
                return new(Geo.Lerp(-half, half, u), y, side * Geo.Lerp(0.045f, deep * (0.72f + 0.28f * fold), MathF.Pow(v, 0.6f)));
            }
            int across = Math.Clamp((int)(m.W * 3.4f), 6, 15);
            foreach (int side in (int[])[1, -1])
                m.Always(() => m.Sheet(net, across, 6, new(half * 2, rail * 0.75f), (u, v) => Net(side > 0 ? u : 1 - u, 1 - v, side), mesh: true));
            Maker.Sides(s =>
            {
                float u = s > 0 ? 1 : 0;
                Vector3 a = Net(u, 1, 1), b = Net(u, 1, -1), c = Net(u, 0, -1), d = Net(u, 0, 1);
                m.Face(net.Shade(0.7f), s > 0 ? [a, b, c, d] : [b, a, d, c]);
            });
            m.Tube(m.Rope, [.. Enumerable.Range(0, across / 2 + 1).Select(i => Net(i * 2f / (across / 2 * 2), 1, 1) + new Vector3(0, 0, 0.004f))], 0.014f, 3);
            int floats = (int)m.Number("floats");
            for (int i = 0; i < floats; i++)
            {
                var at = Net(MathF.Round((i + 0.5f) / floats * across) / across, 1, 1);
                m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2 + random.Around(0.3f)) * Matrix4x4.CreateTranslation(at with { Z = MathF.Min(at.Z, m.D / 2 - 0.045f) }), () => m.Lathe(new(Bands.Wood, new(1, 0.80f, 0.58f), Bands.EndGrain), [(0.032f, -0.03f), (0.042f, 0), (0.032f, 0.03f)], 6, true, 80, top: true, bottom: true));
            }
        },
    };
}
