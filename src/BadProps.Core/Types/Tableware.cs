using System.Numerics;

namespace BadProps.Core.Types;

internal static class Tableware
{
    // Radius and height from foot to rim, as parts of the whole.
    internal static readonly (float R, float Y)[]
        Pitcher = [(0.60f, 0), (0.96f, 0.22f), (1, 0.40f), (0.66f, 0.72f), (0.56f, 0.86f), (0.72f, 1)],
        Jar = [(0.62f, 0), (0.94f, 0.30f), (1, 0.55f), (0.82f, 0.82f), (0.62f, 0.90f), (0.74f, 1)],
        Amphora = [(0.30f, 0), (0.62f, 0.18f), (1, 0.52f), (0.82f, 0.72f), (0.36f, 0.84f), (0.34f, 0.93f), (0.50f, 1)],
        Tankard = [(0.92f, 0), (0.88f, 0.12f), (0.82f, 0.55f), (0.88f, 1)];

    private static readonly Dictionary<string, (float R, float Y)[]> Bottles = new()
    {
        ["onion"] = [(0.80f, 0), (1, 0.10f), (0.98f, 0.28f), (0.62f, 0.48f), (0.26f, 0.60f), (0.21f, 0.88f), (0.29f, 0.89f), (0.29f, 0.93f)],
        ["long"] = [(0.94f, 0), (1, 0.03f), (1, 0.55f), (0.84f, 0.66f), (0.36f, 0.76f), (0.31f, 0.90f), (0.42f, 0.905f), (0.42f, 0.94f)],
        ["flask"] = [(0.52f, 0), (0.90f, 0.12f), (1, 0.30f), (0.84f, 0.48f), (0.34f, 0.62f), (0.24f, 0.82f), (0.42f, 0.90f)],
        ["square"] = [(0.96f, 0), (1, 0.04f), (1, 0.60f), (0.82f, 0.70f), (0.34f, 0.78f), (0.32f, 0.88f), (0.44f, 0.885f), (0.44f, 0.93f)],
    };
    private static readonly Dictionary<string, Vector3> Glass = new() { ["green"] = new(0.22f, 0.36f, 0.20f), ["brown"] = new(0.38f, 0.21f, 0.10f), ["blue"] = new(0.20f, 0.33f, 0.46f), ["clear"] = new(0.66f, 0.74f, 0.70f) };

    public static readonly PropType Bottle = new("bottle", "Bottles", Category.Household)
    {
        About = "One or a small crowd. In a fantasy world they glow.",
        Eras = [Era.Medieval, Era.Fantasy], Mounts = [Mount.Surface, Mount.Floor],
        Size = new(0.10f, 0.27f, 0.10f), Min = new(0.04f, 0.08f, 0.04f), Max = new(0.8f, 0.6f, 0.5f), Budget = 620, Aliases = ["bottles", "potion"],
        Settings =
        [
            Setting.Number("count", "How many", 1, 1, 5, 1, "They share the width"), Setting.Choice("shape", "Shape", new("onion", "Onion"), new("long", "Long", 0.3f), new("flask", "Flask", 0.2f), new("square", "Square", 0.4f)),
            Setting.Choice("glass", "Glass", new("green", "Green"), new("brown", "Brown"), new("blue", "Blue", 0.5f), new("clear", "Clear", 0.6f)), Setting.Switch("cork", "Cork", true),
        ],
        Make = m =>
        {
            int count = (int)m.Number("count");
            var random = m.Random("bottles");
            string[] shapes = [.. Bottles.Keys], glasses = [.. Glass.Keys];
            float slot = m.W / count, r = MathF.Min(slot, m.D) / 2;
            for (int i = 0; i < count; i++)
            {
                // The first is as asked for, the others are its friends.
                string shape = i == 0 ? m.Choice("shape") : random.Pick(shapes), glass = i == 0 ? m.Choice("glass") : random.Pick(glasses);
                float size = i == 0 ? 1 : random.Between(0.72f, 1), z = random.Around(m.D / 2 - r), turn = random.Next();
                m.At(Geo.Place(-m.W / 2 + slot * (i + 0.5f), 0, count == 1 ? 0 : z, turn), () => Build(m, Bottles[shape], shape == "square", Glass[glass], r * 0.98f * MathF.Sqrt(size), m.H * size, m.On("cork"), m.Era == Era.Fantasy));
            }
            if (m.Era == Era.Fantasy) m.Shine("light", new(0, m.H * 0.3f, 0), new(0.25f, 0.75f, 0.9f), 1.2f);
        },
    };

    private static void Build(Maker m, (float R, float Y)[] shape, bool square, Vector3 glass, float r, float h, bool cork, bool glows)
    {
        // Glass is not see-through here: dark and shiny looks right, sorts right and costs one draw call less.
        var finish = new Finish(Bands.Glass, glass);
        Vector2[] line = [.. shape.Select(p => new Vector2(p.R * r * (square ? 0.72f : 1), p.Y * h))];
        int sides = square ? 8 : 9;
        Vector3 Square(Vector3 p)
        {
            // Round at the neck, square at the belly.
            float a = MathF.Atan2(p.X, p.Z), wide = new Vector2(p.X, p.Z).Length(), t = Geo.Smooth(r * 0.35f, r * 0.7f, wide), corner = 1 / MathF.Max(MathF.Abs(MathF.Sin(a)), MathF.Abs(MathF.Cos(a)));
            float s = Geo.Lerp(1, corner * 0.97f, t);
            return new(p.X * s, p.Y, p.Z * s);
        }
        if (glows)
        {
            // The belly is what glows; the neck stays glass.
            int cut = 4;
            m.Lathe(new(Bands.Arcane, Vector3.One), line[..cut], sides, crease: 60, warp: square ? Square : null);
            m.Lathe(new(Bands.Glass, new(0.55f, 0.80f, 0.85f)), line[(cut - 1)..], sides, crease: 60, top: !cork, warp: square ? Square : null);
        }
        else m.Lathe(finish, line, sides, crease: 60, top: !cork, warp: square ? Square : null);
        if (cork) m.Lathe(new(Bands.Clay, new(0.86f, 0.80f, 0.68f)), [(r * 0.17f, line[^1].Y - 0.002f), (r * 0.21f, h)], 6, top: true);
    }

    public static readonly PropType Jug = new("jug", "Jug", Category.Household)
    {
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.20f, 0.26f, 0.17f), Min = new(0.07f, 0.08f, 0.07f), Max = new(0.8f, 1.1f, 0.8f), Budget = 260, Aliases = ["pitcher", "jar", "amphora"],
        Settings =
        [
            Setting.Choice("shape", "Shape", new("pitcher", "Pitcher"), new("jar", "Jar", 0, 0.6f), new("amphora", "Two handles", 0.4f), new("tankard", "Tankard", 0.2f, 0.8f)),
            Setting.Choice("ware", "Made of", new("clay", "Bare clay", 0, 0.5f), new("cream", "Cream glaze", 0.3f), new("green", "Green glaze", 0.3f), new("blue", "Blue glaze", 0.5f), new("pewter", "Pewter", 0.7f)),
        ],
        Make = m =>
        {
            string shape = m.Choice("shape");
            var (line, handles, spout) = shape switch { "jar" => (Jar, 0, 0f), "amphora" => (Amphora, 2, 0f), "tankard" => (Tankard, 1, 0f), _ => (Pitcher, 1, 0.4f) };
            // The handle reaches out to the left, so the body moves to the right.
            float grip = handles == 0 ? 1 : 1.56f, r = handles == 2 ? MathF.Min(m.W / 2 / 1.56f, m.D / 2) : MathF.Min(m.W / (1 + MathF.Max(grip, 1)), m.D / 2);
            if (spout > 0) r = MathF.Min(m.W / (grip + 1.14f), m.D / 2);
            float shift = handles == 1 ? m.W / 2 - r * (spout > 0 ? 1.14f : 1) : 0;
            m.At(shift, 0, 0, () => m.Pot(Ware(m), default, r, m.H * (spout > 0 ? 0.985f : 0.96f), line, 11, handles, spout, handles == 2 ? 0 : MathF.PI / 2));
        },
    };

    private static Finish Ware(Maker m) => m.Choice("ware") switch
    {
        "cream" => new(Bands.Glaze, new(0.92f, 0.86f, 0.72f)), "green" => new(Bands.Glaze, new(0.36f, 0.52f, 0.36f)), "blue" => new(Bands.Glaze, new(0.33f, 0.46f, 0.64f)), "pewter" => Maker.Steel with { Tint = new(0.66f, 0.67f, 0.68f) },
        "wood" => new(Bands.Wood, m.Wood.Tint), _ => m.Clay,
    };

    public static readonly PropType Bowl = new("bowl", "Bowls", Category.Household)
    {
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.20f, 0.075f, 0.20f), Min = new(0.06f, 0.02f, 0.06f), Max = new(0.7f, 0.4f, 0.7f), Budget = 440, Aliases = ["plate", "dish"],
        Settings =
        [
            Setting.Choice("ware", "Made of", new("wood", "Wood", 0, 0.5f), new("clay", "Bare clay", 0, 0.45f), new("cream", "Cream glaze", 0.3f), new("green", "Green glaze", 0.3f), new("blue", "Blue glaze", 0.5f), new("pewter", "Pewter", 0.7f)),
            Setting.Choice("inside", "Inside", new("empty", "Empty"), new("stew", "Stew", 2), new("flour", "Flour", 2)), Setting.Number("stack", "Stacked", 1, 1, 5, 1),
        ],
        Make = m =>
        {
            int stack = (int)m.Number("stack");
            float r = MathF.Min(m.W, m.D) / 2, nest = 0.42f, one = m.H / (1 + nest * (stack - 1));
            var food = m.Choice("inside") switch { "stew" => new Finish(Bands.Clay, new(0.78f, 0.56f, 0.36f)), "flour" => new Finish(Bands.Plaster, Vector3.One), _ => null };
            for (int i = 0; i < stack; i++) m.Bowl(Ware(m), new(0, i * one * nest, 0), r, one, i == stack - 1 ? food : null, 14);
        },
    };

    internal static void Cup(Maker m, Finish f, Vector3 at, float r, float h)
        => m.At(at.X, at.Y, at.Z, () => { m.Lathe(f, [(r * 0.9f, 0), (r, h), (r * 0.82f, h), (r * 0.78f, h * 0.7f)], 7, true, crease: 40); m.Plate(m.Soot, r * 0.8f, h * 0.72f, 7); });
}
