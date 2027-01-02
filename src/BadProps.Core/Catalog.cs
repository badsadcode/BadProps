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
        PlasticFurniture.Chair, PlasticFurniture.Table, Cargo.OilDrum, Cargo.Container, Sandbags.Wall, Sandbags.Corner, Street.Lamp, Fences.Panel, Fences.Corner,
        Freight.PlasticDrum, Freight.DrumPallet, Freight.PalletType, Freight.CargoPallet, Freight.ShippingCrate, Freight.CardboardBoxes, Freight.PlasticCrate, Freight.JerryCan, Freight.GasBottle, Freight.IbcTank, Freight.TarpPile,
        Quay.Bollard, Quay.Cleat, Quay.Fender, Quay.LifeRing, Quay.Buoy, Quay.FuelPump, Quay.Crane, Quay.Cradle, Quay.Outboard, Quay.IceBox, Quay.Marker,
        Airfield.Windsock, Airfield.RunwayLight, Airfield.Chocks, Airfield.Stairs, Airfield.PowerUnit, Airfield.BaggageCart, Airfield.FuelTank, Airfield.Radar, Airfield.Trolley, Airfield.EngineStand,
        Checkpoint.Gabion, Checkpoint.ConcreteBarrier, Checkpoint.BarrierGate, Checkpoint.Booth, Checkpoint.RazorWire, Checkpoint.TankTrap, Checkpoint.AmmoCrate, Checkpoint.Locker, Checkpoint.Tent, Checkpoint.CamoNet, Checkpoint.FieldRadio, Checkpoint.Searchlight, Checkpoint.Siren, Checkpoint.RadioMast, Checkpoint.Dish,
        PowerGrid.Pole, PowerGrid.Transformer, PowerGrid.Cabinet, PowerGrid.Generator, PowerGrid.Solar,
        Roadside.Sign, Roadside.Cone, Roadside.Barricade, Roadside.Bin, Roadside.Dumpster, Roadside.Heap, Roadside.BusStop, Roadside.ParkBench, Roadside.Billboard, Roadside.Phone, Roadside.Mailbox, Roadside.Hydrant, Roadside.Shrine,
        Appliances.Fridge, Appliances.Cooker, Appliances.Sink, Appliances.Washer, Appliances.Television, Appliances.Radio, Appliances.Fan, Appliances.AirConditioner, Appliances.Toilet, Appliances.DrinksCooler, Appliances.Register,
        Backyard.Hammock, Backyard.ClothesLine, Backyard.WaterTank, Backyard.Antenna, Backyard.Sofa, Backyard.Barbecue, Backyard.Bicycle, Backyard.TyreStack, Backyard.FoodCart, Backyard.ShopShelf,
        ModernHome.Table, ModernHome.Chair, ModernHome.Stool, ModernHome.Bench, ModernHome.Bar, ModernHome.Bed, ModernHome.Cupboard, ModernHome.Drawers, ModernHome.Shelf, ModernHome.Kitchen, ModernHome.Bucket, ModernHome.Bottle, ModernHome.Lantern,
        ModernWork.Workbench, ModernWork.ToolRack, ModernWork.Ladder, ModernWork.Wheelbarrow, ModernWork.RopeCoil, ModernWork.NetPile, ModernWork.LobsterPot, ModernWork.Anchor, ModernWork.FishingRod, ModernWork.Stall, ModernWork.Awning, ModernWork.Tent, ModernWork.Backpack, ModernWork.Railing, ModernWork.Support, ModernWork.MineCart, ModernWork.WarningSign, ModernWork.Rubble,
        OutpostWalls.Wall, OutpostWalls.Corner, OutpostWalls.Barrier, OutpostWalls.Container, OutpostPosts.Command, OutpostPosts.Ammo, OutpostPosts.Beacon, OutpostPosts.Boundary,
        OutpostGear.Generator, OutpostGear.Floodlight, OutpostGear.TurretBase, OutpostBuildings.Habitat, OutpostBuildings.Watchtower, OutpostGear.PadLight, OutpostGear.Dish, OutpostGear.Sensor, OutpostGear.Cables, OutpostGear.CableCorner, OutpostGear.Pipes, OutpostGear.PipeCorner, OutpostGear.Cells,
        OutpostCrates.Weapons, OutpostCrates.Medical, OutpostCrates.Grenades, OutpostCrates.AmmoBox, OutpostCrates.Pod, OutpostCrates.DropPod, OutpostPickups.Core, OutpostPickups.Canister, OutpostPickups.Cell, OutpostPickups.Barrel, OutpostPickups.Charge,
        ShipQuarters.Bunk, ShipQuarters.Locker, ShipQuarters.Rack, ShipQuarters.Mess, ShipQuarters.Vending, ShipStations.CrashSeat, ShipStations.Briefing, ShipStations.Console, ShipStations.Chair, ShipStations.Clone, ShipStations.MedicalBed,
        ShipFittings.Net, ShipFittings.Cart, ShipFittings.Extinguisher, ShipFittings.Lamp, ShipFittings.Grate, ShipFittings.Pipes,
        PlanetWrecks.Debris, PlanetWrecks.Gear, PlanetWrecks.Parachute, PlanetField.Marker, PlanetField.Drill, PlanetField.Weather, PlanetField.Probe, PlanetCamp.Tent, PlanetCamp.Light, PlanetCamp.Sled, PlanetCamp.Bridge,
        SpaceMine.Support, SpaceMine.Junction, SpaceMine.WallLamp, SpaceMine.CageLamp, SpaceMine.WorkLight, SpaceRails.Track, SpaceRails.Bend, SpaceRails.Switch, SpaceRails.End, SpaceRails.Cart, SpaceShaft.Ladder, SpaceShaft.Lift, SpaceShaft.HeadFrame, SpaceShaft.Railing, SpaceShaft.Portal, SpaceMachines.Drill, SpaceMachines.Conveyor, SpaceMachines.Lift, SpaceMachines.Crusher, SpaceMachines.Pump, SpaceMachines.Fan, SpaceMachines.Duct, SpaceMachines.Reel,
        OtherEras.CrystalLamp, OtherEras.SupplyCase, OtherEras.DeskLamp,
    ];

    private static readonly Dictionary<string, PropType> ByName = All.SelectMany(t => t.Aliases.Prepend(t.Id).Select(n => (n, t))).ToDictionary(p => p.n, p => p.t);

    /// <summary>The type that a place asks for with its name and tags. The first tag that leads to another type counts, and from there the next one. An era comes last: a junction in a mine is first a junction, then one of steel.</summary>
    public static string Meant(string name, IEnumerable<string> tags)
    {
        string type = Get(name).Id;
        foreach (string tag in tags.OrderBy(t => t is "modern" or "scifi"))
            type = All.FirstOrDefault(t => t.For == (type, tag))?.Id ?? type;
        return type;
    }

    public static bool Knows(string name) => ByName.ContainsKey(name);
    public static PropType Get(string name) => ByName.TryGetValue(name, out var type) ? type
        : throw new FormatException($"There is no prop called '{name}'. There are: {string.Join(", ", All.Select(t => t.Id))}.");
}
