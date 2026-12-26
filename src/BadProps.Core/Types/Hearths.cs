using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Everything a fire burns in.</summary>
internal static class Hearths
{
    internal static readonly Setting Burning = Setting.Choice("fire", "Fire", new("burning", "Burning"), new("embers", "Embers", 2), new("cold", "Cold ash", 2));
    internal static int Heat(Maker m) => m.Choice("fire") switch { "burning" => 2, "embers" => 1, _ => 0 };
    internal static readonly Finish Sooty = new(Bands.Soot, new(1.7f, 1.6f, 1.5f));

    /// <summary>The way out for the smoke: as the slot says, or straight up in the middle of the back.</summary>
    internal static (Vector3 At, Vector2 Size) Flue(Maker m, float width, float depth)
        => m.Chimney is { } c ? (c.At, c.Size) : (new(0, m.H, -m.D / 2 + depth / 2), new(width, depth));

    /// <summary>The open end of a chimney. A building that asked for one carries it on, so then there is none.</summary>
    internal static void FlueTop(Maker m, Finish f, Vector3 at, Vector2 size)
    {
        if (m.Chimney is not null) return;
        var hole = size - new Vector2(m.Close ? 0.12f : 0);
        if (m.Close) m.Hood(f, at, size, at, hole, back: true);
        // The smoke hole, a little lower than the rim.
        float y = at.Y - (m.Close ? 0.03f : 0), x = size.X / 2, z = size.Y / 2;
        m.Face(Sooty, new(at.X - x, y, at.Z + z), new(at.X + x, y, at.Z + z), new(at.X + x, y, at.Z - z), new(at.X - x, y, at.Z - z));
    }

    public static readonly PropType Fireplace = new("fireplace", "Fireplace", Category.Fire)
    {
        About = "An open hearth of field stones with its back to the wall, and a kettle over the fire.",
        Size = new(1.8f, 2.4f, 0.95f), Min = new(1.0f, 1.2f, 0.6f), Max = new(3.2f, 4.5f, 1.6f), Budget = 1150, Aliases = ["hearth", "wall_fireplace"],
        Settings =
        [
            Setting.Choice("mouth", "Mouth", new("beam", "Under a beam", 0, 0.6f), new("arch", "Stone arch", 0.35f)), Setting.Choice("hood", "Hood", new("plaster", "Plastered", 0, 0.7f), new("stone", "Field stones", 0.2f), new("brick", "Bricks", 0.6f)),
            Burning, Setting.Switch("kettle", "Kettle", true), Common.Wood, Common.Metal,
        ],
        Make = m =>
        {
            float x = m.W / 2, back = -m.D / 2, step = Math.Clamp(m.D * 0.24f, 0.14f, 0.3f), front = m.D / 2 - step, floor = MathF.Min(0.24f, m.H * 0.1f);
            float side = x - 0.05f, half = side * 0.62f, lintel = MathF.Min(m.H * 0.52f, 1.35f), mantel = MathF.Min(0.16f, m.H * 0.07f);
            bool arch = m.Choice("mouth") == "arch";
            var rubble = new Finish(Bands.Rubble, m.Stone.Tint);
            int heat = Heat(m);

            // The hearthstone: slabs side by side, worn round in front.
            int slabs = m.Close ? 4 : 1;
            for (int i = 0; i < slabs; i++)
            {
                float a = Geo.Lerp(-x, x, i / (float)slabs), b = Geo.Lerp(-x, x, (i + 1f) / slabs);
                m.Block(m.Stone.Shade(0.88f + 0.16f * Rng.At(new(a, 0, 1))), new(a, floor - 0.09f, back), new(b, floor, m.D / 2 - (i % 2) * 0.012f * m.Wear), 0.014f, Edges.Top, Faces.Back | Faces.Bottom, 0);
            }
            m.Masonry(rubble, new(-x + 0.03f, 0, back), new(x - 0.03f, floor - 0.08f, m.D / 2 - 0.035f), Faces.Bottom | Faces.Back | Faces.Top);

            // The walls around the fire.
            float spring = arch ? lintel - half * 0.72f : lintel - 0.001f, rise = arch ? half * 0.72f - 0.16f : 0.001f, top = arch ? lintel + 0.06f : lintel;
            m.Mouth(rubble, Sooty, -side, side, floor, top, front, half, floor + 0.003f, spring, rise, front - back - 0.12f, arch ? 8 : 1);
            foreach (int s in (int[])[-1, 1]) m.Face(rubble, s > 0 ? [new(side, floor, front), new(side, floor, back), new(side, top, back), new(side, top, front)] : [new(-side, floor, back), new(-side, floor, front), new(-side, top, front), new(-side, top, back)]);

            // Big stones at the corners, long and short by turns.
            if (m.Level < 2)
            {
                float high = spring - floor;
                int stones = Math.Max(3, (int)MathF.Round(high / 0.24f));
                Maker.Sides(s =>
                {
                    for (int i = 0; i < stones; i++)
                    {
                        float y0 = floor + high * i / stones, y1 = floor + high * (i + 1) / stones - 0.006f, wide = (side - half) * (i % 2 == 0 ? 0.92f : 0.62f), inner = s * (half - 0.022f), outer = s * (half - 0.022f + wide);
                        m.Hewn(m.Stone, new(MathF.Min(inner, outer), y0, front - 0.10f), new(MathF.Max(inner, outer), y1, front + 0.022f), 0.016f, Faces.Back, 0.007f);
                    }
                });
            }
            if (arch) m.Arch(m.Stone, spring, half - 0.006f, rise - 0.006f, 0.17f, front - 0.08f, front + 0.026f, 9);
            else
            {
                m.Block(m.Wood, new(-side - 0.035f, lintel - 0.004f, front - 0.16f), new(side + 0.035f, lintel + 0.19f, front + 0.05f), 0.022f, Edges.AlongX | Edges.AlongY, Faces.None, 0);
                top = lintel + 0.185f;
                m.Masonry(rubble, new(-side, lintel, back), new(side, top, front - 0.1f), Faces.Bottom | Faces.Back | Faces.Top);
            }

            // A shelf over it, and the hood that leads the smoke away.
            float shelf = top + mantel * 0.42f;
            m.Block(arch ? m.Stone : m.Wood, new(-x, top, back), new(x, shelf, MathF.Min(front + 0.10f, m.D / 2)), 0.014f, Edges.Top | Edges.Bottom, Faces.Back, 0);
            m.Holds(new(0, shelf, front + 0.02f), x * 2, 0.16f, 0.4f);
            var hood = m.Choice("hood") switch { "stone" => rubble, "brick" => new Finish(Bands.Brick, Vector3.One), _ => new Finish(Bands.Plaster, new(0.97f, 0.94f, 0.88f)) };
            var (flue, pipe) = Flue(m, MathF.Min(0.72f, m.W * 0.42f), MathF.Min(0.5f, m.D * 0.52f));
            float neck = shelf + (flue.Y - shelf) * 0.62f, hoodDeep = front - back - 0.06f;
            m.Hood(hood, new(0, shelf, back + hoodDeep / 2), new(side * 2 - 0.14f, hoodDeep), new(flue.X, neck, flue.Z), pipe * 1.02f);
            m.Hood(hood, new(flue.X, neck, flue.Z), pipe * 1.02f, flue, pipe, back: true);
            FlueTop(m, hood, flue, pipe);
            if (m.Close)
            {
                // A row of stones where the hood becomes the chimney.
                m.Block(hood.Band == Bands.Brick ? hood : m.Stone, new(flue.X - pipe.X * 0.55f, neck - 0.03f, flue.Z - pipe.Y * 0.5f), new(flue.X + pipe.X * 0.55f, neck + 0.03f, flue.Z + pipe.Y * 0.56f), 0.012f, Edges.Top | Edges.Bottom, Faces.Back, 0);
            }

            float middle = (front + back) / 2 + 0.03f;
            m.Fire(new(0, floor, middle), half * 1.15f, (front - back) * 0.52f, MathF.Min(0.42f, (lintel - floor) * 0.45f), heat, 6, Vector3.UnitZ);
            if (m.Close) Maker.Sides(s =>
            {
                // Fire dogs hold the logs.
                float dx = s * half * 0.5f;
                m.Tube(m.Iron, [new(dx, floor + 0.05f, middle - 0.14f), new(dx, floor + 0.06f, front - 0.10f), new(dx, floor, front - 0.08f)], 0.012f, 4);
                m.Beam(m.Iron, new(dx, floor, front - 0.10f), new(dx, floor + 0.24f, front - 0.10f), Vector3.UnitZ, 0.022f, 0.022f, 0, Edges.None, Faces.Left);
            });
            if (m.On("kettle") && lintel - floor > 0.75f)
            {
                float r = MathF.Min(0.15f, half * 0.34f), y = floor + (lintel - floor) * 0.47f, z = middle + 0.02f, bar = lintel - (arch ? 0.24f : 0.08f);
                m.Kettle(new(0, y, z), r);
                m.Beam(m.Iron, new(-half - 0.02f, bar, z), new(half + 0.02f, bar, z), Vector3.UnitY, 0.024f, 0.024f, 0, Edges.None, Faces.Left | Faces.Right);
                m.Chain(m.Iron, new(0, bar, z), new(0, y + r * 2.1f, z), 0.03f);
            }
            m.Bump(new(-x, 0, back), new(x, floor, m.D / 2));
            Maker.Sides(s => m.Bump(new(s > 0 ? half : -side, floor, back), new(s > 0 ? side : -half, top, front)));
            m.Bump(new(-half, floor, back), new(half, top, back + 0.12f));
            m.Bump(new(-x, top, back), new(x, m.H, front + 0.06f));
        },
    };

    public static readonly PropType Stove = new("stove", "Stove", Category.Fire)
    {
        About = "A clay oven, a whitewashed farmhouse stove with room for firewood, or a tiled one for people with money.",
        Size = new(1.25f, 2.2f, 1.1f), Min = new(0.8f, 1.2f, 0.7f), Max = new(2.4f, 4.5f, 2.2f), Budget = 1150, Aliases = ["oven"],
        Settings =
        [
            Setting.Choice("style", "Style", new("clay", "Clay dome", 0, 0.3f), new("whitewashed", "Whitewashed", 0.2f, 0.75f), new("tiled", "Tiled", 0.7f)), Burning,
            Setting.Choice("tiles", "Tiles and trim", new("green", "Green"), new("cream", "Cream", 0.5f), new("blue", "Blue", 0.4f), new("ochre", "Ochre", 0.2f)), Setting.Switch("firewood", "Firewood below", true), Setting.Switch("pots", "Pots on top", true), Common.Wood,
        ],
        Make = m =>
        {
            switch (m.Choice("style")) { case "clay": ClayOven(m); break; case "tiled": TiledStove(m); break; default: Farmhouse(m); break; }
            m.Use("open", new(0, 0.6f, m.D / 2), Vector3.UnitZ);
        },
    };

    private static Vector3 Trim(Maker m) => m.Choice("tiles") switch { "green" => new(0.24f, 0.44f, 0.30f), "blue" => new(0.24f, 0.38f, 0.58f), "ochre" => new(0.78f, 0.52f, 0.22f), _ => new(0.94f, 0.88f, 0.74f) };

    private static void Farmhouse(Maker m)
    {
        float x = m.W / 2, back = -m.D / 2, ledge = Math.Clamp(m.D * 0.14f, 0.1f, 0.2f), front = m.D / 2 - ledge, high = MathF.Min(1.38f, m.H * 0.64f), plinth = 0.10f;
        float niche = high * 0.335f, sill = high * 0.44f, half = MathF.Min(0.25f, x * 0.42f), rise = half * 0.62f, spring = sill + (high - sill) * 0.36f;
        var lime = new Finish(Bands.Plaster, new(0.985f, 0.97f, 0.93f));
        var brick = new Finish(Bands.Brick, new(0.95f, 0.92f, 0.90f));
        var trim = new Finish(Bands.Plaster, Trim(m));
        const float round = 0.045f;

        m.Block(m.Stone, new(-x, 0, back), new(x, plinth, front + 0.03f), 0.018f, Edges.Top, Faces.Bottom | Faces.Back, 0);
        // The front in two parts: the wood store below, the oven above. The body is a hand narrower than the plinth.
        float body = x - 0.035f;
        m.Mouth(lime, new(Bands.Soot, new(2.6f, 2.4f, 2.2f)), -body, body, plinth, sill - 0.05f, front, half * 1.15f, plinth + 0.004f, plinth + (niche - plinth) * 0.45f, (niche - plinth) * 0.5f, (front - back) * 0.6f, 6);
        m.Mouth(lime, Sooty, -body, body, sill - 0.05f, high - round, front, half, sill, spring, rise, (front - back) * 0.72f, 8);
        foreach (int s in (int[])[-1, 1]) m.Face(lime, s > 0 ? [new(body, plinth, front), new(body, plinth, back), new(body, high - round, back), new(body, high - round, front)] : [new(-body, plinth, back), new(-body, plinth, front), new(-body, high - round, front), new(-body, high - round, back)]);
        // Shoulders rubbed round by many coats of lime.
        m.Block(lime, new(-body, high - round, back), new(body, high, front), round * 0.98f, Edges.Top, Faces.Bottom | Faces.Back, 0);

        // Bricks around the mouth and a stone shelf in front of it.
        m.Arch(new(Bands.Brick, new(1.0f, 0.95f, 0.92f)), spring, half - 0.006f, rise - 0.006f, 0.095f, front - 0.05f, front + 0.022f, 11, 0.007f);
        if (m.Level < 2)
        {
            Maker.Sides(s =>
            {
                int rows = m.Close ? 3 : 1;
                for (int i = 0; i < rows; i++)
                {
                    float y0 = Geo.Lerp(sill, spring, i / (float)rows), y1 = Geo.Lerp(sill, spring, (i + 1f) / rows) - 0.004f, a = s * (half - 0.006f), b = s * (half + 0.089f + (i % 2) * 0.016f);
                    m.Hewn(brick, new(MathF.Min(a, b), y0, front - 0.05f), new(MathF.Max(a, b), y1, front + 0.022f), 0.007f, Faces.Back, 0.002f);
                }
            });
        }
        m.Block(m.Stone, new(-half - 0.16f, sill - 0.065f, front - 0.05f), new(half + 0.16f, sill, m.D / 2), 0.016f, Edges.Top | Edges.Bottom | Edges.Front, Faces.Back, 0);
        if (m.Close) Maker.Sides(s => m.Block(m.Stone.Shade(0.9f), new(s * (half + 0.02f) - 0.04f, sill - 0.17f, front - 0.01f), new(s * (half + 0.02f) + 0.04f, sill - 0.064f, m.D / 2 - 0.045f), 0.012f, Edges.Front, Faces.Back | Faces.Top, 1, p => p.Y < sill - 0.16f && p.Z > front ? new(p.X, p.Y, Geo.Lerp(front, p.Z, 0.3f)) : p));

        // A painted band under the top, and a wooden rail to dry things on.
        m.Block(trim, new(-body - 0.008f, high - 0.17f, back), new(body + 0.008f, high - 0.105f, front + 0.008f), 0.006f, Edges.Top | Edges.Bottom, Faces.Back, 0);
        if (m.Close)
        {
            foreach (int s in (int[])[-1, 1]) m.Beam(m.Wood, new(s * body * 0.86f, high - 0.225f, front - 0.01f), new(s * body * 0.86f, high - 0.225f, front + 0.075f), Vector3.UnitY, 0.03f, 0.045f, 0.006f, Edges.AlongX, Faces.Left);
            m.Beam(m.Wood, new(-body * 0.95f, high - 0.225f, front + 0.062f), new(body * 0.95f, high - 0.225f, front + 0.062f), Vector3.UnitY, 0.026f, 0.026f, 0.006f);
            // A cloth hung over it.
            float cx = body - 0.13f;
            m.Sheet(new(Bands.Cloth, new(0.90f, 0.84f, 0.72f)), 3, 1, new(0.2f, 0.24f), (u, v) => new(cx + (u - 0.5f) * 0.2f, high - (v > 0.5f ? 0.208f : 0.43f), front + 0.078f + 0.007f * MathF.Sin(u * 9) * (1 - v)));
        }

        var (flue, pipe) = Flue(m, MathF.Min(0.62f, m.W * 0.5f), MathF.Min(0.55f, m.D * 0.5f));
        if (flue.Y > high + 0.1f)
        {
            float collar = MathF.Min(0.12f, (flue.Y - high) * 0.3f);
            m.Hood(lime, new(flue.X, high - 0.005f, flue.Z + 0.03f), pipe + new Vector2(0.16f, 0.06f), new(flue.X, high + collar, flue.Z), pipe, back: true);
            m.Hood(lime, new(flue.X, high + collar, flue.Z), pipe, flue, pipe, back: true);
            FlueTop(m, lime, flue, pipe);
            if (m.Close && flue.Y - high > 0.5f) m.Block(trim, new(flue.X - pipe.X / 2 - 0.007f, flue.Y - 0.16f, flue.Z - pipe.Y / 2), new(flue.X + pipe.X / 2 + 0.007f, flue.Y - 0.11f, flue.Z + pipe.Y / 2 + 0.007f), 0.005f, Edges.Top | Edges.Bottom, Faces.Back, 0);
        }

        m.Fire(new(0, sill, front - 0.27f), half * 1.55f, 0.34f, (spring + rise - sill) * 0.86f, Heat(m), 5, Vector3.UnitZ);
        if (m.On("firewood")) Firewood(m, half * 1.02f, plinth, front - 0.02f, (niche - plinth) * 0.95f);
        if (m.On("pots") && m.Close)
        {
            var glaze = new Finish(Bands.Glaze, Trim(m) * 1.2f);
            float room = body + flue.X - pipe.X / 2 - 0.1f; // to the left of the chimney
            m.Pot(m.Clay, new(-body + 0.16f, high, front - 0.17f), 0.095f, 0.2f, Tableware.Jar, 8);
            if (room > 0.35f) m.Pot(glaze, new(-body + 0.17f, high, front - 0.42f), 0.08f, 0.22f, Tableware.Pitcher, 8, 1, 0.3f, 0.8f);
            m.Bowl(m.Clay, new(half + 0.07f, sill, m.D / 2 - 0.075f), 0.06f, 0.04f, null, 8);
        }
        m.Holds(new(0, high, 0), m.W * 0.9f, m.D * 0.7f, 0.5f);
        m.Bump(new(-x, 0, back), new(x, high, front));
        m.Bump(new(flue.X - pipe.X / 2, high, flue.Z - pipe.Y / 2), new(flue.X + pipe.X / 2, flue.Y, flue.Z + pipe.Y / 2));
    }

    /// <summary>Logs with their cut ends to the front, stacked in a hole <paramref name="half"/> wide to each side.</summary>
    private static void Firewood(Maker m, float half, float floor, float front, float high)
    {
        if (m.Level == 2) return;
        var random = m.Random("firewood");
        float r = MathF.Min(0.055f, high * 0.2f);
        for (int row = 0; row < 2; row++)
        {
            int count = Math.Max(1, (int)((half * 2 - row * r * 2) / (r * 2.06f)));
            for (int i = 0; i < count; i++)
            {
                float px = (i - (count - 1) / 2f) * r * 2.06f, size = r * random.Between(0.84f, 1), out_ = random.Next() * 0.05f;
                m.Log(new(px, floor + size + row * r * 1.72f, front - 0.30f), new(px + random.Around(0.008f), floor + size + row * r * 1.72f, front - 0.03f - out_), size, 6);
            }
        }
    }

    private static void ClayOven(Maker m)
    {
        float back = -m.D / 2, plinth = MathF.Min(0.72f, m.H * 0.36f), x = m.W / 2, porch = m.D * 0.13f, r = MathF.Min(x, (m.D - porch) / 2) * 0.96f, z = back + r + 0.02f, front = m.D / 2 - 0.03f, half = r * 0.37f;
        var rubble = new Finish(Bands.Rubble, m.Stone.Tint);
        var clay = new Finish(Bands.Plaster, new(0.83f, 0.66f, 0.50f));
        float niche = half * 1.35f;
        m.Mouth(rubble, Sooty, -x + 0.04f, x - 0.04f, 0, plinth, front, niche, 0.02f, plinth * 0.42f, plinth * 0.30f, m.D * 0.5f, 6);
        m.Masonry(rubble, new(-x + 0.04f, 0, back), new(x - 0.04f, plinth, front), Faces.Bottom | Faces.Back | Faces.Top | Faces.Front);
        m.Arch(m.Stone, plinth * 0.42f, niche - 0.006f, plinth * 0.30f - 0.006f, 0.10f, front - 0.06f, front + 0.018f, 7);
        m.Block(m.Stone, new(-x, plinth, back), new(x, plinth + 0.07f, m.D / 2), 0.018f, Edges.Top | Edges.Bottom, Faces.Back, 0);

        // The dome, patted into shape by hand, with a smoke hole or a clay pipe on top.
        float y = plinth + 0.07f, high = MathF.Min(r * 1.12f, (m.H - y) * 0.8f), mouth = high * 0.52f;
        Vector3 Patted(Vector3 p) { float a = MathF.Atan2(p.X, p.Z), s = 1 + 0.018f * MathF.Sin(a * 3 + 1) + 0.012f * MathF.Sin(a * 5 + p.Y * 7); return new(p.X * s, p.Y + y, p.Z * s + z); }
        m.Lathe(clay, [(r * 0.98f, 0), (r * 0.97f, high * 0.28f), (r * 0.86f, high * 0.58f), (r * 0.60f, high * 0.84f), (r * 0.24f, high * 0.97f), (0.0f, high)], 16, crease: 90, warp: Patted, open: m.Close ? (row, side) => row < 2 && side is 7 or 8 : null);
        // The mouth stands out from the dome.
        float lip = z + r * 1.10f;
        m.Mouth(clay.Shade(0.95f), Sooty, -half - 0.09f, half + 0.09f, y, y + mouth + 0.10f, lip, half, y + 0.004f, y + mouth * 0.42f, mouth * 0.58f, m.Close ? r * 0.75f : r * 0.1f, 8);
        m.Block(clay.Shade(0.95f), new(-half - 0.09f, y, z + r * 0.4f), new(half + 0.09f, y + mouth + 0.10f, lip), 0, Edges.None, Faces.Front | Faces.Back | Faces.Bottom, 1);
        m.Arch(new(Bands.Brick, new(0.98f, 0.93f, 0.90f)), y + mouth * 0.42f, half - 0.006f, mouth * 0.58f - 0.006f, 0.085f, lip - 0.05f, lip + 0.018f, 9, 0.007f);
        // The wooden lid that closes it, leaning beside the mouth.
        if (m.Close) m.At(Matrix4x4.CreateRotationX(-0.22f) * Matrix4x4.CreateRotationY(0.25f) * Matrix4x4.CreateTranslation(x * 0.66f, y, lip - 0.055f), () => { m.Block(m.Boards, new(-0.13f, 0, 0), new(0.13f, 0.26f, 0.022f), 0.006f, Edges.Front | Edges.AlongZ, Faces.Bottom, 1); m.Block(m.Wood, new(-0.09f, 0.11f, 0.022f), new(0.09f, 0.15f, 0.042f), 0.005f, Edges.Front, Faces.Back, 0); });

        var (flue, pipe) = m.Chimney is { } c ? (c.At, c.Size) : (new Vector3(0, m.H, z), new Vector2(0.26f, 0.26f));
        float pr = MathF.Min(pipe.X, pipe.Y) / (m.Chimney is null ? 2 : 3), from = y + high * 0.86f;
        if (flue.Y > from + 0.1f)
        {
            Vector3 lean = new((flue.X - 0) / (flue.Y - from), 0, (flue.Z - z) / (flue.Y - from));
            m.Lathe(clay.Shade(0.92f), [(pr * 1.35f, from), (pr, from + 0.12f), (pr * 0.94f, flue.Y - 0.07f), (pr, flue.Y - 0.06f), (pr, flue.Y), (pr * 0.7f, flue.Y), (pr * 0.7f, flue.Y - 0.1f)], 10, crease: 50, top: true, warp: p => new(p.X + lean.X * (p.Y - from), p.Y, p.Z + z + lean.Z * (p.Y - from)));
            // A round pipe does not cover a square chimney, so it widens to the chimney's own shape.
            if (m.Chimney is not null)
            {
                float flare = MathF.Min(0.3f, (flue.Y - from) * 0.5f);
                m.Hood(clay, flue with { Y = flue.Y - flare }, new(pr * 1.7f), flue with { Y = flue.Y - 0.08f }, pipe, back: true);
                m.Hood(clay, flue with { Y = flue.Y - 0.08f }, pipe, flue, pipe, back: true);
            }
        }
        m.Fire(new(0, y + 0.004f, z + r * 0.72f), half * 1.7f, 0.34f, mouth * 0.88f, Heat(m), 5, Vector3.UnitZ);
        if (m.On("firewood")) Firewood(m, niche * 0.95f, 0.02f, front - 0.02f, plinth * 0.66f);
        if (m.On("pots") && m.Close) m.Pot(m.Clay, new(-x * 0.74f, y, m.D / 2 - 0.14f), 0.085f, 0.18f, Tableware.Jar, 8);
        m.Bump(new(-x, 0, back), new(x, y, m.D / 2));
        m.Bump(new(-r, y, z - r), new(r, y + high, z + r), true);
    }

    private static void TiledStove(Maker m)
    {
        // Whole tiles only: the size goes in steps of 40 cm, the rest is moulding.
        const float tile = 0.2f;
        float wide = MathF.Max(2, MathF.Floor((m.W - 0.1f) / (tile * 2)) * 2) * tile, deep = MathF.Max(2, MathF.Floor((m.D - 0.16f) / (tile * 2)) * 2) * tile, x = wide / 2, zc = -m.D / 2 + 0.03f + deep / 2, front = deep / 2;
        float foot = 0.14f, lowRows = MathF.Max(2, MathF.Round((m.H * 0.40f - foot) / tile)), low = foot + 0.06f, lowTop = low + lowRows * tile;
        var glaze = new Finish(Bands.Tiles, Trim(m) * 1.12f);
        var plain = new Finish(Bands.Glaze, Trim(m) * 0.92f);
        float half = tile, doorLow = low;

        m.At(0, 0, zc, () =>
        {
            foreach (int s in (int[])[-1, 1]) foreach (int t in (int[])[-1, 1]) m.Lathe(plain, [(0.05f, 0), (0.07f, 0.035f), (0.05f, 0.09f), (0.075f, foot)], 7, crease: 80, warp: p => p + new Vector3(s * (x - 0.07f), 0, t * (front - 0.07f)));
            Moulding(foot, 0.06f, x, front, 0.03f);
            Tiled(low, lowTop, x, front, half);
            Moulding(lowTop, 0.055f, x, front, 0.045f);

            // The tower is one tile narrower on each side, or half a one where there is no room.
            float ledge = lowTop + 0.055f, tx = x > tile * 1.6f ? x - tile / 2 : x, tz = front > tile * 1.6f ? front - tile / 2 : front, head = m.Chimney is { } above ? above.At.Y - 0.45f : m.H - 0.17f;
            float rows = MathF.Max(0, MathF.Floor((head - ledge) / tile));
            if (m.Chimney is { } c)
            {
                // Plaster leads from the tiles to the chimney.
                var lime = new Finish(Bands.Plaster, Vector3.One);
                float from = rows >= 1 ? ledge + rows * tile + 0.05f : ledge, neck = Geo.Lerp(from, c.At.Y, 0.6f);
                Vector3 flue = c.At - new Vector3(0, 0, zc);
                m.Hood(lime, new(0, from, tz - front), rows >= 1 ? new(tx * 1.8f, tz * 1.8f) : new(x * 1.8f, front * 1.8f), flue with { Y = neck }, c.Size, back: true);
                m.Hood(lime, flue with { Y = neck }, c.Size, flue, c.Size, back: true);
            }
            if (rows >= 1)
            {
                float towerTop = ledge + rows * tile;
                m.At(0, 0, -(front - tz), () =>
                {
                    Tiled(ledge, towerTop, tx, tz, 0);
                    Moulding(towerTop, 0.05f, tx, tz, 0.045f);
                    if (m.Chimney is not null) return;
                    // A crown of upright tiles with a knob.
                    m.Block(plain, new(-tx * 0.80f, towerTop + 0.05f, -tz * 0.80f), new(tx * 0.80f, m.H - 0.075f, tz * 0.80f), 0.03f, Edges.Top, Faces.Bottom, 0);
                    m.Lathe(plain, [(0.05f, m.H - 0.077f), (0.022f, m.H - 0.055f), (0.042f, m.H - 0.025f), (0, m.H)], 8, crease: 90);
                });
                m.Holds(new(0, ledge, front - 0.03f), x * 2, 0.08f, 0.3f);
                m.Bump(new(-tx, ledge, -front), new(tx, m.H, tz));
            }
            // The iron door, with slits that show the fire.
            float dz = front, y0 = doorLow + 0.02f, y1 = doorLow + tile * 2 - 0.02f, dx = half - 0.02f;
            m.Block(m.Iron, new(-half, doorLow, front - 0.05f), new(half, doorLow + tile * 2, dz + 0.012f), 0.008f, Edges.Front, Faces.Back, 0);
            m.Hinged("door", new(-dx + 0.01f, y0, dz + 0.012f), -Vector3.UnitY, 110, 0, () =>
            {
                m.Block(m.Iron.Shade(0.9f), new(-dx + 0.01f, y0 + 0.01f, dz + 0.012f), new(dx - 0.01f, y1 - 0.01f, dz + 0.034f), 0.008f, Edges.Front, Faces.Back, 1);
                for (int i = 0; i < 4; i++) { float px = Geo.Lerp(-0.075f, 0.075f, i / 3f); m.Picture(Heat(m) > 0 ? new(Bands.Embers, Vector3.One) : m.Soot, new(px - 0.011f, y0 + 0.17f, dz + 0.0348f), new(0.022f, 0, 0), new(0, 0.11f, 0), i * 0.2f, i * 0.2f + 0.05f); }
                if (m.Close) { m.Tube(m.Iron, [new(dx - 0.04f, y0 + 0.08f, dz + 0.03f), new(dx - 0.045f, y0 + 0.08f, dz + 0.062f), new(dx - 0.09f, y0 + 0.08f, dz + 0.066f)], 0.008f, 4, ends: true); foreach (float t in (float[])[0.2f, 0.8f]) m.Strap(m.Iron, [new(-dx, Geo.Lerp(y0, y1, t), dz + 0.034f), new(-dx * 0.3f, Geo.Lerp(y0, y1, t), dz + 0.034f)], [Vector3.UnitZ, Vector3.UnitZ], 0.022f, 0.004f); }
            });
            m.Bump(new(-x, 0, -front), new(x, lowTop, front));
        });
        m.Shine("fire", new(0, doorLow + tile, zc + front - 0.1f), Heat(m) > 0 ? new(1, 0.5f, 0.18f) : Vector3.Zero, Heat(m) > 0 ? 3 : 0, Vector3.UnitZ);

        void Moulding(float y, float high, float mx, float mz, float proud)
        {
            m.Block(plain, new(-mx - proud, y, -mz - 0.02f), new(mx + proud, y + high, mz + proud), high * 0.36f, Edges.Top | Edges.Bottom, Faces.Back, 0);
        }
        // Local heights start at a joint, so that no tile is cut.
        void Tiled(float y0, float y1, float tx, float tz, float gap)
        {
            // Half a tile to the side where the wall is an odd number of tiles wide.
            float sx = Odd(tx), sz = Odd(tz), h = y1 - y0;
            m.At(sx, y0, sz, () =>
            {
                float l = -tx - sx, r = tx - sx, f = tz - sz, b = -tz - sz;
                m.Face(glaze, new(r, 0, f), new(r, 0, b), new(r, h, b), new(r, h, f));
                m.Face(glaze, new(l, 0, b), new(l, 0, f), new(l, h, f), new(l, h, b));
                if (gap <= 0) { m.Face(glaze, new(l, 0, f), new(r, 0, f), new(r, h, f), new(l, h, f)); return; }
                m.Face(glaze, new(l, 0, f), new(-gap, 0, f), new(-gap, h, f), new(l, h, f));
                m.Face(glaze, new(gap, 0, f), new(r, 0, f), new(r, h, f), new(gap, h, f));
                if (h > tile * 2 + 0.01f) m.Face(glaze, new(-gap, tile * 2, f), new(gap, tile * 2, f), new(gap, h, f), new(-gap, h, f));
            });
            static float Odd(float half) => (int)MathF.Round(half * 2 / tile) % 2 == 1 ? tile / 2 : 0;
        }
    }

    public static readonly PropType LowStove = new("low_stove", "Low clay stove", Category.Fire)
    {
        About = "A range of smoothed clay with a mouth for the fire under every pot, for cooking on the floor or on one's knees. It gets a flue if its place is high enough.",
        Size = new(1.4f, 0.95f, 0.8f), Min = new(0.55f, 0.5f, 0.5f), Max = new(2.6f, 4.5f, 1.6f), Budget = 1350, For = ("stove", "low"), Aliases = ["kamado"],
        Settings = [Setting.Choice("colour", "Clay", new("earth", "Earth", 0, 0.75f), new("lime", "White lime", 0.35f), new("dark", "Dark and polished", 0.6f)), Burning, Setting.Switch("pots", "Pots on top", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, back = -m.D / 2, front = m.D / 2 - 0.03f;
            bool flue = m.Chimney is not null || m.H > 1.5f;
            float high = MathF.Min(0.72f, m.H * (flue ? 0.45f : 0.74f)), slab = 0.055f, sill = high * 0.17f, body = x - 0.025f;
            var clay = m.Choice("colour") switch { "lime" => new Finish(Bands.Plaster, new(0.98f, 0.96f, 0.91f)), "dark" => new(Bands.Glaze, new(0.27f, 0.25f, 0.24f)), _ => new(Bands.Plaster, new(0.84f, 0.65f, 0.46f)) };
            int fires = Math.Clamp((int)MathF.Round(m.W / 0.62f), 1, 3), lit = fires == 3 ? 1 : 0;
            float one = body * 2 / fires, half = MathF.Min(one * 0.30f, 0.19f), spring = sill + (high - slab - sill) * 0.42f, rise = MathF.Min(half, (high - slab - spring) * 0.72f), deep = (front - back) * 0.62f;

            // The flue rises at the back, no wider than it needs to be, and opens to the chimney at the top.
            var (end, pipe) = Flue(m, 0.34f, MathF.Min(0.30f, m.D * 0.36f));
            Vector2 shaft = new(MathF.Min(0.40f, pipe.X), MathF.Min(MathF.Min(0.32f, m.D * 0.36f), pipe.Y));
            Vector3 foot = new(end.X, high - 0.01f, MathF.Max(end.Z - pipe.Y / 2, back) + shaft.Y / 2);
            if (flue)
            {
                float neck = Geo.Lerp(high, end.Y, 0.72f);
                m.Hood(clay, foot, shaft + new Vector2(0.08f, 0), foot with { Y = high + 0.12f }, shaft, back: true);
                m.Hood(clay, foot with { Y = high + 0.12f }, shaft, foot with { Y = neck }, shaft, back: true);
                m.Hood(clay, foot with { Y = neck }, shaft, end with { Y = end.Y - 0.06f }, pipe, back: true);
                m.Hood(clay, end with { Y = end.Y - 0.06f }, pipe, end, pipe, back: true);
                FlueTop(m, clay, end, pipe);
                m.Bump(new(foot.X - shaft.X / 2, high, foot.Z - shaft.Y / 2), new(foot.X + shaft.X / 2, end.Y, foot.Z + shaft.Y / 2));
            }

            for (int i = 0; i < fires; i++)
            {
                float left = -body + one * i, mid = left + one / 2;
                m.Mouth(clay, Sooty, left, left + one, 0, high - slab, front, half, sill, spring, rise, deep, 6, mid);
                // The clay around the mouth is thicker.
                if (m.Level == 2) continue;
                m.Arch(clay.Shade(0.86f), spring, half - 0.004f, rise - 0.004f, 0.05f, front - 0.02f, front + 0.016f, 6, 0.012f, mid);
                Maker.Sides(s => m.Block(clay.Shade(0.86f), new(mid + s * (half + 0.021f) - 0.025f, sill, front - 0.02f), new(mid + s * (half + 0.021f) + 0.025f, spring, front + 0.016f), 0.012f, Edges.Front, Faces.Back | Faces.Top, 1));
            }
            Maker.Sides(s => m.Face(clay, s > 0 ? [new(body, 0, front), new(body, 0, back), new(body, high - slab, back), new(body, high - slab, front)] : [new(-body, 0, back), new(-body, 0, front), new(-body, high - slab, front), new(-body, high - slab, back)]));
            m.Face(clay, new(body, 0, back), new(-body, 0, back), new(-body, high - slab, back), new(body, high - slab, back));
            m.Block(clay.Shade(1.06f), new(-x, high - slab, back), new(x, high, m.D / 2), slab * 0.45f, Edges.Top | Edges.Bottom | Edges.AlongY, Faces.None, 0);

            // Every fire has a pot over it, in front of the flue.
            float from = flue ? foot.Z + shaft.Y / 2 : back, pz = (from + front) / 2, r = MathF.Min(MathF.Min(one * 0.34f, (front - from) * 0.44f), MathF.Min(0.19f, (m.H - high) / 1.25f));
            for (int i = 0; i < fires; i++)
            {
                float px = -body + one * (i + 0.5f);
                m.At(px, high - 0.004f, pz, () =>
                {
                    m.Lathe(clay.Shade(0.86f), [(r * 1.16f, 0), (r * 1.10f, 0.018f), (r * 0.90f, 0.018f)], 11, crease: 40);
                    if (!m.On("pots")) { m.Always(() => m.Plate(Sooty, r * 0.92f, 0.014f, 10)); return; }
                    if (i == lit) RicePot(r); else if (i == 0) Steamer(r); else IronPot(r);
                });
            }
            m.Fire(new(-body + one * (lit + 0.5f), sill, front - 0.20f), half * 1.7f, 0.30f, (spring + rise - sill) * 0.92f, Heat(m), 4.5f, Vector3.UnitZ);
            m.Bump(new(-x, 0, back), new(x, high, m.D / 2));

            // With a broad collar that keeps it from falling in, and a heavy wooden lid.
            void RicePot(float r)
            {
                m.Lathe(m.Iron, [(r * 0.90f, 0.01f), (r * 1.10f, r * 0.12f), (r * 1.10f, r * 0.17f), (r * 0.86f, r * 0.20f), (r * 0.80f, r * 0.62f), (r * 0.86f, r * 0.68f)], 11, crease: 40);
                m.Lathe(m.Wood, [(r * 0.90f, r * 0.68f), (r * 0.90f, r * 0.82f), (r * 0.86f, r * 0.85f)], 11, crease: 40, top: true);
                Maker.Sides(s => m.Block(m.Wood.Shade(0.85f), new(s * r * 0.36f - r * 0.07f, r * 0.84f, -r * 0.62f), new(s * r * 0.36f + r * 0.07f, r * 1.02f, r * 0.62f), 0.004f, Edges.Top, Faces.Bottom, 2));
            }

            // Baskets of cane one above the other, over boiling water.
            void Steamer(float r)
            {
                var cane = new Finish(Bands.Burlap, new(1, 0.88f, 0.64f));
                m.Lathe(m.Iron, [(r * 0.88f, 0.01f), (r * 1.02f, r * 0.24f), (r * 0.92f, r * 0.24f)], 11, crease: 40);
                for (int i = 0; i < 2; i++) m.Lathe(cane.Shade(i == 0 ? 0.86f : 1), [(r * 0.86f, r * (0.24f + 0.34f * i)), (r * 0.86f, r * (0.54f + 0.34f * i)), (r * 0.80f, r * (0.58f + 0.34f * i))], 11, crease: 40);
                m.Lathe(cane, [(r * 0.89f, r * 0.92f), (r * 0.86f, r * 1.0f), (0, r * 1.13f)], 11, crease: 40);
            }

            void IronPot(float r)
            {
                m.Lathe(m.Iron, [(r * 0.86f, 0.01f), (r * 1.0f, r * 0.30f), (r * 0.88f, r * 0.66f), (r * 0.95f, r * 0.72f)], 11, crease: 50);
                m.Lathe(m.Iron.Shade(1.15f), [(r * 0.92f, r * 0.72f), (r * 0.5f, r * 0.88f), (r * 0.10f, r * 0.92f), (r * 0.14f, r * 1.04f), (0, r * 1.10f)], 11, crease: 50);
            }
        },
    };

    public static readonly PropType Furnace = new("furnace", "Furnace", Category.Fire)
    {
        About = "For melting ore: a shaft with fire in its mouth, iron bands against bursting, and bellows.",
        Size = new(1.5f, 1.9f, 1.4f), Min = new(0.8f, 1.0f, 0.8f), Max = new(3.0f, 4.0f, 3.0f), Budget = 1050, Aliases = ["smelter", "bloomery", "kiln"],
        Settings = [Setting.Choice("shaft", "Shaft", new("clay", "Clay", 0, 0.35f), new("brick", "Brick", 0.25f), new("stone", "Field stones", 0.15f, 0.6f)), Burning, Setting.Number("bands", "Iron bands", 3, 0, 5, 1), Setting.Switch("bellows", "Bellows", true), Common.Wood],
        Make = m =>
        {
            bool bellows = m.On("bellows") && m.W > 1.15f;
            float right = m.W / 2, room = bellows ? m.W * 0.30f : 0, r = MathF.Min((m.W - room) / 2, m.D * 0.40f), cx = right - r, cz = -m.D / 2 + r, h = m.H, floor = 0.16f;
            int heat = Heat(m);
            var (wall, tint) = m.Choice("shaft") switch { "clay" => (Bands.Plaster, new Vector3(0.80f, 0.60f, 0.45f)), "stone" => (Bands.Rubble, m.Stone.Tint), _ => (Bands.Brick, new Vector3(0.98f, 0.95f, 0.93f)) };
            var shaft = new Finish(wall, tint);
            float foot = r * 0.90f, neck = r * 0.60f, shoulder = h * 0.80f;
            const int sides = 16;

            m.At(cx, 0, cz, () =>
            {
                // A round plinth of stones.
                if (m.Close) for (int i = 0; i < 12; i++)
                    {
                        float a0 = MathF.Tau * i / 12, a1 = MathF.Tau * (i + 1) / 12;
                        m.Block(m.Stone.Shade(0.86f + 0.2f * Rng.At(new(i, 3, 0))), new(0, 0, 0), new(r * 0.5f, floor, 0.1f), 0, Edges.None, Faces.Bottom | Faces.Left | Faces.Right | Faces.Back, 0, p => { float a = Geo.Lerp(a0, a1, p.X / (r * 0.5f)), rr = p.Z < 0.05f ? foot * 0.9f : r * (p.Y > 0.01f ? 0.97f : 1); return new(MathF.Sin(a) * rr, p.Y, MathF.Cos(a) * rr); });
                    }
                else m.Lathe(m.Stone, [(r, 0), (r * 0.97f, floor), (foot * 0.9f, floor)], sides);
                m.Shaft(shaft, foot, floor, neck, shoulder, sides);
                float rim = shoulder + h * 0.03f;
                m.Always(() => m.Lathe(shaft, [(neck, shoulder), (neck * 1.14f, rim)], sides));
                m.Shaft(shaft, neck * 1.14f, rim, neck * 1.14f, h, sides);
                m.Lathe(shaft, [(neck * 1.14f, h), (neck * 0.80f, h)], sides);
                m.Lathe(Sooty, [(neck * 0.80f, h), (neck * 0.74f, h * 0.9f)], sides);
                m.Plate(heat > 0 ? new(Bands.Embers, Vector3.One) : m.Soot, neck * 0.77f, h * 0.915f, 12);
                int bands = (int)m.Number("bands");
                for (int i = 0; i < bands; i++)
                {
                    float t = Geo.Lerp(0.16f, 0.94f, bands == 1 ? 0.5f : i / (bands - 1f)), y = Geo.Lerp(floor, shoulder, t), tall = 0.05f, slope = (neck - foot) / (shoulder - floor);
                    // Over the mouth the band would cross the opening, so it starts above it.
                    if (y < floor + h * 0.36f && i > 0) y = floor + h * 0.36f;
                    float br = foot + slope * (y - floor);
                    m.Hoop(m.Iron, br, y, br + slope * tall, y + tall, sides, 0.010f);
                    if (y > floor + h * 0.34f) for (int s = 0; s < 6; s++) { float a = MathF.Tau * s / 6; Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a)); m.Stud(m.Iron, way * (br + 0.009f) + new Vector3(0, y + tall / 2, 0), way, 0.013f); }
                }
            });

            // The mouth, in a porch of its own.
            float half = r * 0.34f, lip = cz + r + MathF.Min(0.06f, m.D - 2 * r), top = floor + h * 0.30f, spring = floor + h * 0.15f, rise = h * 0.085f, porch = half + 0.10f, inner = cz + foot * 0.60f;
            m.At(cx, 0, 0, () =>
            {
                m.Mouth(shaft, Sooty, -porch, porch, 0, top, lip, half, floor, spring, rise, lip - (cz + foot * 0.90f), 8);
                m.Masonry(shaft, new(-porch, 0, inner), new(porch, top, lip), Faces.Front | Faces.Back | Faces.Bottom);
                m.Arch(m.Stone, spring, half - 0.006f, rise - 0.006f, 0.09f, lip - 0.05f, lip + 0.022f, 7, 0.009f);
                if (m.Level < 2) Maker.Sides(s => { for (int i = 0; i < 2; i++) { float a = s * (half - 0.006f), b = s * (half + 0.085f); m.Hewn(m.Stone, new(MathF.Min(a, b), Geo.Lerp(floor, spring, i / 2f), lip - 0.05f), new(MathF.Max(a, b), Geo.Lerp(floor, spring, (i + 1) / 2f) - 0.004f, lip + 0.022f), 0.009f, Faces.Back, 0.004f); } });
                // The trough the slag runs into.
                float end = m.D / 2;
                if (end - lip > 0.12f)
                {
                    m.Block(m.Stone.Shade(0.8f), new(-half * 1.25f, 0, lip), new(half * 1.25f, floor * 0.62f, end), 0.02f, Edges.Top | Edges.Front, Faces.Back | Faces.Bottom, 2);
                    m.Lathe(heat > 0 ? new(Bands.Embers, Vector3.One) : m.Soot, [(1, floor * 0.62f + 0.001f), (0, floor * 0.62f + 0.012f)], 9, warp: p => new(p.X * half * 0.55f * (1 + 0.2f * MathF.Sin(p.Z * 9)), p.Y, (lip + end) / 2 + p.Z * (end - lip) * 0.36f), heap: true);
                }
                m.Fire(new(0, floor, lip - (lip - cz - foot * 0.9f) * 0.5f), half * 1.7f, (lip - cz - foot * 0.9f) * 0.8f, (spring + rise - floor) * 0.9f, heat, 5, Vector3.UnitZ);
            });
            if (bellows) Bellows(m, -m.W / 2, cx - foot * 0.92f, cz + r * 0.1f, floor + h * 0.09f, MathF.Min(0.34f, m.D * 0.26f));
            m.Bump(new(cx - r, 0, cz - r), new(cx + r, h, cz + r), true);
        },
    };

    /// <summary>Two boards with leather between them, blowing to the right.</summary>
    internal static void Bellows(Maker m, float x0, float x1, float z, float y, float wide)
    {
        float length = x1 - x0, tail = x0 + length * 0.06f, nose = x0 + length * 0.70f, gape = MathF.Min(0.30f, length * 0.6f);
        var leather = new Finish(Bands.Leather, new(0.86f, 0.78f, 0.70f));
        Vector3 Shape(Vector3 p) { float t = Math.Clamp((p.X - tail) / (nose - tail), 0, 1); return new(p.X, p.Y, z + (p.Z - z) * Geo.Lerp(1, 0.32f, t * t)); }
        m.At(0, 0, 0, () =>
        {
            m.Block(m.Wood, new(tail, y - 0.03f, z - wide / 2), new(nose, y, z + wide / 2), 0.007f, Edges.Bottom, Faces.None, 0, Shape);
            // The upper board and the folds under it rise towards the tail.
            float Lift(float px) => gape * Geo.Lerp(1, 0.16f, (px - tail) / (nose - tail));
            m.Block(m.Wood, new(tail, y, z - wide / 2), new(nose, y + 0.028f, z + wide / 2), 0.007f, Edges.Top, Faces.None, 0, p => { var q = Shape(p); return q with { Y = q.Y + Lift(p.X) }; });
            int folds = m.Close ? 4 : 1;
            foreach (int s in (int[])[-1, 1])
                m.Sheet(leather, 1, folds * 2, new(nose - tail, gape), (u, v) =>
                {
                    float px = s > 0 ? Geo.Lerp(tail, nose, u) : Geo.Lerp(nose, tail, u), fold = m.Close && (int)MathF.Round(v * folds * 2) % 2 == 1 ? 0.018f : -0.006f;
                    var q = Shape(new(px, 0, z + s * (wide / 2 - 0.012f)));
                    return new(q.X, y + Lift(px) * v, q.Z + s * fold);
                });
            m.Sheet(leather, 1, folds * 2, new(wide, gape), (u, v) => new(tail + 0.008f - (m.Close && (int)MathF.Round(v * folds * 2) % 2 == 1 ? 0.018f : 0), y + Lift(tail) * v, z + (u - 0.5f) * (wide - 0.024f)));
            m.Tube(m.Iron, [new(nose - 0.03f, y + 0.02f, z), new(x1 + 0.05f, y + 0.01f, z)], 0.032f, 6, 0.6f);
            m.Beam(m.Wood, new(tail + 0.03f, y + gape + 0.015f, z), new(x0, y + gape + 0.035f, z), Vector3.UnitY, 0.035f, 0.03f, 0.005f);
            // A trestle carries it.
            foreach (float t in (float[])[0.16f, 0.78f]) { float px = Geo.Lerp(tail, nose, t), reach = wide * Geo.Lerp(0.42f, 0.2f, t); Maker.Sides(s => m.SquareLeg(new(px, 0, z + s * reach * 1.15f), new(px, y - 0.03f, z + s * reach * 0.8f), 0.045f)); }
        });
    }
}
