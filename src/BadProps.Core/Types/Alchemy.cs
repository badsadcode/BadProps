using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What a healer or a witch works with. Glass is not see-through: what is inside is painted as a brighter lower half.</summary>
internal static class Alchemy
{
    // Radius and height as parts of the whole, and how many of the points the drink reaches.
    private static readonly Dictionary<string, ((float R, float Y)[] Line, int Full, int Sides)> Shapes = new()
    {
        ["round"] = ([(0.45f, 0), (0.86f, 0.10f), (1, 0.29f), (0.86f, 0.48f), (0.30f, 0.62f), (0.27f, 0.84f), (0.42f, 0.86f), (0.42f, 0.91f)], 4, 9),
        ["cone"] = ([(0.95f, 0), (1, 0.05f), (0.66f, 0.38f), (0.34f, 0.66f), (0.30f, 0.84f), (0.44f, 0.86f), (0.44f, 0.91f)], 3, 9),
        ["drop"] = ([(0.55f, 0), (0.95f, 0.10f), (1, 0.24f), (0.62f, 0.46f), (0.34f, 0.64f), (0.22f, 0.84f), (0.38f, 0.86f), (0.38f, 0.90f)], 4, 9),
        ["crystal"] = ([(0.60f, 0), (1, 0.18f), (0.94f, 0.44f), (0.36f, 0.64f), (0.30f, 0.84f), (0.44f, 0.86f), (0.44f, 0.91f)], 3, 6),
        ["vial"] = ([(0.40f, 0), (0.54f, 0.05f), (0.54f, 0.58f), (0.54f, 0.78f), (0.40f, 0.83f), (0.40f, 0.86f), (0.54f, 0.88f), (0.54f, 0.92f)], 3, 8),
    };

    private static readonly Dictionary<string, Vector3> Drinks = new()
    {
        ["red"] = new(0.92f, 0.13f, 0.12f), ["blue"] = new(0.16f, 0.36f, 0.95f), ["green"] = new(0.28f, 0.78f, 0.20f), ["purple"] = new(0.62f, 0.22f, 0.85f), ["golden"] = new(1, 0.70f, 0.16f),
    };

    private static readonly ChoiceSetting Drink = Setting.Choice("drink", "Potion", new("red", "Red"), new("blue", "Blue"), new("green", "Green"), new("purple", "Purple"), new("golden", "Golden"), new("glowing", "Glowing", 2), new("empty", "Empty", 2));

    /// <summary>One bottle with its foot at the origin.</summary>
    private static void Bottle(Maker m, string shape, string drink, float r, float h, bool cord)
    {
        var (line, full, sides) = Shapes[shape];
        Vector2[] glass = [.. line.Select(p => new Vector2(p.R * r, p.Y * h))];
        bool facets = shape == "crystal";
        var clear = new Finish(Bands.Glass, new(0.66f, 0.76f, 0.76f));
        if (drink == "empty") m.Lathe(clear, glass, sides, crease: 60, facets: facets);
        else
        {
            m.Lathe(drink == "glowing" ? new(Bands.Arcane, Vector3.One) : new Finish(Bands.Glass, Drinks[drink]), glass[..(full + 1)], sides, crease: 60, facets: facets);
            // From afar the lip is not worth its triangles.
            m.Lathe(clear, m.Level == 2 ? [glass[full], glass[^1]] : glass[full..], sides, crease: 60, facets: facets);
        }
        float neck = line.Where(p => p.Y is > 0.6f and < 0.87f).Min(p => p.R) * r;
        m.Lathe(new(Bands.Clay, new(0.80f, 0.68f, 0.54f)), [(neck * 0.92f, glass[^1].Y - 0.001f), (neck * 1.12f, h)], 6, top: true);
        if (cord && m.Close) m.Lathe(m.Rope, [(neck * 1.32f, h * 0.70f), (neck * 1.32f, h * 0.745f)], 6);
    }

    private static string Any(Maker m, Rng random) => random.Pick([.. Drinks.Keys]);

    public static readonly PropType Potion = new("potion", "Potion", Category.Magic)
    {
        About = "One bottle. Red for health and blue for magic is only a habit.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.11f, 0.17f, 0.11f), Min = new(0.03f, 0.06f, 0.03f), Max = new(0.5f, 0.8f, 0.5f), Budget = 170, Eras = Books.Eras, Aliases = ["flask", "elixir", "vial"],
        Settings = [Setting.Choice("shape", "Shape", [.. Shapes.Keys.Select(k => new Option(k, char.ToUpperInvariant(k[0]) + k[1..]))]), Drink, Setting.Switch("cord", "Cord around the neck", true)],
        Make = m =>
        {
            string drink = m.Choice("drink");
            m.Always(() => Bottle(m, m.Choice("shape"), drink, MathF.Min(m.W, m.D) / 2, m.H, m.On("cord")));
            if (drink == "glowing") m.Shine("light", new(0, m.H * 0.3f, 0), new(0.25f, 0.75f, 0.9f), 1.2f);
        },
    };

    public static readonly PropType Potions = new("potions", "Potions", Category.Magic)
    {
        About = "A small crowd of different ones.",
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.46f, 0.19f, 0.22f), Min = new(0.2f, 0.09f, 0.1f), Max = new(1.4f, 0.5f, 0.6f), Budget = 760, Eras = Books.Eras, Aliases = ["elixirs"],
        Settings = [Setting.Number("count", "How many", 5, 2, 6, 1)],
        Make = m =>
        {
            int count = (int)m.Number("count");
            var random = m.Random("potions");
            string[] shapes = [.. Shapes.Keys], drinks = [.. Drinks.Keys];
            int other = (int)(random.Next() * 5);
            float slot = m.W / count, r = MathF.Min(slot * 0.5f, m.D * 0.25f), start = random.Next() * 5;
            if (count < 5) r = MathF.Min(slot * 0.5f, m.D * 0.34f);
            for (int i = 0; i < count; i++)
            {
                // Alternately in front and behind.
                string shape = shapes[(i + (int)start) % shapes.Length], drink = drinks[(i * 2 + other) % drinks.Length];
                float z = (i % 2 == 0 ? 1 : -1) * (m.D / 2 - r) * random.Between(0.55f, 0.95f), size = i == 0 ? 1 : random.Between(0.62f, 1);
                m.At(Geo.Place(-m.W / 2 + slot * (i + 0.5f), 0, z, random.Next() * 6), () => m.Always(() => Bottle(m, shape, drink, r * MathF.Sqrt(size), m.H * size, i % 3 == 0)));
            }
        },
    };

    public static readonly PropType Vials = new("vial_rack", "Rack of vials", Category.Magic)
    {
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.32f, 0.17f, 0.09f), Min = new(0.14f, 0.08f, 0.045f), Max = new(0.9f, 0.5f, 0.3f), Budget = 800, Eras = Books.Eras, Aliases = ["vials", "test_tubes"], Settings = [Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, side = m.W * 0.045f, foot = m.H * 0.09f, shelf = m.H * 0.56f, thin = m.H * 0.055f, inner = x - side;
            Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s > 0 ? inner : -x, 0, -z), new(s > 0 ? x : -inner, shelf + thin * 2, z), thin * 0.4f, Edges.Top, Faces.Bottom, 1)));
            foreach (float y in (float[])[foot - thin, shelf]) m.Always(() => m.Block(m.Wood, new(-inner, y, -z * 0.86f), new(inner, y + thin, z * 0.86f), 0, Edges.None, Faces.Left | Faces.Right, 0));
            var random = m.Random("vials");
            int count = Math.Clamp((int)(inner * 2 / (m.H * 0.29f)), 3, 6);
            float slot = inner * 2 / count, r = MathF.Min(slot * 0.42f, z * 0.62f) / 0.54f;
            for (int i = 0; i < count; i++)
            {
                string drink = random.Next() < 0.15f ? "empty" : Any(m, random);
                float turn = random.Next() * 6, size = random.Between(0.92f, 1);
                m.At(Geo.Place(-inner + slot * (i + 0.5f), foot, 0, turn), () => m.Always(() => Bottle(m, "vial", drink, r, (m.H - foot) * size, false)));
            }
        },
    };

    public static readonly PropType Cauldron = new("cauldron", "Cauldron", Category.Magic)
    {
        About = "On three feet, with a fire below if wanted. In a fantasy world the brew glows.",
        Size = new(0.85f, 0.85f, 0.85f), Min = new(0.3f, 0.3f, 0.3f), Max = new(2.0f, 1.8f, 2.0f), Budget = 600, Eras = Books.Eras,
        Settings = [Setting.Choice("inside", "Inside", new("brew", "A witch's brew"), new("stew", "Stew"), new("water", "Water"), new("empty", "Nothing", 2)), Setting.Switch("ladle", "Ladle", true), Setting.Switch("fire", "Fire below", false), Common.Wood],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2 * 0.88f, rim = m.H * (m.On("ladle") ? 0.82f : 0.99f), foot = m.H * 0.17f, body = rim - foot * 0.75f, low = rim - body;
            string inside = m.Choice("inside");
            var iron = m.Iron.Shade(1.1f);
            m.Always(() => m.Lathe(iron, [(0, low), (r * 0.52f, low + body * 0.05f), (r * 0.90f, low + body * 0.26f), (r, low + body * 0.50f), (r * 0.90f, low + body * 0.78f), (r * 0.80f, low + body * 0.90f), (r * 0.93f, rim), (r * 0.80f, rim - body * 0.015f), (r * 0.74f, low + body * 0.86f), (r * 0.80f, low + body * 0.70f)], 13, crease: 50));
            for (int i = 0; i < 3; i++)
            {
                float a = MathF.Tau * (i + 0.5f) / 3;
                Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a));
                m.Always(() => m.Beam(iron, way * r * 0.66f + new Vector3(0, low + body * 0.20f, 0), way * r * 0.80f + new Vector3(0, r * 0.012f, 0), way, r * 0.15f, r * 0.13f, 0, Edges.None, Faces.Left, 0.65f));
            }
            // A ring on each side.
            Maker.Sides(s => m.Tube(iron, [.. Enumerable.Range(0, 7).Select(i => { float a = MathF.Tau * i / 6; return new Vector3(s * (r * 0.97f + r * 0.09f * (1 - MathF.Cos(a)) * 0.5f), low + body * (0.72f - 0.10f * (1 - MathF.Cos(a))), MathF.Sin(a) * r * 0.16f); })], r * 0.022f, 4));
            bool glows = inside == "brew" && m.Era == Era.Fantasy;
            float level = low + body * 0.80f;
            Finish brew = inside switch
            {
                "brew" => glows ? new(Bands.Arcane, Vector3.One) : new(Bands.Glass, new(0.32f, 0.66f, 0.18f)), "stew" => new(Bands.Clay, new(0.78f, 0.52f, 0.32f)), "water" => new(Bands.Glass, new(0.30f, 0.46f, 0.52f)), _ => m.Soot,
            };
            if (inside == "empty") level = low + body * 0.70f;
            m.Always(() => m.Plate(brew, r * 0.80f, level, 13));
            var random = m.Random("bubbles");
            if (inside is "brew" or "stew" && m.Close)
                for (int i = 0; i < 5; i++)
                {
                    float a = i * 2.4f + random.Next(), far = r * random.Between(0.16f, 0.56f), size = r * random.Between(0.06f, 0.13f);
                    m.At(MathF.Sin(a) * far, level, MathF.Cos(a) * far, () => m.Lathe(inside == "stew" ? new(Bands.Clay, i % 2 == 0 ? new(0.95f, 0.50f, 0.22f) : new(0.72f, 0.70f, 0.40f)) : brew, [(size, 0), (size * 0.72f, size * 0.62f), (0, size * 0.9f)], 6, crease: 80));
                }
            if (m.On("ladle")) m.Always(() => m.Beam(m.Wood, new(r * 0.12f, level - 0.01f, r * 0.10f), new(r * 0.80f, m.H - r * 0.03f, -r * 0.30f), Vector3.UnitZ, r * 0.07f, r * 0.055f, r * 0.012f, Edges.AlongX, Faces.Left));
            if (m.On("fire")) m.Fire(new(0, 0, 0), r * 1.5f, r * 1.2f, low + body * 0.12f, 2, 5);
            if (glows) m.Shine("light", new(0, rim + 0.08f, 0), new(0.25f, 0.75f, 0.9f), 2.5f);
            m.Use("work", new(0, rim, m.D / 2), -Vector3.UnitZ);
            m.Bump(new(-r, 0, -r), new(r, rim, r), true);
        },
    };

    public static readonly PropType Mortar = new("mortar", "Mortar and pestle", Category.Magic)
    {
        Mounts = [Mount.Surface, Mount.Floor], Size = new(0.17f, 0.19f, 0.17f), Min = new(0.07f, 0.08f, 0.07f), Max = new(0.6f, 0.7f, 0.6f), Budget = 205, Eras = Books.Eras, Aliases = ["pestle"],
        Settings = [Setting.Choice("ware", "Made of", new("stone", "Stone", 0, 0.7f), new("wood", "Wood", 0, 0.5f), new("brass", "Brass", 0.6f)), Setting.Switch("herbs", "Herbs in it", true)],
        Make = m =>
        {
            string ware = m.Choice("ware");
            var f = ware switch { "brass" => Maker.Brass, "wood" => m.Wood, _ => m.Stone.Shade(0.85f) };
            float r = MathF.Min(m.W, m.D) / 2, h = m.H * 0.64f, floor = h * 0.80f;
            m.Always(() => m.Lathe(f, [(r * 0.62f, 0), (r * 0.66f, h * 0.10f), (r * 0.54f, h * 0.20f), (r * 0.84f, h * 0.55f), (r * 0.98f, h), (r * 0.80f, h * 0.98f), (r * 0.72f, floor)], 11, crease: 45));
            m.Plate(m.On("herbs") ? new(Bands.Hay, new(0.44f, 0.66f, 0.30f)) : f.Shade(0.6f), r * 0.74f, floor, 9);
            // The pestle leans on the rim.
            const float lean = 0.42f;
            float thick = r * 0.17f, length = (m.H - floor - thick * MathF.Sin(lean)) / MathF.Cos(lean);
            m.At(Matrix4x4.CreateRotationZ(-lean) * Geo.Place(-r * 0.22f, floor, 0, m.Random("pestle").Next() * 0.8f), () => m.Always(() => m.Lathe(ware == "stone" ? m.Wood : f, [(thick * 1.1f, 0), (thick * 1.05f, length * 0.2f), (thick * 0.66f, length * 0.45f), (thick * 0.72f, length * 0.88f), (thick, length * 0.95f), (thick * 0.7f, length)], 7, true, 80, top: true)));
        },
    };
}
