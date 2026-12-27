using System.Numerics;

namespace BadProps.Core.Types;

internal static class Seats
{
    public static readonly PropType Chair = new("chair", "Chair", Category.Furniture)
    {
        About = "From a plank with four pegs to a seat for the head of the table.",
        Size = new(0.48f, 0.98f, 0.50f), Min = new(0.34f, 0.7f, 0.34f), Max = new(0.8f, 1.7f, 0.75f), Budget = 420,
        Settings =
        [
            Setting.Choice("style", "Style", new("plank", "Plank with a carved back", 0, 0.45f), new("ladder", "Ladder back", 0.15f, 0.75f), new("panelled", "Panelled armchair", 0.7f)),
            Setting.Switch("cushion", "Cushion", false), Common.Wood, Common.Cloth,
        ],
        Make = m =>
        {
            float seat = Math.Clamp(m.H * 0.46f, 0.32f, 0.47f);
            switch (m.Choice("style"))
            {
                case "plank": PlankChair(m, seat); break;
                case "ladder": LadderChair(m, m.W, m.H, m.D, seat, false); break;
                default: PanelledChair(m, seat); break;
            }
            if (m.On("cushion")) m.Cushion(m.Cloth, new(-m.W * 0.40f, seat - 0.004f, -m.D * 0.32f), new(m.W * 0.40f, seat + 0.055f, m.D * 0.42f));
            m.Use("sit", new(0, seat, 0), Vector3.UnitZ);
            m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, seat, m.D / 2));
            m.Bump(new(-m.W / 2, seat, -m.D / 2), new(m.W / 2, m.H, -m.D / 2 + 0.08f));
        },
    };

    public static readonly PropType Stool = new("stool", "Stool", Category.Furniture)
    {
        Size = new(0.36f, 0.45f, 0.36f), Min = new(0.2f, 0.2f, 0.2f), Max = new(0.6f, 0.8f, 0.6f), Budget = 190,
        Settings = [Setting.Choice("style", "Style", new("round", "Round, three legs", 0, 0.7f), new("four", "Round, four legs", 0.3f), new("board", "Sawn boards", 0.1f, 0.6f)), Common.Wood],
        Make = m =>
        {
            string style = m.Choice("style");
            if (style == "board")
            {
                m.Slab(m.Wood, new(-m.W / 2, m.H - 0.035f, -m.D * 0.40f), new(m.W / 2, m.H, m.D * 0.40f), 0.009f, Faces.None, 0);
                Maker.Sides(s => m.At(Geo.Place(s * m.W * 0.34f, 0, 0, MathF.PI / 2), () => m.SawnBoard(m.Wood, m.D * 0.72f, 0.72f, 0, m.H - 0.035f, 0.03f)));
                m.Block(m.Wood, new(-m.W * 0.34f, m.H * 0.62f, -0.014f), new(m.W * 0.34f, m.H * 0.8f, 0.014f), 0.006f, Edges.Bottom, Faces.Left | Faces.Right);
            }
            else RoundStool(m, MathF.Min(m.W, m.D), m.H, style == "four" ? 4 : 3);
            m.Use("sit", new(0, m.H, 0), Vector3.UnitZ);
        },
    };

    public static readonly PropType Bench = new("bench", "Bench", Category.Furniture)
    {
        Size = new(1.5f, 0.45f, 0.34f), Min = new(0.6f, 0.3f, 0.22f), Max = new(3.2f, 1.2f, 0.7f), Budget = 130, Aliases = ["pew"],
        Settings = [Setting.Choice("style", "Style", new("sawn", "Sawn boards", 0.1f), new("split", "Half a log on pegs", 0, 0.25f)), Setting.Switch("back", "With a back", false, "Needs a place higher than 70 cm"), Common.Wood],
        Make = m =>
        {
            bool back = m.On("back") && m.H > 0.7f;
            float seat = back ? MathF.Min(0.46f, m.H * 0.5f) : MathF.Min(m.H, 0.5f);
            if (m.Choice("style") == "split") SplitLog(m, m.W, seat, m.D); else PlankBench(m, m.W, seat, m.D);
            if (back)
            {
                Maker.Sides(s => m.Beam(m.Wood, new(s * m.W * 0.42f, seat - 0.08f, -m.D / 2 + 0.045f), new(s * m.W * 0.42f, m.H, -m.D / 2 + 0.022f), Vector3.UnitZ, 0.05f, 0.04f, 0.008f, Edges.AlongX, Faces.Left));
                float low = seat + (m.H - seat) * 0.42f;
                m.Planking(new(-m.W / 2, low, -m.D / 2 + 0.042f), new(m.W / 2, m.H - 0.02f, -m.D / 2 + 0.07f), 0, 1, 2, 0.007f, Edges.Front);
                m.Bump(new(-m.W / 2, seat, -m.D / 2), new(m.W / 2, m.H, -m.D / 2 + 0.08f));
            }
            int places = Math.Max(1, (int)(m.W / 0.6f));
            for (int i = 0; i < places; i++) m.Use("sit", new(((i + 0.5f) / places - 0.5f) * m.W * 0.94f, seat, 0), Vector3.UnitZ);
            m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, seat, m.D / 2));
        },
    };

    internal static void PlankBench(Maker m, float w, float h, float d)
    {
        const float thick = 0.045f;
        m.Slab(m.Wood, new(-w / 2, h - thick, -d / 2), new(w / 2, h, d / 2), 0.011f, Faces.None, 0);
        float x = w / 2 - MathF.Min(0.2f, w * 0.14f);
        Maker.Sides(s => m.At(Geo.Place(s * x, 0, 0, MathF.PI / 2), () => m.SawnBoard(m.Wood, d * 0.88f, 0.66f, 0, h - thick, 0.04f)));
        m.Block(m.Wood, new(-x - 0.05f, h * 0.55f, -0.017f), new(x + 0.05f, h * 0.55f + 0.075f, 0.017f), 0.007f, Edges.Top);
    }

    /// <summary>The flat side of a split log is the seat.</summary>
    private static void SplitLog(Maker m, float w, float h, float d)
    {
        float belly = MathF.Min(d * 0.42f, h * 0.35f);
        var bark = new Finish(Bands.Wood, m.Wood.Tint * 0.62f);
        m.Always(() =>
        {
            // The round side, from one long edge under the log to the other.
            m.Sheet(bark, 1, m.Close ? 6 : 3, new(w, d * 1.3f), (u, v) => { float a = MathF.PI * v; return new((u - 0.5f) * w, h - 0.012f - MathF.Sin(a) * belly, -MathF.Cos(a) * d / 2); });
            m.Block(m.Wood, new(-w / 2, h - 0.013f, -d / 2), new(w / 2, h, d / 2), 0.006f, Edges.Top, Faces.Bottom, 0);
            Maker.Sides(s => m.At(Geo.Place(s * w / 2, 0, 0, s * MathF.PI / 2), () =>
            {
                int n = m.Close ? 6 : 3;
                m.Face(new(Bands.EndGrain, m.Wood.Tint), [.. Enumerable.Range(0, n + 1).Select(i => { float a = MathF.PI * i / n; return new Vector3(-MathF.Cos(a) * d / 2, h - 0.012f - MathF.Sin(a) * belly, 0); })]);
            }));
        });
        foreach (int s in (int[])[-1, 1])
            foreach (int t in (int[])[-1, 1])
                m.SquareLeg(new(s * w * 0.41f, 0, t * d * 0.42f), new(s * w * 0.35f, h - belly * 0.75f, t * d * 0.14f), 0.05f, 0.8f);
    }

    internal static void RoundStool(Maker m, float w, float h, int legs)
    {
        float r = w / 2, thick = MathF.Min(0.045f, h * 0.12f);
        var top = new Finish(m.Wood.Band, m.Wood.Tint, m.Rustic ? Bands.Boards : null);
        m.Lathe(top, [(r * 0.90f, h - thick), (r, h - thick * 0.62f), (r, h - thick * 0.22f), (r * 0.94f, h)], 12, crease: 30, top: true);
        for (int i = 0; i < legs; i++)
        {
            float a = MathF.Tau * (i + 0.5f) / legs;
            m.At(Matrix4x4.CreateRotationY(a), () =>
            {
                Vector3 foot = new(0, 0, r * 0.90f), head = new(0, h - thick, r * 0.52f);
                float leg = Math.Clamp(w * 0.11f, 0.022f, 0.045f);
                m.Beam(m.Wood, head, m.Stray(foot, h) + new Vector3(0, leg * 0.2f, -leg * 0.35f), Vector3.UnitZ, leg, leg, leg * 0.28f, Edges.AlongX, Faces.Left | Faces.Right, 0.8f);
            });
        }
        // Rungs keep the legs apart.
        if (legs == 4)
            for (int i = 0; i < 4; i++)
                m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () => { float y = h * (0.28f + 0.09f * (i % 2)), at = r * 0.55f; m.Beam(m.Wood, new(-at, y, at), new(at, y, at), Vector3.UnitY, 0.02f, 0.02f, 0, Edges.None, Faces.Left | Faces.Right); });
    }

    /// <summary>Two posts with slats between them and a seat of woven rush.</summary>
    /// <param name="simple">Fewer triangles, for a chair among many.</param>
    internal static void LadderChair(Maker m, float w, float h, float d, float seat, bool simple)
    {
        float post = 0.038f, x = w / 2 - post / 2, front = d / 2 - post / 2, back = -d / 2 + post / 2, lean = MathF.Min(0.06f, d * 0.12f);
        Maker.Sides(s =>
        {
            m.SquareLeg(new(s * x, 0, front), new(s * x, seat + 0.012f, front), post);
            // Back posts lean from the seat up.
            m.Beam(m.Wood, new(s * x, seat, back + lean), new(s * x, 0, back + lean * 0.7f), Vector3.UnitZ, post, post, post * 0.16f, Edges.AlongX, Faces.Left | Faces.Right);
            m.Beam(m.Wood, new(s * x, seat, back + lean), new(s * x, h, back + 0.003f), Vector3.UnitZ, post, post, post * 0.16f, Edges.AlongX, Faces.Left, 0.8f);
            for (int i = 0; i < (simple ? 1 : 2); i++) m.Beam(m.Wood, new(s * x, seat * (0.30f + 0.3f * i), back + lean), new(s * x, seat * (0.30f + 0.3f * i), front), Vector3.UnitY, 0.02f, 0.024f, 0, Edges.None, Faces.Left | Faces.Right);
        });
        m.Beam(m.Wood, new(-x, seat * 0.42f, front), new(x, seat * 0.42f, front), Vector3.UnitY, 0.02f, 0.026f, 0, Edges.None, Faces.Left | Faces.Right);
        // The seat sags a little between its rails.
        m.Block(new(Bands.Burlap, new(0.98f, 0.92f, 0.76f)), new(-x, seat - 0.035f, back + lean), new(x, seat, front), 0.014f, Edges.Top | Edges.Bottom, Faces.None, 0);
        int slats = simple ? 2 : 3;
        for (int i = 0; i < slats; i++)
        {
            float y = Geo.Lerp(seat + 0.14f, h - 0.09f, i / (slats - 1f)), z = Geo.Lerp(back + lean, back, (y - seat) / (h - seat)), tall = 0.062f;
            // Bent backwards in the middle, and the top one is curved.
            m.Block(m.Wood, new(-x, y - tall / 2, z - 0.008f), new(x, y + tall / 2, z + 0.008f), 0.004f, Edges.Front, Faces.Left | Faces.Right, 0);
        }
    }

    private static void PlankChair(Maker m, float seat)
    {
        float w = m.W, d = m.D, thick = 0.04f, z0 = -d / 2;
        // The seat is wider in front.
        m.Block(m.Wood, new(-w / 2, seat - thick, z0 + 0.02f), new(w / 2, seat, d / 2), 0.01f, Edges.Top, Faces.None, 2, p => new(p.X * Geo.Lerp(0.80f, 1, (p.Z - z0) / d), p.Y, p.Z));
        foreach (int s in (int[])[-1, 1])
            foreach (int t in (int[])[-1, 1])
                m.SquareLeg(new(s * w * 0.42f, 0, t * d * 0.41f), new(s * w * 0.27f, seat - thick, t * d * 0.27f), 0.042f, 0.78f);
        // A board with shoulders, a round head and a hole to lift it by.
        float top = m.H, waist = w * 0.20f, broad = w * 0.41f;
        float tall = top - seat, lean = MathF.Atan2(0.05f, tall), high = tall / MathF.Cos(lean) - 0.006f;
        m.At(Matrix4x4.CreateRotationX(-lean) * Matrix4x4.CreateTranslation(0, seat, z0 + 0.066f), () =>
        {
            m.Always(() => m.Sawn(m.Wood, [(waist * 0.9f, -0.01f), (waist, high * 0.16f), (broad * 0.72f, high * 0.34f), (broad, high * 0.56f), (broad * 0.95f, high * 0.80f), (broad * 0.70f, high * 0.94f), (broad * 0.36f, high)], 0.026f, 0.005f, true));
            if (m.Close) foreach (int s in (int[])[-1, 1]) m.Lathe(new(Bands.Soot, new(1.4f, 1.2f, 1)), [(0.026f, 0), (0, 0.0012f)], 7, warp: p => new(p.X * s, high * 0.70f - p.Z, s * (0.0132f + p.Y)));
        });
    }

    private static void PanelledChair(Maker m, float seat)
    {
        float w = m.W, d = m.D, post = 0.05f, x = w / 2 - post / 2, front = d / 2 - post / 2, back = -d / 2 + post / 2, arm = seat + 0.23f;
        Maker.Sides(s =>
        {
            m.Block(m.Wood, new(s * x - post / 2, 0, back - post / 2), new(s * x + post / 2, m.H - 0.05f, back + post / 2), 0.008f, Edges.AlongY, Faces.Bottom);
            m.Lathe(m.Metal == m.Iron ? m.Wood : m.Metal, [(0.016f, m.H - 0.05f), (0.027f, m.H - 0.028f), (0.018f, m.H - 0.006f), (0, m.H)], 6, crease: 80, warp: p => p + new Vector3(s * x, 0, back));
            m.At(s * x, 0, front, () => m.TurnedLeg(default, arm, post));
            m.Block(m.Wood, new(s * x - post * 0.62f, arm, back), new(s * x + post * 0.62f, arm + 0.032f, d / 2), 0.009f, Edges.Top | Edges.Front, Faces.Back, 2);
            m.Block(m.Wood, new(s * x - 0.012f, seat - 0.12f, back), new(s * x + 0.012f, seat - 0.02f, front), 0, Edges.None, Faces.Front | Faces.Back | Faces.Top);
        });
        m.Block(m.Wood, new(-x, seat - 0.12f, front - 0.012f), new(x, seat - 0.02f, front + 0.012f), 0.005f, Edges.Bottom, Faces.Left | Faces.Right | Faces.Top);
        m.Block(m.Wood, new(-w / 2, seat - 0.03f, back), new(w / 2, seat, d / 2), 0.008f, Edges.Top, Faces.Back, 0);
        m.Panelled(m.Wood, new(-x + post / 2, seat, back - 0.014f), new(x - post / 2, m.H - 0.10f, back + 0.014f), 0.06f, 0.014f, true);
        // A crest over the back.
        m.Block(m.Wood, new(-x + post / 2, m.H - 0.10f, back - 0.018f), new(x - post / 2, m.H - 0.02f, back + 0.018f), 0.007f, Edges.Front, Faces.Left | Faces.Right | Faces.Bottom, 0);
    }
}
