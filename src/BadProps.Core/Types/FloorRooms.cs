using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Furniture of homes where people sit and sleep on the floor or close to it, as in Japan and Vietnam.</summary>
internal static class FloorRooms
{
    public static readonly PropType Futon = new("futon", "Futon", Category.Furniture)
    {
        About = "A thin mattress on a straw mat, for sleeping on the floor. By day it is folded away. The head is at the back.",
        Size = new(1.1f, 0.26f, 2.0f), Min = new(0.6f, 0.12f, 1.2f), Max = new(2.2f, 0.6f, 2.5f), Budget = 260, For = ("bed", "futon"),
        Settings = [Setting.Choice("state", "State", new("made", "Made"), new("turned", "Turned back"), new("folded", "Folded away", 2)), Setting.Switch("mat", "Straw mat", true), Common.Cloth],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, floor = m.On("mat") ? MathF.Min(0.035f, m.H * 0.15f) : 0;
            string state = m.Choice("state");
            if (floor > 0) Mat(m, x, z, 0, floor);
            float wide = x * (floor > 0 ? 0.88f : 0.99f), back = -z * (floor > 0 ? 0.95f : 1), front = -back, room = m.H - floor;
            if (state == "folded")
            {
                // The mattress folded in three, with the quilt and the pillow on it.
                float deep = MathF.Min((front - back) / 3, 0.75f), y = floor, layer = room * 0.17f;
                for (int i = 0; i < 4; i++, y += layer) m.Block(i < 3 ? m.Linen.Shade(1 - 0.05f * (i % 2)) : m.Cloth, new(-wide, y, back), new(wide, y + layer, back + deep), layer * 0.36f, Edges.All, Faces.None, 0);
                Roll(m, y, back + deep * 0.5f, wide * 0.5f, (m.H - y) / 2);
                return;
            }
            float thick = room * 0.46f, from = Geo.Lerp(back, front, state == "made" ? 0.24f : 0.52f), pillow = MathF.Min(room - thick, 0.13f);
            m.Block(m.Linen, new(-wide + 0.02f, floor, back), new(wide - 0.02f, floor + thick, front - 0.015f), thick * 0.3f, Edges.Top | Edges.AlongY, Faces.Bottom, 2);
            Roll(m, floor + thick - 0.008f, Geo.Lerp(back, front, 0.11f), wide * 0.52f, pillow / 2);
            m.At(0, floor, 0, () => Beds.Cover(m, wide, from, front, thick, 0.01f));
            m.Use("sleep", new(0, floor + thick, 0), Vector3.UnitZ);
        },
    };

    public static readonly PropType LowBed = new("low_bed", "Low bed", Category.Furniture)
    {
        About = "A platform with a mat or a net of ropes. By day people sit on it too. The head is at the back.",
        Size = new(1.1f, 0.55f, 2.0f), Min = new(0.6f, 0.28f, 1.2f), Max = new(2.4f, 0.9f, 2.6f), Budget = 420, For = ("bed", "low"),
        Settings =
        [
            Setting.Choice("style", "Style", new("plank", "Planks", 0, 0.6f), new("carved", "Carved legs", 0.5f), new("rope", "Net of ropes", 2)),
            Setting.Switch("blanket", "Folded blanket", true), Common.Wood, Common.Cloth,
        ],
        Make = m =>
        {
            string style = m.Choice("style");
            float x = m.W / 2, z = m.D / 2, soft = MathF.Min(0.13f, m.H * 0.26f), top = m.H - soft, thick = style == "carved" ? 0.05f : 0.07f, leg = 0.09f;
            if (style == "rope")
            {
                float rail = 0.065f, px = x - 0.045f, pz = z - 0.045f, y = top - rail / 2;
                Maker.Sides(s =>
                {
                    foreach (int t in (int[])[-1, 1]) m.At(s * px, 0, t * pz, () => m.Always(() => m.Lathe(m.Wood, [(0.030f, 0), (0.044f, top * 0.2f), (0.028f, top * 0.45f), (0.044f, top * 0.8f), (0.044f, top + 0.03f), (0, top + 0.05f)], 6, true, 60)));
                    m.Beam(m.Wood, new(s * px, y, -pz), new(s * px, y, pz), Vector3.UnitY, rail, rail, 0.012f, hide: Faces.Left | Faces.Right);
                    m.Beam(m.Wood, new(-px, y, s * pz), new(px, y, s * pz), Vector3.UnitY, rail, rail, 0.012f, hide: Faces.Left | Faces.Right);
                });
                // It sags a little in the middle.
                m.Always(() => m.Sheet(m.Burlap, 4, 4, new(px * 2, pz * 2), (u, v) => new((u * 2 - 1) * px, y + 0.012f - 0.03f * MathF.Sin(u * MathF.PI) * MathF.Sin(v * MathF.PI), (1 - v * 2) * pz)));
                m.Face(m.Burlap.Shade(0.7f), new(-px, y - 0.02f, -pz), new(px, y - 0.02f, -pz), new(px, y - 0.02f, pz), new(-px, y - 0.02f, pz));
                top = y + 0.012f;
            }
            else
            {
                m.Planking(new(-x, top - thick, -z), new(x, top - 0.012f, z), 2, 0, Math.Clamp((int)(m.W / 0.28f), 2, 6), 0.01f, Edges.Top);
                if (style == "carved")
                {
                    CurvedLegs(m, x - 0.075f, z - 0.075f, top - thick, 0.075f);
                    float drop = MathF.Min(0.10f, top * 0.24f), under = top - thick;
                    Maker.Sides(s =>
                    {
                        m.Block(m.Wood, new(-x + 0.09f, under - drop, s * (z - 0.05f) - 0.014f), new(x - 0.09f, under, s * (z - 0.05f) + 0.014f), 0.006f, Edges.Bottom, Faces.Top | Faces.Left | Faces.Right, 0);
                        m.Block(m.Wood, new(s * (x - 0.05f) - 0.014f, under - drop, -z + 0.09f), new(s * (x - 0.05f) + 0.014f, under, z - 0.09f), 0.006f, Edges.Bottom, Faces.Top | Faces.Front | Faces.Back, 2);
                    });
                }
                else
                {
                    foreach (int t in (int[])[-1, 1])
                    {
                        float at = t * (z - 0.24f);
                        m.Always(() => Maker.Sides(s => m.SquareLeg(new(s * (x - 0.10f), 0, at), new(s * (x - 0.10f), top - thick, at), leg)));
                        m.Block(m.Wood, new(-x + 0.10f, top - thick - 0.09f, at - 0.022f), new(x - 0.10f, top - thick, at + 0.022f), 0.008f, Edges.Bottom, Faces.Top | Faces.Left | Faces.Right, 0);
                    }
                }
                m.At(0, top - 0.012f, 0, () => Mat(m, x - 0.035f, z - 0.035f, 0, 0.012f));
            }
            Roll(m, top - 0.004f, -z + 0.22f, x * 0.52f, MathF.Min(0.055f, (m.H - top) / 2));
            if (m.On("blanket"))
            {
                float high = (m.H - top) * 0.72f;
                m.Block(m.Cloth, new(-x * 0.72f, top, z - 0.50f), new(x * 0.72f, top + high * 0.55f, z - 0.12f), high * 0.2f, Edges.All, Faces.Bottom, 0);
                m.Block(m.Cloth.Shade(1.12f), new(-x * 0.70f, top + high * 0.55f, z - 0.49f), new(x * 0.70f, top + high, z - 0.13f), high * 0.18f, Edges.All, Faces.Bottom, 0);
            }
            m.Use("sleep", new(0, top, 0), Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, top, z));
        },
    };

    public static readonly PropType LowTable = new("low_table", "Low table", Category.Furniture)
    {
        About = "For people who sit on the floor, with cushions around it and tea on it.",
        Size = new(1.6f, 0.55f, 1.6f), Min = new(0.9f, 0.3f, 0.9f), Max = new(3.2f, 0.9f, 2.6f), Budget = 1110, For = ("table_set", "low"),
        Settings =
        [
            Setting.Choice("style", "Style", new("table", "Table"), new("brass", "Brass tray on a stand", 2)), Setting.Choice("laid", "On it", new("tea", "Tea"), new("food", "Rice and fish"), new("nothing", "Nothing", 2)),
            Setting.Choice("ground", "Under it", new("bare", "Nothing", 0, 0.6f), new("straw", "Straw mat", 0.1f), new("rug", "Rug", 2)), Setting.Switch("cushions", "Cushions", true), Common.Wood, Common.Cloth,
        ],
        Make = m =>
        {
            string ground = m.Choice("ground");
            bool brass = m.Choice("style") == "brass";
            float x = m.W / 2, z = m.D / 2, floor = ground == "bare" ? 0 : 0.012f, high = MathF.Min(0.36f, m.H * 0.6f), pad = Math.Clamp(MathF.Min(m.W, m.D) * 0.28f, 0.24f, 0.5f);
            if (ground == "straw") Mat(m, x, z, 0, floor);
            if (ground == "rug")
            {
                m.Block(m.Cloth.Shade(0.35f), new(-x, 0, -z), new(x, floor * 0.6f, z), 0, Edges.None, Faces.Bottom, 0);
                m.Always(() => m.Face(m.Cloth.Shade(0.6f), new(-x * 0.9f, floor, z * 0.88f), new(x * 0.9f, floor, z * 0.88f), new(x * 0.9f, floor, -z * 0.88f), new(-x * 0.9f, floor, -z * 0.88f)));
            }
            // The cushions reach a little under the table.
            float tx = x - pad * 0.86f, tz = z - pad * 0.86f;
            if (brass)
            {
                tx = tz = MathF.Min(tx, tz);
                m.Always(() => m.Lathe(Maker.Brass, [(tx * 0.86f, high - 0.03f), (tx, high), (tx * 0.97f, high), (tx * 0.86f, high - 0.018f)], 14, crease: 30, top: true, bottom: true));
                foreach (int s in (int[])[-1, 1])
                    foreach (int t in (int[])[-1, 1]) m.Always(() => m.Beam(m.Wood, new(s * tx * 0.55f, floor, t * tx * 0.5f + s * 0.018f), new(-s * tx * 0.55f, high - 0.03f, t * tx * 0.5f + s * 0.018f), Vector3.UnitZ, 0.035f, 0.03f, 0.006f, hide: Faces.Left | Faces.Right));
            }
            else
            {
                const float thick = 0.035f;
                m.Planking(new(-tx, high - thick, -tz), new(tx, high, tz), 0, 2, Math.Clamp((int)(tz * 2 / 0.22f), 2, 5), 0.009f, Edges.Top);
                float apron = high * 0.2f, lx = tx - 0.06f, lz = tz - 0.06f;
                if (m.Wealth > 0.55f) CurvedLegs(m, lx, lz, high - thick, 0.05f, floor);
                else m.Always(() => Maker.Sides(s => { foreach (int t in (int[])[-1, 1]) m.SquareLeg(new(s * lx, floor, t * lz), new(s * lx, high - thick, t * lz), 0.055f, 0.8f); }));
                Maker.Sides(s =>
                {
                    m.Block(m.Wood, new(-lx, high - thick - apron, s * lz - 0.011f), new(lx, high - thick, s * lz + 0.011f), 0.005f, Edges.Bottom, Faces.Top | Faces.Left | Faces.Right, 0);
                    m.Block(m.Wood, new(s * lx - 0.011f, high - thick - apron, -lz), new(s * lx + 0.011f, high - thick, lz), 0.005f, Edges.Bottom, Faces.Top | Faces.Front | Faces.Back, 2);
                });
            }
            m.Bump(new(-tx, 0, -tz), new(tx, high, tz));
            m.Holds(new(0, high, 0), tx * (brass ? 1.4f : 2), tz * (brass ? 1.4f : 2), 1);

            int along = Math.Max(1, (int)(tx * 2 / (pad * 1.25f))), ends = Math.Max(1, (int)(tz * 2 / (pad * 1.25f)));
            var seats = new List<(float X, float Z, float Turn)>();
            for (int i = 0; i < along; i++) foreach (int s in (int[])[1, -1]) seats.Add((((i + 0.5f) / along - 0.5f) * tx * 2, s * (z - pad / 2), s > 0 ? MathF.PI : 0));
            for (int i = 0; i < ends; i++) Maker.Sides(s => seats.Add((s * (x - pad / 2), ((i + 0.5f) / ends - 0.5f) * tz * 2, -s * MathF.PI / 2)));
            float soft = m.On("cushions") ? MathF.Min(0.09f, high * 0.3f) : 0, dish = brass ? high - 0.018f : high;
            var random = m.Random("places");
            foreach (var (sx, sz, turn) in seats)
                m.At(Geo.Place(sx, floor, sz, turn), () =>
                {
                    float half = pad * 0.48f;
                    if (soft > 0) Pad(m, random.Chance(0.3f) ? m.Cloth.Shade(0.72f) : m.Cloth, half, half, soft, 4, false);
                    m.Use("sit", new(0, soft * 0.85f, 0), Vector3.UnitZ);
                });
            Laid(m, m.Choice("laid"), dish, tx * (brass ? 0.72f : 1), tz * (brass ? 0.72f : 1), m.H - dish, seats, brass);
        },
    };

    public static readonly PropType Cushion = new("cushion", "Cushion", Category.Furniture)
    {
        About = "For sitting on the floor.",
        Mounts = [Mount.Floor, Mount.Surface],
        Size = new(0.52f, 0.13f, 0.52f), Min = new(0.25f, 0.05f, 0.25f), Max = new(1.0f, 0.6f, 1.0f), Budget = 225,
        Settings = [Setting.Choice("shape", "Shape", new("square", "Square", 0.1f), new("round", "Round, of plaited straw", 0, 0.35f), new("pile", "A pile of them", 2)), Common.Cloth],
        Make = m =>
        {
            string shape = m.Choice("shape");
            float x = m.W / 2, z = m.D / 2;
            if (shape == "round")
                m.Always(() => m.Lathe(m.Burlap, [(0.93f, 0), (1, m.H * 0.35f), (0.95f, m.H * 0.8f), (0.72f, m.H), (0.62f, m.H * 0.94f), (0.36f, m.H * 0.97f), (0, m.H * 0.9f)], 14, crease: 50, warp: p => new(p.X * x, p.Y, p.Z * z)));
            else if (shape == "square") Pad(m, m.Cloth, x, z, m.H, 6, true);
            else
            {
                int count = Math.Clamp((int)(m.H / 0.07f), 3, 5);
                float layer = m.H / count;
                var random = m.Random("pile");
                for (int i = 0; i < count; i++)
                    m.At(Geo.Place(0, layer * i, 0, random.Around(0.13f)), () => m.Block(i % 2 == 0 ? m.Cloth : m.Cloth.Shade(0.7f), new(-x * 0.87f, 0, -z * 0.87f), new(x * 0.87f, layer, z * 0.87f), layer * 0.42f, Edges.All, Faces.None, 0));
            }
            m.Use("sit", new(0, m.H * 0.85f, 0), Vector3.UnitZ);
        },
    };

    public static readonly PropType Screen = new("folding_screen", "Folding screen", Category.Furniture)
    {
        About = "Paper or lacquer in wooden frames, to divide a room or to change clothes behind.",
        Size = new(1.6f, 1.6f, 0.34f), Min = new(0.7f, 0.7f, 0.14f), Max = new(3.6f, 2.3f, 0.9f), Budget = 680,
        Settings =
        [
            Setting.Choice("style", "Style", new("lattice", "Paper on a lattice", 0, 0.75f), new("mountains", "Painted mountains", 0.35f), new("bamboo", "Bamboo", 0.2f)),
            Setting.Number("panels", "Panels", 4, 2, 6, 1), Common.Wood,
        ],
        Make = m =>
        {
            string style = m.Choice("style");
            int panels = (int)m.Number("panels");
            const float thick = 0.024f, frame = 0.034f;
            float h = m.H, step = (m.W - thick) / panels, fold = m.D - thick * 1.6f, length = MathF.Sqrt(step * step + fold * fold), half = length / 2;
            bool lacquer = style == "bamboo" && m.Wealth > 0.6f;
            Finish paper = new(Bands.Cloth, new(1, 0.97f, 0.88f)), gold = new(Bands.Cloth, new(0.93f, 0.74f, 0.38f)), black = new(Bands.Wood, new(0.20f, 0.16f, 0.15f));
            var ground = style == "mountains" ? gold : lacquer ? black : paper;
            var random = m.Random("painting");
            float shift = random.Next() * 6;
            for (int i = 0; i < panels; i++)
            {
                float rise = i % 2 == 0 ? fold : -fold;
                int panel = i;
                m.At(Geo.Place((i + 0.5f - panels / 2f) * step, 0, 0, MathF.Atan2(-rise, step)), () => m.Always(() =>
                {
                    const float front = thick / 2;
                    m.Block(m.Wood, new(-half, 0, -front), new(half, h, front), 0, Edges.None, Faces.Bottom, 1);
                    float x = half - frame, y0 = 0.09f, y1 = h - frame;
                    m.Face(ground, new(-x, y0, front + 0.001f), new(x, y0, front + 0.001f), new(x, y1, front + 0.001f), new(-x, y1, front + 0.001f));
                    m.Face(style == "lattice" ? paper : ground.Shade(0.8f), new(x, y0, -front - 0.001f), new(-x, y0, -front - 0.001f), new(-x, y1, -front - 0.001f), new(x, y1, -front - 0.001f));
                    if (m.Level == 2) return;
                    if (style == "lattice") Lattice(x, y0, y1, front);
                    if (style == "mountains") Mountains(panel, x, y0, y1, front + 0.003f);
                    if (style == "bamboo") Bamboo(x, y0, y1, front + 0.003f);
                }));
            }

            void Lattice(float x, float y0, float y1, float front)
            {
                int rows = Math.Clamp((int)((y1 - y0) / 0.24f), 3, 7);
                const float bar = 0.006f;
                // A solid board below, where feet would go through paper.
                float kick = Geo.Lerp(y0, y1, 1f / rows);
                m.Face(m.Wood.Shade(1.15f), new(-x, y0, front + 0.003f), new(x, y0, front + 0.003f), new(x, kick, front + 0.003f), new(-x, kick, front + 0.003f));
                // From afar the bars are flat.
                var hide = m.Close ? Faces.Back : ~Faces.Front;
                for (int i = 1; i < rows; i++) { float y = Geo.Lerp(y0, y1, i / (float)rows); m.Block(m.Wood, new(-x, y - bar, front), new(x, y + bar, front + 0.009f), 0, Edges.None, Faces.Left | Faces.Right | hide, 0); }
                foreach (float t in (float[])[-1 / 3f, 1 / 3f]) m.Block(m.Wood, new(t * x - bar, kick, front), new(t * x + bar, y1, front + 0.008f), 0, Edges.None, Faces.Top | Faces.Bottom | hide, 1);
            }

            // One picture runs over all panels.
            void Mountains(int panel, float x, float y0, float y1, float z)
            {
                if (panel == panels / 2)
                {
                    float r = MathF.Min(x * 0.42f, 0.11f);
                    m.Face(new(Bands.Cloth, new(0.70f, 0.16f, 0.11f)), [.. Enumerable.Range(0, 10).Select(i => { float a = MathF.Tau * i / 10; return new Vector3(MathF.Cos(a) * r, Geo.Lerp(y0, y1, 0.80f) + MathF.Sin(a) * r, z); })]);
                }
                Finish[] inks = [new(Bands.Plaster, new(0.50f, 0.56f, 0.52f)), new(Bands.Plaster, new(0.22f, 0.33f, 0.30f))];
                for (int layer = 0; layer < 2; layer++)
                    for (int i = 0; i < 3; i++)
                    {
                        float a = Geo.Lerp(-x, x, i / 3f), b = Geo.Lerp(-x, x, (i + 1) / 3f), deep = z + layer * 0.002f;
                        m.Face(inks[layer], new(a, y0, deep), new(b, y0, deep), new(b, Ridge(panel + (i + 1) / 3f, layer), deep), new(a, Ridge(panel + i / 3f, layer), deep));
                    }

                float Ridge(float at, int layer)
                {
                    float wave = MathF.Abs(MathF.Sin(at * (layer == 0 ? 1.15f : 1.9f) + shift + layer * 2)) * 0.75f + 0.25f * MathF.Abs(MathF.Sin(at * 4.7f + shift));
                    return Geo.Lerp(y0, y1, layer == 0 ? 0.24f + 0.36f * wave : 0.08f + 0.20f * wave);
                }
            }

            void Bamboo(float x, float y0, float y1, float z)
            {
                var ink = lacquer ? gold : new Finish(Bands.Plaster, new(0.20f, 0.27f, 0.20f));
                int stalks = random.Chance(0.5f) ? 2 : 1;
                for (int i = 0; i < stalks; i++)
                {
                    float foot = x * random.Between(-0.75f, 0.75f), lean = x * random.Between(-0.25f, 0.25f), wide = random.Between(0.007f, 0.013f), top = Geo.Lerp(y0, y1, random.Between(0.72f, 0.98f));
                    m.Face(ink, new(foot - wide, y0, z), new(foot + wide, y0, z), new(Math.Clamp(foot + lean, -x, x) + wide * 0.4f, top, z), new(Math.Clamp(foot + lean, -x, x) - wide * 0.4f, top, z));
                    for (int k = 0; k < 5; k++)
                    {
                        float t = random.Between(0.45f, 0.98f), at = foot + lean * t, y = Geo.Lerp(y0, top, t), side = k % 2 == 0 ? 1 : -1, reach = MathF.Min(random.Between(0.09f, 0.16f), x * 0.7f), tip = Math.Clamp(at + side * reach, -x, x);
                        Vector3 root = new(Math.Clamp(at, -x, x), y, z + 0.001f), end = new(tip, y - reach * 0.55f, z + 0.001f), belly = new((root.X * 2 + tip) / 3, y - reach * 0.02f, z + 0.001f), under = new((root.X * 2 + tip) / 3, y - reach * 0.36f, z + 0.001f);
                        if (m.Close || k < 3) m.Face(ink, side > 0 ? [root, under, end, belly] : [root, belly, end, under]);
                    }
                }
            }
        },
    };

    /// <summary>Woven straw with a band of cloth along both long sides, lying at <paramref name="y"/>.</summary>
    private static void Mat(Maker m, float x, float z, float y, float thick) => m.Always(() =>
    {
        var straw = new Finish(Bands.Burlap, new(1, 0.95f, 0.72f));
        float band = MathF.Min(0.045f, x * 0.1f);
        m.Block(straw, new(-x + band, y, -z), new(x - band, y + thick, z), 0, Edges.None, Faces.Bottom | Faces.Left | Faces.Right, 2);
        Maker.Sides(s => m.Block(m.Cloth.Shade(0.45f), new(s * (x - band / 2) - band / 2, y, -z), new(s * (x - band / 2) + band / 2, y + thick, z), 0, Edges.None, Faces.Bottom | (s > 0 ? Faces.Left : Faces.Right), 2));
    });

    /// <summary>A firm round pillow, lying across the bed.</summary>
    private static void Roll(Maker m, float y, float z, float half, float r) => m.Tube(m.Linen, [new(-half, y + r, z), new(half, y + r, z)], r, 8, ends: true);

    /// <summary>A flat cushion with full sides, sewn down in the middle.</summary>
    /// <param name="under">With an underside, so that it can lie on another one.</param>
    private static void Pad(Maker m, Finish f, float x, float z, float h, int n, bool under)
    {
        if (under && m.Level == 2) { m.Always(() => m.Block(f, new(-x * 0.95f, 0, -z * 0.95f), new(x * 0.95f, h * 0.85f, z * 0.95f), 0, Edges.None, Faces.Bottom, 0)); return; }
        float seam = under ? h * 0.4f : 0.003f;
        foreach (int s in under ? (int[])[1, -1] : [1])
            m.Always(() => m.Sheet(f, n, n, new(x * 2, z * 2), (u, v) =>
            {
                float a = Outwards(u * 2 - 1) * s, b = Outwards(1 - v * 2), full = MathF.Sqrt((1 - MathF.Pow(a, 6)) * (1 - MathF.Pow(b, 6)));
                if (n > 4 && MathF.Abs(a) + MathF.Abs(b) < 0.01f) full = 0.86f;
                float pull = 1 - 0.05f * (1 - MathF.Abs(a * b)); // corners stick out
                return new(a * x * (MathF.Abs(a) > 0.99f ? pull : 1), s > 0 ? seam + (h - seam) * full : seam * (1 - full), b * z * (MathF.Abs(b) > 0.99f ? pull : 1));
            }));

        // More of the triangles go to the sides, where it is round.
        static float Outwards(float t) => MathF.CopySign(1 - MathF.Pow(1 - MathF.Abs(t), 1.7f), t);
    }

    /// <summary>Four legs that bulge at the knee and turn out at the foot.</summary>
    private static void CurvedLegs(Maker m, float x, float z, float h, float r, float floor = 0)
    {
        foreach (int s in (int[])[-1, 1])
            foreach (int t in (int[])[-1, 1])
                m.At(s * x, floor, t * z, () => m.Always(() => m.Lathe(m.Wood, [(r * 0.85f, 0), (r * 0.62f, (h - floor) * 0.18f), (r * 0.72f, (h - floor) * 0.45f), (r * 1.15f, (h - floor) * 0.78f), (r, h - floor)], 4, true, 60, turn: MathF.PI / 4)));
    }

    private static void Laid(Maker m, string what, float y, float x, float z, float room, List<(float X, float Z, float Turn)> seats, bool round)
    {
        if (what == "nothing" || room < 0.05f) return;
        var glaze = new Finish(Bands.Glaze, m.Random("glaze").Pick<Vector3>([new(0.88f, 0.87f, 0.80f), new(0.50f, 0.62f, 0.56f), new(0.34f, 0.29f, 0.26f)]));
        var fish = new Finish(Bands.Clay, new(0.82f, 0.60f, 0.42f));
        if (what == "tea")
        {
            float high = MathF.Min(0.15f, room);
            m.Pot(glaze, new(0, y, 0), high * 0.55f, high, [(0.62f, 0), (1, 0.34f), (0.78f, 0.68f), (0.36f, 0.82f), (0.12f, 1)], 9, 1, 0.55f, 0.6f);
        }
        else
        {
            m.Bowl(m.Wood, new(-x * 0.22f, y, 0), MathF.Min(0.13f, z * 0.42f), MathF.Min(0.09f, room), new(Bands.Plaster, new(1, 0.98f, 0.93f)), 9);
            m.Bowl(glaze, new(x * 0.34f, y, 0), MathF.Min(0.11f, z * 0.38f), 0.03f, null, 9);
            if (m.Close) m.Lathe(fish, [(0.002f, -0.09f), (0.026f, -0.03f), (0.020f, 0.04f), (0.007f, 0.07f), (0.022f, 0.095f)], 5, crease: 60, warp: p => new(x * 0.34f + p.Y, y + 0.022f + p.X * 0.5f, p.Z));
        }
        foreach (var (sx, sz, turn) in seats)
        {
            // In front of whoever sits there.
            var at = round ? Vector3.Normalize(new(sx, 0, sz)) * x + new Vector3(0, y, 0) : Vector3.Clamp(new(sx, y, sz), new(-x + 0.09f, y, -z + 0.09f), new(x - 0.09f, y, z - 0.09f));
            if (what == "tea") { if (m.Close) m.Lathe(glaze.Shade(0.9f), [(0.022f, 0), (0.034f, 0.045f), (0.024f, 0.035f)], 6, crease: 50, top: true, warp: p => p + at); continue; }
            m.Bowl(glaze, at, 0.055f, 0.045f, new(Bands.Plaster, new(1, 0.98f, 0.93f)), 7);
            if (m.Close) m.At(Geo.Place(at.X, y, at.Z, turn + 0.12f), () => { foreach (float s in (float[])[0.070f, 0.080f]) m.Beam(m.Wood.Shade(0.6f), new(s, 0.004f, -0.09f), new(s, 0.004f, 0.09f), Vector3.UnitY, 0.005f, 0.005f, 0, Edges.None, Faces.Bottom); });
        }
    }
}
