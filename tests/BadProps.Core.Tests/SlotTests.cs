using System.Numerics;
using BadProps.Core;

namespace BadProps.Core.Tests;

public class SlotTests
{
    // As BadVillages writes it.
    private const string Hearth = """
        {"prop": {"type": "fireplace", "size": [1.1, 2.475, 1.04], "mount": "floor", "tags": ["stone", "plaster", "medieval"], "seed": 1927869470,
        "use": [{"kind": "fire", "at": [0, 0.43, 0.052], "facing": [0, 0, 1]}], "connect": [{"kind": "chimney", "at": [0.05, 2.475, -0.2], "size": [0.6, 0.6]}]}}
        """;

    [Fact]
    public void AFireplaceMeetsTheChimneyOfTheHouse()
    {
        var recipe = Slot.Fill(Hearth);
        Assert.Equal(1927869470ul, recipe.Seed);
        Assert.Equal("plaster", recipe["hood"]);
        var prop = Prop.Generate(recipe);
        var top = prop.Levels[0].Parts.SelectMany(p => p.Mesh.Vertices.Select(v => v.Position + p.Pivot)).Where(v => v.Y > 2.47f).ToList();
        Assert.Equal(-0.25f, top.Min(v => v.X), 0.01f);
        Assert.Equal(0.35f, top.Max(v => v.X), 0.01f);
        Assert.Equal(-0.5f, top.Min(v => v.Z), 0.01f);
    }

    [Theory]
    [InlineData("stove")]
    [InlineData("low_stove")]
    [InlineData("fireplace")]
    [InlineData("forge")]
    public void HeatersEndAtTheChimneyWhateverTheirStyle(string type)
    {
        for (int i = 0; i < 12; i++)
        {
            var prop = Prop.Generate(Recipes.Any(type, i) with { Size = new(1.5f, 2.5f, 1.2f), Chimney = new(new(0, 2.5f, -0.2f), new(0.6f, 0.6f)) });
            Assert.Equal(2.5f, prop.Bounds.Max.Y, 0.011f);
            // At least as wide as the stack that goes on above it, in every level of detail.
            foreach (var level in prop.Levels)
            {
                var top = level.Parts.SelectMany(p => p.Mesh.Vertices.Select(v => v.Position + p.Pivot)).Where(v => v.Y > 2.485f).ToList();
                Assert.True(top.Count > 0 && top.Max(v => v.X) > 0.29f && top.Min(v => v.X) < -0.29f && top.Max(v => v.Z) > 0.09f && top.Min(v => v.Z) < -0.49f, $"{type} {i} is narrower than the chimney: {prop.Recipe.ToJson()}");
            }
        }
    }

    [Fact]
    public void TagsChangeWhatTheyNameAndNothingElse()
    {
        var r = Slot.Fill("""{"type":"chest","tags":["rich","old","ebony","living","whatever"]}""");
        Assert.Equal(("ebony", 0.88f, 0.6f), (r["wood"], r.Wealth, r.Wear));
        Assert.Equal(PropRecipe.For("chest").Size, r.Size);
    }

    [Fact]
    public void EveryVillageHasItsOwnColours()
    {
        var looks = new HashSet<string>();
        foreach (var village in VillageStyle.All)
        {
            var recipe = Slot.Fill($$"""{"type":"bed","tags":["{{village.Id}}"],"seed":7}""");
            Assert.Equal(village.Id, recipe.Village);
            Assert.Equal(recipe.ToJson(), PropRecipe.FromJson(recipe.ToJson()).ToJson());
            Assert.True(looks.Add(Colours(recipe)), $"{village.Id} looks like another village.");
        }
        Assert.Throws<FormatException>(() => (PropRecipe.For("bed") with { Village = "atlantis" }).Checked());
    }

    [Fact]
    public void AChosenWoodAndClothComeBeforeTheVillage()
    {
        var plain = PropRecipe.For("bed").With("wood", "pine").With("cloth", "woad");
        Assert.Equal(Colours(plain), Colours(plain with { Village = "japanese" }));
    }

    /// <summary>An export says what it is in the words of a slot, so filling that slot has to give the same village and era again.</summary>
    [Theory]
    [InlineData("bed", "")]
    [InlineData("bed", "medieval")]
    [InlineData("bed", "oasis")]
    [InlineData("crystal_lamp", "nordic")]
    public void AnExportKeepsItsVillage(string type, string village)
    {
        var recipe = PropRecipe.For(type) with { Village = village };
        var again = Slot.Fill(Slot.Describe(Prop.Generate(recipe)).ToJsonString());
        Assert.Equal((recipe.Village, recipe.Era), (again.Village, again.Era));
    }

    private static string Colours(PropRecipe r) => string.Join(",", Prop.Generate(r).Levels[0].Parts.SelectMany(p => p.Mesh.Vertices.Select(v => v.Color)));

    [Theory]
    [InlineData("long_table_set", "table_set")]
    [InlineData("wall_fireplace", "fireplace")]
    [InlineData("candle_stand", "candle")]
    [InlineData("pew", "bench")]
    public void OtherNamesWork(string name, string type) => Assert.Equal(type, Slot.Fill($$"""{"type":"{{name}}","mount":"floor"}""").Type);

    /// <summary>With the tags that BadVillages writes, in its order.</summary>
    [Theory]
    [InlineData("bed", "cloth,straw,futon,low,japanese", "futon")]
    [InlineData("bed", "wood,straw,low,vietnamese", "low_bed")]
    [InlineData("bed", "wood,cloth,box_bed,tall", "box_bed")]
    [InlineData("stove", "clay,low,japanese", "low_stove")]
    [InlineData("mine_support", "junction,corner", "mine_junction")]
    [InlineData("mine_support", "scifi,bent", "scifi_mine_support")]
    [InlineData("mine_support", "junction,corner,scifi", "scifi_mine_junction")]
    [InlineData("mine_support", "scifi,junction", "scifi_mine_junction")]
    [InlineData("mine_rails", "scifi", "scifi_mine_rails")]
    [InlineData("ladder", "scifi", "scifi_ladder")]
    [InlineData("railing", "scifi", "scifi_railing")]
    [InlineData("mine_rails", "curve,left,scifi", "scifi_mine_rails_curve")]
    [InlineData("mine_rails", "end,scifi", "scifi_mine_rails_end")]
    [InlineData("mine_cart", "scifi,tipped", "scifi_mine_cart")]
    [InlineData("mine_support", "logs,collapsed", "mine_collapse")]
    [InlineData("mine_rails", "curve,left", "mine_rails_curve")]
    [InlineData("mine_rails", "switch", "mine_rails_switch")]
    [InlineData("mine_rails", "end", "mine_rails_end")]
    [InlineData("table_set", "wood,cloth,low", "low_table")]
    [InlineData("table_set", "wood,chairs", "table_set")]
    [InlineData("bed", "wood,cloth", "bed")]
    public void ATagMayAskForAnotherType(string name, string tags, string type)
        => Assert.Equal(type, Slot.Fill($$"""{"type":"{{name}}","tags":["{{tags.Replace(",", "\",\"")}}"]}""").Type);

    [Fact]
    public void WhoSleepsInABoxBedLiesAlongTheWall()
        => Assert.Equal(System.Numerics.Vector3.UnitX, Prop.Generate(Slot.Fill("""{"type":"bed","size":[2.12,1.95,1.04],"tags":["box_bed"]}""")).Uses.Single(u => u.Kind == "sleep").Facing);

    /// <summary>Entries as they stand in the JSON of a ship.</summary>
    [Theory]
    [InlineData("""{"id":"prop_crate_3","type":"crate","label":"Crate","position":[0,1,2],"rotation":[0,0,0,1],"size":[0.59,0.46,0.54],"mount":"surface","on":"prop_crate_2","tags":["wood"],"seed":5}""")]
    [InlineData("""{"id":"prop_chest","type":"chest","label":"Sea chest","position":[0,0,2],"rotation":[0,1,0,0],"size":[0.76,0.43,0.43],"mount":"floor","tags":["wood"],"seed":7,"parts":["chest_lid"]}""")]
    [InlineData("""{"id":"prop_lantern","type":"lantern","label":"Lantern","position":[0,2,0],"rotation":[0,0,0,1],"size":[0.2,0.31,0.2],"mount":"ceiling","tags":["iron"],"seed":9,"parts":["cabin_lantern"]}""")]
    public void PlacesOnAShipAreFilledToo(string entry)
    {
        var prop = Prop.Generate(Slot.Fill(entry));
        Assert.Empty(prop.Notes);
        var size = prop.Bounds.Max - prop.Bounds.Min;
        Assert.True(size.X < prop.Recipe.Size.X + 0.012f && size.Z < prop.Recipe.Size.Z + 0.012f);
        Assert.Equal(prop.Recipe.Size.Y, size.Y, 0.02f);
    }

    [Fact]
    public void SeedsMayHaveADecimalPoint()
    {
        Assert.Equal(2147483647ul, Slot.Fill("""{"type":"stool","seed":2147483647.0}""").Seed);
        Assert.Throws<FormatException>(() => Slot.Fill("""{"type":"stool","seed":1.5}"""));
        Assert.Throws<FormatException>(() => Slot.Fill("""{"type":"stool","seed":-3}"""));
    }

    [Fact]
    public void AnUnknownTypeIsNamedInTheMessage() => Assert.Contains("spaceship", Assert.ThrowsAny<Exception>(() => Slot.Fill("""{"type":"spaceship"}""")).Message);

    [Fact]
    public void TheListOfTypesIsUpToDate()
    {
        string path = Path.Combine(Root(), "docs", "prop-types.md"), text = File.ReadAllText(path).ReplaceLineEndings("\n");
        Assert.True(TypeList.Update(text) == text, "Run 'badprops docs'.");
        // Whatever is planned must not be there already.
        foreach (string line in text[text.IndexOf("## Planned", StringComparison.Ordinal)..].Split('\n').Where(l => l.StartsWith("| `")))
            Assert.DoesNotContain(line.Split('`')[1], Catalog.All.SelectMany(t => t.Aliases.Append(t.Id)));
    }

    private static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "BadProps.slnx"))) d = d.Parent;
        return d!.FullName;
    }
}
