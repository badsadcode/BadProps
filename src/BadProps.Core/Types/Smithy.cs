using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What stands in a smithy or a shed.</summary>
internal static class Smithy
{
    public static readonly PropType Anvil = new("anvil", "Anvil", Category.Workshop)
    {
        About = "On a block of wood, its horn to the right.",
        Size = new(0.84f, 0.87f, 0.52f), Min = new(0.4f, 0.45f, 0.26f), Max = new(1.3f, 1.2f, 0.9f), Budget = 230,
        Settings = [Setting.Switch("hammer", "Hammer on it", true)],
        Make = m =>
        {
            bool hammer = m.On("hammer");
            float w = m.W, face = m.H - (hammer ? 0.052f : 0), stump = face * 0.57f, high = face - stump, r = MathF.Min(m.D / 2 - 0.008f, w * 0.33f), half = MathF.Min(m.D * 0.2f, w * 0.13f);
            var random = m.Random("stump");
            float a = random.Next() * 6, skew = random.Between(0.02f, 0.05f);
            m.Lathe(new(Bands.Wood, new(0.62f, 0.54f, 0.48f), Bands.EndGrain), [(r, 0), (r * 0.94f, stump * 0.2f), (r * 0.92f, stump)], 11, true, top: true, warp: p => { float f = 1 - skew * (1 + MathF.Sin(MathF.Atan2(p.X, p.Z) * 3 + a)); return new(p.X * f, p.Y, p.Z * f); });
            m.Hoop(m.Iron, r * 0.93f, stump * 0.78f, r * 0.925f, stump * 0.88f, 11, 0.004f);

            m.Block(m.Iron, new(-w * 0.21f, stump, -half * 1.3f), new(w * 0.21f, stump + high * 0.22f, half * 1.3f), 0.012f, Edges.Top, Faces.Bottom, 0, p => p.Y > stump + 0.01f ? new(p.X * 0.86f, p.Y, p.Z * 0.82f) : p);
            m.Block(m.Iron, new(-w * 0.13f, stump + high * 0.2f, -half * 0.62f), new(w * 0.13f, stump + high * 0.62f, half * 0.62f), 0, Edges.None, Faces.Top | Faces.Bottom, 0, p => p.Y > stump + high * 0.4f ? new(p.X * 1.25f, p.Y, p.Z * 1.2f) : p);
            // Bright where the hammer falls.
            m.Block(m.Iron.Shade(1.25f), new(-w * 0.29f, stump + high * 0.60f, -half), new(w * 0.23f, face, half), 0.008f, Edges.Top, Faces.None, 0, p => p.X < -w * 0.2f && p.Y < face - high * 0.1f ? p with { Y = p.Y + high * 0.16f } : p);
            float horn = high * 0.19f;
            m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(w * 0.22f, face - horn - 0.004f, 0), () => m.Always(() =>
                m.Lathe(m.Iron, [(1, 0), (0.72f, 0.5f), (0.12f, 1)], 8, top: true, warp: p => new(p.X * horn - p.Y * horn * 0.3f, p.Y * w * 0.275f, p.Z * half * 0.86f))));
            if (hammer) m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2) * Matrix4x4.CreateRotationX(MathF.PI / 2) * Geo.Place(-w * 0.17f, face + 0.026f, 0, 0.25f + random.Next() * 0.4f), () => Tools.Hammer(m, 0.95f, w * 0.36f));
            m.Bump(new(-r, 0, -r), new(r, stump, r), true);
            m.Bump(new(-w * 0.29f, stump, -half), new(w * 0.4f, face, half));
        },
    };

    public static readonly PropType Bellows = new("bellows", "Bellows", Category.Workshop)
    {
        About = "They blow to the back, where the fire is.",
        Size = new(0.6f, 0.92f, 1.24f), Min = new(0.3f, 0.6f, 0.7f), Max = new(1.1f, 1.4f, 2.2f), Budget = 170, Settings = [Common.Wood],
        Make = m =>
        {
            // Hearths has bellows that blow to the right.
            float gape = MathF.Min(0.30f, (m.D - 0.05f) * 0.6f);
            m.At(Matrix4x4.CreateRotationY(MathF.PI / 2), () => Hearths.Bellows(m, -m.D / 2, m.D / 2 - 0.05f, 0, m.H - gape - 0.054f, m.W - 0.06f));
        },
    };

    public static readonly PropType Grindstone = new("grindstone", "Grindstone", Category.Workshop)
    {
        About = "The wheel turns with its crank. Its lower edge runs through a trough of water.",
        Size = new(0.9f, 0.9f, 0.56f), Min = new(0.45f, 0.5f, 0.3f), Max = new(1.6f, 1.6f, 1.0f), Budget = 300, Settings = [Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, r = MathF.Min(m.W * 0.31f, m.H * 0.34f), axle = m.H - r - 0.004f, thick = Math.Clamp(m.D * 0.2f, 0.06f, 0.16f), trestle = thick / 2 + 0.055f, leg = 0.055f;
            Maker.Sides(s =>
            {
                float z = s * trestle;
                // The slanted feet touch the ground with a corner.
                Maker.Sides(e => m.Always(() => m.SquareLeg(new(e * (x - leg * 0.62f), leg * 0.5f * x / m.H + 0.004f, z + s * 0.03f), new(e * 0.03f, axle + 0.01f, z), leg)));
                m.Block(m.Wood, new(-0.075f, axle - 0.03f, z - 0.03f), new(0.075f, axle + 0.035f, z + 0.03f), 0.01f, Edges.Top, Faces.None, 0);
            });
            // The trough hangs between the trestles.
            float top = axle - r * 0.70f, low = axle - r - 0.05f, half = MathF.Min(r * 0.92f, x * (1 - low / axle) + 0.10f), tz = thick / 2 + 0.028f;
            m.Block(m.Boards, new(-half, low, -tz), new(half, top, tz), 0.008f, Edges.Bottom, Faces.Top, 0);
            m.Face(Casks.Water, new(-half, top - 0.004f, tz), new(half, top - 0.004f, tz), new(half, top - 0.004f, -tz), new(-half, top - 0.004f, -tz));
            Maker.Sides(s => m.Block(m.Wood, new(-half - 0.012f, top - 0.022f, s * tz - 0.010f), new(half + 0.012f, top + 0.012f, s * tz + 0.010f), 0, Edges.None, Faces.None, 0));

            float chip = m.Random("wheel").Next() * 6;
            m.Hinged("wheel", new(0, axle, 0), Vector3.UnitZ, 360, 0, () => m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, axle, 0), () =>
            {
                // Worn unevenly, as they are.
                m.Lathe(m.Stone, [(r * 0.985f, -thick / 2), (r, -thick * 0.3f), (r, thick * 0.3f), (r * 0.985f, thick / 2)], 16, top: true, bottom: true, warp: p => { float f = 1 - (0.006f + 0.012f * m.Wear) * (1 + MathF.Sin(MathF.Atan2(p.X, p.Z) * 2 + chip)); return new(p.X * f, p.Y, p.Z * f); });
                float end = m.D / 2, arm = MathF.Min(0.14f, r * 0.55f), bend = MathF.Max(trestle + 0.05f, end - 0.12f);
                m.Always(() => m.Tube(m.Iron, [new(0, -trestle - 0.04f, 0), new(0, bend, 0)], 0.014f, 5));
                m.Tube(m.Iron, [new(0, bend, 0), new(arm, bend + 0.008f, 0), new(arm, end - 0.004f, 0)], 0.012f, 4);
                if (m.Close) m.Lathe(m.Wood, [(0.017f, bend + 0.03f), (0.02f, end - 0.02f), (0.012f, end)], 6, true, top: true, warp: p => p + new Vector3(arm, 0, 0));
            }));
            m.Bump(new(-x * 0.8f, 0, -trestle), new(x * 0.8f, m.H, trestle));
        },
    };

    public static readonly PropType Workbench = new("workbench", "Workbench", Category.Workshop)
    {
        Size = new(1.6f, 0.95f, 0.7f), Min = new(0.8f, 0.6f, 0.4f), Max = new(3.2f, 1.3f, 1.2f), Budget = 250,
        Settings = [Setting.Switch("tools", "Tools on it", true), Setting.Switch("vice", "Vice", true, "In front, on the left"), Setting.Switch("shelf", "Shelf below", true), Common.Wood],
        Make = m =>
        {
            bool tools = m.On("tools"), vice = m.On("vice");
            float x = m.W / 2, z = m.D / 2, top = m.H - (tools ? 0.10f : 0), thick = 0.075f, front = vice ? z - 0.075f : z, leg = 0.09f, lx = x - 0.12f - leg / 2, lz = -z + 0.05f + leg / 2, fz = front - 0.02f - leg / 2, under = top - thick;
            m.Planking(new(-x, under, -z), new(x, top, front), 0, 2, Math.Clamp((int)MathF.Round((front + z) / 0.18f), 2, 6), 0.010f, Edges.Top);
            foreach (int s in (int[])[-1, 1]) foreach (float pz in (float[])[lz, fz]) m.Always(() => m.SquareLeg(new(s * lx, 0, pz), new(s * lx, under, pz), leg));
            float low = m.H * 0.2f;
            Maker.Sides(s => m.Block(m.Wood, new(s * lx - 0.025f, low - 0.07f, lz), new(s * lx + 0.025f, low, fz), 0.006f, Edges.Top, Faces.Front | Faces.Back, 2));
            m.Block(m.Wood, new(-lx, under - 0.12f, lz - 0.02f), new(lx, under - 0.01f, lz + 0.02f), 0.006f, Edges.Front, Faces.Left | Faces.Right, 0);
            if (m.On("shelf"))
            {
                m.Planking(new(-lx - 0.03f, low, lz), new(lx + 0.03f, low + 0.025f, fz), 0, 2, 3, 0.006f, Edges.Top);
                m.Holds(new(0, low + 0.025f, (lz + fz) / 2), lx * 1.8f, fz - lz, under - low - 0.1f);
            }
            if (vice)
            {
                // A jaw as long as the leg behind it, and the screw through both.
                m.Always(() => m.Block(m.Wood, new(-lx - 0.075f, top * 0.18f, front + 0.012f), new(-lx + 0.075f, top - 0.004f, front + 0.052f), 0.010f, Edges.Front | Edges.Top, Faces.None, 1, p => p.Y < top * 0.5f ? new(-lx + (p.X + lx) * 0.6f, p.Y, p.Z) : p));
                float y = top - 0.22f;
                m.Tube(m.Iron, [new(-lx, y, front - 0.02f), new(-lx, y, z - 0.004f)], 0.016f, 5, ends: true);
                if (m.Close) m.Tube(m.Iron, [new(-lx - 0.11f, y + 0.02f, z - 0.012f), new(-lx + 0.11f, y - 0.02f, z - 0.012f)], 0.007f, 4, ends: true);
            }
            var random = m.Random("bench");
            float free = x * 0.86f, zc = (front - z) / 2;
            if (tools)
            {
                m.At(Lying(-free * 0.42f, top, zc + 0.05f, 1.1f + random.Around(0.5f)), () => Tools.Hammer(m, 1, 0.30f));
                // A plane, and the board it is meant for.
                float turn = random.Around(0.25f);
                m.At(Geo.Place(free * 0.45f, top, zc - 0.02f, turn), () =>
                {
                    float half = MathF.Min(0.30f, free * 0.48f);
                    m.Block(m.Wood.Shade(1.2f), new(-half, 0, -0.065f), new(half, 0.024f, 0.065f), 0, Edges.None, Faces.Bottom, 0);
                    m.Block(m.Wood.Shade(0.8f), new(-0.10f, 0.024f, -0.028f), new(0.10f, 0.072f, 0.028f), 0.008f, Edges.Top | Edges.AlongY, Faces.Bottom, 0);
                    m.Beam(m.Iron, new(0.0f, 0.045f, 0), new(0.03f, 0.094f, 0), Vector3.UnitZ, 0.004f, 0.036f);
                });
                m.At(Geo.Place(0, top, zc - 0.10f + random.Around(0.03f), random.Around(0.6f)), () =>
                {
                    m.Beam(m.Iron, new(-0.02f, 0.012f, 0), new(0.11f, 0.008f, 0), Vector3.UnitY, 0.018f, 0.007f);
                    m.Beam(m.Wood, new(-0.12f, 0.014f, 0), new(-0.02f, 0.014f, 0), Vector3.UnitY, 0.026f, 0.026f, 0.006f);
                });
            }
            else m.Holds(new(0, top, zc), m.W, front + z, 1);
            m.Bump(new(-x, 0, -z), new(x, top, front));
        },
    };

    /// <summary>Puts something built upright flat on a table, turned by an angle.</summary>
    private static Matrix4x4 Lying(float x, float y, float z, float turn) => Matrix4x4.CreateRotationX(MathF.PI / 2) * Geo.Place(x, y + 0.03f, z, turn);

    public static readonly PropType ToolRack = new("tool_rack", "Tool rack", Category.Workshop)
    {
        About = "Shovels, rakes and forks against a wall.",
        Size = new(1.2f, 1.72f, 0.28f), Min = new(0.5f, 1.1f, 0.18f), Max = new(2.4f, 2.3f, 0.6f), Budget = 330,
        Settings = [Setting.Number("tools", "Tools", 4, 0, 6, 1, "As many as there is room for"), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, back = -m.D / 2, post = 0.06f, high = m.H * 0.94f;
            Stand(m, x, back, post, high);
            foreach (float t in (float[])[0.30f, 0.88f]) m.Always(() => m.Block(m.Wood, new(-x + post, m.H * t, back + 0.012f), new(x - post, m.H * t + 0.075f, back + 0.048f), 0.008f, Edges.Front, Faces.Left | Faces.Right, 0));
            int count = Math.Min((int)m.Number("tools"), (int)((m.W - post * 2) / 0.2f));
            var random = m.Random("rack");
            string[] tools = Tools.Some(m, count);
            float slot = (m.W - post * 2) / Math.Max(count, 1), foot = m.D / 2 - 0.045f, lean = MathF.Atan2(back + 0.075f - foot, m.H);
            for (int i = 0; i < count; i++)
            {
                float px = -x + post + slot * (i + 0.5f), tall = m.H * random.Between(0.93f, 0.995f);
                m.At(Matrix4x4.CreateRotationX(lean) * Matrix4x4.CreateTranslation(px, 0.004f, foot), () => Tools.Standing(m, tools[i], tall, MathF.Min(0.15f, slot * 0.46f)));
            }
            m.Bump(new(-x, 0, back), new(x, m.H, m.D / 2));
        },
    };

    /// <summary>Two posts with feet, for a rack that stands against a wall.</summary>
    private static void Stand(Maker m, float x, float back, float post, float high) => Maker.Sides(s =>
    {
        float a = s > 0 ? x - post : -x, b = s > 0 ? x : -x + post;
        m.Always(() => m.Block(m.Wood, new(a, 0, back), new(b, high, back + post), 0.009f, Edges.AlongY | Edges.Top, Faces.Bottom, 1));
        m.Block(m.Wood, new(a + 0.006f, 0, back + post), new(b - 0.006f, 0.06f, m.D / 2), 0.008f, Edges.Top, Faces.Bottom | Faces.Back, 2);
    });

    public static readonly PropType SmithRack = new("smith_rack", "Smith's rack", Category.Workshop)
    {
        About = "Tongs, hammers and horseshoes on a board, bar iron on the shelf below.",
        Size = new(1.3f, 1.89f, 0.24f), Min = new(0.6f, 1.2f, 0.16f), Max = new(2.4f, 2.4f, 0.6f), Budget = 570, Settings = [Setting.Switch("iron", "Bar iron", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, back = -m.D / 2, post = 0.06f, low = m.H * 0.47f, high = m.H * 0.965f, face = back + 0.045f, inner = x - post;
            Stand(m, x, back, post, m.H);
            m.Planking(new(-inner, low, back + 0.02f), new(inner, high, face), 0, 1, Math.Clamp((int)MathF.Round((high - low) / 0.18f), 3, 6), 0.006f, Edges.Front, Faces.Left | Faces.Right);
            float rail = Geo.Lerp(low, high, 0.86f), z = face + 0.035f;
            m.Always(() => m.Block(m.Wood, new(-inner, rail, face), new(inner, rail + 0.035f, face + 0.022f), 0.006f, Edges.Front, Faces.Back | Faces.Left | Faces.Right, 0));
            // Tongs on the left, hammers on the right.
            float reach = MathF.Min(0.42f, (rail - low) * 0.66f), slot = MathF.Max(0.135f, (inner * 2 - 0.04f) / 7);
            int count = Math.Min(7, (int)((inner * 2 - 0.04f) / slot + 0.01f)), tongs = count / 2;
            var random = m.Random("hooks");
            for (int i = 0; i < count; i++)
            {
                float px = (i - (count - 1) / 2f) * slot, much = random.Between(0.75f, 1);
                m.At(px, rail - (i < tongs ? 0.10f : 0.01f), z, () => { if (i < tongs) Tools.Tongs(m, reach * much * 0.8f); else Tools.Hammer(m, 0.55f + 0.35f * much, reach * much * 0.85f); });
            }
            if (m.Close) for (int i = 0, shoes = Math.Min(4, (int)(inner * 2 / 0.24f)); i < shoes; i++)
                    m.At(Matrix4x4.CreateRotationZ(random.Around(0.15f)) * Matrix4x4.CreateTranslation((i - (shoes - 1) / 2f) * inner * 2 / shoes, low + 0.095f, face), () => Tools.Horseshoe(m));
            float shelf = m.H * 0.18f;
            m.Block(m.Wood, new(-inner, shelf, back + 0.012f), new(inner, shelf + 0.03f, m.D / 2 - 0.01f), 0.007f, Edges.Top, Faces.Left | Faces.Right, 0);
            if (m.On("iron")) for (int i = 0; i < 4; i++)
                {
                    float half = inner * random.Between(0.62f, 0.94f), pz = i == 3 ? 0.02f : Geo.Lerp(back + 0.05f, m.D / 2 - 0.05f, i / 2f), py = shelf + 0.043f + (i == 3 ? 0.026f : 0), slip = random.Around(inner - half);
                    m.Block(m.Iron.Shade(random.Between(0.85f, 1.15f)), new(slip - half, py - 0.013f, pz - 0.016f), new(slip + half, py + 0.013f, pz + 0.016f), 0, Edges.None, Faces.Bottom, 0);
                }
            else m.Holds(new(0, shelf + 0.03f, 0), inner * 2, m.D * 0.8f, low - shelf - 0.05f);
            m.Bump(new(-x, 0, back), new(x, m.H, m.D / 2));
        },
    };

    public static readonly PropType WaterTrough = new("water_trough", "Water trough", Category.Workshop)
    {
        Size = new(1.2f, 0.56f, 0.52f), Min = new(0.5f, 0.25f, 0.3f), Max = new(3.0f, 1.0f, 1.2f), Budget = 200, Aliases = ["trough"],
        Settings = [Setting.Choice("walls", "Made of", new("boards", "Boards", 0, 0.75f), new("stone", "Stone", 0.5f)), Setting.Number("full", "Water", 0.8f, 0, 0.95f, 0.05f, "How full it is"), Common.Wood],
        Make = m =>
        {
            bool stone = m.Choice("walls") == "stone";
            float x = m.W / 2, z = m.D / 2, thick = stone ? MathF.Min(0.09f, m.D * 0.18f) : 0.035f, foot = MathF.Min(0.08f, m.H * 0.16f), floor = foot + (stone ? 0.09f : 0.035f), full = Geo.Lerp(floor, m.H, m.Number("full"));
            var side = stone ? m.Stone : m.Boards;
            float bevel = stone ? 0.016f : 0.007f, end = stone ? 0 : 0.04f;
            Maker.Sides(s =>
            {
                // The long boards stand out beyond the ends.
                m.Always(() => m.Block(side, new(-x, foot, s > 0 ? z - thick : -z), new(x, m.H, s > 0 ? z : -z + thick), bevel, Edges.Top | Edges.Bottom, Faces.None, 0));
                m.Always(() => m.Block(side, new(s > 0 ? x - end - thick : -x + end, foot, -z + thick), new(s > 0 ? x - end : -x + end + thick, m.H - (stone ? 0 : 0.012f), z - thick), bevel, Edges.Top, Faces.Front | Faces.Back, stone ? 2 : 2));
                float px = s * x * 0.66f;
                m.Block(stone ? m.Stone.Shade(0.85f) : m.Wood, new(px - 0.06f, 0, -z + 0.015f), new(px + 0.06f, foot + 0.004f, z - 0.015f), 0.01f, Edges.None, Faces.Bottom | Faces.Top, 2);
            });
            float ix = x - end - thick, iz = z - thick;
            bool wet = m.Number("full") > 0.02f;
            m.Face(wet ? Casks.Water : side.Shade(0.6f), new(-ix, full, iz), new(ix, full, iz), new(ix, full, -iz), new(-ix, full, -iz));
            m.Face(side.Shade(0.5f), new(-ix, foot + 0.005f, -iz), new(ix, foot + 0.005f, -iz), new(ix, foot + 0.005f, iz), new(-ix, foot + 0.005f, iz));
            if (!stone) foreach (float t in (float[])[-0.4f, 0.4f]) Maker.Sides(s => m.Block(m.Iron, new(t * m.W - 0.018f, foot, s > 0 ? z - 0.002f : -z - 0.004f), new(t * m.W + 0.018f, m.H - 0.02f, s > 0 ? z + 0.004f : -z + 0.002f), 0, Edges.None, s > 0 ? Faces.Back : Faces.Front, 1));
            m.Bump(new(-x, 0, -z), new(x, m.H, z));
        },
    };
}
