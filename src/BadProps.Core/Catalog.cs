using BadProps.Core.Types;

namespace BadProps.Core;

/// <summary>Every type of prop. A new one is written in one of the files in Types and named here.</summary>
public static class Catalog
{
    public static IReadOnlyList<PropType> All { get; } =
    [
        Tables.Table, Tables.TableSet, Seats.Chair, Seats.Stool, Seats.Bench, Home.Throne, Taproom.Bar, Beds.Bed, Beds.Bedding, Home.Cradle,
        Storage.Chest, Storage.Cupboard, Storage.Shelf, Casks.Barrel, Casks.Bucket, Casks.Tub, Storage.Crate, Storage.Sacks,
        Stacks.Barrels, Stacks.Crates, Stacks.SackStack, Stacks.ClayJars, Farm.GrainBin,
        Tableware.Bottle, Tableware.Jug, Tableware.Bowl, Home.SpinningWheel, Home.Mat, Desk.Book, Desk.Chart,
        Lights.Candle, Lights.Lantern,
        Hearths.Fireplace, Hearths.Stove, Hearths.Furnace, OpenFires.Forge, OpenFires.FirePit,
        Smithy.Anvil, Smithy.Bellows, Smithy.Grindstone, Smithy.Workbench, Smithy.ToolRack, Smithy.SmithRack, Smithy.WaterTrough, Mill.Millworks,
        .. ((HandTool[])[CraftTools.Hammer, CraftTools.Sledgehammer, CraftTools.FellingAxe, CraftTools.Hatchet, CraftTools.Adze, CraftTools.Wrench, CraftTools.Crowbar, CraftTools.Tongs, CraftTools.Pincers, CraftTools.Chisel, CraftTools.File,
            CraftTools.HandSaw, CraftTools.CrosscutSaw, CraftTools.Plane, CraftTools.Auger, CraftTools.Drawknife, CraftTools.Trowel, CraftTools.Shears, CraftTools.Poker, CraftTools.Ladle,
            FieldTools.Shovel, FieldTools.Pitchfork, FieldTools.Rake, FieldTools.Hoe, FieldTools.Scythe, FieldTools.Sickle, FieldTools.Flail, FieldTools.Pickaxe, FieldTools.Broom]).Select(t => t.Type()),
        ToolSets.Set, ToolSets.Box, ToolSets.Barrel, ToolSets.ChoppingBlock, ToolSets.Sawhorse, ToolSets.Wheelbarrow, ToolSets.WateringCan,
        Harbour.RopeCoil, Harbour.FishCrate, Harbour.LobsterPot, Harbour.NetPile, Stacks.FishCrates, Stacks.LobsterPots, Racks.Fish, Racks.Nets, Harbour.Anchor,
        Stacks.Woodpile, Stacks.Timber, Farm.HayPile, Farm.LooseStraw, Farm.Haystack, Farm.Manger, Farm.Ladder, Yard.Well, Yard.Cart, Yard.WagonWheel, Yard.HitchingRail, Racks.Drying, Farm.Beehives, Market.Stall, Market.Awning,
        Worship.Altar, Worship.Font, Worship.Offerings, Worship.Shrine, Worship.Lantern, Worship.Grave, Worship.RuneStone,
        OtherEras.CrystalLamp, OtherEras.SupplyCase, OtherEras.DeskLamp,
    ];

    private static readonly Dictionary<string, PropType> ByName = All.SelectMany(t => t.Aliases.Prepend(t.Id).Select(n => (n, t))).ToDictionary(p => p.n, p => p.t);

    public static bool Knows(string name) => ByName.ContainsKey(name);
    public static PropType Get(string name) => ByName.TryGetValue(name, out var type) ? type
        : throw new FormatException($"There is no prop called '{name}'. There are: {string.Join(", ", All.Select(t => t.Id))}.");
}
