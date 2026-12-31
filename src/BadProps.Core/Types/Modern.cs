using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Short ways to describe the types of the modern world.</summary>
internal static class Modern
{
    public static Vector3 V(float x, float y, float z) => new(x, y, z);
    public static readonly Setting Open = Setting.Number("open", "Open", 0, 0, 1, 0.05f), Lit = Setting.Switch("lit", "Lit", true);

    /// <param name="bend">How much of the stylized look's bending it gets.</param>
    public static PropType Type(string id, string label, Category category, Vector3 size, int budget, string about, Setting[] settings, Action<Maker> make, bool breaks = false, bool joins = false, float bend = 0.45f, Vector3? min = null, Vector3? max = null, Mount[]? mounts = null, string[]? aliases = null, (string, string)? @for = null)
        => new(id, label, category)
        {
            About = about, Eras = [Era.Modern], Size = size, Min = min ?? Rounded(size * 0.6f), Max = max ?? Rounded(size * 1.5f), Budget = budget, Settings = settings, Make = make,
            Breaks = breaks, Joins = joins, FactoryBend = joins ? 0 : bend, Mounts = mounts ?? [Mount.Floor], Aliases = aliases ?? [], For = @for,
        };

    private static Vector3 Rounded(Vector3 v) => new(MathF.Round(v.X, 3), MathF.Round(v.Y, 3), MathF.Round(v.Z, 3));
}
