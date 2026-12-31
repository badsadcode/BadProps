using System.Numerics;

namespace BadProps.Core;

/// <summary>Settings that many types share.</summary>
public static class Common
{
    public static readonly ChoiceSetting Wood = Setting.Choice("wood", "Wood",
        new("weathered", "Weathered", 0, 0.2f), new("pine", "Pine", 0, 0.45f), new("oak", "Oak", 0.2f, 0.85f), new("walnut", "Walnut", 0.6f), new("ebony", "Ebony", 0.95f),
        // Not tinted at all, for games that colour the wood themselves.
        new("raw", "Raw", 2));
    public static readonly ChoiceSetting Cloth = Setting.Choice("cloth", "Cloth",
        new("undyed", "Undyed", 0, 0.3f), new("moss", "Moss green", 0.1f, 0.6f), new("madder", "Madder red", 0.2f, 0.8f), new("woad", "Woad blue", 0.2f, 0.8f), new("ochre", "Ochre", 0.2f, 0.7f), new("crimson", "Crimson", 0.75f), new("royal", "Royal blue", 0.75f), new("purple", "Purple", 0.95f));
    public static readonly ChoiceSetting Metal = Setting.Choice("metal", "Metal",
        new("iron", "Iron", 0, 0.65f), new("brass", "Brass", 0.55f), new("steel", "Steel", 2), new("gold", "Gold", 2));
    /// <summary>What comes out of a paint shop or a mould. Every type lists the colours that are usual for it.</summary>
    /// <param name="usual">How many of them, from the first on, the seed may pick.</param>
    public static ChoiceSetting Paint(int usual, params string[] colors) => Setting.Choice("color", "Colour", [.. colors.Select((c, i) => new Option(c, char.ToUpperInvariant(c[0]) + c[1..], i < usual ? 0 : 2))]);
}

/// <summary>Materials that suit the recipe.</summary>
public sealed partial class Maker
{
    private static readonly Dictionary<string, Vector3> WoodTints = new()
    {
        ["weathered"] = new(0.78f, 0.84f, 0.93f), ["pine"] = new(1, 0.98f, 0.93f), ["oak"] = new(0.80f, 0.74f, 0.68f), ["walnut"] = new(0.60f, 0.49f, 0.44f), ["ebony"] = new(0.36f, 0.32f, 0.33f), ["raw"] = Vector3.One,
    };
    private static readonly Dictionary<string, Vector3> ClothTints = new()
    {
        ["undyed"] = new(0.86f, 0.79f, 0.65f), ["moss"] = new(0.44f, 0.51f, 0.30f), ["madder"] = new(0.69f, 0.27f, 0.21f), ["woad"] = new(0.31f, 0.43f, 0.57f), ["ochre"] = new(0.83f, 0.61f, 0.25f),
        ["crimson"] = new(0.64f, 0.10f, 0.13f), ["royal"] = new(0.17f, 0.25f, 0.58f), ["purple"] = new(0.42f, 0.18f, 0.44f),
    };

    private static readonly Dictionary<string, Vector3> PaintTints = new()
    {
        ["white"] = new(0.95f, 0.94f, 0.90f), ["grey"] = new(0.60f, 0.63f, 0.64f), ["black"] = new(0.17f, 0.17f, 0.18f), ["blue"] = new(0.29f, 0.46f, 0.63f), ["turquoise"] = new(0.33f, 0.62f, 0.61f), ["green"] = new(0.33f, 0.50f, 0.38f),
        ["olive"] = new(0.42f, 0.44f, 0.28f), ["sand"] = new(0.80f, 0.71f, 0.53f), ["yellow"] = new(0.92f, 0.70f, 0.20f), ["orange"] = new(0.78f, 0.40f, 0.15f), ["red"] = new(0.50f, 0.13f, 0.10f), ["brown"] = new(0.50f, 0.27f, 0.19f), ["bone"] = new(0.70f, 0.69f, 0.65f), ["graphite"] = new(0.18f, 0.195f, 0.215f),
    };

    /// <summary>A surface in the colour that was chosen, or in one that is named. The sun has bleached it, but the coating of armour plate keeps its colour.</summary>
    public Finish Painted(Band band, string? color = null) => new(band, Vector3.Lerp(PaintTints[color ?? Choice("color")], new(0.82f, 0.80f, 0.74f), band == Bands.Plate || band == Bands.Hazard ? Wear * 0.10f : 0.04f + Wear * 0.26f));
    public static Finish Rust { get; } = new(Bands.Rust, Vector3.One);
    public static Finish Concrete { get; } = new(Bands.Concrete, Vector3.One);
    /// <summary>What comes out of a factory is a little thicker in the stylized look. Only close by, where it shows.</summary>
    public float Chunky => Stylized && Close && Era is Era.SciFi or Era.Modern ? 1.25f : 1;

    /// <summary>For beams and legs.</summary>
    public Finish Wood { get; private set; } = null!;
    /// <summary>For wide faces that are made of several boards.</summary>
    public Finish Boards { get; private set; } = null!;
    public Finish Iron { get; } = new(Bands.Iron, Vector3.One);
    /// <summary>Iron, or brass where there is money.</summary>
    public Finish Metal { get; private set; } = null!;
    /// <summary>In the colour of the recipe.</summary>
    public Finish Cloth { get; private set; } = null!;
    public Finish Linen { get; } = new(Bands.Cloth, new(1, 0.96f, 0.87f));
    public Finish Burlap { get; } = new(Bands.Burlap, Vector3.One);
    public Finish Clay { get; } = new(Bands.Clay, Vector3.One);
    public Finish Stone { get; private set; } = null!;
    public Finish Soot { get; } = new(Bands.Soot, Vector3.One);
    public Finish Wax { get; } = new(Bands.Wax, Vector3.One);
    public Finish Rope { get; } = new(Bands.Rope, Vector3.One);

    public static Finish Brass { get; } = new(Bands.Metal, new(0.93f, 0.70f, 0.36f));
    public static Finish Bronze { get; } = new(Bands.Metal, new(0.74f, 0.51f, 0.30f));
    public static Finish Steel { get; } = new(Bands.Metal, new(0.80f, 0.82f, 0.85f));

    private void ChooseMaterials()
    {
        // What somebody chose comes first, then what is usual in the village.
        var village = VillageStyle.Find(_recipe.Village);
        var tint = village is not null && !Chosen("wood") ? Vector3.Lerp(VillageStyle.Tint(village.Boards, Bands.Wood, 0.72f), VillageStyle.Tint(village.Wood, Bands.Wood, 0.72f), 0.15f + Wealth * 0.85f)
            : WoodTints[Has("wood") ? Choice("wood") : Wealth < 0.2f ? "weathered" : Wealth < 0.7f ? "oak" : "walnut"];
        // Old wood loses its colour before it falls apart.
        tint = Vector3.Lerp(tint, new Vector3(0.74f, 0.77f, 0.82f) * MathF.Max(tint.X, 0.5f), (Rustic && !(Has("wood") && Choice("wood") == "raw") ? Wear : _recipe.Wear) * 0.35f) * (1 + Random("wood tone").Around(0.06f));
        Wood = new(Bands.Wood, tint, Bands.EndGrain);
        Boards = new(Bands.Boards, tint, Bands.EndGrain);
        Cloth = new(Bands.Cloth, Vector3.Lerp(village is not null && Has("cloth") && !Chosen("cloth") ? VillageCloth(village) : ClothTints[Has("cloth") ? Choice("cloth") : "undyed"], new(0.70f, 0.66f, 0.58f), Wear * 0.4f));
        Metal = (Has("metal") ? Choice("metal") : "iron") switch { "brass" => Brass, "steel" => Steel, "bronze" => Bronze, "gold" => new(Bands.Metal, new(1, 0.78f, 0.28f)), _ => Iron };
        Stone = new(Bands.Stone, village is not null ? VillageStyle.Tint(village.Stone, Bands.Stone, 0.5f) * (1 + Random("stone").Around(0.06f))
            : Random("stone").Pick<Vector3>([new(0.94f, 0.91f, 0.86f), new(0.84f, 0.85f, 0.87f), new(0.96f, 0.86f, 0.74f)]));
    }

    private bool Chosen(string key) => Has(key) && !IsOpen(key);

    /// <summary>Mostly the colour the village likes best. Dye costs money, so the poor have less of it.</summary>
    private Vector3 VillageCloth(VillageStyle village)
    {
        float luck = Random("village cloth").Next();
        return luck < 0.45f - Wealth * 0.4f ? ClothTints["undyed"] : VillageStyle.Tint(luck < 0.75f ? village.Accent : village.Second, Bands.Cloth, 0.8f);
    }
}
