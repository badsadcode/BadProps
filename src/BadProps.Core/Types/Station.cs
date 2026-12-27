using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What several workstations have in common.</summary>
internal static class Station
{
    internal static Finish Meat => new(Bands.Clay, new(0.62f, 0.38f, 0.36f));
    internal static Finish Hide => new(Bands.Leather, new(0.80f, 0.94f, 1));

    /// <summary>Lays flat what was built upright in the plane of X and Y. Its upper end points to the back before it is turned.</summary>
    internal static Matrix4x4 Lying(float x, float y, float z, float turn) => Matrix4x4.CreateRotationX(-MathF.PI / 2) * Geo.Place(x, y, z, turn);

    /// <summary>A top of boards on four legs with rails between them, and a shelf if <paramref name="low"/> is not 0. Whoever works there stands in front.</summary>
    internal static void Table(Maker m, float x, float z, float top, float thick, float leg, float low = 0, int across = 3)
    {
        float lx = x - leg * 0.5f - x * 0.07f, lz = z - leg * 0.5f - 0.02f, under = top - thick;
        m.Always(() => m.Planking(new(-x, under, -z), new(x, top, z), 0, 2, across, MathF.Min(0.010f, thick * 0.2f), Edges.Top));
        Maker.Sides(s =>
        {
            Maker.Sides(t => m.Always(() => m.SquareLeg(new(s * lx, 0, t * lz), new(s * lx, under, t * lz), leg)));
            m.Block(m.Wood, new(s * lx - leg * 0.25f, under - leg * 1.1f, -lz), new(s * lx + leg * 0.25f, under, lz), 0, Edges.None, Faces.Front | Faces.Back | Faces.Top, 2);
            m.Block(m.Wood, new(-lx, under - leg * 1.1f, s * lz - leg * 0.25f), new(lx, under, s * lz + leg * 0.25f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Top, 0);
        });
        if (low > 0)
        {
            m.Planking(new(-lx - leg * 0.3f, low - 0.025f, -lz), new(lx + leg * 0.3f, low, lz), 0, 2, 2, 0.006f, Edges.Top);
            m.Holds(new(0, low, 0), lx * 1.8f, lz * 1.7f, under - low - leg * 1.2f);
        }
        m.Use("work", new(0, top, z), -Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, top, z));
    }

    /// <summary>A vessel of staves with two hoops, open at the top. Gives how wide it is inside at a height.</summary>
    internal static Func<float, float> Staved(Maker m, float foot, float rim, float y, float h, float thick, int staves = 13)
    {
        m.Always(() => m.Lathe(m.Boards, [(foot, y), (rim, y + h), (rim - thick, y + h), (foot - thick, y + h * 0.10f)], staves, true, 50));
        foreach (float t in (float[])[0.14f, 0.76f]) m.Lathe(m.Iron, [(Geo.Lerp(foot, rim, t) + 0.005f, y + h * t), (Geo.Lerp(foot, rim, t + 0.08f) + 0.005f, y + h * (t + 0.08f))], staves);
        return at => Geo.Lerp(foot, rim, (at - y) / h) - thick;
    }

    /// <summary>Upright, its blade above and its edge at +X.</summary>
    internal static void Knife(Maker m, float length, bool cleaver)
    {
        float t = length * 0.018f, grip = length * 0.38f, wide = length * (cleaver ? 0.30f : 0.12f);
        m.Block(m.Wood.Shade(0.7f), new(-length * 0.035f, 0, -t * 1.6f), new(length * 0.035f, grip, t * 1.6f), 0, Edges.None, Faces.Top, 1);
        m.Always(() => m.Blade(m.Iron.Shade(1.25f), cleaver
            ? [(new(-length * 0.03f, grip), new(length * 0.03f, grip)), (new(-length * 0.05f, grip * 1.12f), new(wide, grip * 1.16f)), (new(-length * 0.05f, length), new(wide * 0.94f, length))]
            : [(new(-length * 0.03f, grip), new(wide * 0.7f, grip)), (new(-length * 0.03f, length * 0.78f), new(wide * 0.62f, length * 0.78f)), (new(-length * 0.02f, length), new(-length * 0.012f, length))], t, 0, 0.3f));
    }

    /// <summary>Something to eat that hangs from a hook at the origin.</summary>
    internal static void Hanging(Maker m, string what, float length, float shade)
    {
        float w = length * 0.17f;
        switch (what)
        {
            case "fish":
                m.Always(() => m.Lathe(new(Bands.Glaze, new Vector3(0.72f, 0.60f, 0.44f) * shade), [(w * 0.35f, -length), (w, -length * 0.66f), (w * 0.24f, -length * 0.14f), (w * 0.7f, 0)], 4, crease: 80, bottom: true, warp: p => p with { Z = p.Z * 0.45f }));
                break;
            case "sausages":
                // Two links on a string.
                m.Always(() => m.Lathe(new(Bands.Clay, new Vector3(0.50f, 0.32f, 0.28f) * shade), [(0, -length), (w * 0.42f, -length * 0.90f), (w * 0.42f, -length * 0.62f), (w * 0.10f, -length * 0.52f), (w * 0.42f, -length * 0.42f), (w * 0.42f, -length * 0.14f), (0, 0)], 4, crease: 80));
                break;
            default:
                m.Always(() => m.Lathe(Meat.Shade(shade), [(w * 0.5f, -length), (w * 1.25f, -length * 0.76f), (w * 1.05f, -length * 0.46f), (w * 0.26f, 0)], 6, crease: 80, bottom: true, warp: p => p with { Z = p.Z * 0.8f }));
                break;
        }
    }

    internal static readonly Setting Dye = Setting.Choice("liquid", "Inside", new("tan", "Oak bark"), new("madder", "Madder red", 2), new("woad", "Woad blue", 2), new("weld", "Weld yellow", 2), new("moss", "Moss green", 2), new("water", "Water", 2), new("empty", "Nothing", 2));

    /// <summary>What colours is matt, because a shine would hide the colour.</summary>
    internal static Finish? Liquid(string what) => what switch
    {
        "tan" => new(Bands.Plaster, new(0.60f, 0.36f, 0.20f)), "madder" => new(Bands.Plaster, new(0.85f, 0.18f, 0.15f)), "woad" => new(Bands.Plaster, new(0.22f, 0.40f, 0.90f)), "weld" => new(Bands.Plaster, new(0.86f, 0.66f, 0.12f)),
        "moss" => new(Bands.Plaster, new(0.38f, 0.60f, 0.22f)), "water" => new(Bands.Glass, new(0.30f, 0.46f, 0.52f)), "ale" => new(Bands.Plaster, new(0.88f, 0.52f, 0.16f)), _ => null,
    };
}
