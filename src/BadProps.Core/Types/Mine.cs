using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>The timber that holds up a gallery. Every piece is as wide and as high as the gallery it stands in.</summary>
internal static class Mine
{
    private static readonly Setting Timber = Setting.Choice("timber", "Timber", new("logs", "Round logs", 0, 0.65f), new("hewn", "Squared", 0.4f));
    private const float Board = 0.035f;

    /// <summary>How thick the posts are for a gallery of this size.</summary>
    private static float Thick(float width, float height) => Math.Clamp(MathF.Min(width, height * 1.2f) * 0.075f, 0.10f, 0.26f);

    /// <summary>A post or beam, round or squared.</summary>
    internal static void Piece(Maker m, Vector3 from, Vector3 to, float thick, bool round, float shade = 1)
    {
        var f = m.Wood.Shade(shade);
        if (!round) { m.Always(() => m.Beam(f, from, to, MathF.Abs(Vector3.Normalize(to - from).Y) > 0.9f ? Vector3.UnitZ : Vector3.UnitY, thick, thick, thick * 0.09f)); return; }
        Vector3 y = Vector3.Normalize(to - from), x = Vector3.Normalize(Vector3.Cross(y, MathF.Abs(y.Y) > 0.9f ? Vector3.UnitX : Vector3.UnitY)), z = Vector3.Cross(x, y);
        // The ends of a post are in the dark, between floor and beam, and it has no corners in between.
        float r = thick / 2, length = Vector3.Distance(from, to), light = MathF.Abs(y.Y) > 0.9f ? 1.22f : 0.92f;
        m.At(new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, from.X, from.Y, from.Z, 1), () => m.Always(() => m.Lathe(f.Shade(light), [(r, 0), (r * 0.93f, length)], 7, true, top: true, bottom: true)));
    }

    /// <summary>Loose boards side by side between two corners. They run along <paramref name="grain"/> and lie next to each other along <paramref name="across"/>.</summary>
    private static void Boards(Maker m, Vector3 min, Vector3 max, int grain, int across, Faces hide = Faces.None)
    {
        if (m.Level == 2) { m.Always(() => m.Block(m.Boards, min, max, 0, Edges.None, hide, grain)); return; }
        var random = m.Random("boards" + min);
        float room = max[across] - min[across];
        int count = Math.Clamp((int)MathF.Round(room / (m.Level == 0 ? 0.27f : 0.5f)), 1, 12);
        for (int i = 0; i < count; i++)
        {
            Vector3 a = min, b = max;
            a[across] = min[across] + room * (i + random.Next() * 0.07f) / count;
            b[across] = min[across] + room * (i + 1 - random.Next() * 0.07f) / count;
            float slip = MathF.Min(0.05f, (max[grain] - min[grain]) * 0.05f);
            a[grain] += random.Next() * slip;
            b[grain] -= random.Next() * slip;
            var f = m.Wood.Shade(random.Between(0.78f, 1.06f));
            m.Always(() => m.Block(f, a, b, 0, Edges.None, hide, grain));
        }
    }

    public static readonly PropType Support = new("mine_support", "Mine support", Category.Mining)
    {
        About = "Two posts and a cap beam, as wide and as high as the gallery. With planks it lines a stretch of gallery as long as it is deep, and one follows the other without a gap.",
        Size = new(2.6f, 2.4f, 0.3f), Min = new(1.2f, 1.4f, 0.12f), Max = new(5.0f, 4.5f, 4.0f), Budget = 640, Joins = true, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["timber_set", "gallery_support"],
        Settings =
        [
            Setting.Choice("style", "Style", new("plain", "Posts and cap"), new("braced", "With braces"), new("cracked", "Cracked", 2)), Timber,
            Setting.Choice("planks", "Planks", new("bare", "None"), new("roof", "Roof", 2), new("walls", "Walls", 2), new("lined", "Roof and walls", 2)), Common.Wood,
        ],
        Make = m =>
        {
            string style = m.Choice("style"), planks = m.Choice("planks");
            bool round = m.Choice("timber") == "logs", roof = planks is "roof" or "lined", walls = planks is "walls" or "lined";
            float x = m.W / 2 - (walls ? Board : 0), top = m.H - (roof ? Board : 0), z = m.D / 2, t = MathF.Min(Thick(m.W, m.H), m.D * 0.95f), under = top - t;
            // The posts lean inwards, unless boards have to lie flat against them.
            float foot = x - t * 0.55f, head = walls ? foot : foot - m.H * 0.055f, lean = (foot - head) / m.H;
            Maker.Sides(s =>
            {
                Piece(m, new(s * foot, t / 2 * lean, 0), new(s * head, under + 0.015f, 0), t, round, 0.95f);
                m.Bump(new(s > 0 ? head - t / 2 : -x, 0, -t / 2), new(s > 0 ? x : t / 2 - head, under, t / 2));
                if (style == "braced") Piece(m, new(s * (Geo.Lerp(foot, head, 0.72f) - t * 0.3f), under * 0.76f, 0), new(s * (head - under * 0.24f), under + 0.01f, 0), t * 0.7f, round, 0.9f);
                // Where the cap lies on the post, a wedge keeps it tight.
                if (m.Close) m.Block(m.Wood.Shade(1.15f), new(s * head - t * 0.62f, under - 0.012f, t * 0.05f), new(s * head + t * 0.45f, under + 0.03f, t * 0.62f > z ? z : t * 0.62f), 0, Edges.None, Faces.Back, 0);
            });
            float end = MathF.Min(x, head + t * 1.15f), mid = top - t / 2;
            if (style == "cracked")
            {
                // The cap has broken in the middle. A third post, put in later, keeps it from coming down.
                float sag = MathF.Min(m.H * 0.085f, 0.24f), at = m.W * 0.05f, drop = t / 2 * sag / end;
                Piece(m, new(-end + drop, mid - drop, 0), new(at + t * 0.25f, mid - sag, 0), t, round);
                Piece(m, new(end - drop, mid - drop, 0), new(at - t * 0.1f, mid - sag, 0), t, round, 0.94f);
                var random = m.Random("splinters");
                if (m.Level < 2) for (int i = 0; i < 6; i++)
                    {
                        float a = at + random.Around(t * 0.6f), up = random.Between(-0.55f, 0.35f) * t, pz = random.Around(t * 0.35f);
                        m.Beam(m.Wood.Shade(1.3f), new(a, mid - sag + up, pz), new(a + random.Around(t * 1.8f), mid - sag + up + random.Between(-0.5f, 0.1f) * t, pz), Vector3.UnitZ, 0.03f, 0.025f, 0, Edges.None, Faces.Left, 0.1f);
                    }
                float below = mid - sag - t * 0.5f;
                Piece(m, new(at + m.W * 0.09f, t * 0.05f, 0), new(at + 0.02f, below - 0.02f, 0), t * 0.85f, true, 1.1f);
                m.Always(() => m.Block(m.Wood.Shade(1.1f), new(at - t, below - 0.035f, -t * 0.45f), new(at + t, below + 0.01f, t * 0.45f), 0, Edges.None, Faces.None, 0));
                m.Bump(new(at - t / 2, 0, -t / 2), new(at + m.W * 0.09f + t / 2, below, t / 2));
            }
            else Piece(m, new(-end, mid, 0), new(end, mid, 0), t, round);
            m.Bump(new(-end, under, -t / 2), new(end, top, t / 2));

            if (roof) { Boards(m, new(-m.W / 2, top, -z), new(m.W / 2, m.H, z), 2, 0); m.Bump(new(-m.W / 2, top, -z), new(m.W / 2, m.H, z)); }
            if (walls) Maker.Sides(s =>
                {
                    Vector3 a = new(s > 0 ? x : -m.W / 2, 0, -z), b = new(s > 0 ? m.W / 2 : -x, top, z);
                    Boards(m, a, b, 2, 1);
                    m.Bump(a, b);
                });
        },
    };

    public static readonly PropType Junction = new("mine_junction", "Mine junction", Category.Mining)
    {
        About = "Posts and beams for the place where galleries meet. A corner is open to the front and to the right, a branch also to the left, a crossing to all sides. Planks close the rest.",
        Size = new(2.8f, 2.4f, 2.8f), Min = new(1.4f, 1.4f, 1.4f), Max = new(6.0f, 4.5f, 6.0f), Budget = 860, Joins = true, Eras = [Era.Medieval, Era.Fantasy], For = ("mine_support", "junction"),
        Settings = [Setting.Choice("shape", "Shape", new("crossing", "Crossing"), new("branch", "Branch"), new("corner", "Corner")), Timber, Setting.Switch("roof", "Planked roof", true), Common.Wood],
        Make = m =>
        {
            string shape = m.Choice("shape");
            bool round = m.Choice("timber") == "logs", roof = m.On("roof"), back = shape != "crossing", left = shape == "corner";
            float x = m.W / 2, z = m.D / 2, t = Thick(MathF.Min(m.W, m.D), m.H) * 1.1f, top = m.H - (roof ? Board : 0), px = x - t * 0.5f - Board, pz = z - t * 0.5f - Board, under = top - t;
            Maker.Sides(s => Maker.Sides(f =>
            {
                Piece(m, new(s * px, 0, f * pz), new(s * px, under + 0.01f, f * pz), t, round, 0.95f);
                m.Bump(new(s * px - t / 2, 0, f * pz - t / 2), new(s * px + t / 2, under, f * pz + t / 2));
                // A brace in each corner, except where it would lie against a wall.
                if (m.Level < 2) Piece(m, new(s * px, under * 0.78f, f * pz), new(s * (px - under * 0.2f), under + 0.01f, f * pz), t * 0.6f, round, 0.88f);
            }));
            Maker.Sides(f => Piece(m, new(-x, top - t / 2, f * pz), new(x, top - t / 2, f * pz), t, round));
            Maker.Sides(s => Piece(m, new(s * px, top - t / 2, -pz), new(s * px, top - t / 2, pz), t * 0.92f, round, 0.92f));
            if (m.D > 2.2f) Piece(m, new(-px, top - t * 0.46f, 0), new(px, top - t * 0.46f, 0), t * 0.85f, round, 0.9f);
            m.Bump(new(-x, under, -z), new(x, m.H, z));
            if (roof) Boards(m, new(-x, top, -z), new(x, m.H, z), 2, 0);
            if (back)
            {
                Boards(m, new(-x, 0, -z), new(x, top - t, -z + Board), 0, 1);
                Piece(m, new(0, 0, -pz), new(0, under + 0.01f, -pz), t * 0.9f, round, 0.95f);
                m.Bump(new(-x, 0, -z), new(x, under, -z + Board));
            }
            if (left)
            {
                Boards(m, new(-x, 0, -z + Board), new(-x + Board, top - t, z), 2, 1);
                Piece(m, new(-px, 0, 0), new(-px, under + 0.01f, 0), t * 0.9f, round, 0.95f);
                m.Bump(new(-x, 0, -z), new(-x + Board, under, z));
            }
        },
    };

    public static readonly PropType PitProp = new("pit_prop", "Pit prop", Category.Mining)
    {
        About = "A single post under a weak spot, with a board on its head and wedges to keep it tight.",
        Size = new(0.6f, 2.4f, 0.3f), Min = new(0.25f, 0.8f, 0.15f), Max = new(1.4f, 5.0f, 0.9f), Budget = 66, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["mine_post"],
        Settings = [Timber, Common.Wood],
        Make = m =>
        {
            float t = MathF.Min(MathF.Min(0.19f, m.W * 0.45f), m.D * 0.85f), head = MathF.Min(0.06f, m.H * 0.03f), y = m.H - head * 1.7f;
            float lean = m.Random("lean").Around(MathF.Min(0.03f, (m.W / 2 - t / 2) / m.H));
            Piece(m, new(-lean * m.H / 2, t / 2 * MathF.Abs(lean), 0), new(lean * m.H / 2, y, 0), t, m.Choice("timber") == "logs");
            m.Always(() => m.Block(m.Wood.Shade(0.9f), new(-m.W / 2, m.H - head, -m.D / 2), new(m.W / 2, m.H, m.D / 2), 0.008f, Edges.Bottom, Faces.None, 0));
            Maker.Sides(s => m.Block(m.Wood.Shade(1.2f), new(lean * m.H / 2 - t * 0.6f, y, s > 0 ? 0.01f : -t * 0.45f), new(lean * m.H / 2 + t * 0.6f, m.H - head, s > 0 ? t * 0.45f : -0.01f), 0, Edges.None, Faces.Top | Faces.Bottom, 0,
                p => p with { Y = p.Y > y + 0.001f && p.X * s > lean * m.H / 2 * s ? y + head * 0.3f : p.Y }));
            m.Bump(new(-t / 2 - MathF.Abs(lean) * m.H / 2, 0, -t / 2), new(t / 2 + MathF.Abs(lean) * m.H / 2, m.H, t / 2));
        },
    };

    public static readonly PropType Collapse = new("mine_collapse", "Collapsed support", Category.Mining)
    {
        About = "Broken timbers in a heap of fallen rock. In a place as wide as the gallery it blocks the way.",
        Size = new(2.6f, 1.7f, 2.2f), Min = new(1.2f, 0.7f, 1.0f), Max = new(5.0f, 4.0f, 5.0f), Budget = 360, Joins = true, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["cave_in"], For = ("mine_support", "collapsed"),
        Settings = [Timber, Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, t = Thick(m.W, m.H * 1.3f), high = m.H * 0.72f;
            bool round = m.Choice("timber") == "logs";
            var random = m.Random("timbers");
            int side = random.Chance(0.5f) ? 1 : -1;
            Rocks.Pile(m, default, new(x, high, z), "rock", 14, 0.75f);
            // One post still stands askew, the cap has come down over the heap, and the rest sticks out of it.
            float lean = random.Between(0.10f, 0.2f) * x;
            Piece(m, new(-side * (x - t), 0.1f, -z * 0.15f), new(-side * (x - t - lean), m.H - t * 0.3f, -z * 0.05f), t, round);
            Piece(m, new(-side * (x - t * 1.6f), m.H * 0.86f, z * 0.10f), new(side * x * 0.72f, high * 0.42f, z * 0.52f), t, round, 0.94f);
            Piece(m, new(side * x * 0.15f, high * 0.4f, z * 0.1f), new(side * (x - t * 1.2f), m.H * 0.8f, -z * 0.45f), t * 0.95f, round, 0.9f);
            for (int i = 0; i < 4; i++)
            {
                float a = random.Around(x * 0.55f), b = Math.Clamp(a + random.Around(x * 0.8f), -x * 0.8f, x * 0.8f), y = high * random.Between(0.35f, 0.6f);
                m.Beam(m.Wood.Shade(random.Between(0.8f, 1.1f)), new(a, y, z * random.Between(-0.1f, 0.3f)), new(b, high * random.Between(0.18f, 0.9f), z * 0.8f), Vector3.UnitY, 0.18f, Board, 0, Edges.None);
            }
            m.Bump(new(-x * 0.9f, 0, -z * 0.8f), new(x * 0.9f, high * 0.7f, z * 0.8f));
        },
    };
}
