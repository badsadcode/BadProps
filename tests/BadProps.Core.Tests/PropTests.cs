using System.Numerics;
using BadProps.Core;

namespace BadProps.Core.Tests;

public class PropTests(Xunit.Abstractions.ITestOutputHelper output)
{
    public static TheoryData<string> Types => Recipes.Types;
    private const int Tries = 24;

    [Theory, MemberData(nameof(Types))]
    public void StaysWithinItsBudget(string type)
    {
        int worst = 0, worstRich = 0;
        for (int i = 0; i < Tries; i++)
        {
            var r = Recipes.Any(type, i);
            worst = Math.Max(worst, Prop.Generate(r).Levels[0].Triangles);
            worstRich = Math.Max(worstRich, Prop.Generate(r with { Detail = Detail.Rich }).Levels[0].Triangles);
        }
        int budget = Catalog.Get(type).Budget;
        output.WriteLine($"{type}: {worst} of {budget}, rich {worstRich}");
        Assert.True(worst <= budget, $"{type} has {worst} triangles, allowed are {budget}; rich {worstRich}");
        Assert.True(worst > budget * 0.6f, $"{type} only needs {worst} triangles, its budget of {budget} says nothing");
        Assert.True(worstRich <= budget * 3, $"{type} has {worstRich} triangles when rich, allowed are {budget * 3}");
    }

    [Theory, MemberData(nameof(Types))]
    public void FitsItsPlace(string type)
    {
        for (int i = 0; i < Tries; i++)
        {
            var r = Recipes.Any(type, i);
            var prop = Prop.Generate(r);
            var (low, high) = Place(r);
            foreach (var level in prop.Levels)
                foreach (var part in level.Parts)
                    foreach (var v in part.Mesh.Vertices)
                    {
                        var p = Vector3.Transform(v.Position, part.Place());
                        var over = Vector3.Max(low - p, p - high);
                        Assert.True(MathF.Max(over.X, MathF.Max(over.Y, over.Z)) < 0.012f, $"{type} {i} ({part.Name}) sticks out by {over} at {p}: {r.ToJson()}");
                    }
            // And it does not get lost in it.
            var size = prop.Bounds.Max - prop.Bounds.Min;
            Assert.True(size.Y > r.Size.Y * 0.5f || size.X > r.Size.X * 0.8f, $"{type} {i} is much smaller than its place: {size} in {r.Size}");
        }
    }

    private static (Vector3, Vector3) Place(PropRecipe r)
    {
        var (w, h, d) = (r.Size.X / 2, r.Size.Y, r.Size.Z);
        return r.Mount switch { Mount.Wall => (new(-w, -h / 2, 0), new(w, h / 2, d)), Mount.Ceiling => (new(-w, -h, -d / 2), new(w, 0, d / 2)), _ => (new Vector3(-w, 0, -d / 2), new Vector3(w, h, d / 2)) };
    }

    [Theory, MemberData(nameof(Types))]
    public void GetsCheaperFurtherAway(string type)
    {
        for (int i = 0; i < Tries; i++)
        {
            var levels = Prop.Generate(Recipes.Any(type, i)).Levels;
            Assert.True(levels[1].Triangles <= levels[0].Triangles && levels[2].Triangles <= levels[1].Triangles, $"{type} {i}: {string.Join(" / ", levels.Select(l => l.Triangles))}");
            Assert.True(levels[2].Triangles <= 200, $"{type} {i} still has {levels[2].Triangles} triangles from afar");
            Assert.Single(levels[2].Parts, p => !p.Glows);
            Assert.True(levels[0].Until < levels[1].Until && levels[1].Until < levels[2].Until);
        }
    }

    [Theory, MemberData(nameof(Types))]
    public void HasSoundGeometry(string type)
    {
        for (int i = 0; i < 6; i++) Sound(Prop.Generate(Recipes.Any(type, i)), $"{type} {i}");
    }

    internal static void Sound(Prop prop, string name)
    {
        foreach (var part in prop.Levels.SelectMany(l => l.Parts))
        {
            Assert.All(part.Mesh.Vertices, v => Assert.True(MathF.Abs(v.Normal.Length() - 1) < 0.01f && float.IsFinite(v.Position.X + v.Position.Y + v.Position.Z + v.Uv.X + v.Uv.Y), $"{name} {part.Name}"));
            Assert.All(part.Mesh.Vertices, v => Assert.InRange(v.Uv.Y, -0.001f, 1.001f));
            Assert.All(part.Mesh.Indices, k => Assert.InRange(k, 0, part.Mesh.Vertices.Length - 1));
            for (int k = 0; k < part.Mesh.Indices.Length; k += 3)
            {
                var (a, b, c) = (part.Mesh.Vertices[part.Mesh.Indices[k]], part.Mesh.Vertices[part.Mesh.Indices[k + 1]], part.Mesh.Vertices[part.Mesh.Indices[k + 2]]);
                var n = Vector3.Cross(b.Position - a.Position, c.Position - a.Position);
                // Light has to come from the side the triangle faces.
                if (n.Length() > 1e-6f) Assert.True(Vector3.Dot(Vector3.Normalize(n), Vector3.Normalize(a.Normal + b.Normal + c.Normal)) > -0.1f, $"{name} {part.Name}: a triangle at {a.Position} looks the wrong way");
            }
        }
    }

    [Theory, MemberData(nameof(Types))]
    public void SeedsMakeADifference(string type)
    {
        var some = Enumerable.Range(1, 8).Select(s => Prop.Generate(PropRecipe.For(type) with { Seed = (ulong)s }).Levels[0].Parts[0].Mesh.Vertices).ToList();
        Assert.Contains(some, v => v.Length != some[0].Length || !v.AsSpan().SequenceEqual(some[0]));
    }

    [Theory, MemberData(nameof(Types))]
    public void ShowsOnlyBandsThatTheSharedTextureHas(string type)
    {
        for (int i = 0; i < Tries; i++)
        {
            var r = Recipes.Any(type, i);
            Assert.Empty(Prop.Generate(r).Bands.Except(Atlas.For(r.Era).Bands));
        }
    }

    [Fact]
    public void LidsAndDoorsHangOnTheirHinges()
    {
        var chest = Prop.Generate(PropRecipe.For("chest"));
        var lid = chest.Levels[0].Parts.Single(p => p.Name == "lid");
        Assert.InRange(lid.Pivot.Z, -0.30f, -0.22f);
        float shut = Height(0), open = Height(lid.Motion!.Max);
        Assert.True(open > shut + 0.3f, $"The lid reaches {shut} when shut and {open} when open.");
        float Height(float at) => lid.Mesh.Vertices.Max(v => Vector3.Transform(v.Position, lid.Place(at)).Y);

        var doors = Prop.Generate(PropRecipe.For("cupboard")).Levels[0].Parts.Where(p => p.Name.StartsWith("door")).ToList();
        Assert.Equal(2, doors.Count);
        foreach (var door in doors)
        {
            float before = door.Mesh.Vertices.Max(v => v.Position.Z + door.Pivot.Z), after = door.Mesh.Vertices.Max(v => Vector3.Transform(v.Position, door.Place(door.Motion!.Max)).Z);
            Assert.True(after > before + 0.2f, $"{door.Name} opens into the cupboard");
        }
    }

    [Fact]
    public void FiresAndCandlesSayWhereTheirLightIs()
    {
        foreach (string type in (string[])["fireplace", "stove", "low_stove", "furnace", "forge", "fire_pit", "candle", "lantern", "torch", "crystal_lamp", "desk_lamp"])
        {
            var light = Prop.Generate(PropRecipe.For(type)).Uses.First(u => u.Kind is "fire" or "light");
            Assert.True(light.Range > 0 && light.Color is { X: > 0 }, type);
        }
        var cold = Prop.Generate(PropRecipe.For("fireplace").With("fire", "cold")).Uses.Single(u => u.Kind == "fire");
        Assert.Equal(0, cold.Range);
    }

    [Theory]
    [InlineData("scythe", 1.6f, 0.13f, 0.86f, 1)] // lying
    [InlineData("scythe", 0.86f, 1.7f, 0.5f, 1)] // leaning, blade up
    [InlineData("axe", 0.21f, 0.82f, 0.3f, -1)] // leaning, head down
    public void AToolSaysHowAHandHoldsIt(string type, float w, float h, float d, int up)
    {
        var prop = Prop.Generate(PropRecipe.For(type) with { Size = new(w, h, d) });
        var grip = prop.Uses.Single(u => u.Kind == "grip");
        var other = prop.Uses.Single(u => u.Kind == "support");
        Assert.True((h > w ? grip.Up!.Value.Y : grip.Up!.Value.X) * up > 0.9f, $"The handle points to {grip.Up}");
        Assert.True(MathF.Abs(Vector3.Dot(grip.Up.Value, grip.Facing!.Value)) < 1e-3f);
        // The second hand is further up the same handle.
        Assert.True(Vector3.Dot(Vector3.Normalize(other.At - grip.At), grip.Up.Value) > 0.999f);
        Assert.True(prop.Bounds.Min.Y > -0.005f);
    }

    /// <summary>A track that ends where the next one begins, whatever the pieces are: at the edge of its place, at the height a cart stands on.</summary>
    [Theory]
    [InlineData("mine_rails", 2)]
    [InlineData("mine_rails_curve", 2)]
    [InlineData("mine_rails_switch", 3)]
    [InlineData("mine_rails_end", 1)]
    [InlineData("scifi_mine_rails", 2)]
    [InlineData("scifi_mine_rails_curve", 2)]
    [InlineData("scifi_mine_rails_switch", 3)]
    [InlineData("scifi_mine_rails_end", 1)]
    public void RailsSayWhereTheNextPieceGoesOn(string type, int ends)
    {
        foreach (string side in (string[])["right", "left"])
        {
            var recipe = PropRecipe.For(type);
            if (Catalog.Get(type).Settings.Any(s => s.Key == "side")) recipe = recipe.With("side", side);
            var prop = Prop.Generate(recipe);
            var tracks = prop.Uses.Where(u => u.Kind == "track").ToList();
            Assert.Equal(ends, tracks.Count);
            foreach (var t in tracks)
            {
                Assert.Equal(0.12f, t.At.Y, 3);
                Vector3 half = recipe.Size / 2, way = t.Facing!.Value;
                Assert.Equal(MathF.Abs(Vector3.Dot(way, half)), Vector3.Dot(way, t.At), 3);
                // Two rails arrive there, 0.6 m apart.
                Vector3 across = new(way.Z, 0, -way.X);
                foreach (int s in (int[])[-1, 1])
                    Assert.Contains(prop.Levels[0].Parts[0].Mesh.Vertices, v => Vector3.Distance(v.Position, t.At + across * s * 0.3f) < 0.05f);
            }
        }
    }

    [Fact]
    public void APlaceThatIsTooSmallShrinksTheWholeProp()
    {
        var prop = Prop.Generate(PropRecipe.For("table") with { Size = new(0.3f, 0.25f, 0.2f) });
        Assert.True(prop.Bounds.Max.X <= 0.16f && prop.Bounds.Max.Y <= 0.26f);
        Assert.Contains("shrunk", prop.Notes.Single());
    }
}
