using System.Numerics;

namespace BadProps.Core.Types;

internal static class Tables
{
    private static readonly ChoiceSetting Style = Setting.Choice("style", "Legs", new("trestle", "Sawn trestles", 0, 0.5f), new("joined", "Square, with rails", 0.15f, 0.8f), new("turned", "Turned", 0.6f));

    public static readonly PropType Table = new("table", "Table", Category.Furniture)
    {
        About = "For eating, working and hiding under.",
        Size = new(1.5f, 0.76f, 0.8f), Min = new(0.5f, 0.45f, 0.4f), Max = new(3.2f, 0.95f, 1.4f), Budget = 520,
        Settings = [Style, Setting.Choice("top", "Top", new("rectangular", "Rectangular"), new("round", "Round", 2)), Setting.Switch("runner", "Table runner", false), Common.Wood, Common.Cloth],
        Make = m =>
        {
            Build(m, m.W, m.H, m.D, m.Choice("top") == "round");
            if (m.On("runner")) Runner(m, m.W, m.H, m.D);
            m.Holds(new(0, m.H, 0), m.W, m.D, 1);
        },
    };

    public static readonly PropType TableSet = new("table_set", "Table with seats", Category.Furniture)
    {
        About = "A table with benches or stools around it, and dinner if you like.",
        Size = new(1.6f, 0.96f, 1.72f), Min = new(0.9f, 0.7f, 1.2f), Max = new(4, 1.3f, 2.4f), Budget = 1500, Aliases = ["long_table_set"],
        Settings =
        [
            Style, Setting.Choice("seats", "Seats", new("benches", "Benches", 0, 0.75f), new("stools", "Stools", 0.2f, 0.6f), new("chairs", "Chairs", 0.7f)),
            Setting.Switch("laid", "Laid with food", true), Setting.Switch("runner", "Table runner", false), Common.Wood, Common.Cloth,
        ],
        Make = m =>
        {
            bool laid = m.On("laid");
            float high = laid ? MathF.Min(0.76f, m.H * 0.8f) : MathF.Min(0.76f, m.H), deep = m.D * 0.49f;
            string seats = m.Choice("seats");
            // Chairs have backs that a low place has no room for.
            if (seats == "chairs" && m.H < 0.85f) seats = "benches";
            Build(m, m.W, high, deep, false);
            m.Bump(new(-m.W / 2, 0, -deep / 2), new(m.W / 2, high, deep / 2));
            m.Holds(new(0, high, 0), m.W, deep, 1);

            float seat = high * 0.6f, broad = MathF.Min(0.3f, m.D * 0.18f);
            int places = Math.Max(1, (int)(m.W / 0.62f));
            foreach (int s in (int[])[1, -1])
                m.At(Geo.Place(0, 0, s * (m.D / 2 - broad / 2), s > 0 ? MathF.PI : 0), () =>
                {
                    if (seats == "benches")
                    {
                        Seats.PlankBench(m, m.W * 0.92f, seat, broad);
                        m.Bump(new(-m.W * 0.46f, 0, -broad / 2), new(m.W * 0.46f, seat, broad / 2));
                    }
                    for (int i = 0; i < places; i++)
                    {
                        float x = ((i + 0.5f) / places - 0.5f) * m.W * 0.9f;
                        if (seats == "stools") m.At(x, 0, 0, () => Seats.RoundStool(m, broad, seat, 3));
                        if (seats == "chairs") m.At(x, 0, 0.03f, () => Seats.LadderChair(m, 0.42f, MathF.Min(m.H, 0.92f), broad + 0.06f, seat, true));
                        m.Use("sit", new(x, seat, 0), Vector3.UnitZ);
                    }
                });
            if (m.On("runner")) Runner(m, m.W, high, deep);
            if (laid) Dinner(m, m.W, high + (m.On("runner") ? 0.004f : 0), deep, m.H - high, places);
        },
    };

    /// <summary>A table standing in the middle, with its top at <paramref name="h"/>.</summary>
    internal static void Build(Maker m, float w, float h, float d, bool round)
    {
        string style = m.Choice("style");
        float thick = m.Wealth > 0.7f ? 0.035f : 0.045f, under = h - thick, leg = Math.Clamp(w * 0.05f, 0.05f, 0.085f);
        if (round)
        {
            m.Lathe(m.Boards, [(0.955f, under), (1, under + thick * 0.3f), (1, h - thick * 0.25f), (0.975f, h)], 16, crease: 30, top: true, warp: p => new(p.X * w / 2, p.Y, p.Z * d / 2));
            m.TurnedLeg(new(0, 0.08f, 0), under - 0.08f, leg * 2.4f, 8);
            for (int i = 0; i < 4; i++)
                m.At(Matrix4x4.CreateRotationY(MathF.PI / 4 + i * MathF.PI / 2), () => m.Beam(m.Wood, new(0, 0.13f, 0.02f), new(0, 0.035f, MathF.Min(w, d) * 0.42f), Vector3.UnitY, 0.06f, 0.075f, 0.01f, Edges.AlongX, Faces.Left, 0.85f));
            return;
        }
        int boards = Math.Clamp((int)MathF.Round(d / 0.19f), 2, 6);
        m.Planking(new(-w / 2, under, -d / 2), new(w / 2, h, d / 2), 0, 2, boards, 0.007f, Edges.Top);

        float x = w / 2 - leg * 1.4f, z = d / 2 - leg * 1.1f;
        if (style == "trestle")
        {
            x = w / 2 - w * 0.14f;
            foreach (int s in (int[])[-1, 1])
            {
                m.At(Geo.Place(s * x, 0, 0, MathF.PI / 2), () =>
                {
                    m.SawnBoard(m.Wood, d * 0.80f, 0.55f, 0.055f, under - 0.05f, 0.05f);
                    m.Block(m.Wood, new(-d * 0.43f, 0, -0.045f), new(d * 0.43f, 0.06f, 0.045f), 0.012f, Edges.Top, Faces.Bottom);
                    m.Block(m.Wood, new(-d * 0.45f, under - 0.055f, -0.04f), new(d * 0.45f, under, 0.04f), 0.01f, Edges.Bottom, Faces.Top);
                });
                // The wedge that holds the rail.
                if (m.Close) m.Block(m.Wood.Shade(0.8f), new(s * (x + 0.045f) - 0.012f, h * 0.36f, -0.018f), new(s * (x + 0.045f) + 0.012f, h * 0.36f + 0.13f, 0.018f), 0, Edges.None, Faces.None);
            }
            m.Block(m.Wood, new(-x - 0.07f, h * 0.39f, -0.02f), new(x + 0.07f, h * 0.39f + 0.085f, 0.02f), 0.008f, Edges.Top);
            return;
        }
        float apron = MathF.Min(0.1f, h * 0.14f);
        Maker.Sides(s =>
        {
            foreach (int t in (int[])[-1, 1])
            {
                Vector3 foot = new(s * x, 0, t * z);
                if (style == "turned") m.TurnedLeg(foot, under, leg * 1.15f); else m.SquareLeg(foot, foot with { Y = under }, leg, 0.88f);
            }
            m.Block(m.Wood, new(s * x - 0.013f, under - apron, -z), new(s * x + 0.013f, under, z), 0.006f, Edges.Bottom, Faces.Top | Faces.Front | Faces.Back);
            m.Block(m.Wood, new(-x, under - apron, s * z - 0.013f), new(x, under, s * z + 0.013f), 0.006f, Edges.Bottom, Faces.Top | Faces.Left | Faces.Right);
            if (style == "joined") m.Block(m.Wood, new(s * x - 0.02f, h * 0.15f, -z), new(s * x + 0.02f, h * 0.15f + 0.05f, z), 0.008f, Edges.Top, Faces.Front | Faces.Back);
        });
        if (style == "joined") m.Block(m.Wood, new(-x, h * 0.155f, -0.025f), new(x, h * 0.155f + 0.045f, 0.025f), 0.008f, Edges.Top, Faces.Left | Faces.Right);
    }

    /// <summary>A strip of cloth along the table that hangs down at both ends.</summary>
    private static void Runner(Maker m, float w, float h, float d)
    {
        float half = w / 2 + 0.004f, drop = MathF.Min(0.22f, h * 0.3f), wide = d * 0.42f;
        m.Sheet(m.Cloth, 6, 1, new(w + drop * 2, wide), (u, v) =>
        {
            int i = (int)MathF.Round(u * 6);
            float x = i switch { 0 or 1 => -half, 5 or 6 => half, _ => (i - 3) * (half * 0.985f) }, y = i switch { 0 or 6 => h - drop, 1 or 5 => h - 0.004f, _ => h + 0.004f };
            return new(x, y, (0.5f - v) * wide);
        });
    }

    private static void Dinner(Maker m, float w, float y, float d, float room, int places)
    {
        var random = m.Random("dinner");
        var wood = new Finish(Bands.Wood, m.Wood.Tint * 0.85f);
        var plate = m.Wealth > 0.75f ? Maker.Steel : m.Wealth > 0.4f ? new Finish(Bands.Glaze, new(0.80f, 0.74f, 0.60f)) : wood;
        foreach (int s in (int[])[1, -1])
            for (int i = 0; i < places; i++)
            {
                if (random.Chance(0.2f)) { random.Next(); random.Next(); continue; }
                float x = ((i + 0.5f) / places - 0.5f) * w * 0.9f + random.Around(0.05f), z = s * (d / 2 - 0.13f);
                m.Bowl(plate, new(x, y, z), 0.085f, MathF.Min(0.05f, room), random.Chance(0.7f) ? new(Bands.Clay, new(0.80f, 0.62f, 0.40f)) : null, 8);
                if (m.Close && random.Chance(0.6f)) Tableware.Cup(m, wood, new(x + 0.13f, y, z - s * 0.03f), 0.036f, MathF.Min(0.09f, room));
            }
        float high = MathF.Min(room, 0.21f);
        m.Loaf(new(-w * 0.14f, y, d * 0.03f), 0.085f, random.Around(0.6f));
        if (high > 0.1f) m.Pot(new(m.Wealth > 0.4f ? Bands.Glaze : Bands.Clay, m.Wealth > 0.4f ? new(0.55f, 0.62f, 0.50f) : new(0.92f, 0.86f, 0.80f)), new(w * 0.13f, y, -d * 0.04f), high * 0.36f, high, Tableware.Pitcher, 9, 1, 0.35f, random.Around(1));
        if (m.H - y > 0.1f)
        {
            float tall = MathF.Min(0.13f, room * 0.62f);
            m.Bowl(m.Metal, new(0, y, -d * 0.12f), 0.05f, 0.018f, null, 8);
            m.Candle(new(0, y + 0.004f, -d * 0.12f), tall, 0.018f, 6);
            m.Flame("flame", new(0, y + tall, -d * 0.12f), MathF.Min(0.06f, room * 0.34f), 3);
        }
    }
}
