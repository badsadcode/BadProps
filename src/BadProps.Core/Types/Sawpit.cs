using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Where trees become boards.</summary>
internal static class Sawpit
{
    public static readonly PropType Bench = new("saw_bench", "Saw bench", Category.Workshop)
    {
        About = "Two trestles for a log that lies along X. Between them a saw can go up and down.",
        Size = new(1.62f, 0.84f, 1.05f), Min = new(0.8f, 0.4f, 0.5f), Max = new(4.0f, 1.3f, 1.8f), Budget = 260, Settings = [Common.Wood],
        Make = m =>
        {
            // The log lies on the beams, 10 cm below the top of the stops that keep it from rolling off.
            float z = m.D / 2, stop = MathF.Min(0.10f, m.H * 0.15f), top = m.H - stop, spread = MathF.Min(0.11f, m.W * 0.08f), at = m.W / 2 - spread, thick = MathF.Min(0.13f, spread * 1.2f), leg = thick * 0.72f;
            Maker.Sides(s =>
            {
                float x = s * at;
                m.Always(() => m.Block(m.Wood, new(x - thick / 2, top - thick, -z), new(x + thick / 2, top, z), 0.012f, Edges.AlongZ, Faces.None, 2));
                foreach (int t in (int[])[-1, 1])
                {
                    float cut = 0.07f * m.D / 1.05f;
                    m.Always(() => m.Block(m.Wood, new(x - thick * 0.36f, top, t * (z - cut / 2) - cut / 2), new(x + thick * 0.36f, m.H, t * (z - cut / 2) + cut / 2), 0.010f, Edges.Top, Faces.Bottom, 1));
                    foreach (int side in (int[])[-1, 1])
                        m.Always(() => m.SquareLeg(new(x + side * (spread - leg / 2), leg * 0.09f, t * (z - leg * 0.8f)), new(x + side * thick * 0.2f, top - thick * 0.6f, t * z * 0.72f), leg));
                    // Holds the two legs of an end together.
                    float y = top * 0.34f, half = Geo.Lerp(spread - leg / 2, thick * 0.2f, y / top);
                    m.Block(m.Wood, new(x - half, y - leg * 0.45f, t * z * 0.87f - leg * 0.3f), new(x + half, y + leg * 0.45f, t * z * 0.87f + leg * 0.3f), 0, Edges.None, Faces.Left | Faces.Right, 0);
                }
                m.Block(m.Wood, new(x - leg * 0.35f, top * 0.34f - leg * 0.5f, -z * 0.86f), new(x + leg * 0.35f, top * 0.34f + leg * 0.5f, z * 0.86f), 0, Edges.None, Faces.Front | Faces.Back, 2);
                m.Bump(new(x - spread, 0, -z), new(x + spread, top, z));
            });
        },
    };

    public static readonly PropType Whipsaw = new("whipsaw", "Pit saw", Category.Tools)
    {
        About = "For two, one above the log and one below. It hangs upright, with its teeth to the left.",
        Mounts = [Mount.Wall], Size = new(0.2f, 1.5f, 0.36f), Min = new(0.1f, 0.8f, 0.2f), Max = new(0.34f, 2.4f, 0.5f), Budget = 230, Eras = [Era.Medieval, Era.Fantasy, Era.Modern], Aliases = ["pit_saw"],
        Settings = [HandTool.Metals, Common.Wood],
        Make = m =>
        {
            m.Fine = true;
            var f = HandTool.Forged(m);
            float s = m.H / 1.5f, y = m.H / 2, z = m.D / 2, r = 0.017f * s, high = y - 0.13f * s, low = -y + 0.028f * s, tooth = 0.012f * s, teeth = -m.W / 2 + tooth, wide = m.W - tooth, narrow = wide * 0.55f, middle = teeth + narrow * 0.5f;
            m.At(0, 0, z, () => m.Always(() =>
            {
                float Back(float t) => teeth + Geo.Lerp(narrow, wide, t);
                const int parts = 4;
                m.Blade(f, [.. Enumerable.Range(0, parts + 1).Select(i => { float t = i / (float)parts, at = Geo.Lerp(low, high, t); return (new Vector2(Back(t), at), new Vector2(teeth, at)); })], 0.004f * s, 0.004f * s);
                m.Teeth(f, new(teeth, high - 0.03f * s), new(teeth, low + 0.03f * s), 32, tooth);
                // A bar carries the upper grip. The lower one is a block with a slot for the blade.
                m.Block(f, new(middle - 0.012f * s, high - 0.03f * s, -0.005f * s), new(middle + 0.012f * s, y - r, 0.005f * s), 0, Edges.None, Faces.Top | Faces.Bottom, 1);
                Grip(y - r * 1.2f);
                m.Block(m.Wood, new(middle - r * 1.7f, low - r * 1.6f, -r * 2.2f), new(middle + r * 1.7f, low + r * 1.4f, r * 2.2f), 0.005f * s, Edges.AlongZ, Faces.None, 2);
                Grip(low - r * 0.1f);
                void Grip(float at) => m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(middle, at, 0), () => m.Lathe(m.Wood.Shade(1.1f), [(r * 1.15f, -z), (r, -z * 0.6f), (r, z * 0.6f), (r * 1.15f, z)], 6, true, 80, top: true, bottom: true));
            }));
            m.Grip("grip", new(middle, y - r * 1.2f, z), -Vector3.UnitX, Vector3.UnitY);
            m.Grip("support", new(middle, low, z), -Vector3.UnitX, Vector3.UnitY);
        },
    };

    public static readonly PropType Plank = new("plank", "Plank", Category.Workshop)
    {
        About = "One sawn board, exactly as large as its place and with only twelve triangles, because there are always many.",
        Mounts = [Mount.Floor, Mount.Surface], Size = new(2.2f, 0.035f, 0.2f), Min = new(0.2f, 0.01f, 0.04f), Max = new(6.0f, 0.12f, 0.6f), Budget = 12, Aliases = ["board"], Settings = [Common.Wood],
        Make = m =>
        {
            // Where a block is decides which part of the grain it gets, so it is made somewhere else and moved back.
            var away = new Vector3(m.Random("grain").Between(0, 9), 0, 0);
            m.Always(() => m.Block(m.Wood, away + new Vector3(-m.W / 2, 0, -m.D / 2), away + new Vector3(m.W / 2, m.H, m.D / 2), grain: 0, warp: p => p - away));
        },
    };

    public static readonly PropType Sawdust = new("sawdust", "Sawdust", Category.Workshop)
    {
        About = "With offcuts in it.",
        Size = new(1.0f, 0.2f, 0.8f), Min = new(0.4f, 0.08f, 0.3f), Max = new(3.0f, 0.8f, 3.0f), Budget = 150, Settings = [Setting.Number("offcuts", "Offcuts", 5, 0, 7, 1), Common.Wood],
        Make = m =>
        {
            var random = m.Random("sawdust");
            float roll = random.Next() * 6, x = m.W / 2, z = m.D / 2, peak = m.H * 0.8f;
            // Neither round nor even: somebody swept it together.
            m.Always(() => m.Lathe(new Finish(Bands.Stone, new(1.0f, 0.85f, 0.60f)), [(1, 0), (0.62f, 0.42f), (0.28f, 0.88f), (0, 1)], 11, crease: 80, heap: true, warp: p =>
            {
                float a = MathF.Atan2(p.X, p.Z), rough = 0.93f + 0.07f * MathF.Sin(a * 3 + roll);
                return new(p.X * x * rough, p.Y * peak, p.Z * z * rough);
            }));
            for (int i = 0; i < (int)m.Number("offcuts"); i++)
            {
                float a = i * 2.4f + random.Around(0.5f), far = random.Between(0.40f, 0.62f), turn = random.Next() * 6, half = MathF.Min(x, z) * random.Between(0.17f, 0.30f), wide = half * random.Between(0.3f, 0.55f), thick = m.H * 0.07f;
                float height = peak * Geo.Lerp(0.66f, 0.34f, (far - 0.40f) / 0.22f);
                m.At(Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateRotationX(MathF.Cos(a) * m.H) * Matrix4x4.CreateRotationZ(-MathF.Sin(a) * m.H) * Matrix4x4.CreateTranslation(MathF.Sin(a) * far * x, height, MathF.Cos(a) * far * z),
                    () => m.Block(m.Wood, new(-half, 0, -wide), new(half, thick, wide), 0, Edges.None, Faces.None, 0));
            }
        },
    };
}
