using System.Numerics;
using System.Text.Json.Nodes;
using BadProps.Core;

namespace BadProps.Core.Tests;

public sealed class FileTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("badprops").FullName;
    public static TheoryData<string> Types => Recipes.Types;

    [Theory, MemberData(nameof(Types))]
    public void TheSameRecipeMakesTheSameBytes(string type)
    {
        var recipe = Recipes.Any(type, 5) with { Name = "x" };
        var first = Exporter.Save(recipe, Path.Combine(_folder, "a"));
        var again = Exporter.Save(Exporter.LoadRecipe(first[^1]), Path.Combine(_folder, "b"));
        Assert.Equal(first.Select(Path.GetFileName), again.Select(Path.GetFileName));
        foreach (var (a, b) in first.Zip(again)) Assert.True(File.ReadAllBytes(a).AsSpan().SequenceEqual(File.ReadAllBytes(b)), Path.GetFileName(a));
    }

    [Fact]
    public void ARecipeSurvivesItsFile()
    {
        foreach (var t in Catalog.All)
            for (int i = 0; i < 8; i++)
            {
                var r = (Recipes.Any(t.Id, i) with { Detail = i % 2 == 0 ? Detail.Lean : Detail.Rich, Name = "a " + i }).Checked();
                string text = r.ToJson();
                Assert.Equal(text, PropRecipe.FromJson(text).ToJson());
            }
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("nonsense")]
    [InlineData("""{"format":"badprops-1","type":"dragon"}""")]
    [InlineData("""{"format":"badprops-1","type":"table","settings":{"wings":"2"}}""")]
    [InlineData("""{"format":"badprops-1","type":"table","size":[1,2]}""")]
    [InlineData("""{"format":"badprops-1","type":"table","wealth":7}""")]
    [InlineData("""{"format":"badprops-1","type":"table","era":"scifi"}""")]
    public void ABadRecipeIsRefusedInPlainWords(string text)
    {
        var e = Assert.ThrowsAny<Exception>(() => PropRecipe.FromJson(text));
        Assert.True(e is FormatException or ArgumentException, e.GetType().Name);
    }

    [Fact]
    public void AnExportedPropHasOneMaterialAndSaysWhatItIs()
    {
        var files = Exporter.Save(PropRecipe.For("chest"), _folder);
        Assert.Equal(["chest.glb", "chest_lod1.glb", "chest_lod2.glb", "chest_collision.glb", "chest.prop.json"], files.Select(f => Path.GetFileName(f)!));
        var glb = Read(files[0]);
        Assert.Single(glb["materials"]!.AsArray());
        // Godot repeats a texture in both directions or not at all.
        Assert.All(glb["samplers"]!.AsArray(), t => Assert.Equal((10497, 10497), ((int)t!["wrapS"]!, (int)t["wrapT"]!)));
        var nodes = glb["nodes"]!.AsArray();
        var root = nodes.Single(n => n!["extras"]?["prop"] is not null)!["extras"]!["prop"]!;
        Assert.Equal("chest", (string?)root["type"]);
        Assert.Contains(root["use"]!.AsArray(), u => (string?)u!["kind"] == "open");
        Assert.Equal("turn", (string?)nodes.Single(n => (string?)n!["name"] == "lid")!["extras"]!["moves"]!["kind"]);
        Assert.All(nodes, n => Assert.Null(n!["scale"]));
        // What it says can be used as a slot for another one.
        Assert.Equal("chest", Slot.Fill(root.ToJsonString()).Type);
    }

    [Fact]
    public void WithoutMovingPartsItIsOneMesh()
    {
        var glb = Read(Exporter.Save(PropRecipe.For("cupboard"), _folder, new() { MovingParts = false })[0]);
        Assert.Single(glb["meshes"]!.AsArray());
    }

    [Fact]
    public void ASetSharesOneTextureAndOneMaterial()
    {
        var set = new PropSet("room", [PropRecipe.For("table"), PropRecipe.For("chair"), PropRecipe.For("chair") with { Seed = 2 }, PropRecipe.For("desk_lamp")]);
        var files = Exporter.Save(set, _folder);
        var glb = Read(files[0]);
        Assert.Single(glb["materials"]!.AsArray());
        Assert.InRange(glb["images"]!.AsArray().Count, 3, 4);
        Assert.Equal(["chair_1", "chair_2", "desk_lamp", "table"], glb["nodes"]!.AsArray().Where(n => n!["extras"]?["prop"] is not null).Select(n => (string)n!["name"]!).Order());
        Assert.Equal(set.ToJson(), Exporter.LoadSet(files[^1]).ToJson());
    }

    [Fact]
    public void SharedTexturesAreTheSameForEveryProp()
    {
        var a = Exporter.Save(PropRecipe.For("table"), Path.Combine(_folder, "a"), new() { Textures = Textures.Shared });
        var b = Exporter.Save(PropRecipe.For("crystal_lamp"), Path.Combine(_folder, "b"), new() { Textures = Textures.Shared });
        foreach (string kind in (string[])["color", "normal", "surface", "glow"])
            Assert.Equal(File.ReadAllBytes(a.Single(f => f.EndsWith($"crafted_{kind}.png"))), File.ReadAllBytes(b.Single(f => f.EndsWith($"crafted_{kind}.png"))));
        Assert.True(new FileInfo(a.Single(f => f.EndsWith("table.glb"))).Length < 40_000);
    }

    [Fact]
    public void EveryAtlasIsAPowerOfTwo()
    {
        foreach (var t in Catalog.All)
        {
            var atlas = new Atlas(Prop.Generate(PropRecipe.For(t.Id)).Bands);
            Assert.True(BitOperations.IsPow2(atlas.Height) && atlas.Height <= 2048, t.Id);
        }
        Assert.All(Enum.GetValues<Era>(), e => Assert.True(Atlas.For(e).Height <= 2048));
    }

    /// <summary>Games find the wood that they may colour by its place in the texture.</summary>
    [Fact]
    public void BareWoodIsTheUpperQuarterOfTheSharedTexture()
    {
        var atlas = Atlas.For(Era.Medieval);
        foreach (var band in atlas.Bands)
            foreach (float v in (float[])[0, 1])
                Assert.True(atlas.Map(band.Index, new(0, v)).Y < 0.25f == band.Name is "wood" or "boards" or "end_grain", band.Name);
    }

    [Fact]
    public void TheOriginCanBeInTheMiddle()
    {
        var glb = Read(Exporter.Save(PropRecipe.For("plank"), _folder, new() { Middle = true })[0]);
        var root = glb["nodes"]!.AsArray().Single(n => n!["extras"]?["prop"] is not null)!;
        Assert.Equal([0, -0.0175f, 0], root["translation"]!.AsArray().Select(n => MathF.Round((float)n!, 5)));
    }

    private static JsonObject Read(string path)
    {
        var bytes = File.ReadAllBytes(path);
        Assert.Equal(0x46546C67u, BitConverter.ToUInt32(bytes, 0));
        Assert.Equal(bytes.Length, BitConverter.ToInt32(bytes, 8));
        return JsonNode.Parse(bytes.AsSpan(20, BitConverter.ToInt32(bytes, 12)))!.AsObject();
    }

    public void Dispose() => Directory.Delete(_folder, true);
}
