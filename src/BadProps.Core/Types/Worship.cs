using System.Numerics;

namespace BadProps.Core.Types;

internal static class Worship
{
    private static readonly Finish Gold = new(Bands.Metal, new(1, 0.78f, 0.28f));

    /// <summary>A candle in a stick, with its flame <paramref name="high"/> over the foot.</summary>
    private static void Light(Maker m, string name, Vector3 at, float high)
    {
        float foot = MathF.Min(0.055f, high * 0.24f), stick = high * 0.42f, flame = m.On("lit") ? MathF.Min(0.07f, high * 0.22f) : 0;
        m.At(at.X, at.Y, at.Z, () => m.Lathe(m.Metal, [(foot, 0), (foot * 0.8f, high * 0.05f), (0.010f, high * 0.10f), (0.010f, stick * 0.85f), (0.028f, stick)], 7, crease: 50, top: true));
        // From afar one piece is enough to hold up the flame.
        if (m.Level == 2) m.Always(() => m.Block(m.Wax, at - new Vector3(0.012f, 0, 0.012f), at + new Vector3(0.012f, high - flame, 0.012f), 0, Edges.None, Faces.Bottom, 1));
        else m.Candle(at + new Vector3(0, stick, 0), high - stick - flame, 0.016f, 6);
        if (flame > 0) m.Flame(name, at + new Vector3(0, high - flame, 0), flame, 5); else m.Shine("light", at + new Vector3(0, high, 0), Vector3.Zero, 0);
    }

    public static readonly PropType Altar = new("altar", "Altar", Category.Worship)
    {
        About = "A block of stone under a white cloth.",
        Size = new(1.6f, 1.55f, 0.9f), Min = new(0.8f, 1.0f, 0.5f), Max = new(3.2f, 2.4f, 1.6f), Budget = 480,
        Settings =
        [
            Setting.Switch("cross", "Cross", true), Setting.Switch("candles", "Candles", true), Setting.Switch("lit", "Lit", true), Setting.Switch("covered", "Covered", true, "The white cloth and the coloured one"),
            Common.Cloth, Setting.Choice("metal", "Metal", new("brass", "Brass", 0, 0.7f), new("gold", "Gold", 0.6f), new("iron", "Iron", 0, 0.2f)),
        ],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, top = Math.Clamp(m.H * 0.58f, 0.75f, 1.05f), slab = 0.09f, foot = 0.10f, bx = x - 0.08f, bz = z - 0.07f, cover = m.On("covered") ? 0.010f : 0, plate = top - cover;
            m.Always(() => m.Block(m.Stone.Shade(0.94f), new(-x + 0.03f, 0, -z + 0.02f), new(x - 0.03f, foot, z - 0.02f), 0.02f, Edges.Top, Faces.Bottom, 0));
            m.Always(() => m.Panelled(m.Stone, new(-bx, foot, bz - 0.05f), new(bx, plate - slab, bz), 0.12f, 0.02f));
            m.Always(() => m.Block(m.Stone, new(-bx, foot, -bz), new(bx, plate - slab, bz - 0.05f), 0, Edges.None, Faces.Front | Faces.Top | Faces.Bottom, 0));
            m.Always(() => m.Block(m.Stone, new(-x + cover, plate - slab, -z), new(x - cover, plate, z - cover), 0.02f, cover > 0 ? Edges.None : Edges.Top | Edges.Bottom, cover > 0 ? Faces.Top : Faces.None, 0));
            if (cover > 0)
            {
                float fall = MathF.Min(0.42f, top * 0.45f), run = MathF.Min(0.27f, x * 0.4f), low = top * 0.36f;
                m.Always(() => m.Face(m.Linen, new(-x, top, z - 0.004f), new(x, top, z - 0.004f), new(x, top, -z), new(-x, top, -z)));
                m.Always(() => m.Face(m.Linen, new(-x, top - 0.13f, z - 0.004f), new(x, top - 0.13f, z - 0.004f), new(x, top, z - 0.004f), new(-x, top, z - 0.004f)));
                m.Face(m.Linen, new(x, top - 0.13f, z), new(-x, top - 0.13f, z), new(-x, top - slab, z - cover), new(x, top - slab, z - cover));
                Maker.Sides(s =>
                {
                    Vector3 a = new(s * x, top - fall, s > 0 ? z - 0.004f : -z), b = new(s * x, top - fall, s > 0 ? -z : z - 0.004f), up = new(0, fall, 0);
                    m.Always(() => m.Face(m.Linen, a, b, b + up, a + up));
                    m.Face(m.Linen.Shade(0.6f), b, a, a + up, b + up);
                });
                // The coloured one lies over it and hangs down in front.
                m.Always(() => m.Face(m.Cloth, new(-run, low, z), new(run, low, z), new(run, top + 0.003f, z), new(-run, top + 0.003f, z)));
                m.Always(() => m.Face(m.Cloth, new(-run, top + 0.003f, z), new(run, top + 0.003f, z), new(run, top + 0.003f, -z), new(-run, top + 0.003f, -z)));
                m.Face(m.Cloth.Shade(0.5f), new(run, low, z - 0.002f), new(-run, low, z - 0.002f), new(-run, top - 0.13f, z - 0.002f), new(run, top - 0.13f, z - 0.002f));
            }
            float cz = -m.D * 0.22f, rise = m.H - top;
            if (m.On("cross"))
            {
                float thick = MathF.Min(0.035f, rise * 0.06f), wide = MathF.Min(rise * 0.27f, m.W * 0.2f), bar = top + rise * 0.72f;
                m.At(0, top, cz, () => m.Lathe(m.Metal, [(0.10f, 0), (0.095f, 0.02f), (0.035f, 0.05f), (0.020f, 0.09f)], 8, crease: 40));
                m.Always(() => m.Block(m.Metal, new(-thick / 2, top + 0.085f, cz - thick / 2), new(thick / 2, m.H, cz + thick / 2), thick * 0.2f, Edges.AlongY | Edges.Top, Faces.Bottom, 1));
                m.Always(() => m.Block(m.Metal, new(-wide, bar - thick / 2, cz - thick * 0.48f), new(wide, bar + thick / 2, cz + thick * 0.48f), thick * 0.2f, Edges.AlongX, Faces.None, 0));
            }
            if (m.On("candles")) Maker.Sides(s => Light(m, s < 0 ? "flame_left" : "flame_right", new(s * m.W * 0.3125f, top, cz), MathF.Min(rise, 0.38f)));
            else m.Holds(new(0, top, z * 0.4f), m.W, m.D * 0.6f, rise);
            m.Use("work", new(0, 0, z + 0.35f), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, top, z));
        },
    };

    public static readonly PropType Font = new("font", "Font", Category.Worship)
    {
        About = "A basin of stone on a foot, with water in it.",
        Size = new(0.66f, 0.93f, 0.66f), Min = new(0.35f, 0.6f, 0.35f), Max = new(1.4f, 1.4f, 1.4f), Budget = 230,
        Settings = [Setting.Choice("shape", "Shape", new("eight", "Eight sides", 0.2f), new("round", "Round", 0, 0.5f)), Setting.Choice("inside", "Inside", new("water", "Water"), new("empty", "Empty", 2), new("lid", "Under a lid", 2)), Common.Wood],
        Make = m =>
        {
            bool eight = m.Choice("shape") == "eight";
            string inside = m.Choice("inside");
            float h = inside == "lid" ? m.H * 0.86f : m.H, r = MathF.Min(m.W, m.D) / 2 / (eight ? MathF.Cos(MathF.PI / 8) : 1) * (eight ? 1 : 0.995f);
            r = MathF.Min(r, MathF.Min(m.W, m.D) / 2 * 1.08f);
            // At level 0 a small lathe loses sides, and eight have to stay eight.
            void Turn(Finish f, (float, float)[] line, float crease) { for (int i = 1; i < line.Length; i++) { var piece = line[(i - 1)..(i + 1)]; m.Always(() => m.Lathe(f, piece, 8, crease: crease, facets: true, open: (_, _) => false, turn: MathF.PI / 8)); } }
            (float, float)[] line = [(r * 0.84f, 0), (r * 0.84f, h * 0.10f), (r * 0.44f, h * 0.18f), (r * 0.38f, h * 0.52f), (r * 0.92f, h * 0.72f), (r, h * 0.76f), (r, h)];
            if (eight) Turn(m.Stone, m.Level == 2 ? [line[0], line[3], line[5], line[6]] : line, 20);
            else m.Always(() => m.Lathe(m.Stone, line, 14, crease: 40));
            float rim = r * 0.80f, water = h - 0.05f;
            if (eight) Turn(m.Stone, m.Level == 2 ? [(r, h), (rim, h)] : [(r, h), (rim, h), (rim * 0.96f, water - 0.01f)], 20);
            else m.Always(() => m.Lathe(m.Stone, m.Level == 2 ? [(r, h), (rim, h)] : [(r, h), (rim, h), (rim * 0.96f, water - 0.01f)], 14, crease: 40));
            if (inside == "lid") m.Always(() => m.Lathe(m.Boards, [(r * 0.9f, h), (r * 0.9f, h + m.H * 0.02f), (r * 0.12f, h + m.H * 0.09f), (r * 0.10f, m.H * 0.97f), (0, m.H)], 8, true, 30));
            else m.Always(() => m.Lathe(inside == "water" ? Casks.Water : m.Stone.Shade(0.55f), [(rim, m.Level == 2 ? h - 0.002f : water), (0, (m.Level == 2 ? h - 0.002f : water) - (inside == "water" ? 0 : h * 0.1f))], 8, turn: eight ? MathF.PI / 8 : 0));
            m.Use("work", new(0, 0, m.D / 2 + 0.35f), -Vector3.UnitZ);
            m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, h, m.D / 2), true);
        },
    };

    public static readonly PropType Offerings = new("offering_table", "Offering table", Category.Worship)
    {
        About = "Fruit, flowers and candles on a low table.",
        Size = new(1.56f, 1.04f, 0.79f), Min = new(0.8f, 0.6f, 0.4f), Max = new(2.8f, 1.5f, 1.2f), Budget = 900,
        Settings =
        [
            Setting.Switch("fruit", "Fruit", true), Setting.Switch("flowers", "Flowers", true), Setting.Switch("candles", "Candles", true), Setting.Switch("lit", "Lit", true), Common.Wood, Common.Cloth,
            Setting.Choice("metal", "Metal", new("brass", "Brass", 0, 0.75f), new("gold", "Gold", 0.6f)),
        ],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, top = m.H * 0.56f, thick = 0.05f, over = m.H - top;
            var random = m.Random("offerings");
            m.Always(() => m.Block(m.Wood, new(-x + 0.04f, top - thick, -z), new(x - 0.04f, top, z), 0.012f, Edges.Front | Edges.Bottom, Faces.Left | Faces.Right, 0));
            // Its ends turn up a little.
            Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s * (x - 0.02f) - 0.02f, top - thick, -z), new(s * (x - 0.02f) + 0.02f, top + 0.03f, z), 0.008f, Edges.Top, Faces.None, 2)));
            Maker.Sides(s => m.Always(() => m.At(Geo.Place(s * (x - m.W * 0.09f), 0, 0, MathF.PI / 2), () => m.SawnBoard(m.Wood, m.D * 0.88f, 0.66f, 0, top - thick, 0.045f))));
            m.Block(m.Wood, new(-x + m.W * 0.09f, top - thick - 0.10f, -0.015f), new(x - m.W * 0.09f, top - thick, 0.015f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Top, 0);

            float run = m.W * 0.23f, low = top * 0.52f, lie = top + 0.003f;
            m.Always(() => m.Face(m.Cloth, new(-run, lie, z), new(run, lie, z), new(run, lie, -z), new(-run, lie, -z)));
            foreach (int s in (int[])[1, -1])
            {
                Vector3 a = new(-s * run, low, s * z), b = new(s * run, low, s * z), up = new(0, lie - low, 0);
                m.Always(() => m.Face(m.Cloth, a, b, b + up, a + up));
                m.Face(m.Cloth.Shade(0.5f), b, a, a + up with { Y = top - thick - low }, b + up with { Y = top - thick - low });
                m.Face(m.Metal, a + new Vector3(0, 0.02f, s * 0.0015f), b + new Vector3(0, 0.02f, s * 0.0015f), b + new Vector3(0, 0.05f, s * 0.0015f), a + new Vector3(0, 0.05f, s * 0.0015f));
            }

            if (m.On("fruit"))
            {
                float r = MathF.Min(MathF.Min(0.21f, run * 0.7f), z * 0.5f), h = MathF.Min(0.15f, over * 0.35f);
                m.At(0, lie, -z * 0.22f, () =>
                {
                    m.Lathe(m.Metal, [(r * 0.45f, 0), (r * 0.28f, h * 0.3f), (r * 0.7f, h * 0.62f), (r, h), (r * 0.8f, h * 0.8f), (0, h * 0.75f)], 10, crease: 50);
                    Vector3[] skins = [new(0.88f, 0.50f, 0.12f), new(0.72f, 0.14f, 0.09f), new(0.86f, 0.70f, 0.22f)];
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * MathF.Tau / 5, far = i == 5 ? 0 : r * 0.50f, fr = r * 0.29f, y = i == 5 ? h * 0.80f + fr * 1.05f : h * 0.80f;
                        var skin = new Finish(Bands.Glaze, random.Pick(skins) * random.Between(0.9f, 1.1f));
                        if (m.Level < 2) m.At(MathF.Sin(a) * far, y, MathF.Cos(a) * far, () => m.Always(() => m.Lathe(skin, [(fr * 0.6f, 0), (fr, fr * 0.85f), (fr * 0.58f, fr * 1.65f)], 6, crease: 80, top: true)));
                    }
                });
            }
            if (m.On("flowers")) Maker.Sides(s =>
            {
                float r = MathF.Min(0.075f, over * 0.18f), h = over * 0.46f;
                m.At(Geo.Place(s * m.W * 0.36f, top, -z * 0.45f, random.Next() * 3), () =>
                {
                    m.Always(() => m.Lathe(new(Bands.Glaze, new(0.33f, 0.46f, 0.64f)), [(r * 0.55f, 0), (r, h * 0.45f), (r * 0.45f, h * 0.85f), (r * 0.62f, h)], 8, crease: 60, top: false));
                    m.Plate(m.Soot, r * 0.55f, h * 0.95f, 6);
                    // Leaves below, and blossoms at different heights.
                    m.Always(() => m.Lathe(new(Bands.Hay, new(0.36f, 0.62f, 0.26f)), [(r * 0.3f, h * 0.96f), (r * 1.45f, h * 1.42f), (0, h * 1.50f)], 6, crease: 20, facets: true));
                    var petals = new Finish(Bands.Wax, random.Pick<Vector3>([new(1, 0.62f, 0.70f), new(1, 0.98f, 0.95f), new(1, 0.80f, 0.36f)]));
                    float b = MathF.Min(0.05f, over * 0.12f);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * MathF.Tau / 3, far = i == 3 ? 0 : r * 1.0f, y = i == 3 ? over - b * 0.75f : h * (1.45f + 0.12f * i);
                        if (m.Level < 2 || i == 3) m.At(MathF.Sin(a) * far, y, MathF.Cos(a) * far, () => m.Always(() => m.Lathe(petals.Shade(1 - 0.05f * i), [(b * 0.25f, -b * 0.7f), (b, b * 0.7f), (0, b * 0.2f)], 5, crease: 20)));
                    }
                });
            });
            if (m.On("candles")) Maker.Sides(s => Light(m, s < 0 ? "flame_left" : "flame_right", new(s * m.W * 0.18f, lie, z * 0.32f), MathF.Min(over * 0.55f, 0.25f)));
            m.Use("work", new(0, 0, z + 0.35f), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, top, z));
        },
    };

    public static readonly PropType Shrine = new("shrine", "Wayside shrine", Category.Worship)
    {
        About = "A pillar with a niche under a small roof, as they stand at crossroads.",
        Size = new(1.1f, 3.35f, 1.04f), Min = new(0.5f, 1.4f, 0.5f), Max = new(1.9f, 5.0f, 1.9f), Budget = 500,
        Settings =
        [
            Setting.Switch("cross", "Cross", true), Setting.Switch("figure", "Figure", true, "Someone in a cloak, whoever people here pray to"), Setting.Switch("lit", "Light in the niche", true),
            Setting.Choice("roof", "Roof", new("tiles", "Red tiles", 0.3f), new("boards", "Boards", 0, 0.5f)), Common.Wood, Common.Cloth,
        ],
        Make = m =>
        {
            float s = MathF.Min(m.W, m.D) / 2, peak = m.On("cross") ? m.H * 0.81f : m.H, foot = peak * 0.12f, neck = peak * 0.54f, eaves = peak * 0.84f, pillar = s * 0.56f, box = s * 0.76f;
            var lime = new Finish(Bands.Plaster, new(1, 0.98f, 0.93f));
            m.Always(() => m.Block(m.Stone, new(-s * 0.86f, 0, -s * 0.86f), new(s * 0.86f, foot, s * 0.86f), 0.03f, Edges.Top, Faces.Bottom, 0));
            m.Always(() => m.Block(lime, new(-pillar, foot, -pillar), new(pillar, neck, pillar), 0.02f, Edges.AlongY, Faces.Bottom | Faces.Top, 1));
            m.Always(() => m.Block(m.Stone, new(-box - 0.03f, neck, -box - 0.03f), new(box + 0.03f, neck + 0.07f, box + 0.03f), 0.02f, Edges.Top | Edges.Bottom, Faces.None, 0));

            // The box with the niche.
            float low = neck + 0.07f, half = box * 0.62f, sill = low + 0.05f, high = eaves - 0.06f, rise = MathF.Min(half, (high - sill) * 0.5f), deep = box * 1.15f;
            m.Always(() => m.Block(lime, new(-box, low, -box), new(box, eaves, box), 0, Edges.None, Faces.Front | Faces.Top | Faces.Bottom, 1));
            m.Always(() => m.Mouth(lime, new(Bands.Plaster, new(0.42f, 0.52f, 0.66f)), -box, box, low, eaves, box, half, sill, high - rise, rise, deep, 6));

            var roof = m.Choice("roof") == "tiles" ? new Finish(Bands.Clay, new(1, 0.72f, 0.60f)) : m.Boards.Shade(0.8f);
            float edge = s * 0.995f;
            m.Always(() => m.Hood(roof, new(0, eaves, 0), new(edge * 2, edge * 2), new(0, peak, 0), new(0.05f, 0.05f), true));
            m.Always(() => m.Face(m.Wood.Shade(0.6f), new(-edge, eaves, -edge), new(edge, eaves, -edge), new(edge, eaves, edge), new(-edge, eaves, edge)));

            if (m.On("cross"))
            {
                float t = MathF.Max(0.03f, m.H * 0.014f), wide = MathF.Min(s * 0.34f, m.H * 0.054f), bar = Geo.Lerp(peak, m.H, 0.66f);
                m.Always(() => m.Block(m.Iron, new(-t / 2, peak - 0.03f, -t / 2), new(t / 2, m.H, t / 2), 0, Edges.None, Faces.Bottom, 1));
                m.Always(() => m.Block(m.Iron, new(-wide, bar - t / 2, -t * 0.48f), new(wide, bar + t / 2, t * 0.48f), 0, Edges.None, Faces.None, 0));
            }
            float room = high - sill, front = box - deep * 0.55f;
            if (m.On("figure")) m.At(0, sill, front, () =>
            {
                float h = room * 0.80f, r = half * 0.46f;
                if (m.Level < 2) m.Always(() => m.Lathe(m.Cloth, [(r, 0), (r * 0.62f, h * 0.45f), (r * 0.78f, h * 0.66f), (r * 0.36f, h * 0.80f)], 8, true, 60, warp: p => p with { Z = p.Z * 0.72f }));
                if (m.Level < 2) m.Always(() => m.Lathe(new(Bands.Wax, new(0.92f, 0.74f, 0.60f)), [(r * 0.20f, h * 0.76f), (r * 0.34f, h * 0.88f), (0, h)], 6, crease: 90));
                m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, h * 0.90f, -r * 0.45f), () => m.Always(() => m.Plate(Gold, r * 0.62f, 0, 10)));
            });
            if (m.On("lit"))
            {
                Vector3 at = new(half * 0.60f, sill, box - deep * 0.25f);
                float h = room * 0.22f;
                m.At(at.X, at.Y, at.Z, () => m.Lathe(new(Bands.Glaze, new(0.62f, 0.10f, 0.08f)), [(h * 0.24f, 0), (h * 0.34f, h * 0.5f), (h * 0.26f, h * 0.55f), (0, h * 0.45f)], 7, crease: 50));
                m.Flame("flame", at + new Vector3(0, h * 0.45f, 0), h * 0.55f, 3);
            }
            m.Use("work", new(0, 0, s + 0.4f), -Vector3.UnitZ);
            m.Bump(new(-s * 0.86f, 0, -s * 0.86f), new(s * 0.86f, foot, s * 0.86f));
            m.Bump(new(-box, foot, -box), new(box, eaves, box));
            m.Bump(new(-s * 0.6f, eaves, -s * 0.6f), new(s * 0.6f, peak, s * 0.6f));
        },
    };

    public static readonly PropType Grave = new("grave_marker", "Grave marker", Category.Worship)
    {
        About = "If none is chosen, thin places get a wooden cross and thicker ones a stone.",
        Size = new(0.56f, 0.90f, 0.16f), Min = new(0.25f, 0.4f, 0.05f), Max = new(1.2f, 2.2f, 0.6f), Budget = 200, Aliases = ["gravestone", "headstone"],
        Settings = [Setting.Choice("kind", "Kind", new("slab", "Round-topped stone"), new("cross", "Wooden cross"), new("ringed", "Stone cross with a ring")), Setting.Switch("lines", "Writing", true, "Words on the round-topped stone, a board on the wooden cross"), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, h = m.H;
            string kind = m.IsOpen("kind") ? m.D < 0.11f ? "cross" : h > m.W * 2.2f ? "ringed" : "slab" : m.Choice("kind");
            var ink = m.Stone.Shade(0.38f);
            if (kind == "cross")
            {
                float t = MathF.Min(0.09f, m.W * 0.18f), d = MathF.Min(t * 0.7f, z * 0.96f), bar = h * 0.71f;
                m.Always(() => m.Block(m.Wood, new(-t / 2, 0, -d), new(t / 2, h, d * 0.92f), 0.010f, Edges.AlongY | Edges.Top, Faces.Bottom, 1));
                m.Always(() => m.Block(m.Wood, new(-x, bar - t / 2, -d * 0.80f), new(x, bar + t / 2, d * 0.80f), 0.010f, Edges.AlongX, Faces.None, 0));
                // A strut from each arm, as on a cross that has to stand in the wind.
                if (m.On("lines")) m.Block(m.Wood.Shade(1.15f), new(-x * 0.42f, bar - t * 0.32f, d * 0.8f), new(x * 0.42f, bar + t * 0.32f, d), 0, Edges.None, Faces.Back, 0);
            }
            else if (kind == "slab")
            {
                float plinth = MathF.Min(0.10f, h * 0.11f), w = x * 0.90f, d = z * 0.66f;
                m.Always(() => m.Block(m.Stone.Shade(0.92f), new(-x, 0, -z), new(x, plinth, z), 0.012f, Edges.Top, Faces.Bottom, 0));
                m.Always(() => m.At(0, 0, 0, () => m.Sawn(m.Stone, [(w, plinth), (w, h * 0.70f), (w * 0.93f, h * 0.83f), (w * 0.70f, h * 0.94f), (w * 0.36f, h * 0.99f), (w * 0.10f, h)], d * 2, 0.010f, true)));
                if (m.On("lines")) Lines(w * 0.62f, h * 0.70f, h * 0.36f, d + 0.0015f);
            }
            else
            {
                float t = MathF.Min(m.W * 0.26f, h * 0.17f), d = z * 0.62f, bar = h - x * 0.98f, foot = h * 0.12f, ring = x * 0.70f;
                m.Always(() => m.Block(m.Stone.Shade(0.92f), new(-x * 0.86f, 0, -z), new(x * 0.86f, foot, z), 0.016f, Edges.Top, Faces.Bottom, 0));
                m.Always(() => m.Block(m.Stone, new(-t / 2, foot, -d), new(t / 2, h, d), 0.010f, Edges.AlongY | Edges.Top, Faces.Bottom, 1, p => p.Y < foot + 0.05f ? p with { X = p.X * 1.35f } : p));
                m.Always(() => m.Block(m.Stone, new(-x, bar - t / 2, -d * 0.96f), new(x, bar + t / 2, d * 0.96f), 0.010f, Edges.AlongX, Faces.None, 0));
                m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, bar, 0), () =>
                {
                    float a = ring - t * 0.22f, b = ring + t * 0.12f, k = d * 0.6f;
                    foreach (var (p, q) in ((Vector2, Vector2)[])[(new(a, -k), new(b, -k)), (new(b, -k), new(b, k)), (new(b, k), new(a, k)), (new(a, k), new(a, -k))]) m.Always(() => m.Lathe(m.Stone.Shade(0.95f), [p, q], 12));
                });
            }
            m.Bump(new(-x, 0, -z), new(x, h, z));

            // A few words that are too worn to read.
            void Lines(float half, float high, float low, float at)
            {
                var random = m.Random("writing");
                int rows = Math.Clamp((int)((high - low) / 0.075f), 2, 5);
                for (int i = 0; i < rows; i++)
                {
                    float y = Geo.Lerp(high, low, i / (rows - 1f)), long_ = half * random.Between(0.55f, 1), t = 0.012f;
                    // Two or three words to a line.
                    int words = m.Close ? random.Chance(0.5f) ? 2 : 3 : 0;
                    for (int k = 0; k < words; k++)
                    {
                        float a = Geo.Lerp(-long_, long_, k / (float)words), b = a + long_ * 2 / words * random.Between(0.62f, 0.86f);
                        m.Always(() => m.Face(ink, new(a, y - t, at), new(b, y - t, at), new(b, y + t, at), new(a, y + t, at)));
                    }
                }
            }
        },
    };

    // Strokes of a rune, with X along the line of writing and Y across it, both from 0 to 1.
    private static readonly (Vector2 From, Vector2 To)[][] Runes =
    [
        [(new(0.1f, 0), new(0.1f, 1)), (new(0.1f, 1), new(0.7f, 0.72f)), (new(0.1f, 0.66f), new(0.7f, 0.38f))],
        [(new(0.1f, 0), new(0.1f, 1)), (new(0.1f, 1), new(0.75f, 0))],
        [(new(0.1f, 0), new(0.1f, 1)), (new(0.1f, 0.75f), new(0.6f, 0.5f)), (new(0.6f, 0.5f), new(0.1f, 0.25f))],
        [(new(0.4f, 0), new(0.4f, 1)), (new(0.05f, 0.66f), new(0.75f, 0.34f))],
        [(new(0.4f, 0), new(0.4f, 1)), (new(0.4f, 1), new(0.02f, 0.62f)), (new(0.4f, 1), new(0.78f, 0.62f))],
        [(new(0.1f, 0), new(0.1f, 1)), (new(0.7f, 0), new(0.7f, 1)), (new(0.1f, 0.66f), new(0.7f, 0.34f))],
        [(new(0.4f, 0), new(0.4f, 1))],
    ];

    public static readonly PropType RuneStone = new("rune_stone", "Rune stone", Category.Worship)
    {
        About = "A raised stone with a band of runes. In a fantasy world they glow.",
        Eras = [Era.Medieval, Era.Fantasy],
        Size = new(1.16f, 2.1f, 0.43f), Min = new(0.4f, 0.7f, 0.14f), Max = new(2.4f, 4.5f, 1.2f), Budget = 470, Aliases = ["runestone", "menhir"],
        Settings = [Setting.Choice("paint", "Runes", new("red", "Red"), new("dark", "Without paint", 2), new("none", "None", 2))],
        Make = m =>
        {
            var random = m.Random("stone");
            const int rows = 8;
            // Where the left and the right edge are, from the ground to the top. One of them reaches the edge of the place.
            float[] shape = [0.86f, 0.95f, 1, 0.99f, 0.96f, 0.91f, 0.82f, 0.64f, 0.30f];
            float[] left = [.. shape.Select((s, i) => i == 2 ? s : s * random.Between(0.88f, 1))], right = [.. shape.Select((s, i) => i == 2 ? s : s * random.Between(0.88f, 1))];
            float x = m.W / 2, z = m.D / 2, lean = random.Around(0.16f), bevel = m.D * 0.16f;
            var stone = m.Stone.Shade(0.80f);
            float At(float[] side, float v) { float t = Math.Clamp(v, 0, 1) * rows; int i = Math.Min((int)t, rows - 1); return Geo.Lerp(side[i], side[i + 1], t - i); }
            // The point at u from the left edge (-1) to the right one (1). The top leans to one side.
            float X(float u, float v) => (u < 0 ? -At(left, v) : At(right, v)) * MathF.Abs(u) * x + lean * x * MathF.Max(0, v - 0.5f);
            float Thick(float v) => z * (1 - 0.42f * v * v);
            Vector3 P(float u, float v, int side) => new(Math.Clamp(X(u, v), -x, x), v * m.H, side * (Thick(v) - (MathF.Abs(u) > 0.99f ? bevel : 0)));
            foreach (int side in (int[])[1, -1])
                m.Always(() => m.Sheet(stone, 4, rows, new(m.W, m.H), (u, v) => { float c = (u * 2 - 1) * side; return P(MathF.Abs(MathF.Abs(c) - 0.5f) < 0.01f ? c * 1.6f : c, v, side); }));
            Maker.Sides(s => m.Always(() => m.Sheet(stone.Shade(0.95f), 1, rows, new(m.D, m.H), (u, v) => P(s, v, (u < 0.5f ? 1 : -1) * s))));
            m.Always(() => m.Face(stone, P(-1, 1, 1), P(-0.8f, 1, 1), P(0.8f, 1, 1), P(1, 1, 1), P(1, 1, -1), P(0.8f, 1, -1), P(-0.8f, 1, -1), P(-1, 1, -1)));
            m.Bump(new(-x, 0, -z), new(x, m.H * 0.75f, z));
            m.Bump(new(-x * 0.7f, m.H * 0.75f, -z * 0.8f), new(x * 0.7f, m.H, z * 0.8f));
            if (m.Choice("paint") == "none") return;

            var paint = m.Era == Era.Fantasy ? new Finish(Bands.Arcane, Vector3.One) : m.Choice("paint") == "red" ? new Finish(Bands.Plaster, new(0.62f, 0.13f, 0.08f)) : stone.Shade(0.38f);
            // The band goes up on the left, over the top and down on the right. These are the middles of its corners.
            float wide = MathF.Min(m.W * 0.15f, m.H * 0.085f);
            Vector2 B(float u, float v) => new(X(u, v), v * m.H);
            Vector2[] band = [B(-0.60f, 0.16f), B(-0.60f, 0.42f), B(-0.58f, 0.64f), B(-0.42f, 0.80f), B(0, 0.86f), B(0.42f, 0.80f), B(0.58f, 0.64f), B(0.60f, 0.42f), B(0.60f, 0.16f)];
            Vector2 Across(int i) { var d = Vector2.Normalize(band[Math.Min(i + 1, band.Length - 1)] - band[Math.Max(i - 1, 0)]); return new(d.Y, -d.X); }
            // From afar the front has fewer points and slopes from its middle to its edges.
            float Sunk(Vector2 p) => m.Level switch { 0 => 0, 1 => bevel * MathF.Min(1, MathF.Abs(p.X) / x) * 0.9f, _ => bevel };
            Vector3 On(Vector2 p) => new(p, Thick(p.Y / m.H) - Sunk(p) + 0.004f);
            void Stroke(Vector2 a, Vector2 b, float t)
            {
                var d = Vector2.Normalize(b - a);
                var n = new Vector2(-d.Y, d.X) * t / 2;
                m.Always(() => m.Face(paint, On(a - n), On(b - n), On(b + n), On(a + n)));
            }
            float line = MathF.Max(0.012f, wide * 0.10f);
            for (int i = 0; i < band.Length - 1; i++)
            {
                Vector2 a = band[i], b = band[i + 1], na = Across(i) * wide / 2, nb = Across(i + 1) * wide / 2;
                // From afar the whole band is one line.
                if (!m.Close) { Stroke(a, b, wide * 0.45f); continue; }
                foreach (int s in (int[])[-1, 1]) Stroke(a + na * s, b + nb * s, line);
                int count = Math.Max(1, (int)(Vector2.Distance(a, b) / (wide * 0.95f)));
                for (int k = 0; k < count; k++)
                {
                    var rune = random.Pick(Runes);
                    float from = (k + 0.18f) / count, step = 0.72f / count;
                    // The feet of the runes are at the edge of the stone.
                    Vector2 Place(Vector2 p) { float t = from + p.X * step; return Vector2.Lerp(a, b, t) + Vector2.Lerp(na, nb, t) * (1 - p.Y * 2) * -0.80f; }
                    foreach (var (p, q) in rune) Stroke(Place(p), Place(q), line);
                }
            }
            if (m.Era == Era.Fantasy) m.Shine("light", new(0, m.H * 0.55f, z + 0.15f), new(0.25f, 0.75f, 0.9f), 4, Vector3.UnitZ);
        },
    };

    public static readonly PropType Lantern = new("stone_lantern", "Stone lantern", Category.Worship)
    {
        About = "A lamp of stone for gardens and temple paths.",
        Size = new(0.73f, 1.95f, 0.84f), Min = new(0.25f, 0.6f, 0.25f), Max = new(1.6f, 3.6f, 1.6f), Budget = 430,
        Settings = [Setting.Choice("plan", "Seen from above", new("six", "Six sides"), new("round", "Round", 0, 0.6f), new("four", "Square", 0.2f)), Setting.Switch("lit", "Lit", true)],
        Make = m =>
        {
            int sides = m.Choice("plan") switch { "six" => 6, "four" => 4, _ => 11 };
            bool lit = m.On("lit");
            float half = MathF.Min(m.W, m.D) / 2, r = sides == 4 ? half * MathF.Sqrt(2) : half, h = m.H, turn = MathF.PI / sides;
            var old = Vector3.Lerp(Vector3.One, new(0.80f, 0.86f, 0.74f), m.Wear * 0.8f);
            var stone = m.Stone with { Tint = m.Stone.Tint * old * 0.86f };
            void Turn(int n, params (float R, float Y)[] line)
                => m.Always(() => m.Lathe(stone, [.. line.Select(p => (p.R * r, p.Y * h))], n, crease: 20, facets: n < 7, open: n < 7 ? (_, _) => false : null, turn: turn));
            // Foot, shaft, table. Where the shaft begins and ends, a square has to be wider to hold it.
            float wide = 0.34f / MathF.Cos(MathF.PI / sides);
            if (m.Level == 2) Turn(sides, (0.90f, 0), (0.86f, 0.06f), (wide, 0.10f), (0.2f, 0.10f));
            else Turn(sides, (0.90f, 0), (0.90f, 0.045f), (MathF.Max(0.62f, wide), 0.055f), (wide, 0.10f), (0.2f, 0.10f));
            // The shaft ends where the others begin: an end inside them would be shaded as covered.
            m.Always(() => m.Lathe(stone, m.Close ? [(r * 0.32f, h * 0.10f), (r * 0.28f, h * 0.28f), (r * 0.36f, h * 0.29f), (r * 0.36f, h * 0.32f), (r * 0.28f, h * 0.33f), (r * 0.32f, h * 0.51f)] : [(r * 0.32f, h * 0.10f), (r * 0.30f, h * 0.51f)], 9, true, 40));
            Turn(sides, (wide, 0.51f), (0.72f, 0.56f), (0.72f, 0.595f), (0.40f, 0.60f));

            // The room for the light: four posts and paper between them.
            float room = half * 0.52f, low = h * 0.597f, high = h * 0.765f, post = room * 0.30f;
            var paper = lit ? new Finish(Bands.Pane, Vector3.One) : new Finish(Bands.Soot, Vector3.One);
            m.Loose("glow", new(0, (low + high) / 2, 0), () =>
            {
                for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(i * MathF.PI / 2), () => m.Always(() => m.Picture(paper, new(-room * 0.8f, low, room * 0.78f), new(room * 1.6f, 0, 0), new(0, high - low, 0), 0.25f * i, 0.25f * (i + 1))));
            });
            for (int i = 0; i < 4; i++)
                m.At(Matrix4x4.CreateRotationY(i * MathF.PI / 2), () =>
                {
                    m.Always(() => m.Block(stone, new(room - post, low, room - post), new(room, high, room), 0, Edges.None, Faces.Top | Faces.Bottom, 1));
                    m.Block(stone, new(-room + post, high - post * 0.8f, room - post), new(room - post, high, room - post * 0.1f), 0, Edges.None, Faces.Top | Faces.Left | Faces.Right | Faces.Back, 0);
                });
            // The roof turns up at its edge, and a bud sits on top.
            if (m.Level == 2) Turn(sides, (0.5f, 0.765f), (1, 0.785f), (0.28f, 0.895f), (0.14f, 0.90f));
            else Turn(sides, (0.45f, 0.765f), (1, 0.785f), (1, 0.808f), (0.62f, 0.835f), (0.26f, 0.90f), (0.12f, 0.905f));
            m.Always(() => m.Lathe(stone, [(r * 0.13f, h * 0.90f), (r * 0.22f, h * 0.94f), (r * 0.14f, h * 0.972f), (0, h)], 8, crease: 60));
            m.Shine("light", new(0, h * 0.677f, 0), lit ? new(1, 0.66f, 0.32f) : Vector3.Zero, lit ? 5 : 0);
            m.Bump(new(-half * 0.9f, 0, -half * 0.9f), new(half * 0.9f, h * 0.06f, half * 0.9f), true);
            m.Bump(new(-half * 0.72f, h * 0.06f, -half * 0.72f), new(half * 0.72f, h, half * 0.72f), true);
        },
    };
}
