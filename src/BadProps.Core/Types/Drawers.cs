using System.Numerics;

namespace BadProps.Core.Types;

internal static class Drawers
{
    public static readonly PropType Chest = new("drawer_chest", "Drawer chest", Category.Storage)
    {
        About = "Every drawer can be pulled out, except the many small ones for herbs. The one like a staircase can be climbed.",
        Size = new(1.04f, 1.2f, 0.48f), Min = new(0.45f, 0.4f, 0.25f), Max = new(2.4f, 2.6f, 1.0f), Budget = 1260, Aliases = ["tansu"],
        Settings =
        [
            Setting.Choice("style", "Style", new("wide", "Wide drawers"), new("herbs", "Many small ones", 0.25f), new("steps", "Like a staircase", 0.35f)), Setting.Switch("fittings", "Iron corners", true), Storage.Open, Common.Wood, Common.Metal,
        ],
        Make = m =>
        {
            string style = m.Choice("style");
            float x = m.W / 2, z = m.D / 2, front = z - 0.026f, foot = MathF.Min(0.06f, m.H * 0.06f);
            int number = 0;
            if (style == "steps")
            {
                int steps = Math.Clamp((int)MathF.Round(m.H / 0.32f), 3, 4);
                float wide = m.W / steps;
                for (int i = 0; i < steps; i++)
                {
                    float a = -x + wide * i, high = m.H * (i + 1) / steps;
                    Body(a, a + wide, high, i < steps - 1 ? Faces.Right : Faces.None);
                    int cells = Math.Clamp((int)MathF.Round(high / 0.5f), 1, 3);
                    for (int k = 0; k < cells; k++) Cell(a, a + wide, Geo.Lerp(foot, high - 0.03f, k / (float)cells), Geo.Lerp(foot, high - 0.03f, (k + 1f) / cells));
                    m.Bump(new(a, 0, -z), new(a + wide, high, z));
                }
            }
            else
            {
                Body(-x, x, m.H, Faces.None);
                bool herbs = style == "herbs";
                float top = m.H - 0.035f;
                int rows = Math.Clamp((int)MathF.Round((top - foot) / (herbs ? 0.22f : 0.30f)), 1, herbs ? 5 : 4);
                for (int r = 0; r < rows; r++)
                {
                    // Large ones below, for a chest that doesn't fall over.
                    float low = foot + (top - foot) * Height(r), high = foot + (top - foot) * Height(r + 1);
                    int across = herbs ? Math.Clamp((int)MathF.Round(m.W / 0.22f), 2, 5) : r == 0 || m.W < 0.6f ? 1 : r == rows - 1 && rows > 2 ? 3 : 2;
                    float inner = x - 0.03f, split = across == 2 ? r % 2 == 0 ? 0.4f : 0.6f : 0;
                    for (int c = 0; c < across; c++)
                    {
                        float a = across == 2 ? c == 0 ? 0 : split : c / (float)across, b = across == 2 ? c == 0 ? split : 1 : (c + 1f) / across;
                        Cell(Geo.Lerp(-inner, inner, a), Geo.Lerp(-inner, inner, b), low, high, herbs);
                    }
                }
                m.Holds(new(0, m.H, 0), m.W, m.D, 1);

                float Height(int row) => herbs ? row / (float)rows : row * (2.6f * rows - row) / (1.6f * rows * rows);
            }
            m.Use("open", new(0, m.H * 0.5f, z), Vector3.UnitZ);

            void Body(float a, float b, float high, Faces hide)
            {
                m.Block(m.Boards, new(a, 0, -z), new(b, high - 0.028f, front - 0.012f), 0, Edges.None, Faces.Bottom | Faces.Top | Faces.Front | hide, 1);
                m.Always(() => m.Face(m.Wood.Shade(0.45f), new(a, 0, front - 0.012f), new(b, 0, front - 0.012f), new(b, high - 0.028f, front - 0.012f), new(a, high - 0.028f, front - 0.012f)));
                m.Block(m.Wood, new(a, high - 0.028f, -z), new(b, high, z), 0.007f, Edges.Front | Edges.Top, hide, 0);
                foreach (float s in (float[])[a, b - 0.03f]) m.Block(m.Wood, new(s, 0, front - 0.012f), new(s + 0.03f, high - 0.028f, front + 0.006f), 0, Edges.None, Faces.Top | Faces.Bottom | Faces.Back, 1);
                m.Block(m.Wood, new(a + 0.03f, 0, front - 0.012f), new(b - 0.03f, foot, front + 0.006f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Bottom | Faces.Back, 0);
                if (!m.On("fittings") || !m.Close) return;
                // Iron around the corners.
                float iron = MathF.Min(0.055f, (b - a) * 0.14f);
                foreach (float y in (float[])[0.004f, high - 0.030f - iron])
                    for (int s = 0; s < 2; s++)
                        m.Block(m.Metal, new(s == 0 ? a - 0.002f : b - iron, y, front - iron), new(s == 0 ? a + iron : b + 0.002f, y + iron, front + 0.009f), 0, Edges.None, Faces.Back | Faces.Bottom | Faces.Top | (s == 0 ? Faces.Right : Faces.Left | hide), 0);
            }

            void Cell(float a, float b, float low, float high, bool still = false)
            {
                Vector3 min = new(a + 0.006f + (style == "steps" ? 0.03f : 0), low + 0.006f, front - 0.014f), max = new(b - 0.006f - (style == "steps" ? 0.03f : 0), high - 0.006f, front + 0.010f);
                float cx = (a + b) / 2, cy = (low + high) / 2;
                if (still)
                {
                    m.Always(() => m.Block(m.Wood.Shade(1.1f), min, max, 0, Edges.None, Faces.Back | (m.Level == 2 ? ~Faces.Front : 0), 0));
                    if (m.Close) m.Always(() => m.Lathe(m.Metal, [(0.012f, 0), (0.014f, 0.010f), (0, 0.016f)], 4, warp: p => new(cx + p.X, cy - p.Z, front + 0.010f + p.Y)));
                    return;
                }
                m.Sliding("drawer_" + ++number, new(cx, cy, front), Vector3.UnitZ, m.D * 0.55f, m.Number("open"), () =>
                {
                    m.Always(() => m.Block(m.Wood.Shade(1.1f), min, max, 0.006f, Edges.Front, Faces.Back, 0));
                    float plate = MathF.Min(0.055f, (b - a) * 0.16f);
                    if (m.Level < 2) m.Always(() => m.Block(m.Metal, new(cx - plate, cy - 0.012f, front + 0.010f), new(cx + plate, cy + 0.020f, front + 0.013f), 0, Edges.None, Faces.Back, 0));
                    if (!m.Close) return;
                    m.At(cx, cy + 0.006f, front + 0.017f, () => m.Tube(m.Metal, [new(-plate * 0.8f, 0.004f, -0.004f), new(-plate * 0.7f, -0.026f, 0.003f), new(plate * 0.7f, -0.026f, 0.003f), new(plate * 0.8f, 0.004f, -0.004f)], 0.004f, 3));
                    // The box behind the front, seen when it is pulled out.
                    var dark = m.Wood.Shade(0.62f);
                    float end = -z + m.D * 0.3f, rim = max.Y - 0.02f;
                    Storage.Hollow(m, new(min.X + 0.014f, min.Y + 0.01f, end), new(max.X - 0.014f, rim, min.Z), dark, "empty");
                    Maker.Sides(s => m.Block(dark, new(s < 0 ? min.X + 0.004f : max.X - 0.014f, min.Y, end), new(s < 0 ? min.X + 0.014f : max.X - 0.004f, rim, min.Z), 0, Edges.None, Faces.Front | Faces.Bottom | (s < 0 ? Faces.Right : Faces.Left), 2));
                });
            }
        },
    };
}
