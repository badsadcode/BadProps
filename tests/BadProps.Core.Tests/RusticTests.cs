using System.Numerics;
using BadProps.Core;

namespace BadProps.Core.Tests;

/// <summary>A rustic prop has to be able to take the place of the neat one.</summary>
public class RusticTests(Xunit.Abstractions.ITestOutputHelper output)
{
    public static TheoryData<string> Types => Recipes.Types;

    private static PropRecipe Old(PropRecipe r) => r with { Look = Look.Rustic };

    [Theory, MemberData(nameof(Types))]
    public void TakesThePlaceOfTheNeatOne(string type)
    {
        int budget = Catalog.Get(type).Budget, worst = 0;
        for (int i = 0; i < 12; i++)
        {
            // The same wear, because some types are built in another way when they are old.
            var recipe = Recipes.Any(type, i);
            Prop neat = Prop.Generate(recipe), old = Prop.Generate(Old(recipe));
            for (int level = 0; level < Prop.LevelCount; level++)
            {
                Assert.Equal(neat.Levels[level].Parts.Select(p => (p.Name, p.Motion?.Max)), old.Levels[level].Parts.Select(p => (p.Name, p.Motion?.Max)));
                foreach (var (a, b) in neat.Levels[level].Parts.Zip(old.Levels[level].Parts)) Assert.True(Vector3.Distance(a.Pivot, b.Pivot) < 1e-4f, $"{type} {i} {a.Name}: the pivot moved");
                if (level > 0) Assert.True(old.Levels[level].Triangles <= neat.Levels[level].Triangles * 1.05f + 4, $"{type} {i}: level {level} grew from {neat.Levels[level].Triangles} to {old.Levels[level].Triangles}");
            }
            worst = Math.Max(worst, old.Levels[0].Triangles);
            Vector3 low = neat.Bounds.Min - old.Bounds.Min, high = old.Bounds.Max - neat.Bounds.Max, most = Vector3.Max(Vector3.Abs(low), Vector3.Abs(high));
            Assert.True(MathF.Max(low.X, MathF.Max(low.Y, low.Z)) < 0.006f && MathF.Max(high.X, MathF.Max(high.Y, high.Z)) < 0.006f, $"{type} {i} sticks out by {low} and {high}: {recipe.ToJson()}");
            Assert.True(MathF.Max(most.X, MathF.Max(most.Y, most.Z)) < 0.045f, $"{type} {i} is smaller by {most}: {recipe.ToJson()}");
        }
        output.WriteLine($"{type}: {worst} of {budget}");
        Assert.True(worst <= budget * 1.3f, $"{type} has {worst} triangles, a neat one may have {budget}");
    }

    [Theory, MemberData(nameof(Types))]
    public void HasSoundGeometry(string type)
    {
        for (int i = 0; i < 4; i++) PropTests.Sound(Prop.Generate(Old(Recipes.Any(type, i))), $"{type} {i}");
    }

    [Fact]
    public void BareWoodIsInTheSamePlaceOfItsTexture()
    {
        Atlas neat = Atlas.For(Era.Medieval), old = Atlas.For(Era.Medieval, Look.Rustic);
        Assert.Equal(neat.Height, old.Height);
        foreach (var band in neat.Bands) Assert.Equal(neat.Map(band.Index, new(0.3f, 0.7f)), old.Map(band.Index, new(0.3f, 0.7f)));
        Assert.NotEqual(neat.Color.Pixels, old.Color.Pixels);
        // Red says how grey the wood is. The neat one has never seen rain.
        for (int i = 0; i < neat.Surface.Pixels.Length; i += 4) Assert.Equal(255, neat.Surface.Pixels[i]);
        Assert.Contains(Enumerable.Range(0, Atlas.Width * old.Height / 4), i => old.Surface.Pixels[i * 4] < 80);
        for (int i = Atlas.Width * old.Height / 4; i < Atlas.Width * old.Height; i++) Assert.Equal(255, old.Surface.Pixels[i * 4]);
    }

    [Fact]
    public void TheRecipeRemembersIt()
    {
        var recipe = Old(PropRecipe.For("chest"));
        Assert.Equal(Look.Rustic, PropRecipe.FromJson(recipe.ToJson()).Look);
        Assert.DoesNotContain("look", PropRecipe.For("chest").ToJson());
        Assert.Equal(Look.Rustic, Slot.Fill("""{"type":"chest","tags":["rustic"]}""").Look);
        Assert.Throws<ArgumentException>(() => Exporter.Save(new PropSet("both", [recipe, PropRecipe.For("stool")]), Path.Combine(Path.GetTempPath(), "badprops_both")));
    }
}
