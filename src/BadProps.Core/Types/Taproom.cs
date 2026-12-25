using System.Numerics;

namespace BadProps.Core.Types;

internal static class Taproom
{
    public static readonly PropType Bar = new("bar_counter", "Bar counter", Category.Furniture)
    {
        About = "The guests stand in front, the host between the counter and the kegs. Where there is no room for that, the kegs are left out.",
        Size = new(2.3f, 1.6f, 1.7f), Min = new(0.9f, 0.85f, 0.4f), Max = new(5.0f, 2.4f, 2.6f), Budget = 1320, Aliases = ["bar"],
        Settings =
        [
            Setting.Choice("front", "Front", new("planks", "Planks", 0, 0.5f), new("panels", "Panels", 0.35f)),
            Setting.Number("kegs", "Kegs", 5, 0, 7, 1, "As many as there is room for"), Setting.Number("mugs", "Mugs", 4, 0, 8, 1), Setting.Switch("jug", "Jug", true), Casks.Hoops, Common.Wood,
        ],
        Make = m =>
        {
            var random = m.Random("bar");
            bool rack = m.D > 1.25f && m.H > 1.25f && m.Number("kegs") > 0;
            float top = Math.Clamp(m.H * 0.64f, 0.8f, 1.08f), x = m.W / 2, deep = MathF.Min(m.D, 0.56f), front = m.D / 2, back = front - deep, thick = 0.05f, face = front - 0.10f;
            m.Always(() => m.Planking(new(-x, top - thick, back), new(x, top, front), 0, 2, 3, 0.010f, Edges.Top | Edges.Front, Faces.None));

            // The body: a front that the guests see, and shelves towards the host.
            float side = x - 0.07f;
            if (m.Choice("front") == "panels")
            {
                int panels = Math.Clamp((int)MathF.Round(side * 2 / 0.7f), 1, 6);
                for (int i = 0; i < panels; i++)
                    m.Always(() => m.Panelled(m.Wood, new(Geo.Lerp(-side, side, i / (float)panels), 0.08f, face - 0.03f), new(Geo.Lerp(-side, side, (i + 1f) / panels), top - thick, face), 0.075f, 0.014f));
                m.Block(m.Wood.Shade(0.85f), new(-side - 0.012f, 0, face - 0.03f), new(side + 0.012f, 0.08f, face + 0.014f), 0.008f, Edges.Top, Faces.Back | Faces.Bottom, 0);
            }
            else m.Always(() => m.Block(m.Boards, new(-side, 0, face - 0.03f), new(side, top - thick, face), 0, Edges.None, Faces.Top | Faces.Bottom | Faces.Back, 1));
            Maker.Sides(s => m.Always(() => m.Block(m.Boards, new(s > 0 ? side - 0.03f : -side, 0, back + 0.05f), new(s > 0 ? side : -side + 0.03f, top - thick, face - 0.03f), 0, Edges.None, Faces.Top | Faces.Bottom | Faces.Front, 1)));
            foreach (float y in (float[])[0.10f, top * 0.52f]) m.Block(m.Wood.Shade(0.8f), new(-side + 0.03f, y - 0.03f, back + 0.07f), new(side - 0.03f, y, face - 0.03f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Front, 0);
            m.Face(m.Boards.Shade(0.45f), new(side, 0, face - 0.031f), new(-side, 0, face - 0.031f), new(-side, top - thick, face - 0.031f), new(side, top - thick, face - 0.031f));

            // Mugs where the guests left them, the jug in the middle.
            int mugs = (int)m.Number("mugs"), places = mugs + (m.On("jug") ? 1 : 0), jug = m.On("jug") ? mugs / 2 : -1;
            float tall = MathF.Min(0.14f, m.H - top);
            if (m.Level < 2 && tall > 0.05f) for (int i = 0; i < places; i++)
                {
                    float room = side * 2 / places, px = (i + 0.5f) * room - side + random.Around(room * 0.25f), pz = Geo.Lerp(back, front, random.Between(0.3f, 0.75f));
                    if (i == jug) m.Pot(m.Clay, new(px, top, pz), 0.085f, MathF.Min(0.25f, m.H - top), Tableware.Pitcher, 8, 1, 0.4f, random.Around(0.8f) + MathF.PI);
                    else if (m.Close) Tableware.Cup(m, m.Wood.Shade(1.05f), new(px, top, pz), 0.042f, tall);
                }
            m.Holds(new(0, top, (back + front) / 2), x * 2, deep, m.H - top);
            m.Bump(new(-x, 0, back), new(x, top, front));
            m.Use("work", new(0, 0, back - 0.25f), Vector3.UnitZ);
            if (rack) Kegs(m, -m.D / 2, MathF.Min(0.58f, back + m.D / 2 - 0.42f));
        },
    };

    /// <summary>Two rows of lying kegs in a frame against the wall, their taps to the front.</summary>
    private static void Kegs(Maker m, float back, float deep)
    {
        const float post = 0.07f;
        float inner = m.W / 2 - post, half = deep / 2, z = back + half, row = MathF.Min((m.H - 0.24f) / 2, 0.72f);
        int most = Math.Max(1, (int)(inner * 2 / 0.62f)), below = Math.Min(most, (int)MathF.Ceiling(m.Number("kegs") / 2)), above = Math.Min(most, (int)m.Number("kegs") - below);
        float r = MathF.Min(MathF.Min(inner / below, row / 2 - 0.03f), 0.30f) * 0.97f, high = 0.22f + (above > 0 ? row : 0);
        Maker.Sides(s =>
        {
            foreach (float pz in (float[])[back, back + deep - post]) m.Always(() => m.Block(m.Wood, new(s * (inner + post / 2) - post / 2, 0, pz), new(s * (inner + post / 2) + post / 2, above > 0 ? m.H : high + 0.22f, pz + post), 0.010f, Edges.AlongY | Edges.Top, Faces.Bottom, 1));
            m.Block(m.Wood, new(s * (inner + post / 2) - 0.025f, high - 0.12f, back + post), new(s * (inner + post / 2) + 0.025f, high - 0.05f, back + deep - post), 0, Edges.None, Faces.Front | Faces.Back);
        });
        m.Bump(new(-m.W / 2, 0, back), new(m.W / 2, above > 0 ? m.H : high + 0.22f, back + deep));
        for (int level = 0; level < (above > 0 ? 2 : 1); level++)
        {
            float rest = 0.22f + level * row;
            int count = level == 0 ? below : above;
            foreach (float pz in (float[])[back + post, back + deep - post * 2]) m.Always(() => m.Block(m.Wood, new(-inner, rest - 0.08f, pz), new(inner, rest, pz + post), 0.006f, Edges.Top | Edges.Front, Faces.Left | Faces.Right, 0));
            for (int i = 0; i < count; i++) m.At((i - (count - 1) / 2f) * inner * 2 / MathF.Max(count, 1), rest + r * 0.94f, z, () => Keg(m, r, half));
        }
    }

    /// <summary>A keg along the Z axis, its middle at the origin.</summary>
    private static void Keg(Maker m, float r, float half)
    {
        float end = r * 0.84f;
        m.At(Matrix4x4.CreateRotationX(MathF.PI / 2), () =>
        {
            m.Always(() => m.Lathe(m.Boards, m.Level == 0 ? [(end, -half), (r * 0.98f, -half * 0.35f), (r * 0.98f, half * 0.35f), (end, half), (end - 0.022f, half), (end - 0.026f, half - 0.03f)] : [(end, -half), (r, 0), (end, half)], 10, true, 50, bottom: m.Level < 2));
            m.Always(() => m.Plate(new(m.Boards.Band, m.Boards.Tint), m.Level == 0 ? end - 0.025f : end, m.Level == 0 ? half - 0.03f : half, 10));
            var hoop = Casks.HoopFinish(m);
            m.Hoop(hoop, end + r * 0.03f, half * 0.76f, end + r * 0.01f, half * 0.92f, 10);
            m.Hoop(hoop, r * 0.985f, half * 0.26f, r * 0.96f, half * 0.42f, 10);
        });
        // The tap stays behind the frame.
        float low = -end * 0.62f;
        m.Beam(m.Wood.Shade(0.8f), new(0, low, half - 0.035f), new(0, low, half + 0.075f), Vector3.UnitY, 0.034f, 0.034f, 0, Edges.None, Faces.Left);
        m.Block(m.Wood.Shade(0.8f), new(-0.011f, low + 0.017f, half + 0.030f), new(0.011f, low + 0.075f, half + 0.052f), 0, Edges.None, Faces.Bottom);
    }
}
