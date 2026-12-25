using System.Numerics;

namespace BadProps.Core.Types;

internal static class Yard
{
    public static readonly PropType Well = new("well", "Well", Category.Yard)
    {
        About = "A round wall of stones, and a bucket on a windlass that turns. The roof needs 1.9 m of height.",
        Size = new(2.6f, 2.88f, 1.9f), Min = new(1.0f, 0.6f, 0.8f), Max = new(4.0f, 4.0f, 3.2f), Budget = 420,
        Settings = [Setting.Choice("walls", "Wall", new("stone", "Field stones", 0, 0.7f), new("brick", "Bricks", 0.5f)), Setting.Switch("roof", "Roof", true), Common.Wood],
        Make = m =>
        {
            bool frame = m.H > 1.3f, roof = frame && m.H > 1.9f && m.On("roof");
            float r = MathF.Min(m.D * 0.485f, m.W * 0.36f), wall = MathF.Min(0.85f, m.H * (frame ? 0.42f : 0.9f)), thick = r * 0.26f, cap = 0.09f;
            var stones = m.Choice("walls") == "brick" ? new Finish(Bands.Brick, Vector3.One) : new Finish(Bands.Rubble, m.Stone.Tint);
            const int sides = 14;
            m.Shaft(stones, r * 0.97f, 0, r * 0.95f, wall - cap, sides);
            m.Always(() => m.Lathe(m.Stone, [(r, wall - cap), (r, wall - 0.012f), (r * 0.985f, wall), (r - thick, wall)], sides));
            float water = wall * 0.35f;
            m.Lathe(stones.Shade(0.55f), [(r - thick, wall), (r - thick, water)], sides);
            m.Always(() => m.Plate(Casks.Water with { Tint = new(0.13f, 0.21f, 0.24f) }, r - thick, water, sides));
            m.Bump(new(-r, 0, -r), new(r, wall, r), true);
            if (!frame) return;

            float post = 0.13f, px = r + post * 0.42f, eaves = roof ? m.H * 0.74f : m.H, axle = Geo.Lerp(wall, eaves, 0.62f), drum = 0.075f;
            Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s * px - post / 2, 0, -post / 2), new(s * px + post / 2, eaves, post / 2), 0.014f, Edges.AlongY | Edges.Top, Faces.Bottom, 1)));
            m.Always(() => m.Block(m.Wood, new(-px - post * 0.7f, eaves - 0.13f, -0.045f), new(px + post * 0.7f, eaves - 0.01f, 0.045f), 0.012f, Edges.AlongX, Faces.None, 0));
            if (roof) Roof(m, eaves - 0.02f);

            // The rope hangs down from the drum beside the middle.
            float end = m.W / 2, hang = Geo.Lerp(wall, axle, 0.18f), bx = r * 0.12f, br = MathF.Min(0.15f, (r - thick) * 0.4f), bh = br * 1.7f;
            m.Hinged("windlass", new(0, axle, 0), Vector3.UnitX, 360, 0, () => m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(0, axle, 0), () =>
            {
                m.Always(() => m.Lathe(m.Wood, [(drum, -px + post * 0.3f), (drum, px - post * 0.3f)], 8, true));
                m.Lathe(m.Rope, [(drum + 0.018f, bx - 0.14f), (drum + 0.02f, bx + 0.12f)], 8);
                float arm = MathF.Min(0.30f, (axle - wall) * 0.6f), reach = MathF.Min(end - 0.01f, px + post / 2 + 0.28f);
                m.Tube(m.Iron, [new(0, px - 0.02f, 0), new(0, px + post / 2 + 0.05f, 0), new(arm, px + post / 2 + 0.06f, 0), new(arm, reach, 0)], 0.017f, 4, ends: true);
            }));
            m.Loose("bucket", new(bx, hang + bh, 0), () => m.At(bx, hang, 0, () =>
            {
                m.Lathe(m.Boards, [(br * 0.82f, 0), (br, bh), (br * 0.88f, bh), (br * 0.72f, bh * 0.3f)], 9, true, 50, top: true, bottom: true);
                m.Hoop(m.Iron, br * 0.95f, bh * 0.66f, br * 0.97f, bh * 0.80f, 9, 0.005f);
                if (m.Close) m.At(0, bh * 0.94f, 0, () => m.Bail(m.Iron, br, br * 0.9f, 0.008f, 4));
            }));
            m.Always(() => m.Tube(m.Rope, [new(bx, axle, drum * 0.4f), new(bx, hang + bh + br * 0.8f, 0)], 0.016f, 4));
        },
    };

    /// <summary>Two slopes of boards with a gable at each end.</summary>
    private static void Roof(Maker m, float eaves)
    {
        float x = m.W / 2, z = m.D / 2, thick = 0.05f, over = MathF.Min(0.16f, x * 0.1f), run = MathF.Sqrt(z * z + (m.H - eaves) * (m.H - eaves)), drop = thick * z / run;
        Maker.Sides(s => m.Always(() => m.Block(m.Boards, new(-x, 0, 0), new(x, thick, 1), 0.008f, Edges.None, Faces.Back, 2, p =>
        {
            // Along Z from the ridge down to the eaves.
            float y = Geo.Lerp(m.H - drop * 1.05f, eaves - 0.10f, p.Z) + (p.Y > 0 ? drop : 0);
            return new(p.X, y, s * p.Z * z);
        })));
        float high = m.H - drop * 1.1f, foot = eaves + 0.005f, half = z * (high - foot) / (high - eaves + 0.10f);
        Maker.Sides(s =>
        {
            float gx = s * (x - over);
            Vector3 a = new(gx, foot, half), b = new(gx, foot, -half), c = new(gx, high, 0);
            // Seen from both sides.
            m.Face(m.Boards.Shade(0.9f), s > 0 ? [a, b, c] : [b, a, c]);
            if (m.Close) m.Face(m.Boards.Shade(0.6f), s > 0 ? [b, a, c] : [a, b, c]);
        });
    }

    /// <summary>A wheel with spokes around the X axis, its middle at the origin. Its outer side looks to +X.</summary>
    internal static void Wheel(Maker m, float r, float thick, int spokes)
    {
        const int sides = 13;
        float t = thick / 2, rim = r * 0.86f, tyre = MathF.Min(0.012f, r * 0.025f), hub = MathF.Max(0.05f, r * 0.17f);
        m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2), () =>
        {
            m.Always(() => m.Lathe(m.Iron, m.Level == 2 ? [(r, -t), (r, t)] : [(r - tyre, -t), (r, -t * 0.9f), (r, t * 0.9f), (r - tyre, t)], sides, crease: 60));
            m.Always(() => m.Lathe(m.Wood, m.Level == 2 ? [(r - tyre, t), (rim, t)] : [(r - tyre, t), (rim, t), (rim, -t), (r - tyre, -t)], sides));
            if (m.Level == 2) m.Always(() => m.Lathe(m.Wood, [(rim, -t), (r - tyre, -t)], sides));
            if (m.Level < 2) m.Lathe(m.Wood.Shade(0.85f), [(hub * 0.72f, -thick * 0.95f), (hub, -t * 0.8f), (hub, t * 0.8f), (hub * 0.66f, thick * 1.0f)], 8, true, 60, top: true, bottom: true);
            // From afar two bars right across, which make four spokes.
            int count = m.Level == 2 ? 2 : spokes;
            for (int i = 0; i < count; i++)
            {
                float a = (m.Level == 2 ? MathF.PI : MathF.Tau) * i / count;
                Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a));
                m.Always(() => m.Beam(m.Wood, way * (m.Level == 2 ? -rim : hub * 0.9f), way * (rim + 0.004f), Vector3.UnitY, r * 0.085f, thick * 0.5f, 0, Edges.None, Faces.Left | Faces.Right));
            }
        });
    }

    public static readonly PropType WagonWheel = new("wagon_wheel", "Wagon wheel", Category.Yard)
    {
        About = "It leans to the back.",
        Size = new(1.06f, 1.05f, 0.31f), Min = new(0.3f, 0.3f, 0.1f), Max = new(2.0f, 2.0f, 0.9f), Budget = 330, Aliases = ["cartwheel"], Settings = [Setting.Number("spokes", "Spokes", 10, 6, 14, 2), Common.Wood],
        Make = m =>
        {
            float thick = Math.Clamp(MathF.Min(m.W, m.H) * 0.075f, 0.03f, 0.10f), r = MathF.Min(m.W, m.H) / 2, lean = 0;
            // The angle at which it just fits, hub and all.
            for (int i = 0; i < 4; i++) { lean = MathF.Asin(Math.Clamp((m.D - thick * 1.6f) / (r * 2), 0.02f, 0.45f)); r = MathF.Min(m.W / 2, (m.H - thick * MathF.Sin(lean)) / (2 * MathF.Cos(lean))); }
            float y = r * MathF.Cos(lean) + thick / 2 * MathF.Sin(lean);
            m.At(Matrix4x4.CreateRotationY(-MathF.PI / 2) * Matrix4x4.CreateRotationX(-lean) * Matrix4x4.CreateTranslation(0, y, 0), () => Wheel(m, r, thick, (int)m.Number("spokes")));
        },
    };

    public static readonly PropType Cart = new("cart", "Cart", Category.Yard)
    {
        About = "Two wheels, its shafts to the front and on the ground. The middle of the axle is the middle of the place.",
        Size = new(1.68f, 1.35f, 5.0f), Min = new(0.7f, 0.6f, 1.6f), Max = new(2.6f, 2.4f, 7.0f), Budget = 900,
        Settings = [Setting.Choice("load", "Load", new("hay", "Hay"), new("sacks", "Sacks"), new("empty", "Nothing")), Common.Wood],
        Make = m =>
        {
            string load = m.Choice("load");
            float wheel = MathF.Min(0.10f, m.W * 0.06f), r = MathF.Min(m.H * 0.44f, m.D * 0.13f), track = m.W / 2 - wheel, side = track - wheel * 0.75f, half = m.D * 0.235f, back = -half * 1.05f, front = half * 0.95f;
            float floor = r * 1.18f, wall = MathF.Min(m.H * 0.29f, m.H - floor), board = 0.03f;
            Maker.Sides(s => m.Hinged(s < 0 ? "wheel_left" : "wheel_right", new(s * track, r, 0), Vector3.UnitX, 360, 0, () => m.At(Matrix4x4.CreateRotationY(s > 0 ? 0 : MathF.PI) * Matrix4x4.CreateTranslation(s * track, r, 0), () => Wheel(m, r, wheel, 8))));
            if (m.Level < 2) m.Always(() => m.Block(m.Wood.Shade(0.8f), new(-track, r - 0.04f, -0.04f), new(track, r + 0.04f, 0.04f), 0, Edges.None, Faces.Left | Faces.Right, 0));

            // Floor, sides that lean out a little, and the boards at both ends.
            m.Always(() => m.Block(m.Boards, new(-side + 0.02f, floor - 0.05f, back), new(side - 0.02f, floor, front), 0.008f, Edges.Bottom, Faces.None, 2));
            Maker.Sides(s =>
            {
                if (m.Level < 2) m.Block(m.Wood, new(s * side * 0.55f - 0.035f, r + 0.03f, back + 0.05f), new(s * side * 0.55f + 0.035f, floor - 0.05f, front), 0, Edges.None, Faces.Top, 2);
                m.Always(() => m.Block(m.Boards, new(s > 0 ? side - board : -side, floor - 0.02f, back), new(s > 0 ? side : -side + board, floor + wall, front), 0.007f, Edges.Top, Faces.None, 2, p => p.Y > floor ? p with { X = p.X + s * wheel * 0.3f } : p));
                float z0 = s > 0 ? front - board : back, z1 = s > 0 ? front : back + board;
                m.Always(() => m.Block(m.Boards, new(-side + board, floor, z0), new(side - board, floor + wall * 0.86f, z1), 0.007f, Edges.Top, Faces.Left | Faces.Right | Faces.Bottom, 0));
                // Down to the ground, a little closer together at the end.
                m.Always(() => m.Beam(m.Wood, new(s * side * 0.72f, floor - 0.085f, front * 0.4f), new(s * side * 0.60f, 0.045f, m.D / 2 - 0.012f), Vector3.UnitY, 0.07f, 0.07f, 0.012f, taper: 0.8f));
                if (m.Close) for (int i = 0; i < 2; i++) { float pz = Geo.Lerp(back + 0.12f, front - 0.12f, i); m.Block(m.Wood, new(s > 0 ? side : -side - 0.035f, floor - 0.05f, pz - 0.03f), new(s > 0 ? side + 0.035f : -side, floor + wall * 0.95f, pz + 0.03f), 0, Edges.None, (s > 0 ? Faces.Left : Faces.Right) | Faces.Bottom, 1, p => p.Y > floor ? p with { X = p.X + s * wheel * 0.27f } : p); }
            });
            float bed = front - back, middle = (front + back) / 2, room = side - board;
            if (load == "hay") Farm.Heap(m, new(0, floor, middle), new(room, m.H - floor, bed / 2 - board), 0.8f, 11, (0.90f, 0), (0.98f, 0.40f), (0.82f, 0.74f), (0.42f, 0.96f), (0, 1));
            else if (load == "sacks")
            {
                if (m.Level == 2) m.Block(m.Burlap, new(-room * 0.86f, floor, back + 0.1f), new(room * 0.86f, floor + (m.H - floor) * 0.6f, front - 0.1f), 0, Edges.None, Faces.Bottom);
                // Three beside each other across the cart, and one on top of them.
                var random = m.Random("sacks");
                float high = MathF.Min((m.H - floor) * 0.52f, 0.30f), wide = bed * 0.21f;
                foreach (float z in (float[])[-0.52f, 0, 0.52f]) Stacks.LyingSack(m, random, new(random.Around(room * 0.05f), floor, middle + z * (bed / 2 - board)), new(room * 0.86f, high, wide * 0.80f), random.Chance(0.5f) ? 0 : MathF.PI);
                Stacks.LyingSack(m, random, new(0, floor + high * 0.93f, middle - bed * 0.12f), new(room * 0.78f, high, wide * 0.76f), 0.12f);
            }
            if (load != "hay") m.Face(m.Boards.Shade(0.75f), new(-room, floor + 0.004f, front - board), new(room, floor + 0.004f, front - board), new(room, floor + 0.004f, back + board), new(-room, floor + 0.004f, back + board));
            if (load == "empty") m.Holds(new(0, floor, middle), room * 2, bed - board * 2, m.H);
            m.Bump(new(-m.W / 2, 0, -r), new(m.W / 2, r * 2, r));
            m.Bump(new(-side, r, back), new(side, floor + wall, front));
        },
    };

    public static readonly PropType HitchingRail = new("hitching_rail", "Hitching rail", Category.Yard)
    {
        About = "For tying up horses.",
        Size = new(2.5f, 1.05f, 0.14f), Min = new(0.8f, 0.6f, 0.08f), Max = new(6.0f, 1.5f, 0.4f), Budget = 120, Settings = [Setting.Switch("rings", "Iron rings", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, post = MathF.Min(0.12f, m.D * 0.9f), rail = m.H * 0.80f, thick = post * 0.62f;
            int posts = m.W > 3.2f ? 3 : 2;
            for (int i = 0; i < posts; i++)
            {
                float px = Geo.Lerp(-x + post * 0.9f, x - post * 0.9f, i / (posts - 1f));
                m.Always(() => m.Block(m.Wood, new(px - post / 2, 0, -post / 2), new(px + post / 2, m.H, post / 2), 0.014f, Edges.AlongY | Edges.Top, Faces.Bottom, 1));
            }
            m.Always(() => m.Block(m.Wood.Shade(1.08f), new(-x, rail - thick, -thick / 2), new(x, rail, thick / 2), 0.014f, Edges.AlongX, Faces.None, 0));
            if (m.On("rings")) for (int i = 0; i < 2; i++) m.RingPull(m.Iron, new((i - 0.5f) * x * 0.8f, rail - thick * 0.5f, thick / 2 + 0.002f), MathF.Min(0.045f, (z - thick / 2) * 1.4f));
        },
    };
}
