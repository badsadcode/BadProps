using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Where tools are kept and what they are used on.</summary>
internal static class ToolSets
{
    private static readonly ChoiceSetting Trade = Setting.Choice("trade", "Trade", new("smith", "Smith"), new("carpenter", "Carpenter"), new("mason", "Mason"), new("farmer", "Farmer"), new("miner", "Miner", 2));

    private static (HandTool Tool, string Kind)[] Of(string trade) => trade switch
    {
        "smith" => [(CraftTools.Tongs, "flat"), (CraftTools.Hammer, "smith"), (CraftTools.Chisel, "cold"), (CraftTools.Chisel, "punch"), (CraftTools.Hammer, "ball"), (CraftTools.File, "rasp"), (CraftTools.Tongs, "round")],
        "carpenter" => [(CraftTools.HandSaw, "panel"), (CraftTools.Hammer, "claw"), (CraftTools.Chisel, "wood"), (CraftTools.File, "flat"), (CraftTools.Hammer, "mallet"), (CraftTools.Hatchet, "broad")],
        "mason" => [(CraftTools.Trowel, "pointed"), (CraftTools.Hammer, "club"), (CraftTools.Chisel, "cold"), (CraftTools.Chisel, "punch"), (CraftTools.Trowel, "square"), (CraftTools.Hammer, "mallet")],
        "miner" => [(FieldTools.Pickaxe, ""), (FieldTools.Shovel, ""), (CraftTools.Sledgehammer, ""), (CraftTools.Crowbar, ""), (CraftTools.Chisel, "cold"), (CraftTools.Chisel, "punch")],
        _ => [(FieldTools.Sickle, "sickle"), (CraftTools.Trowel, "garden"), (CraftTools.Shears, ""), (FieldTools.Sickle, "billhook"), (CraftTools.Hatchet, "felling")],
    };

    public static readonly PropType Set = new("tool_set", "Set of tools", Category.Tools)
    {
        About = "Laid out side by side on a bench or on the ground, for one trade.",
        Eras = [Era.Medieval, Era.Fantasy, Era.Modern], Mounts = [Mount.Surface, Mount.Floor], Size = new(1.0f, 0.06f, 0.62f), Min = new(0.5f, 0.03f, 0.3f), Max = new(2.0f, 0.12f, 1.2f), Budget = 700, Aliases = ["tools"],
        Settings = [Trade, HandTool.Metals, Common.Wood],
        Make = m =>
        {
            var tools = Of(m.Choice("trade"));
            var random = m.Random("laid out");
            // How much of the width and depth a tool takes when it is turned.
            var turned = tools.Select(t => (t.Tool, t.Kind, Turn: MathF.PI / 2 + random.Around(0.09f))).ToArray();
            (float X, float Z) Takes(HandTool t, float turn) { float c = MathF.Abs(MathF.Cos(turn)), s = MathF.Abs(MathF.Sin(turn)); return (t.Length * c + t.Breadth * s, t.Length * s + t.Breadth * c); }
            var room = turned.Select(t => Takes(t.Tool, t.Turn)).ToArray();
            float size = MathF.Min(MathF.Min(m.W * 0.94f / room.Sum(r => r.X), m.D / room.Max(r => r.Z)), m.H / tools.Max(t => t.Tool.Thick)), gap = (m.W - size * room.Sum(r => r.X)) / (tools.Length - 1), x = -m.W / 2;
            for (int i = 0; i < tools.Length; i++)
            {
                float wide = room[i].X * size, free = (m.D - room[i].Z * size) / 2;
                // The heads lie at the back, more or less in one line.
                // From afar nobody misses the smallest.
                if (m.Level < 2 || turned[i].Tool.Length > 0.3f) turned[i].Tool.Lie(m, turned[i].Kind, new(x + wide / 2, 0, -free * random.Between(0.55f, 0.95f)), turned[i].Turn, size);
                x += wide + gap;
            }
        },
    };

    public static readonly PropType Box = new("toolbox", "Toolbox", Category.Tools)
    {
        About = "An open box with a bar to carry it by.",
        Eras = [Era.Medieval, Era.Fantasy, Era.Modern], Mounts = [Mount.Floor, Mount.Surface], Size = new(0.62f, 0.32f, 0.28f), Min = new(0.35f, 0.18f, 0.16f), Max = new(1.2f, 0.65f, 0.55f), Budget = 480, Aliases = ["tool_box"],
        Settings = [Setting.Switch("tools", "Tools in it", true), HandTool.Metals, Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, board = MathF.Min(0.016f, m.D * 0.07f), wall = m.H * 0.46f, bar = m.H * 0.055f, inner = z - board;
            // The two ends rise to the bar. They stand in the plane of X and Y when they are made.
            Maker.Sides(s => m.At(Geo.Place(s * (x - board / 2), 0, 0, MathF.PI / 2), () => m.Always(() => m.Sawn(m.Wood, [(z, 0), (z, wall), (z * 0.30f, m.H), (z * 0.30f, m.H)], board, 0.003f, true))));
            Maker.Sides(s => m.Block(m.Wood, new(-x + board, 0, s > 0 ? inner : -z), new(x - board, wall * 0.94f, s > 0 ? z : -inner), 0.004f, Edges.Top, Faces.Left | Faces.Right | Faces.Bottom, 0));
            m.Block(m.Boards.Shade(0.8f), new(-x + board, 0, -inner), new(x - board, board, inner), 0, Edges.None, Faces.All & ~Faces.Top, 0);
            m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, m.H - bar * 1.6f, 0), () => m.Always(() => m.Lathe(m.Wood.Shade(1.1f), [(bar, -x + board), (bar, x - board)], 6, true)));
            m.Bump(new(-x, 0, -z), new(x, wall, z));
            m.Holds(new(0, board, 0), m.W - board * 2, inner * 2, m.H * 0.8f - board);
            if (!m.On("tools")) return;
            // Hammer and hatchet lean against the two ends, on either side of the bar, and a chisel lies between them.
            float size = MathF.Min((x - board) * 2 / 0.56f, MathF.Min(inner / 0.128f, m.H / 0.30f));
            Lean(CraftTools.Hammer, "claw", 1, -inner * 0.55f, 0.50f);
            Lean(CraftTools.Hatchet, "broad", -1, inner * 0.55f, 0.42f);
            if (m.Level < 2) Lean(CraftTools.Chisel, "wood", 1, 0, 0.30f);

            void Lean(HandTool tool, string kind, int to, float at, float slope) => tool.Stand(m, kind,
                Matrix4x4.CreateRotationZ(slope - MathF.PI / 2) * Matrix4x4.CreateTranslation(-x + board + 0.03f * size, board + 0.018f * size, to * at) * Matrix4x4.CreateRotationY(to > 0 ? 0 : MathF.PI), size);
        },
    };

    public static readonly PropType Barrel = new("tool_barrel", "Barrel of tools", Category.Tools)
    {
        About = "Long tools with their heads up in a cut-down barrel.",
        Eras = [Era.Medieval, Era.Fantasy], Size = new(0.80f, 1.75f, 0.80f), Min = new(0.5f, 1.0f, 0.5f), Max = new(1.4f, 2.4f, 1.4f), Budget = 720,
        Settings = [Setting.Number("tools", "Tools", 4, 1, 4, 1), HandTool.Metals, Casks.Hoops, Common.Wood],
        Make = m =>
        {
            float half = MathF.Min(m.W, m.D) / 2, r = half * 0.66f, h = m.H * 0.36f, foot = r * 0.86f;
            float Radius(float y) => Geo.Lerp(foot, r, y / h);
            m.Lathe(m.Boards, [(foot, 0), (r, h), (r - 0.022f, h), (Radius(h * 0.3f) - 0.03f, h * 0.3f)], 12, true, 50);
            m.Plate(m.Boards.Shade(0.35f), Radius(h * 0.3f) - 0.03f, h * 0.3f, 10);
            if (m.Level < 2) foreach (float t in (float[])[0.08f, 0.76f]) m.Hoop(Casks.HoopFinish(m), Radius(t * h), t * h, Radius((t + 0.11f) * h), (t + 0.11f) * h, 12);
            m.Bump(new(-r, 0, -r), new(r, h, r), true);

            (HandTool Tool, string Kind)[] all = [(FieldTools.Pitchfork, "hay"), (FieldTools.Shovel, "round"), (FieldTools.Hoe, "field"), (FieldTools.Broom, "besom"), (FieldTools.Shovel, "spade"), (FieldTools.Pitchfork, "dung")];
            var random = m.Random("tools");
            int count = Math.Min((int)m.Number("tools"), m.Level == 2 ? 3 : 4), first = (int)(random.Next() * all.Length);
            float bottom = h * 0.3f, size = (m.H - bottom) / 1.70f;
            for (int i = 0; i < count; i++)
            {
                var (tool, kind) = all[(first + i) % all.Length];
                // Each leans on its own corner of the rim, with its broad side outwards.
                float around = MathF.PI / 2 * i + MathF.PI / 4, own = size * random.Between(0.94f, 1), length = tool.Length * own, wide = tool.Breadth * own / 2;
                float reach = half * 1.38f - wide - tool.Thick * own, inner = foot * 0.45f, slope = MathF.Asin(Math.Clamp((MathF.Min(reach, r * 1.25f) - inner) / length, 0, 0.3f));
                var turn = tool.WorksForward ? Matrix4x4.Identity : Matrix4x4.CreateRotationY(-MathF.PI / 2);
                tool.Stand(m, kind, turn * Matrix4x4.CreateRotationX(slope) * Matrix4x4.CreateTranslation(0, bottom, inner) * Matrix4x4.CreateRotationY(around), own);
            }
        },
    };

    public static readonly PropType ChoppingBlock = new("chopping_block", "Chopping block", Category.Tools)
    {
        About = "A stump with an axe in it.",
        Size = new(0.92f, 0.96f, 0.50f), Min = new(0.5f, 0.5f, 0.28f), Max = new(1.7f, 1.6f, 1.0f), Budget = 230, Eras = [Era.Medieval, Era.Fantasy, Era.Modern], Aliases = ["stump"],
        Settings = [Setting.Switch("axe", "Axe in it", true), Setting.Switch("logs", "Split wood", true), HandTool.Metals, Common.Wood],
        Make = m =>
        {
            var random = m.Random("stump");
            bool axe = m.On("axe");
            float r = MathF.Min(m.D * 0.46f, m.W * 0.25f), h = m.H * 0.50f, x = m.W / 2 - r * 1.08f, a = random.Next() * 6;
            var bark = new Finish(Bands.Wood, new(0.62f, 0.54f, 0.48f), Bands.EndGrain);
            if (!axe && !m.On("logs")) x = 0;
            m.At(x, 0, 0, () => m.Always(() => m.Lathe(bark, [(r * 1.06f, 0), (r * 0.92f, h * 0.22f), (r * 0.90f, h)], 11, true, 60, top: true, warp: p => { float f = 1 + 0.035f * MathF.Sin(MathF.Atan2(p.X, p.Z) * 3 + a); return new(p.X * f, p.Y, p.Z * f); })));
            m.Bump(new(x - r, 0, -r), new(x + r, h, r), true);
            m.Holds(new(x, h, 0), r, r, 1);
            if (axe)
            {
                // The edge points down and to the right, the handle up and to the left.
                const float slope = 0.60f;
                float size = MathF.Min(x + m.W / 2 - r * 0.1f, m.H - h) / 0.60f, length = 0.82f * size, reach = 0.21f * size;
                CraftTools.FellingAxe.Stand(m, "felling", Matrix4x4.CreateTranslation(-reach / 2 + 0.030f * size, -length + 0.045f * size, 0) * Matrix4x4.CreateRotationZ(-MathF.PI / 2 - slope) * Matrix4x4.CreateTranslation(x - r * 0.1f, h, 0), size);
            }
            if (!m.On("logs")) return;
            // Two halves of a log beside it.
            float one = MathF.Min(r * 0.42f, m.W * 0.1f), left = -m.W / 2;
            for (int i = 0; i < 2; i++)
            {
                float turn = i == 0 ? 0.5f : -0.35f, long_ = m.D * 0.62f;
                m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Geo.Place(left + one + m.D * 0.16f + i * one * 2.3f, 0, (i - 0.5f) * m.D * 0.12f, turn), () => m.At(0, -long_ / 2, 0, () =>
                    m.Lathe(bark, [(one, 0), (one, long_)], 6, true, top: true, bottom: true, warp: p => p with { Z = MathF.Min(p.Z, 0) * (i == 0 ? 1 : 0.8f) })));
            }
        },
    };

    public static readonly PropType Sawhorse = new("saw_horse", "Saw horse", Category.Tools)
    {
        Size = new(1.1f, 0.74f, 0.62f), Min = new(0.5f, 0.4f, 0.32f), Max = new(2.2f, 1.2f, 1.1f), Budget = 110, Eras = [Era.Medieval, Era.Fantasy, Era.Modern], Aliases = ["sawhorse", "sawbuck", "trestle"],
        Settings = [Setting.Choice("kind", "Kind", new("trestle", "Trestle"), new("buck", "For logs")), Setting.Switch("log", "Log on it", true, "Only on the one for logs"), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, post = Math.Clamp(m.H * 0.085f, 0.04f, 0.09f), end = x * 0.72f;
            bool buck = m.Choice("kind") == "buck";
            if (buck)
            {
                // Two crosses with the log in their forks.
                bool log = m.On("log");
                float top = m.H * 0.92f, cross = m.H * 0.50f;
                Maker.Sides(s =>
                {
                    foreach (int t in (int[])[-1, 1])
                        m.Always(() => m.Beam(m.Wood, new(s * end + t * post * 0.36f, post * 0.3f, t * (z - post * 0.7f)), new(s * end + t * post * 0.36f, top, -t * (z - post * 0.7f) * (top - cross) / cross), Vector3.UnitX, post, post * 0.7f, 0.006f));
                });
                foreach (int t in (int[])[-1, 1]) m.Block(m.Wood, new(-end, cross * 0.42f, t * z * 0.62f - post * 0.25f), new(end, cross * 0.42f + post * 0.8f, t * z * 0.62f + post * 0.25f), 0.005f, Edges.AlongX, Faces.None, 0);
                float r = m.H * 0.12f;
                if (log) m.Always(() => m.Log(new(-x, cross + r * 2.15f, 0), new(x, cross + r * 2.15f, 0), r, 8));
                m.Bump(new(-x, 0, -z), new(x, cross, z));
                return;
            }
            m.Always(() => m.Block(m.Wood, new(-x, m.H - post * 1.5f, -post * 0.75f), new(x, m.H, post * 0.75f), 0.007f, Edges.All, Faces.None, 0));
            foreach (int s in (int[])[-1, 1])
            {
                foreach (int t in (int[])[-1, 1])
                    m.Always(() => m.Beam(m.Wood, new(s * (end + post * 0.8f), post * 0.3f, t * (z - post * 0.5f)), new(s * end, m.H - post * 0.4f, t * post * 0.75f), Vector3.UnitX, post, post * 0.6f, 0.005f));
                float y = m.H * 0.42f, half = Geo.Lerp(z - post * 0.5f, post * 0.75f, y / m.H);
                m.Block(m.Wood, new(s * (end + post * 0.4f) - post * 0.25f, y - post * 0.6f, -half), new(s * (end + post * 0.4f) + post * 0.25f, y + post * 0.6f, half), 0, Edges.None, Faces.Front | Faces.Back, 2);
            }
            m.Holds(new(0, m.H, 0), m.W, post * 1.5f, 1);
        },
    };

    public static readonly PropType Wheelbarrow = new("wheelbarrow", "Wheelbarrow", Category.Tools)
    {
        About = "Its wheel turns. The front with the wheel is at +Z.",
        Size = new(0.66f, 0.66f, 1.6f), Min = new(0.4f, 0.4f, 0.9f), Max = new(1.1f, 1.1f, 2.4f), Budget = 480, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["barrow"],
        Settings = [Setting.Choice("load", "Load", new("empty", "Empty"), new("earth", "Earth", 2), new("hay", "Hay", 2), new("stones", "Stones", 2)), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, wheel = MathF.Min(m.H * 0.32f, m.D * 0.14f), axle = z - wheel, rail = MathF.Min(0.05f, m.W * 0.075f), end = m.H * 0.60f, near = 0.055f + rail;
            // Two poles from the axle to the hands, closer together in front.
            Vector3 Pole(int s, float t) => new(s * Geo.Lerp(near, x - rail * 0.6f, t), Geo.Lerp(wheel, end, t), Geo.Lerp(axle + rail, -z, t));
            Maker.Sides(s => m.Always(() => m.Beam(m.Wood, Pole(s, 0), Pole(s, 0.80f), Vector3.UnitY, rail, rail * 1.2f, 0.006f)));
            Maker.Sides(s => m.Always(() => m.Beam(m.Wood.Shade(1.12f), Pole(s, 0.80f), Pole(s, 1), Vector3.UnitY, rail * 0.8f, rail * 0.8f, 0.010f, Edges.AlongX, Faces.Left)));
            // Legs with a rung between them.
            Maker.Sides(s => m.Always(() => m.Beam(m.Wood, Pole(s, 0.66f) + new Vector3(0, rail * 0.4f, 0), Pole(s, 0.70f) with { Y = 0.010f }, Vector3.UnitX, rail * 0.9f, rail * 0.9f, 0.006f)));
            var rung = Pole(1, 0.68f);
            m.Block(m.Wood, new(-rung.X, m.H * 0.18f, rung.Z - rail * 0.3f), new(rung.X, m.H * 0.18f + rail * 0.9f, rung.Z + rail * 0.3f), hide: Faces.Left | Faces.Right);

            // The tray lies on the poles and opens upwards.
            float t0 = 0.235f, t1 = 0.70f, high = m.H * 0.34f, board = 0.018f;
            Vector3 a = Pole(1, t0), b = Pole(1, t1);
            float lift = rail * 0.6f, wideA = x * 0.52f, wideB = x * 0.62f, topY = m.H;
            Vector3[] low = [new(-wideB, b.Y + lift, b.Z), new(wideB, b.Y + lift, b.Z), new(wideA, a.Y + lift, a.Z), new(-wideA, a.Y + lift, a.Z)];
            Vector3[] up = [new(-x, topY, b.Z - m.D * 0.06f), new(x, topY, b.Z - m.D * 0.06f), new(x * 0.9f, topY - high * 0.1f, a.Z + m.D * 0.09f), new(-x * 0.9f, topY - high * 0.1f, a.Z + m.D * 0.09f)];
            var inside = m.Boards.Shade(0.86f);
            m.Face(m.Boards.Shade(0.6f), low[0], low[1], low[2], low[3]);
            m.Face(inside, low[3], low[2], low[1], low[0]);
            for (int i = 0; i < 4; i++)
            {
                int k = (i + 1) % 4;
                m.Face(m.Boards, low[k], low[i], up[i], up[k]);
                Vector3 In(Vector3 p) => new(p.X - MathF.Sign(p.X) * board, p.Y, p.Z + (p.Z > (a.Z + b.Z) / 2 ? -board : board));
                m.Face(inside, In(low[i]), In(low[k]), In(up[k]), In(up[i]));
                m.Face(m.Wood.Shade(1.1f), up[k], up[i], In(up[i]), In(up[k]));
            }
            Vector3 middle = (low[0] + low[2]) / 2;
            float halfX = x * 0.80f, halfZ = (a.Z - b.Z) / 2 + m.D * 0.03f, level = Geo.Lerp(middle.Y, topY, 0.62f);
            string load = m.Choice("load");
            if (load == "hay") Farm.Heap(m, new(0, level - 0.04f, middle.Z), new(halfX, topY - level + 0.04f, halfZ), 0.7f, 10, (1, 0), (0.8f, 0.6f), (0.35f, 0.95f), (0, 1));
            else if (load is "earth" or "stones")
            {
                m.Always(() => m.Lathe(new(load == "earth" ? Bands.Plaster : Bands.Rubble, load == "earth" ? new(0.38f, 0.27f, 0.19f) : new(0.8f, 0.8f, 0.8f)), [(1, 0), (0.55f, 0.7f), (0, 1)], 9, crease: 80, heap: true, warp: p =>
                {
                    // Round on top, square where it touches the boards.
                    float far = MathF.Sqrt(p.X * p.X + p.Z * p.Z), corner = far < 0.01f ? 1 : Geo.Lerp(1, far / MathF.Max(MathF.Abs(p.X), MathF.Abs(p.Z)), far * 0.75f);
                    return new(p.X * corner * halfX, level + p.Y * (topY - level) * 0.9f, middle.Z + p.Z * corner * halfZ);
                }));
                var random = m.Random("stones");
                if (load == "stones" && m.Level < 2) for (int i = 0; i < 6; i++)
                {
                    float s = m.W * random.Between(0.09f, 0.13f), px = (i % 3 - 1) * halfX * 0.58f + random.Around(0.02f), pz = middle.Z + (i / 3 - 0.5f) * halfZ * 0.95f;
                    m.At(Geo.Place(px, 0, pz, random.Next() * 3), () => m.Hewn(m.Stone, new(-s, level + 0.01f, -s * 0.8f), new(s, MathF.Min(topY, level + s * 1.3f), s * 0.8f), 0.015f, Faces.Bottom, s * 0.12f));
                }
            }

            m.Hinged("wheel", new(0, wheel, axle), Vector3.UnitX, 360, 0, () => m.At(0, wheel, axle, () => Yard.Wheel(m, wheel, 0.05f, 6)));
            m.Bump(new(-x, 0, b.Z - m.D * 0.06f), new(x, topY, z));
            m.Grip("grip", Pole(1, 0.93f), Vector3.UnitZ, Vector3.UnitY);
            m.Grip("support", Pole(-1, 0.93f), Vector3.UnitZ, Vector3.UnitY);
        },
    };

    public static readonly PropType WateringCan = new("watering_can", "Watering can", Category.Tools)
    {
        Size = new(0.56f, 0.38f, 0.21f), Min = new(0.25f, 0.18f, 0.1f), Max = new(1.0f, 0.7f, 0.42f), Budget = 230, Eras = [Era.Medieval, Era.Fantasy], Mounts = [Mount.Floor, Mount.Surface],
        Settings = [Setting.Choice("metal", "Made of", new("iron", "Iron", 0, 0.6f), new("copper", "Copper", 0.35f), new("clay", "Clay", 0, 0.4f))],
        Make = m =>
        {
            var random = m.Random("can");
            string of = m.Choice("metal");
            var f = (of switch { "copper" => new Finish(Bands.Metal, new(0.80f, 0.48f, 0.33f)), "clay" => m.Clay, _ => m.Iron.Shade(1.4f) }).Shade(1 + random.Around(0.07f));
            float r = MathF.Min(m.D / 2, m.W * 0.21f), h = m.H * 0.70f, x = -m.W / 2 + r + m.W * 0.12f, tube = r * 0.13f;
            m.At(x, 0, 0, () =>
            {
                m.Lathe(f, of == "clay" ? [(r * 0.72f, 0), (r, h * 0.42f), (r * 0.86f, h * 0.78f), (r * 0.52f, h), (r * 0.46f, h), (r * 0.40f, h * 0.88f)] : [(r * 0.98f, 0), (r, h * 0.03f), (r * 0.94f, h * 0.80f), (r * 0.62f, h), (r * 0.56f, h), (r * 0.54f, h * 0.88f)], 10, crease: 35);
                m.Plate(Casks.Water, r * 0.55f, h * 0.89f, 8);
                // One handle over the top and back down behind.
                m.Always(() => m.Tube(f, [new(r * 0.45f, h * 0.97f, 0), new(r * 0.20f, m.H - tube, 0), new(-r * 0.55f, m.H - tube, 0), new(-r * 1.3f, h * 0.95f, 0), new(-r * 1.25f, h * 0.55f, 0), new(-r * 0.92f, h * 0.30f, 0)], tube, 5));
            });
            // The spout ends in a rose with holes.
            float rose = r * 0.42f;
            Vector3 root = new(x + r * 0.85f, h * 0.22f, 0), tip = new(m.W / 2 - rose, m.H * 0.88f - rose * 0.4f, 0), way = Vector3.Normalize(tip - root);
            m.Always(() => m.Tube(f, [root, tip], tube * 1.5f, 5, 0.6f));
            m.At(Matrix4x4.CreateRotationZ(MathF.Atan2(way.Y, way.X) - MathF.PI / 2) * Matrix4x4.CreateTranslation(tip), () => m.Always(() => m.Lathe(f.Shade(1.1f), [(tube * 0.8f, -rose * 0.5f), (rose, rose * 0.35f), (rose * 0.94f, rose * 0.5f)], 8, crease: 40, top: true)));
            m.Grip("grip", new(x - r * 0.2f, m.H - tube, 0), Vector3.UnitX, Vector3.UnitX);
        },
    };
}
