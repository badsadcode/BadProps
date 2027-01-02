using System.Numerics;
using System.Text.Json.Nodes;
using BadProps.Core;

namespace BadProps.Core.Tests;

/// <summary>What games with physics need: weight, hooks, broken versions, lights that go out, places for signs.</summary>
public sealed class FactoryTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("badprops").FullName;
    public static TheoryData<string> Heavy => [.. Catalog.All.Where(t => Prop.Generate(PropRecipe.For(t.Id)).Physics is not null).Select(t => t.Id)];
    public static TheoryData<string> Fragile => [.. Catalog.All.Where(t => t.Breaks).Select(t => t.Id)];

    [Theory, MemberData(nameof(Heavy))]
    public void SaysWhatItWeighsAndWhereToHookACable(string type)
    {
        for (int i = 0; i < 12; i++)
        {
            var prop = Prop.Generate(Recipes.Any(type, i) with { Look = (Look)(i % 3) });
            Assert.InRange(prop.Physics!.Mass, 0.01f, 60_000);
            foreach (var a in prop.Physics.Anchors)
            {
                Assert.Equal(1, a.Way.Length(), 3);
                var over = Vector3.Max(prop.Bounds.Min - a.At, a.At - prop.Bounds.Max);
                Assert.True(MathF.Max(over.X, MathF.Max(over.Y, over.Z)) < 0.03f, $"{type} {i}: a hook at {a.At}");
            }
        }
    }

    [Theory, MemberData(nameof(Fragile))]
    public void BreaksIntoAFewClosedPieces(string type)
    {
        for (int i = 0; i < 24; i++)
        {
            var prop = Prop.Generate(Recipes.Any(type, i) with { Look = (Look)(i % 3) });
            Assert.InRange(prop.Broken.Count, 3, 8);
            Assert.Equal(prop.Broken.Count, prop.Broken.Select(s => s.Part.Name).Distinct().Count());
            Assert.Equal(prop.Physics!.Mass, prop.Broken.Sum(s => s.Mass), 0.01f * prop.Physics.Mass);
            foreach (var shard in prop.Broken)
            {
                // Closed: along every edge as many triangles go one way as the other.
                var edges = new Dictionary<(Vector3, Vector3), int>();
                var mesh = shard.Part.Mesh;
                // The same corner may be computed in two ways, which differ by a hair.
                var corners = new List<Vector3>();
                int[] same = [.. mesh.Vertices.Select(v => { int at = corners.FindIndex(c => Vector3.DistanceSquared(c, v.Position) < 1e-8f); if (at < 0) { corners.Add(v.Position); at = corners.Count - 1; } return at; })];
                Vector3 At(int k) => corners[same[mesh.Indices[k]]];
                for (int k = 0; k < mesh.Indices.Length; k += 3)
                    for (int e = 0; e < 3; e++)
                    {
                        Vector3 a = At(k + e), b = At(k + (e + 1) % 3);
                        if (a == b) continue;
                        edges[(a, b)] = edges.GetValueOrDefault((a, b)) + 1;
                        edges[(b, a)] = edges.GetValueOrDefault((b, a)) - 1;
                    }
                Assert.True(edges.Values.All(n => n == 0), $"{type} {i}: {shard.Part.Name} has a hole at {edges.FirstOrDefault(e => e.Value != 0).Key}");
                // Its origin is in its middle.
                var middle = (mesh.Vertices.Select(v => v.Position).Aggregate(Vector3.Min) + mesh.Vertices.Select(v => v.Position).Aggregate(Vector3.Max)) / 2;
                Assert.True(middle.Length() < 0.05f, $"{type} {i}: {shard.Part.Name} turns around {middle}");
            }
        }
    }

    [Theory, MemberData(nameof(Fragile))]
    public void ItsPiecesFindTheirTextureInAFileOfTheirOwn(string type)
    {
        for (int i = 0; i < 8; i++)
        {
            var prop = Prop.Generate(Recipes.Any(type, i));
            Assert.All(prop.Broken.SelectMany(s => s.Part.Mesh.Bands).Distinct(), b => Assert.Contains(Bands.All[b], prop.Bands));
        }
        Assert.Contains(Exporter.Save(PropRecipe.For(type), _folder), f => f.EndsWith("_broken.glb"));
    }

    [Fact]
    public void ALampGoesOutWhenItsLightIsHidden()
    {
        var recipe = PropRecipe.For("street_lamp").With("lit", "yes");
        foreach (var level in Prop.Generate(recipe).Levels)
        {
            var glow = Assert.Single(level.Parts, p => p.Glows);
            Assert.All(level.Parts.Where(p => p != glow), p => Assert.DoesNotContain(p.Mesh.Bands, b => Bands.All[b].Glows));
        }
        Assert.DoesNotContain(Prop.Generate(recipe.With("lit", "no")).Levels[0].Parts, p => p.Glows);
        Assert.Equal("glow", (string?)Json(Exporter.Save(recipe, _folder))["glows"]![0]);
    }

    [Fact]
    public void TheDoorsOfAContainerTakeTheirCollisionAlong()
    {
        var files = Exporter.Save(PropRecipe.For("shipping_container").With("open", "0.5"), _folder, new() { Godot = true });
        foreach (string file in (string[])[files[0], files.Single(f => f.EndsWith("_collision.glb"))])
        {
            var nodes = Glb(file)["nodes"]!.AsArray();
            var door = nodes.Single(n => (string?)n!["name"] == "door_left")!;
            Assert.NotNull(door["rotation"]);
            Assert.Contains(door["children"]!.AsArray(), c => ((string)nodes[(int)c!]!["name"]!).StartsWith("block_"));
        }
    }

    [Fact]
    public void WireMeshIsCutOutAndASignHasItsOwnPlace()
    {
        var files = Exporter.Save(PropRecipe.For("chain_link_fence").With("label", "yes"), _folder, new() { Textures = Textures.Shared });
        var materials = Glb(files.Single(f => f.EndsWith("fence.glb")))["materials"]!.AsArray();
        Assert.Equal([null, "BLEND"], materials.Select(m => (string?)m!["alphaMode"]));
        // Nothing but the mesh has holes.
        Assert.Equal(6, File.ReadAllBytes(files.Single(f => f.EndsWith("factory_color.png")))[25]);
        var atlas = Atlas.For(Era.Modern);
        for (int band = 0; band < Bands.All.Count; band++)
        {
            if (!atlas.Bands.Contains(Bands.All[band]) || Bands.All[band].Holes) continue;
            int from = (int)(atlas.Map(band, default).Y * atlas.Height), to = (int)(atlas.Map(band, new(0, 1)).Y * atlas.Height);
            for (int y = from; y < to; y++) Assert.Equal(255, atlas.Color.Pixels[(y * Atlas.Width + 100) * 4 + 3]);
        }
        var uv = Json(files)["labels"]!["label"]!["uv"]!.AsArray().Select(n => (float)n!).ToArray();
        Assert.True(uv[0] < uv[2] && uv[2] <= 1 && uv[1] < uv[3] && uv[3] <= 1);
    }

    [Theory]
    [InlineData("sandbag_wall")]
    [InlineData("sandbag_corner")]
    [InlineData("chain_link_fence")]
    [InlineData("chain_link_corner")]
    [InlineData("scifi_wall")]
    [InlineData("scifi_wall_corner")]
    [InlineData("scifi_barrier")]
    [InlineData("cable_run")]
    [InlineData("cable_run_corner")]
    [InlineData("pipe_run")]
    [InlineData("pipe_run_corner")]
    [InlineData("ore_conveyor")]
    [InlineData("mine_duct")]
    public void PiecesReachTheEdgeWhereTheNextOneBegins(string type)
    {
        foreach (var look in Enum.GetValues<Look>())
        {
            var recipe = PropRecipe.For(type) with { Look = look };
            var prop = Prop.Generate(recipe);
            var joins = prop.Uses.Where(u => u.Kind == "join").ToList();
            Assert.Equal(2, joins.Count);
            foreach (var j in joins)
            {
                Assert.Equal(MathF.Abs(Vector3.Dot(j.Facing!.Value, recipe.Size / 2)), Vector3.Dot(j.Facing.Value, j.At), 3);
                Assert.Equal(Vector3.Dot(j.Facing.Value, j.At), prop.Levels[0].Parts[0].Mesh.Vertices.Max(v => Vector3.Dot(v.Position, j.Facing.Value)), 0.002f);
            }
        }
        Assert.Equal("sandbag_corner", Slot.Fill("""{"type":"sandbag_wall","tags":["corner"]}""").Type);
    }

    /// <summary>Whoever climbs must not notice where a section ends: the same step everywhere, and the same rails.</summary>
    [Theory]
    [InlineData(3)]
    [InlineData(4.5f)]
    [InlineData(1.2f)]
    public void LadderSectionsStandOnEachOther(float high)
    {
        var section = PropRecipe.For("scifi_ladder");
        var prop = Prop.Generate(section with { Size = section.Size with { Y = high } });
        var head = Prop.Generate(section.With("piece", "head") with { Size = new(0.84f, 1.1f, 0.24f) });
        var joins = prop.Uses.Where(u => u.Kind == "join").ToList();
        Assert.Equal([0, high], joins.Select(j => j.At.Y));
        Assert.Equal(joins[0].At.X, head.Uses.Single(u => u.Kind == "join").At.X);
        // The rungs are the boxes between the rails.
        var rungs = prop.Levels[0].Parts[0].Mesh.Vertices.Where(v => MathF.Abs(v.Position.X) < 0.375f).Select(v => v.Position.Y).Where(y => y > 0.01f && y < high - 0.01f).Distinct().Order().ToList();
        Assert.Equal(0.3f, rungs[2] - rungs[0], 2);
        Assert.Equal(0.3f, rungs[0] + (high - rungs[^2]), 2);
    }

    /// <summary>Two habitats, or two walls, with a gap or a bump between them would show.</summary>
    [Theory]
    [InlineData("habitat_module", "ends", "through")]
    [InlineData("scifi_railing", "piece", "straight")]
    [InlineData("scifi_railing", "piece", "gate")]
    [InlineData("scifi_wall", "piece", "gate")]
    [InlineData("scifi_wall", "piece", "breach")]
    public void OutpostsJoinAtBothEnds(string type, string key, string value)
    {
        var recipe = PropRecipe.For(type).With(key, value);
        var prop = Prop.Generate(recipe);
        Assert.Equal(2, prop.Uses.Count(u => u.Kind == "join"));
        foreach (var level in prop.Levels)
        {
            Assert.Equal(recipe.Size.X / 2, level.Parts[0].Mesh.Vertices.Max(v => v.Position.X), 0.002f);
            Assert.Equal(-recipe.Size.X / 2, level.Parts[0].Mesh.Vertices.Min(v => v.Position.X), 0.002f);
        }
    }

    [Fact]
    public void ACommandPostHasAScreenThatAGameCanColour()
    {
        foreach (var level in Prop.Generate(PropRecipe.For("command_post")).Levels)
            Assert.Equal([Bands.Screen.Index], Assert.Single(level.Parts, p => p.Name == "screen").Mesh.Bands.Select(b => (int)b).Distinct());
    }

    /// <summary>From afar a game reads the texture at a sixteenth of its size. Nothing of one band may be mixed into the next one there.</summary>
    [Theory]
    [InlineData(Look.Neat)]
    [InlineData(Look.Rustic)]
    public void NeighboursOnTheSciFiPageDoNotMix(Look look)
    {
        var atlas = Atlas.For(Era.SciFi, look);
        foreach (var image in new[] { atlas.Color, atlas.Normal, atlas.Surface, atlas.Glow })
            foreach (var band in atlas.Bands)
            {
                int first = (int)MathF.Round(atlas.Map(band.Index, default).Y * atlas.Height) - band.Guard, last = first + band.Rows - 1;
                for (int i = 1; i <= 16; i++)
                {
                    Assert.True(Row(first - i).SequenceEqual(Row(first)), $"{band.Name}, {i} above");
                    Assert.True(Row(last + i).SequenceEqual(Row(last)), $"{band.Name}, {i} below");
                }
                ReadOnlySpan<byte> Row(int y) => image.Pixels.AsSpan(y * Atlas.Width * 4, Atlas.Width * 4);
            }
    }

    [Theory]
    [InlineData("grenade_crate", "grenades", "grenade_", 8)]
    [InlineData("fuel_cell_rack", "cells", "cell_", 6)]
    public void WhatIsLeftInARackIsANodeEach(string type, string key, string name, int most)
    {
        foreach (int left in (int[])[0, 3, most])
            Assert.Equal(left, Prop.Generate(PropRecipe.For(type).With(key, left.ToString())).Levels[0].Parts.Count(p => p.Name.StartsWith(name)));
    }

    [Fact]
    public void APlaceForAStackOfChairsGetsAStack()
    {
        PropRecipe one = PropRecipe.For("plastic_chair"), five = one with { Size = one.Size with { Y = 1.2f } };
        Assert.True(Prop.Generate(five).Physics!.Mass > Prop.Generate(one).Physics!.Mass * 4);
    }

    private static JsonObject Json(List<string> files) => JsonNode.Parse(File.ReadAllText(files[^1]))!.AsObject();
    private static JsonObject Glb(string path) { var bytes = File.ReadAllBytes(path); return JsonNode.Parse(bytes.AsSpan(20, BitConverter.ToInt32(bytes, 12)))!.AsObject(); }

    public void Dispose() => Directory.Delete(_folder, true);

    public static TheoryData<string> StandIns => [.. Catalog.All.Where(t => t.For is (_, "modern" or "scifi")).Select(t => t.Id)];

    /// <summary>A place made for the older type, with its usual size and the tag of an era, takes the one from that era.</summary>
    [Theory, MemberData(nameof(StandIns))]
    public void AModernOneFitsWhereTheOldOneStood(string type)
    {
        var old = Catalog.Get(Catalog.Get(type).For!.Value.Type);
        var recipe = Slot.Fill(FormattableString.Invariant($$"""{"type":"{{old.Id}}","mount":"{{old.Mounts[0].ToString().ToLowerInvariant()}}","size":[{{old.Size.X}},{{old.Size.Y}},{{old.Size.Z}}],"tags":["{{Catalog.Get(type).For!.Value.Tag}}"]}"""));
        Assert.Equal(type, recipe.Type);
        Assert.Equal(Catalog.Get(type).Eras[0], recipe.Era);
        Assert.Empty(Prop.Generate(recipe).Notes);
    }

    /// <summary>What sits on a moving part hangs below its node, or it would stay in the air when a game moves the part.</summary>
    [Fact]
    public void ALampTakesItsLightAlong()
    {
        string file = Exporter.Save(PropRecipe.For("searchlight").With("lit", "yes"), _folder, new())[0];
        var nodes = Glb(file)["nodes"]!.AsArray();
        JsonNode Named(string name) => nodes.Single(n => (string)n!["name"]! == name)!;
        string[] Below(string name) => [.. (Named(name)["children"]?.AsArray() ?? []).Select(c => (string)nodes[(int)c!]!["name"]!)];
        Assert.Contains("lamp", Below("fork"));
        Assert.Contains("glow", Below("lamp"));

        var parts = Prop.Generate(PropRecipe.For("searchlight").With("lit", "yes").With("tilt", "0")).Levels[0].Parts;
        var (lamp, glow) = (parts.Single(p => p.Name == "lamp"), parts.Single(p => p.Name == "glow"));
        Assert.True(glow.Place(p => p == lamp ? 70 : null).Translation.Y < glow.Place().Translation.Y - 0.05f);
    }
}
