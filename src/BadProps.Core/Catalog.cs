using BadProps.Core.Types;

namespace BadProps.Core;

/// <summary>Every type of prop. A new one is written in one of the files in Types and named here.</summary>
public static class Catalog
{
    public static IReadOnlyList<PropType> All { get; } =
    [
        Tables.Table, Tables.TableSet, Seats.Chair, Seats.Stool, Seats.Bench, Home.Throne, Taproom.Bar, Beds.Bed, Beds.Bedding, Beds.BoxBed, FloorRooms.Futon, FloorRooms.LowBed, Home.Cradle, FloorRooms.LowTable, FloorRooms.Cushion, FloorRooms.Screen,
        Storage.Chest, Storage.Cupboard, Drawers.Chest, Storage.Shelf, Casks.Barrel, Casks.Bucket, Casks.Tub, Storage.Crate, Storage.Sacks,
        Stacks.Barrels, Stacks.Crates, Stacks.SackStack, Stacks.ClayJars, Baskets.Some, Farm.GrainBin,
        Tableware.Bottle, Tableware.Jug, Tableware.Bowl, Home.SpinningWheel, Home.Mat, Desk.Book, Desk.Chart,
        Lights.Candle, Lights.Lantern, Pits.Torch,
        Hearths.Fireplace, Hearths.Stove, Hearths.LowStove, Hearths.Furnace, OpenFires.Forge, OpenFires.FirePit,
        Smithy.Anvil, Smithy.Bellows, Smithy.Grindstone, Smithy.Workbench, Sawpit.Bench, Sawpit.Plank, Sawpit.Sawdust, Smithy.ToolRack, Smithy.SmithRack, Smithy.WaterTrough, Mill.Millworks,
        .. ((HandTool[])[CraftTools.Hammer, CraftTools.Sledgehammer, CraftTools.FellingAxe, CraftTools.Hatchet, CraftTools.Adze, CraftTools.Wrench, CraftTools.Crowbar, CraftTools.Tongs, CraftTools.Pincers, CraftTools.Chisel, CraftTools.File,
            CraftTools.HandSaw, CraftTools.CrosscutSaw, CraftTools.Plane, CraftTools.Auger, CraftTools.Drawknife, CraftTools.Trowel, CraftTools.Shears, CraftTools.Poker, CraftTools.Ladle,
            FieldTools.Shovel, FieldTools.Pitchfork, FieldTools.Rake, FieldTools.Hoe, FieldTools.Scythe, FieldTools.Sickle, FieldTools.Flail, FieldTools.Pickaxe, FieldTools.Broom]).Select(t => t.Type()),
        ToolSets.Set, ToolSets.Box, ToolSets.Barrel, ToolSets.ChoppingBlock, ToolSets.Sawhorse, Sawpit.Whipsaw, ToolSets.Wheelbarrow, ToolSets.WateringCan,
        Harbour.RopeCoil, Harbour.FishCrate, Harbour.LobsterPot, Harbour.NetPile, Stacks.FishCrates, Stacks.LobsterPots, Racks.Fish, Racks.Nets, Harbour.Anchor,
        Stacks.Woodpile, Stacks.Timber, Farm.HayPile, Farm.LooseStraw, Farm.Haystack, Farm.Manger, Farm.Ladder, Yard.Well, Yard.Cart, Yard.WagonWheel, Yard.HitchingRail, Racks.Drying, Farm.Beehives, Market.Stall, Market.Awning,
        WoodStations.Bench, WoodStations.Horse, WoodStations.Lathe, FoodStations.Kitchen, FoodStations.Pot, FoodStations.Butcher, FoodStations.Smoker, FoodStations.Quern, FoodStations.Churn, FoodStations.Brewing, FoodStations.Cheese,
        ClothStations.HideFrame, ClothStations.Vat, ClothStations.Loom, ClothStations.Tailor, ClothStations.Potter, Trade.Counter, Trade.Scales, Trade.Rod.Type(), Trade.Bait,
        Camp.Bedroll, Camp.LeanTo, Camp.Tent, Camp.Backpack, Camp.Waterskin, Camp.Spit,
        Mine.Support, Mine.Junction, Mine.PitProp, Mine.Collapse, Rails.Track, Rails.Bend, Rails.Switch, Rails.End, Rails.Cart, Pits.Windlass, Pits.Platform, Pits.Railing, Pits.Pump, Pits.Trough, Rocks.OreHeap, Rocks.OreCrate, Rocks.Rubble, Pits.Sign, Pits.Rest,
        Books.Tome, Books.OpenTome, Books.Pile, Books.Row, Books.Lectern, Books.Scroll, Alchemy.Potion, Alchemy.Potions, Alchemy.Vials, Alchemy.Cauldron, Alchemy.Mortar,
        Worship.Altar, Worship.Font, Worship.Offerings, Worship.Shrine, Worship.Lantern, Worship.Grave, Worship.RuneStone,
        OtherEras.CrystalLamp, OtherEras.SupplyCase, OtherEras.DeskLamp,
    ];

    private static readonly Dictionary<string, PropType> ByName = All.SelectMany(t => t.Aliases.Prepend(t.Id).Select(n => (n, t))).ToDictionary(p => p.n, p => p.t);

    /// <summary>The type that a place asks for with its name and tags. The first tag that leads to another type counts.</summary>
    public static string Meant(string name, IEnumerable<string> tags)
    {
        string type = Get(name).Id;
        return tags.Select(tag => All.FirstOrDefault(t => t.For == (type, tag))?.Id).FirstOrDefault(id => id is not null) ?? type;
    }

    public static bool Knows(string name) => ByName.ContainsKey(name);
    public static PropType Get(string name) => ByName.TryGetValue(name, out var type) ? type
        : throw new FormatException($"There is no prop called '{name}'. There are: {string.Join(", ", All.Select(t => t.Id))}.");
}
