using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Walls of sandbags that go on in the next piece. The middle of the wall is where the middle of its place is.</summary>
internal static class Sandbags
{
    /// <summary>How thick a bag still is where it is tied up.</summary>
    private const float Neck = 0.76f;
    private static readonly Setting Color = Common.Paint(2, "sand", "olive", "white", "grey");

    public static readonly PropType Wall = new("sandbag_wall", "Sandbag wall", Category.Military)
    {
        About = "Goes on to the left and right. As an end piece it steps down to the right.", Eras = [Era.Modern], Joins = true, Breaks = true,
        Size = new(2, 1.1f, 0.5f), Min = new(0.5f, 0.3f, 0.3f), Max = new(4, 2.2f, 1), Budget = 1150,
        Settings = [Setting.Choice("shape", "Shape", new("straight", "Straight"), new("end", "End, steps down", 2)), Color],
        Make = m =>
        {
            bool end = m.Choice("shape") == "end";
            Build(m, [(new(-m.W / 2, 0, 0), Vector3.UnitX, m.W)], end);
            m.Use("join", new(-m.W / 2, 0, 0), -Vector3.UnitX);
            if (!end) m.Use("join", new(m.W / 2, 0, 0), Vector3.UnitX);
        },
    };

    public static readonly PropType Corner = new("sandbag_corner", "Sandbag corner", Category.Military)
    {
        About = "Comes from the right (+X) and turns to the front (+Z). It meets the next pieces in the middle of these two sides of its place.", Eras = [Era.Modern], Joins = true, Breaks = true, For = ("sandbag_wall", "corner"),
        Size = new(2, 1.1f, 2), Min = new(1, 0.3f, 1), Max = new(4, 2.2f, 4), Budget = 1450,
        Settings = [Setting.Number("thick", "Thickness", 0.5f, 0.3f, 1, 0.05f), Color],
        Make = m =>
        {
            float t = m.Number("thick") / 2;
            Build(m, [(new(-t, 0, 0), Vector3.UnitX, m.W / 2 + t), (new(0, 0, -t), Vector3.UnitZ, m.D / 2 + t)], false);
            m.Use("join", new(m.W / 2, 0, 0), Vector3.UnitX);
            m.Use("join", new(0, 0, m.D / 2), Vector3.UnitZ);
        },
    };

    /// <param name="runs">Where each run begins, which way it goes and how long it is. Where two begin, their courses take turns.</param>
    private static void Build(Maker m, (Vector3 From, Vector3 Way, float Length)[] runs, bool steps)
    {
        float thick = runs.Length > 1 ? m.Number("thick") : m.D;
        int courses = Math.Max(1, (int)MathF.Round(m.H / 0.18f));
        float high = m.H / courses, volume = 0;
        var cloth = m.Painted(Bands.Cloth);
        var bags = new List<(int Run, int Course, float From, float To, bool First, bool Last)>();
        for (int run = 0; run < runs.Length; run++)
            for (int c = 0; c < courses; c++)
            {
                // At a corner every other course ends where the other run passes through.
                float start = runs.Length > 1 && c % 2 == run ? thick : 0, stop = steps ? runs[run].Length * (1 - 0.72f * c / courses) : runs[run].Length;
                int count = Math.Max(1, (int)MathF.Round((stop - start) / 0.5f));
                float one = (stop - start) / count;
                var at = new List<float> { start };
                // Every other course is moved by half a bag.
                for (int i = c % 2 == 0 ? 1 : 0; i < count; i++) at.Add(start + (c % 2 == 0 ? i : i + 0.5f) * one);
                at.Add(stop);
                for (int i = 1; i < at.Count; i++) { bags.Add((run, c, at[i - 1], at[i], i == 1, i == at.Count - 1)); volume += (at[i] - at[i - 1]) * high * thick; }
                if (m is { Broken: false } && (c == 0 || steps)) Local(run, () => m.Bump(new(0, steps ? c * high : 0, -thick / 2), new(stop, steps ? (c + 1) * high : m.H, thick / 2)));
            }
        m.Weighs(volume * 1500, Material.Cloth, @fixed: true);

        if (m.Broken)
        {
            // Lower left, lower right and so on: lumps that stay together for a while.
            m.Fine = true;
            int across = runs.Length > 1 ? 1 : 2;
            foreach (var lump in bags.GroupBy(b => (b.Run, Side: Math.Min(across - 1, (int)((b.From + b.To) / 2 / runs[b.Run].Length * across)), Up: Math.Min(2, b.Course * 3 / courses))))
                m.Piece($"piece_{lump.Key.Run * 3 + lump.Key.Side * 3 + lump.Key.Up + 1}", lump.Sum(b => b.To - b.From), () =>
                {
                    foreach (var b in lump) Local(b.Run, () => m.Block(Shade(b), new(b.From + 0.01f, b.Course * high + 0.004f, -thick / 2), new(b.To - 0.01f, (b.Course + 1) * high, thick / 2), high * 0.3f, Edges.All, Faces.None, 0));
                });
            return;
        }
        if (m.Level == 2)
        {
            foreach (var course in bags.GroupBy(b => (b.Run, b.Course)))
                Local(course.Key.Run, () => m.Always(() => m.Block(cloth.Shade(course.Key.Course % 2 == 0 ? 0.84f : 0.98f), new(course.Min(b => b.From), course.Key.Course * high, -thick / 2), new(course.Max(b => b.To), (course.Key.Course + 1) * high, thick / 2), 0, Edges.None, Faces.Bottom, 0)));
            return;
        }
        foreach (var b in bags) Local(b.Run, () => { if (m.Close) Bag(b); else m.Block(Shade(b), new(b.From, b.Course * high, -thick * 0.48f), new(b.To, (b.Course + 1) * high, thick * 0.48f), 0, Edges.None, Faces.Bottom | (b.First ? 0 : Faces.Left) | (b.Last ? 0 : Faces.Right), 0); });

        Finish Shade((int Run, int Course, float From, float To, bool, bool) b) => cloth.Shade(0.78f + 0.26f * Rng.At(new(b.From, b.Course, b.Run), 401));
        void Local(int run, Action build) => m.At((runs[run].Way.X > 0.5f ? Matrix4x4.Identity : Matrix4x4.CreateRotationY(-MathF.PI / 2)) * Matrix4x4.CreateTranslation(runs[run].From), build);

        // From the ground at the front over the top to the ground at the back. It bulges in the middle and is tied up at its ends.
        void Bag((int Run, int Course, float From, float To, bool First, bool Last) b)
        {
            Vector3 seed = new(b.From, b.Course, b.Run);
            float fat = 0.93f + 0.07f * Rng.At(seed, 402), sag = 0.10f * Rng.At(seed, 403);
            (float Z, float Y)[] outline = [(0.68f, 0), (1, 0.42f), (0.72f, 1), (-0.72f, 1), (-1, 0.42f), (-0.68f, 0)];
            var f = Shade(b);
            m.Always(() => m.Sheet(f, 3, 5, new(b.To - b.From, 0.2f), (u, v) =>
            {
                var (oz, oy) = outline[(int)MathF.Round(v * 5)];
                bool middle = u is > 0.1f and < 0.9f;
                // Filled up to close to its ends.
                if (middle) u = u < 0.5f ? 0.15f : 0.85f;
                // The top of the wall is not a ruler.
                float up = oy == 1 && !middle && b.Course == courses - 1 ? 1 - 0.12f - sag : oy;
                return new(Geo.Lerp(b.From, b.To, u), (b.Course + up) * high, oz * thick / 2 * (middle ? fat : Neck));
            }));
            foreach (int s in (int[])[-1, 1])
                if (s < 0 ? b.First : b.Last)
                {
                    var ring = outline.Select(o => new Vector3(s < 0 ? b.From : b.To, (b.Course + (o.Y == 1 && b.Course == courses - 1 ? 1 - 0.12f - sag : o.Y)) * high, o.Z * thick / 2 * Neck));
                    m.Face(f.Shade(0.85f), [.. s < 0 ? ring : ring.Reverse()]);
                }
        }
    }
}
