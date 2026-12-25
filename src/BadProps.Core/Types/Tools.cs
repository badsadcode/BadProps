using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>
/// Hand tools, as they stand in racks and lie on benches. Each is built upright in the plane of X and Y:
/// the long ones stand on their working end at the origin, the short ones have their head at the origin and the handle hanging down.
/// </summary>
internal static class Tools
{
    private static readonly string[] Long = ["shovel", "rake", "fork", "broom", "axe"];

    /// <summary>A few long tools, no two the same until all have been used.</summary>
    public static string[] Some(Maker m, int count)
    {
        var random = m.Random("tools");
        int first = (int)(random.Next() * Long.Length), step = 1 + (int)(random.Next() * 4);
        return [.. Enumerable.Range(0, count).Select(i => Long[(first + i * step) % Long.Length])];
    }

    private static void Handle(Maker m, float y0, float y1, float thick = 0.028f) => m.Always(() => m.Beam(m.Wood.Shade(1.1f), new(0, y0, 0), new(0, y1, 0), Vector3.UnitZ, thick, thick, thick * 0.25f));

    /// <param name="wide">Half the width it may take.</param>
    public static void Standing(Maker m, string tool, float high, float wide)
    {
        switch (tool)
        {
            case "shovel":
                Handle(m, 0.20f, high);
                m.Block(m.Iron, new(-wide * 0.8f, 0, -0.006f), new(wide * 0.8f, 0.28f, 0.006f), 0, Edges.None, Faces.None, 1, p => p.Y < 0.1f ? new(p.X * 0.62f, p.Y, p.Z + 0.012f) : p);
                break;
            case "rake":
                Handle(m, 0.06f, high);
                m.Block(m.Wood, new(-wide, 0.055f, -0.016f), new(wide, 0.09f, 0.016f), 0.005f, Edges.AlongX, Faces.None, 0);
                if (m.Close) for (int i = 0; i < 5; i++) m.Block(m.Wood, new(Geo.Lerp(-wide, wide - 0.014f, i / 4f), 0, -0.007f), new(Geo.Lerp(-wide, wide - 0.014f, i / 4f) + 0.014f, 0.055f, 0.007f), hide: Faces.Top);
                break;
            case "fork":
                Handle(m, 0.24f, high);
                m.Block(m.Iron, new(-wide * 0.72f, 0.24f, -0.007f), new(wide * 0.72f, 0.265f, 0.007f), hide: Faces.None);
                for (int i = -1; i <= 1; i++) m.Beam(m.Iron, new(i * wide * 0.66f, 0.25f, 0), new(i * wide * 0.66f, 0, 0.012f), Vector3.UnitZ, 0.014f, 0.012f, taper: 0.4f);
                break;
            case "broom":
                Handle(m, 0.28f, high);
                m.Lathe(new(Bands.Wood, new(1, 0.90f, 0.56f)), [(wide * 0.62f, 0), (wide * 0.46f, 0.16f), (0.022f, 0.34f)], 6, true, 60, warp: p => p with { Z = p.Z * 0.45f });
                break;
            default:
                // An axe for firewood, head down.
                Handle(m, 0, high * 0.62f, 0.032f);
                m.Block(m.Iron, new(-0.03f, 0.03f, -0.016f), new(wide * 0.95f, 0.13f, 0.016f), 0, Edges.None, Faces.None, 0, p => p.X > 0 ? new(p.X, (p.Y - 0.08f) * 1.3f + 0.08f, p.Z * 0.12f) : p);
                break;
        }
    }

    public static void Hammer(Maker m, float size, float handle)
    {
        Handle(m, -handle, 0.01f, 0.024f);
        m.Block(m.Iron, new(-0.075f * size, -0.028f * size, -0.026f * size), new(0.055f * size, 0.028f * size, 0.026f * size), 0.006f, Edges.All, Faces.None, 0);
        // The peen, a wedge on the other side.
        m.Block(m.Iron, new(0.055f * size, -0.026f * size, -0.022f * size), new(0.10f * size, 0.026f * size, 0.022f * size), 0, Edges.None, Faces.Left, 0, p => p.X > 0.08f * size ? p with { Y = p.Y * 0.2f } : p);
    }

    /// <summary>Hanging by the jaws; the rivet is at the origin.</summary>
    public static void Tongs(Maker m, float length) => Maker.Sides(s => m.Always(() =>
        m.Tube(m.Iron, [new(-s * 0.008f, 0.12f, s * 0.004f), new(-s * 0.032f, 0.055f, s * 0.004f), new(0, 0, s * 0.006f), new(s * 0.032f, -length * 0.5f, s * 0.004f), new(s * 0.026f, -length, s * 0.004f)], 0.008f, 4)));

    public static void Horseshoe(Maker m)
        => m.Strap(m.Iron, [.. Enumerable.Range(0, 7).Select(i => { float a = Geo.Lerp(-0.80f, 0.80f, i / 6f) * MathF.PI; return new Vector3(MathF.Sin(a) * 0.062f, MathF.Cos(a) * 0.072f, 0); })], [.. Enumerable.Repeat(Vector3.UnitZ, 7)], 0.026f, 0.010f);
}
