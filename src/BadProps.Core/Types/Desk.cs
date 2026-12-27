using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Things to read.</summary>
internal static class Desk
{
    internal static readonly Finish Paper = new(Bands.Plaster, new(0.97f, 0.89f, 0.72f)), Ink = new(Bands.Soot, new(2.2f, 1.7f, 1.4f));
    private static readonly Vector3[] Covers = [new(0.80f, 0.42f, 0.32f), new(0.46f, 0.58f, 0.44f), new(0.45f, 0.52f, 0.72f), new(1, 0.92f, 0.80f), new(0.55f, 0.42f, 0.38f)];

    public static readonly PropType Book = new("book", "Book", Category.Household)
    {
        About = "Shut, its spine is at the back.",
        Mounts = [Mount.Surface, Mount.Floor],
        Size = new(0.21f, 0.05f, 0.15f), Min = new(0.08f, 0.015f, 0.06f), Max = new(0.8f, 0.2f, 0.6f), Budget = 110,
        Settings = [Setting.Choice("pose", "Lies there", new("shut", "Shut"), new("open", "Open")), Common.Metal],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, h = m.H, board = MathF.Min(h * 0.12f, 0.006f);
            var cover = new Finish(Bands.Leather, m.Random("cover").Pick(Covers));
            if (m.Choice("pose") == "open") { Open(m, cover, x, z, h, board); return; }
            float edge = m.D * 0.035f, back = -z + h * 0.16f;
            m.Always(() => m.Block(cover, new(-x, 0, back), new(x, board, z), 0, Edges.None, Faces.Bottom, 0));
            m.Always(() => m.Block(cover, new(-x, h - board, back), new(x, h, z), board * 0.4f, Edges.Top, Faces.None, 0));
            m.Block(Paper, new(-x + edge, board, back), new(x - edge, h - board, z - edge), 0, Edges.None, Faces.Top | Faces.Bottom | Faces.Back, 0);
            // A rounded back.
            m.Sheet(cover, 1, 4, new(m.W, h * 1.3f), (u, v) => new(Geo.Lerp(x, -x, u), v * h, back - MathF.Sin(v * MathF.PI) * h * 0.16f));
            if (m.Close && m.Wealth > 0.3f)
                foreach (float t in (float[])[-0.55f, 0.55f])
                    m.Strap(m.Metal, [new(t * x, h, -z * 0.2f), new(t * x, h, z - 0.001f), new(t * x, h * 0.35f, z - 0.001f)], [Vector3.UnitY, new(0, 0.7f, 0.7f), Vector3.UnitZ], m.W * 0.07f, 0.0015f);
        },
    };

    /// <param name="picture">The side that is left free for a picture: 1 is the right one, 0 none.</param>
    /// <returns>How high the pages are at an X.</returns>
    internal static Func<float, float> Open(Maker m, Finish cover, float x, float z, float h, float board, int picture = 0)
    {
        m.Always(() => m.Block(cover, new(-x, 0, -z), new(x, board, z), 0, Edges.None, Faces.Bottom, 0));
        float edge = m.D * 0.035f, more = m.Random("page").Around(0.12f);
        // Pages rise from the fold and fall towards the edge. One side is thicker than the other.
        float Y(float px) { float t = MathF.Abs(px) / (x - edge), thick = 1 - MathF.Max(0, MathF.Sign(px) * more) * 2; return Geo.Lerp(board, h * thick, t < 0.35f ? Geo.Lerp(0.72f, 1, t / 0.35f) : Geo.Lerp(1, 0.80f, (t - 0.35f) / 0.65f)); }
        Maker.Sides(s =>
        {
            float peak = s * (x - edge) * 0.35f, end = s * (x - edge);
            foreach (var (a, b) in ((float, float)[])[(0, peak), (peak, end)])
                m.Always(() => m.Block(Paper, new(MathF.Min(a, b), board, -z + edge), new(MathF.Max(a, b), h, z - edge), 0, Edges.None, Faces.Bottom | (a == 0 ? Faces.Left | Faces.Right : s > 0 ? Faces.Left : Faces.Right), 0, p => p.Y > board + 1e-5f ? p with { Y = Y(p.X) } : p));
            // Lines of writing.
            if (!m.Close || s == picture) return;
            for (int i = 0; i < 7; i++)
            {
                float pz = Geo.Lerp(-z * 0.68f, z * 0.62f, i / 6f), a = s * (x - edge) * 0.40f, b = s * (x - edge) * (i == 6 ? 0.66f : 0.88f), t = m.D * 0.014f, up = h * 0.012f;
                if (a > b) (a, b) = (b, a);
                m.Face(Ink, new(a, Y(a) + up, pz + t), new(b, Y(b) + up, pz + t), new(b, Y(b) + up, pz - t), new(a, Y(a) + up, pz - t));
            }
        });
        return Y;
    }

    public static readonly PropType Chart = new("chart", "Sea chart", Category.Household)
    {
        About = "Land, courses and a compass rose, spread out on a table.",
        Mounts = [Mount.Surface],
        Size = new(0.63f, 0.012f, 0.44f), Min = new(0.2f, 0.006f, 0.15f), Max = new(1.6f, 0.08f, 1.2f), Budget = 90, Aliases = ["map"],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, flat = 0.0015f, over = 0.0012f;
            var random = m.Random("chart");
            float left = random.Between(0.4f, 1), right = random.Between(0.4f, 1);
            // It was rolled up, so its ends do not lie flat.
            m.Always(() => m.Sheet(Paper, 6, 1, new(m.W, m.D), (u, v) => { float t = u * 2 - 1, curl = MathF.Max(0, (MathF.Abs(t) - 0.6f) / 0.4f); return new(t * x, flat + (m.H - flat) * curl * curl * (t < 0 ? left : right), Geo.Lerp(z, -z, v)); }));
            if (!m.Close) return;
            for (int i = 0; i < 3; i++)
            {
                // A coast every time in its own corner.
                float cx = (i - 1) * x * 0.36f, cz = (i == 1 ? 0.45f : -0.38f) * z * (random.Chance(0.5f) ? 1 : -1), size = MathF.Min(x * 0.27f, z * 0.52f) * random.Between(0.7f, 1);
                var land = new Finish(Bands.Plaster, random.Pick<Vector3>([new(0.62f, 0.52f, 0.30f), new(0.50f, 0.52f, 0.32f), new(0.68f, 0.46f, 0.30f)]));
                m.Face(land, [.. Enumerable.Range(0, 8).Select(k => { float a = MathF.Tau * k / 8, r = size * random.Between(0.72f, 1); return new Vector3(cx + MathF.Cos(a) * r, over + flat, cz - MathF.Sin(a) * r); })]);
            }
            // A line around it all.
            float bx = x * 0.60f, bz = z * 0.90f, line = m.D * 0.004f, by = flat + over;
            Maker.Sides(s =>
            {
                m.Face(Ink, new(-bx, by, s * bz + line), new(bx, by, s * bz + line), new(bx, by, s * bz - line), new(-bx, by, s * bz - line));
                m.Face(Ink, new(s * bx - line, by, bz), new(s * bx + line, by, bz), new(s * bx + line, by, -bz), new(s * bx - line, by, -bz));
            });
            // Courses that meet in the rose.
            Vector3 rose = new(random.Around(x * 0.3f), flat + over * 1.6f, random.Around(z * 0.2f));
            for (int i = 0; i < 6; i++)
            {
                float a = MathF.PI * i / 6 + 0.13f, reach = MathF.Min(x * 0.58f - MathF.Abs(rose.X), z * 0.9f - MathF.Abs(rose.Z));
                Vector3 way = new Vector3(MathF.Cos(a), 0, -MathF.Sin(a)) * reach, side = new Vector3(MathF.Sin(a), 0, MathF.Cos(a)) * m.D * 0.0022f;
                m.Face(Ink, rose - way + side, rose + way + side, rose + way - side, rose - way - side);
            }
            var red = new Finish(Bands.Plaster, new(0.72f, 0.22f, 0.16f));
            for (int i = 0; i < 2; i++)
            {
                float a = MathF.PI / 2 * i, r = m.D * 0.085f;
                Vector3 way = new Vector3(MathF.Cos(a), 0, -MathF.Sin(a)) * r, side = new Vector3(MathF.Sin(a), 0, MathF.Cos(a)) * r * 0.2f, up = new(0, 0.0004f * (i + 1), 0);
                m.Face(red, rose - way + up, rose + side + up, rose + way + up, rose - side + up);
            }
        },
    };
}
