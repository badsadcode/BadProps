using BadProps.Core.Types;

namespace BadProps.Core;

/// <summary>Every type of prop. A new one is written in one of the files in Types and named here.</summary>
public static class Catalog
{
    public static IReadOnlyList<PropType> All { get; } =
    [
        Tables.Table, Tables.TableSet, Seats.Chair, Seats.Stool, Seats.Bench, Beds.Bed,
        Storage.Chest, Storage.Cupboard, Storage.Shelf, Casks.Barrel, Casks.Bucket, Storage.Crate, Storage.Sacks,
        Tableware.Bottle, Tableware.Jug, Tableware.Bowl,
        Lights.Candle, Lights.Lantern,
        Hearths.Fireplace, Hearths.Stove, Hearths.Furnace,
        OtherEras.CrystalLamp, OtherEras.SupplyCase, OtherEras.DeskLamp,
    ];

    private static readonly Dictionary<string, PropType> ByName = All.SelectMany(t => t.Aliases.Prepend(t.Id).Select(n => (n, t))).ToDictionary(p => p.n, p => p.t);

    public static bool Knows(string name) => ByName.ContainsKey(name);
    public static PropType Get(string name) => ByName.TryGetValue(name, out var type) ? type
        : throw new FormatException($"There is no prop called '{name}'. There are: {string.Join(", ", All.Select(t => t.Id))}.");
}
