using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What stands at a shaft and along a gallery: hoists, stages, pumps, light, signs and a place to eat.</summary>
internal static class Pits
{
    private static readonly Era[] Old = [Era.Medieval, Era.Fantasy];

    public static readonly PropType Windlass = new("mine_windlass", "Windlass over a shaft", Category.Mining)
    {
        About = "Stands over a hole in the floor: its collar leaves that open. The drum turns, and rope and bucket are nodes of their own.",
        Size = new(2.0f, 1.45f, 1.4f), Min = new(1.0f, 0.8f, 0.7f), Max = new(4.0f, 2.6f, 3.0f), Budget = 400, Eras = Old, Aliases = ["windlass", "hoist"],
        Settings = [Setting.Switch("collar", "Beams around the hole", true), Setting.Choice("hangs", "On the rope", new("bucket", "Bucket"), new("ore", "Bucket of ore"), new("hook", "Hook", 2)), Common.Wood],
        Make = m =>
        {
            float reach = m.W / 2, z = m.D / 2, crank = MathF.Min(0.30f, m.W * 0.14f), t = Math.Clamp(m.W * 0.06f, 0.07f, 0.16f), px = reach - crank - t / 2, arm = MathF.Min(0.28f, m.H * 0.2f), axle = m.H - arm - 0.02f, drum = Math.Clamp(m.H * 0.065f, 0.05f, 0.12f), collar = m.On("collar") ? t : 0;
            if (collar > 0)
            {
                Maker.Sides(s => m.Always(() => m.Block(m.Wood.Shade(0.85f), new(-px - t / 2, 0, s > 0 ? z - t : -z), new(px + t / 2, t, s > 0 ? z : -z + t), 0.012f, Edges.AlongX, Faces.Bottom, 0)));
                Maker.Sides(s => m.Always(() => m.Block(m.Wood.Shade(0.95f), new(s * px - t / 2, 0, -z + t), new(s * px + t / 2, t * 0.94f, z - t), 0.012f, Edges.AlongZ, Faces.Bottom, 2)));
                Maker.Sides(s => m.Bump(new(-px, 0, s > 0 ? z - t : -z), new(px, t, s > 0 ? z : -z + t)));
            }
            Maker.Sides(s =>
            {
                // Two legs that cross under the axle, which lies in the fork. Leaning, they stand on one edge.
                float edge = t * 0.43f * (z - t + drum * 1.3f) / Vector2.Distance(new(z - t, 0), new(-drum * 1.3f, axle));
                Maker.Sides(k => Mine.Piece(m, new(s * px, collar + edge, k * (z - t)), new(s * px, axle + drum * 1.1f, -k * drum * 1.3f), t * 0.85f, false, k > 0 ? 1 : 0.92f));
                m.Bump(new(s * px - t / 2, 0, -z), new(s * px + t / 2, axle, z));
            });
            float bx = px * 0.1f;
            m.Hinged("windlass", new(0, axle, 0), Vector3.UnitX, 360, 0, () => m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(0, axle, 0), () =>
            {
                m.Always(() => m.Lathe(m.Wood, [(drum, -px - t * 0.6f), (drum, px + t * 0.6f)], 8, true, top: true, bottom: true));
                m.Lathe(m.Rope, [(drum + 0.02f, bx - px * 0.32f), (drum + 0.022f, bx + px * 0.2f)], 8);
                Maker.Sides(s => m.Tube(m.Iron, [new(0, s * (px + t * 0.5f), 0), new(0, s * (px + t * 0.5f + 0.05f), 0), new(s * arm, s * (px + t * 0.5f + 0.06f), 0), new(s * arm, s * (reach - 0.005f), 0)], 0.021f, 4, ends: true));
            }));
            string hangs = m.Choice("hangs");
            float r = MathF.Min(0.17f, z * 0.32f), h = r * 1.8f, low = Geo.Lerp(collar, axle, 0.16f), hook = hangs == "hook" ? low + 0.10f : low + h + r * 0.85f;
            m.Loose("rope", new(bx, axle, 0), () => m.Always(() => m.Tube(m.Rope, [new(bx, axle, drum * 0.7f), new(bx, hook, drum * 0.7f)], 0.016f, 4)));
            m.Loose("bucket", new(bx, hook, drum * 0.7f), () => m.At(bx, low, drum * 0.7f, () =>
            {
                if (hangs == "hook") { m.Tube(m.Iron, [new(0, 0.11f, 0), new(0, 0.05f, 0), new(0.03f, 0.01f, 0), new(0.06f, 0.03f, 0), new(0.06f, 0.06f, 0)], 0.009f, 4); return; }
                m.Always(() => m.Lathe(m.Boards, [(r * 0.80f, 0), (r, h), (r * 0.88f, h), (r * 0.74f, h * 0.3f)], 9, true, 50, top: true, bottom: true));
                foreach (float at in (float[])[0.14f, 0.72f]) m.Hoop(m.Iron, r * Geo.Lerp(0.8f, 1, at), h * at, r * Geo.Lerp(0.8f, 1, at + 0.12f), h * (at + 0.12f), 9);
                m.At(0, h * 0.94f, 0, () => m.Bail(m.Iron, r, r * 0.95f, 0.009f, 4));
                if (hangs == "ore" && m.Level < 2) Rocks.Pile(m, new(0, h * 0.92f, 0), new(r * 0.90f, h * 0.30f, r * 0.90f), "iron", 5);
            }));
            m.Use("work", new(reach - crank * 0.4f, 0, 0), -Vector3.UnitX);
        },
    };

    public static readonly PropType Platform = new("mine_platform", "Platform", Category.Mining)
    {
        About = "A stage of planks to stand on. With a railing, which takes up 0.95 m of its height, it is open to the front.",
        Size = new(2.0f, 2.1f, 1.5f), Min = new(0.8f, 0.3f, 0.6f), Max = new(5.0f, 5.0f, 4.0f), Budget = 500, Eras = Old, Aliases = ["staging", "scaffold"], Settings = [Setting.Switch("railing", "Railing", true), Common.Wood],
        Make = m =>
        {
            bool rail = m.On("railing") && m.H > 1.25f;
            float x = m.W / 2, z = m.D / 2, deck = rail ? m.H - 0.95f : m.H, t = 0.11f, board = 0.04f, under = deck - board, px = x - t / 2 - 0.02f, pz = z - t / 2 - 0.02f;
            Maker.Sides(s =>
            {
                Maker.Sides(k => Mine.Piece(m, new(s * px, 0, k * pz), new(s * px, rail && k < 0 ? m.H : under, k * pz), t, true, 0.95f));
                m.Always(() => m.Block(m.Wood.Shade(0.88f), new(s * px - 0.045f, under - 0.12f, -z), new(s * px + 0.045f, under, z), 0, Edges.None, Faces.Top, 2));
                if (under > 0.7f && m.Level < 2) Mine.Piece(m, new(s * px, under * 0.12f, -pz), new(s * px, under - 0.14f, pz), 0.07f, true, 0.85f);
            });
            if (under > 0.7f) Mine.Piece(m, new(-px, under * 0.14f, -pz), new(px, under - 0.14f, -pz), 0.07f, true, 0.85f);
            int count = m.Level == 0 ? Math.Clamp((int)(m.D / 0.24f), 2, 14) : m.Level == 1 ? 3 : 1;
            var random = m.Random("deck");
            for (int i = 0; i < count; i++)
            {
                float a = Geo.Lerp(-z, z, i / (float)count), b = Geo.Lerp(-z, z, (i + (count > 1 ? 0.95f : 1)) / count), cut = random.Next() * 0.03f;
                m.Always(() => m.Block(m.Wood.Shade(random.Between(0.85f, 1.1f)), new(-x + cut, under, a), new(x - cut, deck, b), 0, Edges.None, Faces.None, 0));
            }
            m.Bump(new(-x, under - 0.12f, -z), new(x, deck, z));
            Maker.Sides(s => Maker.Sides(k => m.Bump(new(s * px - t / 2, 0, k * pz - t / 2), new(s * px + t / 2, under, k * pz + t / 2))));
            m.Holds(new(0, deck, 0), m.W - t * 2, m.D - t * 2, rail ? 3 : 2);
            if (!rail) return;
            Maker.Sides(s =>
            {
                Mine.Piece(m, new(s * px, deck, pz), new(s * px, m.H, pz), t * 0.85f, true, 0.95f);
                foreach (float at in (float[])[0.48f, 0.92f]) Mine.Piece(m, new(s * px, deck + 0.95f * at, -pz), new(s * px, deck + 0.95f * at, pz), 0.06f, true, 1.05f);
                m.Bump(new(s * px - t / 2, deck, -z), new(s * px + t / 2, m.H, z));
            });
            foreach (float at in (float[])[0.48f, 0.92f]) Mine.Piece(m, new(-px, deck + 0.95f * at, -pz), new(px, deck + 0.95f * at, -pz), 0.06f, true, 1.05f);
            m.Bump(new(-x, deck, -z), new(x, m.H, -z + t));
        },
    };

    public static readonly PropType Railing = new("railing", "Railing", Category.Mining)
    {
        About = "Along an edge or a shaft. Pieces next to each other share no post, so they can be laid in a row.",
        Size = new(2.0f, 1.0f, 0.12f), Min = new(0.5f, 0.5f, 0.06f), Max = new(8.0f, 1.5f, 0.3f), Budget = 240, Eras = Old, Aliases = ["handrail"],
        Settings = [Setting.Choice("style", "Between the posts", new("poles", "Poles"), new("rope", "Rope")), Common.Wood],
        Make = m =>
        {
            bool rope = m.Choice("style") == "rope";
            float t = MathF.Min(m.D * 0.9f, 0.11f), x = m.W / 2;
            int bays = Math.Max(1, (int)MathF.Round(m.W / 1.6f));
            float At(int i) => Geo.Lerp(-x + t / 2, x - t / 2, i / (float)bays);
            for (int i = 0; i <= bays; i++) Mine.Piece(m, new(At(i), 0, 0), new(At(i), m.H, 0), t, true, 0.92f + 0.03f * (i % 3));
            foreach (float y in (float[])[0.5f, 0.9f])
                if (!rope) Mine.Piece(m, new(-x, m.H * y, 0), new(x, m.H * y, 0), t * 0.62f, true, 1.06f);
                else for (int i = 0; i < bays; i++)
                    {
                        int k = i;
                        m.Always(() => m.Tube(m.Rope, [.. Enumerable.Range(0, 5).Select(n => new Vector3(Geo.Lerp(At(k), At(k + 1), n / 4f), m.H * (y - 0.09f * MathF.Sin(MathF.PI * n / 4)), 0))], 0.017f, 4));
                    }
            m.Bump(new(-x, 0, -t / 2), new(x, m.H, t / 2));
        },
    };

    /// <summary>An open channel of three boards along Z.</summary>
    private static void Channel(Maker m, float half, float low, float high, float back, float front, bool ends)
    {
        const float board = 0.028f;
        Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s > 0 ? half - board : -half, low, back), new(s > 0 ? half : -half + board, high, front), m.Close ? 0.006f : 0, Edges.Top, Faces.None, 2)));
        m.Always(() => m.Block(m.Wood.Shade(0.8f), new(-half + board, low, back), new(half - board, low + board, front), 0, Edges.None, Faces.Left | Faces.Right, 2));
        if (ends) Maker.Sides(s => m.Block(m.Wood.Shade(0.9f), new(-half + board, low + board, s > 0 ? front - board : back), new(half - board, high - 0.01f, s > 0 ? front : back + board), 0, Edges.None, Faces.Left | Faces.Right | Faces.Bottom, 0));
        if (!m.On("water")) return;
        float y = Geo.Lerp(low + board, high, 0.62f), x = half - board;
        m.Face(Casks.Water, new(-x, y, front), new(x, y, front), new(x, y, back), new(-x, y, back));
    }

    public static readonly PropType Trough = new("drain_trough", "Drain trough", Category.Mining)
    {
        About = "Leads water out of the mine. Open at both ends, so that pieces follow each other; on legs if its place is high enough.",
        Size = new(0.40f, 0.35f, 2.4f), Min = new(0.2f, 0.12f, 0.6f), Max = new(1.0f, 2.0f, 3.6f), Budget = 160, Eras = Old, Aliases = ["launder"], Settings = [Setting.Switch("water", "Water", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, deep = MathF.Min(m.H, MathF.Min(0.24f, m.W * 0.7f)), low = m.H - deep, leg = MathF.Min(0.07f, m.W * 0.2f);
            Channel(m, x - (low > 0.05f ? leg : 0), low, m.H, -z, z, false);
            if (low > 0.05f)
            {
                const int pairs = 2;
                for (int i = 0; i < pairs; i++)
                {
                    float at = Geo.Lerp(-z, z, (i + 0.5f) / pairs);
                    Maker.Sides(s => m.Always(() => m.Block(m.Wood.Shade(0.85f), new(s > 0 ? x - leg : -x, 0, at - leg / 2), new(s > 0 ? x : -x + leg, m.H - 0.02f, at + leg / 2), 0, Edges.None, Faces.Bottom, 1)));
                    m.Block(m.Wood.Shade(0.8f), new(-x + leg, low - 0.04f, at - leg / 2), new(x - leg, low, at + leg / 2), 0, Edges.None, Faces.Left | Faces.Right | Faces.Top, 0);
                }
            }
            m.Bump(new(-x, 0, -z), new(x, m.H, z));
        },
    };

    public static readonly PropType Pump = new("mine_pump", "Pump", Category.Mining)
    {
        About = "A bored log with a lever, and a trough in front that catches the water. The lever moves.",
        Size = new(0.6f, 1.75f, 1.9f), Min = new(0.35f, 1.0f, 1.0f), Max = new(1.4f, 3.2f, 3.4f), Budget = 280, Eras = Old, Aliases = ["pump"], Settings = [Setting.Switch("water", "Water", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, r = MathF.Min(0.14f, m.W * 0.24f), high = m.H * 0.80f, at = -z * 0.08f, spout = MathF.Max(m.H * 0.40f, 0.42f), fork = m.H * 0.94f;
            m.At(0, 0, at, () =>
            {
                m.Always(() => m.Lathe(m.Wood.Shade(0.95f), [(r, 0), (r * 0.94f, high), (r * 0.62f, high), (r * 0.6f, high - 0.12f)], 9, true, 50, top: true));
                foreach (float t in (float[])[0.12f, 0.62f, 0.93f]) m.Hoop(m.Iron, r * (1 - 0.06f * t), high * t, r * (1 - 0.06f * t), high * t + 0.045f, 9, 0.006f);
                // The spout, a smaller log.
                Mine.Piece(m, new(0, spout, r * 0.6f), new(0, spout - 0.04f, z * 0.46f), r * 0.85f, true, 0.85f);
                Maker.Sides(s => m.Always(() => m.Block(m.Wood.Shade(0.9f), new(s * r * 0.5f - 0.018f, high * 0.86f, r * 0.55f), new(s * r * 0.5f + 0.018f, fork + 0.03f, r * 0.55f + 0.08f), 0.006f, Edges.AlongY, Faces.None, 1)));
            });
            float hinge = at + r * 0.55f + 0.04f;
            m.Hinged("lever", new(0, fork, hinge), Vector3.UnitX, 24, 0, () =>
            {
                m.Always(() => m.Beam(m.Wood.Shade(1.1f), new(0, fork + 0.02f, hinge + 0.14f), new(0, fork - m.H * 0.09f, -z), Vector3.UnitY, 0.05f, 0.065f, 0.010f));
                m.Tube(m.Iron, [new(-r * 0.62f, fork, hinge), new(r * 0.62f, fork, hinge)], 0.012f, 4);
            });
            // The rod goes down into the log.
            m.Tube(m.Iron, [new(0, fork - 0.03f, at), new(0, high - 0.1f, at)], 0.013f, 4);
            float front = at + z * 0.30f;
            Channel(m, x, 0, MathF.Min(0.32f, spout * 0.72f), front, z, true);
            if (m.On("water") && m.Level < 2) m.Tube(new(Bands.Glass, new(0.45f, 0.62f, 0.68f)), [new(0, spout - 0.04f, at + z * 0.45f), new(0, spout - 0.08f, at + z * 0.52f), new(0, 0.18f, at + z * 0.56f)], r * 0.22f, 4);
            m.Bump(new(-r, 0, at - r), new(r, high, at + r));
            m.Bump(new(-x, 0, front), new(x, MathF.Min(0.32f, spout * 0.72f), z));
            m.Use("work", new(0, 0, -z), Vector3.UnitZ);
        },
    };

    public static readonly PropType Torch = new("torch", "Torch", Category.Lighting)
    {
        About = "In an iron ring on the wall, or on a stake in the ground. The flame is a node of its own.",
        Mounts = [Mount.Wall, Mount.Floor], Size = new(0.16f, 0.75f, 0.30f), OtherSizes = [(Mount.Floor, new(0.2f, 1.7f, 0.2f))], Min = new(0.08f, 0.35f, 0.08f), Max = new(0.5f, 2.6f, 0.6f), Budget = 210, Eras = Old, Aliases = ["torch_holder"],
        Settings = [Setting.Choice("holds", "Holder", new("burning", "Torch, lit"), new("out", "Torch, out", 2), new("empty", "Empty", 2)), Common.Wood],
        Make = m =>
        {
            string holds = m.Choice("holds");
            bool wall = m.Mount == Mount.Wall;
            float r = MathF.Min(MathF.Min(m.W * 0.36f, 0.055f), m.D * 0.3f), flame = MathF.Min(m.H * 0.36f, 0.30f), bottom = wall ? -m.H / 2 : 0, top = bottom + m.H - (holds == "empty" ? 0 : flame), z = wall ? m.D - r * 1.3f : 0, foot = wall ? MathF.Max(r * 0.8f, z * 0.5f) : 0, head = MathF.Min(0.13f, m.H * 0.18f);
            Vector3 On(float t) => new(0, Geo.Lerp(bottom, top, t), Geo.Lerp(foot, z, t));
            if (wall)
            {
                float ring = 0.56f;
                m.Always(() => m.Block(m.Iron, new(-r * 0.8f, On(0.12f).Y, 0), new(r * 0.8f, On(0.70f).Y, 0.012f), 0.004f, Edges.Front, Faces.Back, 1));
                foreach (float t in (float[])[0.2f, ring])
                {
                    m.Tube(m.Iron, [new(0, On(t).Y - 0.02f, 0.008f), On(t) - new Vector3(0, 0, r * 0.7f)], 0.009f, 4);
                    m.At(On(t).X, On(t).Y, On(t).Z, () => m.Lathe(m.Iron, [(r * 0.80f, -0.016f), (r * 0.86f, 0.016f), (r * 0.62f, 0.016f), (r * 0.62f, -0.016f)], 7, crease: 40));
                }
            }
            if (holds == "empty") { if (!wall) m.Always(() => m.Tube(m.Wood, [On(0), On(1)], r * 0.5f, 6, ends: true)); else m.Tube(m.Iron, [On(0) + new Vector3(0, 0.01f, 0), On(1) - new Vector3(0, 0.01f, 0)], r * 0.2f, 4); return; }
            var tip = On(1);
            m.Always(() => m.Tube(m.Wood, [On(0.004f), On(1 - head / (top - bottom) * 0.8f)], r * 0.52f, 6, ends: true));
            m.At(tip.X, tip.Y - head, tip.Z, () =>
            {
                m.Always(() => m.Lathe(m.Burlap.Shade(holds == "out" ? 0.16f : 0.42f), [(r * 0.55f, 0), (r * 0.95f, head * 0.35f), (r, head * 0.75f), (r * 0.6f, head)], 8, crease: 70, top: true));
                if (m.Close) m.Hoop(m.Iron, r * 0.86f, head * 0.2f, r * 0.96f, head * 0.34f, 8, 0.004f);
            });
            if (holds == "burning") m.Flame("flame", tip - new Vector3(0, 0.03f, 0), flame + 0.03f, 7);
        },
    };

    public static readonly PropType Sign = new("warning_sign", "Warning sign", Category.Mining)
    {
        About = "A picture painted on boards, because few can read.",
        Size = new(0.62f, 1.5f, 0.12f), OtherSizes = [(Mount.Wall, new(0.62f, 0.46f, 0.05f))], Min = new(0.25f, 0.2f, 0.03f), Max = new(1.6f, 2.8f, 0.4f), Budget = 110, Mounts = [Mount.Floor, Mount.Wall], Eras = Old, Aliases = ["sign"],
        Settings = [Setting.Choice("shows", "Shows", new("skull", "Skull"), new("rocks", "Falling rocks"), new("picks", "Crossed picks"), new("arrow", "Arrow"), new("blank", "Nothing", 2)), Common.Wood],
        Make = m =>
        {
            bool wall = m.Mount == Mount.Wall;
            float x = m.W / 2, high = wall ? m.H : MathF.Min(m.H * 0.5f, m.W * 0.74f), low = wall ? -m.H / 2 : m.H - high - 0.04f, board = MathF.Min(0.028f, m.D * 0.4f), post = MathF.Min(0.08f, m.D - board - 0.008f), z = wall ? board : m.D / 2 - 0.008f;
            if (!wall) { m.Always(() => m.Block(m.Wood.Shade(0.85f), new(-post / 2, 0, z - board - post), new(post / 2, m.H, z - board), 0.010f, Edges.AlongY | Edges.Top, Faces.Bottom, 1)); m.Bump(new(-post / 2, 0, -m.D / 2), new(post / 2, m.H, m.D / 2)); }
            var random = m.Random("sign");
            for (int i = 0; i < 3; i++)
            {
                float a = low + high * i / 3, b = low + high * (i + 0.96f) / 3, l = random.Next() * 0.03f * m.W, r = random.Next() * 0.03f * m.W;
                m.Always(() => m.Block(m.Wood.Shade(random.Between(0.85f, 1.05f)), new(-x + l, a, z - board), new(x - r, b, z), 0.004f, Edges.Front, Faces.None, 0));
            }
            if (m.Level == 2) return;
            // Painted shapes in units of half the height of the picture, just in front of the boards.
            float unit = MathF.Min(high * 0.42f, x * 0.8f), y = low + high / 2;
            var white = new Finish(Bands.Plaster, new(0.95f, 0.92f, 0.84f));
            var black = new Finish(Bands.Soot, Vector3.One);
            void Paint(Finish f, float lift, params (float X, float Y)[] shape) => m.Always(() => m.Face(f, [.. shape.Select(p => new Vector3(p.X * unit, y + p.Y * unit, z + lift))]));
            (float, float)[] Round(float cx, float cy, float rx, float ry, int sides) => [.. Enumerable.Range(0, sides).Select(i => { float a = MathF.Tau * i / sides; return (cx + MathF.Cos(a) * rx, cy + MathF.Sin(a) * ry); })];
            switch (m.Choice("shows"))
            {
                case "skull":
                    Paint(white, 0.002f, Round(0, 0.22f, 0.76f, 0.70f, 10));
                    Paint(white, 0.003f, (-0.42f, -0.92f), (0.42f, -0.92f), (0.46f, -0.2f), (-0.46f, -0.2f));
                    foreach (int s in (int[])[-1, 1]) { Paint(black, 0.005f, Round(s * 0.32f, 0.16f, 0.21f, 0.22f, 6)); Paint(black, 0.005f, (s * 0.15f - 0.03f, -0.90f), (s * 0.15f + 0.03f, -0.90f), (s * 0.15f + 0.03f, -0.56f), (s * 0.15f - 0.03f, -0.56f)); }
                    Paint(black, 0.005f, (-0.1f, -0.32f), (0.1f, -0.32f), (0, -0.1f));
                    break;
                case "rocks":
                    Paint(white, 0.002f, (-1.15f, 0.95f), (-1.15f, -0.95f), (-0.35f, -0.95f), (-0.75f, -0.1f), (-0.62f, 0.95f));
                    Paint(white, 0.003f, (-0.1f, 0.45f), (0.22f, 0.35f), (0.36f, 0.62f), (0.12f, 0.88f), (-0.16f, 0.76f));
                    Paint(white, 0.003f, (0.42f, -0.12f), (0.70f, -0.08f), (0.74f, 0.18f), (0.48f, 0.26f), (0.32f, 0.06f));
                    Paint(white, 0.003f, (0.1f, -0.92f), (1.0f, -0.92f), (0.92f, -0.62f), (0.56f, -0.48f), (0.18f, -0.64f));
                    break;
                case "picks":
                    foreach (int s in (int[])[-1, 1])
                        m.At(Matrix4x4.CreateTranslation(0, -y, 0) * Matrix4x4.CreateRotationZ(s * 0.80f) * Matrix4x4.CreateTranslation(0, y, s * 0.001f), () =>
                        {
                            Paint(white, 0.003f, (-0.07f, -1.0f), (0.07f, -1.0f), (0.07f, 0.8f), (-0.07f, 0.8f));
                            Paint(white, 0.003f, (0, 0.62f), (0.28f, 0.56f), (0.50f, 0.36f), (0.32f, 0.74f), (0, 0.86f));
                            Paint(white, 0.003f, (0, 0.62f), (0, 0.86f), (-0.32f, 0.74f), (-0.50f, 0.36f), (-0.28f, 0.56f));
                        });
                    break;
                case "arrow":
                    int way = random.Chance(0.5f) ? 1 : -1;
                    (float, float)[] shaft = [(-1.05f, -0.2f), (0.2f, -0.2f), (0.2f, 0.2f), (-1.05f, 0.2f)], tip = [(0.15f, -0.62f), (1.05f, 0), (0.15f, 0.62f)];
                    // Turned half around rather than mirrored, so that it keeps facing the front.
                    m.At(Matrix4x4.CreateTranslation(0, -y, 0) * Matrix4x4.CreateRotationZ(way > 0 ? 0 : MathF.PI) * Matrix4x4.CreateTranslation(0, y, 0), () => { Paint(white, 0.002f, shaft); Paint(white, 0.003f, tip); });
                    break;
            }
        },
    };

    public static readonly PropType Rest = new("miners_rest", "Miners' rest", Category.Mining)
    {
        About = "A board on two blocks with bread, a jug and a candle, and stumps to sit on in front of it.",
        Size = new(1.5f, 0.85f, 1.2f), Min = new(0.8f, 0.5f, 0.7f), Max = new(2.6f, 1.2f, 2.0f), Budget = 400, Eras = Old, Aliases = ["lunch_corner"], Settings = [Setting.Switch("lit", "Candle lit", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, top = MathF.Min(0.62f, m.H * 0.68f), deep = MathF.Min(0.5f, m.D * 0.42f), mid = -z + deep / 2, board = 0.05f, small = MathF.Min(1, deep / 0.46f);
            var random = m.Random("rest");
            Maker.Sides(s =>
            {
                float bx = s * x * 0.62f, half = MathF.Min(0.19f, deep * 0.4f);
                m.Always(() => m.Hewn(m.Stone, new(bx - half, 0, mid - half), new(bx + half, top - board, mid + half), 0.02f, Faces.Bottom | Faces.Top, 0.010f));
            });
            Maker.Sides(s => m.Always(() => m.Block(m.Wood.Shade(s > 0 ? 1.05f : 0.95f), new(-x + random.Next() * 0.04f, top - board, s > 0 ? mid + 0.006f : -z), new(x - random.Next() * 0.04f, top, s > 0 ? mid + deep / 2 : mid - 0.006f), 0.007f, Edges.AlongX, Faces.None, 0)));
            m.Bump(new(-x, 0, -z), new(x, top, -z + deep));
            float room = m.H - top;
            m.Pot(m.Clay, new(-x * 0.62f, top, mid - deep * 0.08f), 0.075f * small, MathF.Min(0.21f, room), Tableware.Pitcher, 8, 1, 0.3f, random.Next() * 6);
            m.Loaf(new(-x * 0.12f, top, mid + deep * 0.05f), 0.10f * small, 0.4f);
            m.Bowl(m.Wood, new(x * 0.28f, top, mid + deep * 0.12f), 0.085f * small, 0.06f, new(Bands.Clay, new(0.62f, 0.42f, 0.26f)), 8);
            float candle = MathF.Min(0.10f, room * 0.45f);
            Vector3 light = new(x * 0.74f, top, mid - deep * 0.15f);
            m.Candle(light, candle, 0.022f, 6);
            if (m.On("lit")) m.Flame("flame", light + new Vector3(0, candle + 0.005f, 0), MathF.Min(0.07f, room * 0.4f), 3.5f);
            int seats = m.W > 1.15f ? 2 : 1;
            for (int i = 0; i < seats; i++)
            {
                float r = MathF.Min(0.17f, (m.D - deep) * 0.36f), sx = seats == 1 ? 0 : (i == 0 ? -1 : 1) * x * 0.5f + random.Around(0.06f), sz = z - r * 1.08f, high = MathF.Min(0.42f, m.H * 0.5f) * random.Between(0.9f, 1);
                m.At(sx, 0, sz, () => m.Always(() => m.Lathe(new(Bands.Wood, m.Wood.Tint * 0.72f, Bands.EndGrain), [(r * 1.04f, 0), (r * 0.95f, high)], 9, true, top: true)));
                m.Bump(new(sx - r, 0, sz - r), new(sx + r, high, sz + r), true);
                m.Use("sit", new(sx, high, sz), -Vector3.UnitZ);
            }
        },
    };
}
