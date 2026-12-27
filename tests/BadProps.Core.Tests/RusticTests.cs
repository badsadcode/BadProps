using System.Numerics;
using BadProps.Core;

namespace BadProps.Core.Tests;

/// <summary>A rustic or stylized prop has to be able to take the place of the neat one.</summary>
public class RusticTests(Xunit.Abstractions.ITestOutputHelper output)
{
    public static TheoryData<string, Look> Both { get { var all = new TheoryData<string, Look>(); foreach (var t in Catalog.All) { all.Add(t.Id, Look.Rustic); all.Add(t.Id, Look.Stylized); } return all; } }

    private static PropRecipe Old(PropRecipe r) => r with { Look = Look.Rustic };

    [Theory, MemberData(nameof(Both))]
    public void TakesThePlaceOfTheNeatOne(string type, Look look)
    {
        // Stylized props lean and are cut into more pieces to be bent.
        var (turned, inside, more) = look == Look.Rustic ? (1e-4f, 0.045f, 1.3f) : (0.11f, 0.18f, 2f);
        int budget = Catalog.Get(type).Budget, worst = 0;
        for (int i = 0; i < 12; i++)
        {
            // The same wear, because some types are built in another way when they are old.
            var recipe = Recipes.Any(type, i);
            Prop neat = Prop.Generate(recipe), old = Prop.Generate(recipe with { Look = look });
            for (int level = 0; level < Prop.LevelCount; level++)
            {
                Assert.Equal(neat.Levels[level].Parts.Select(p => (p.Name, p.Motion?.Max)), old.Levels[level].Parts.Select(p => (p.Name, p.Motion?.Max)));
                foreach (var (a, b) in neat.Levels[level].Parts.Zip(old.Levels[level].Parts)) Assert.True(Vector3.Distance(a.Pivot, b.Pivot) < turned, $"{type} {i} {a.Name}: the pivot moved");
                if (level > 0) Assert.True(old.Levels[level].Triangles <= neat.Levels[level].Triangles * 1.05f + 4, $"{type} {i}: level {level} grew from {neat.Levels[level].Triangles} to {old.Levels[level].Triangles}");
            }
            worst = Math.Max(worst, old.Levels[0].Triangles);
            Vector3 low = neat.Bounds.Min - old.Bounds.Min, high = old.Bounds.Max - neat.Bounds.Max, most = Vector3.Max(Vector3.Abs(low), Vector3.Abs(high));
            Assert.True(MathF.Max(low.X, MathF.Max(low.Y, low.Z)) < 0.006f && MathF.Max(high.X, MathF.Max(high.Y, high.Z)) < 0.006f, $"{type} {i} sticks out by {low} and {high}: {recipe.ToJson()}");
            Assert.True(MathF.Max(most.X, MathF.Max(most.Y, most.Z)) < inside, $"{type} {i} is smaller by {most}: {recipe.ToJson()}");
        }
        output.WriteLine($"{type}: {worst} of {budget} {look}");
        Assert.True(worst <= budget * more + 20, $"{type} has {worst} triangles, a neat one may have {budget}");
    }

    [Theory, MemberData(nameof(Both))]
    public void HasSoundGeometry(string type, Look look)
    {
        for (int i = 0; i < 4; i++) PropTests.Sound(Prop.Generate(Recipes.Any(type, i) with { Look = look }), $"{type} {i}");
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
    public void StylizedIsBentButHasTheTexturesOfTheRusticOne()
    {
        Assert.Same(Atlas.For(Era.Medieval, Look.Rustic), Atlas.For(Era.Medieval, Look.Stylized));
        var recipe = PropRecipe.For("table").With("wood", "raw") with { Look = Look.Stylized };
        var table = Prop.Generate(recipe);
        // Somewhere in the middle its top hangs lower than at the ends.
        float Top(float from, float to) => table.Levels[0].Parts[0].Mesh.Vertices.Where(v => v.Position.X >= from && v.Position.X <= to).Max(v => v.Position.Y);
        Assert.True(Top(-0.4f, 0.4f) < MathF.Max(Top(-1, -0.6f), Top(0.6f, 1)) - 0.008f);
        // What has to fit the next piece stays straight.
        var rails = PropRecipe.For("mine_rails");
        Assert.Equal(Prop.Generate(rails with { Look = Look.Rustic }).Levels[0].Parts[0].Mesh.Vertices, Prop.Generate(rails with { Look = Look.Stylized }).Levels[0].Parts[0].Mesh.Vertices);
        Assert.Equal(Look.Stylized, Slot.Fill("""{"type":"chest","tags":["stylized"]}""").Look);
        Assert.Equal(Look.Stylized, PropRecipe.FromJson(recipe.ToJson()).Look);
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
