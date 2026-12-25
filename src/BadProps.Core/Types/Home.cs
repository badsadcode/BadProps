using System.Numerics;

namespace BadProps.Core.Types;

internal static class Home
{
    public static readonly PropType Cradle = new("cradle", "Cradle", Category.Furniture)
    {
        About = "On two rockers, with its head to the back.",
        Size = new(0.64f, 0.60f, 0.84f), Min = new(0.4f, 0.4f, 0.55f), Max = new(0.95f, 1.1f, 1.4f), Budget = 330,
        Settings = [Setting.Switch("hood", "Hood", false), Setting.Switch("bedding", "Bedding", true), Common.Wood, Common.Cloth],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, board = 0.022f, floor = m.H * 0.18f, side = m.H * (m.On("hood") ? 0.60f : 0.68f), low = x * 0.66f, high = x * 0.90f;
            float At(float y) => Geo.Lerp(low, high, (y - floor) / (side - floor));
            // Rockers, round below.
            foreach (float pz in (float[])[-z * 0.62f, z * 0.62f])
                m.Always(() => m.At(0, 0, pz, () => m.Sawn(m.Wood, [(x * 0.30f, 0), (x * 0.68f, m.H * 0.035f), (x, m.H * 0.115f), (x * 0.94f, m.H * 0.16f), (x * 0.60f, floor)], 0.036f, 0.004f, true)));
            // The sides lean outwards.
            Maker.Sides(s => m.Always(() => m.Block(m.Boards, new(s > 0 ? 0 : -board, floor, -z + board), new(s > 0 ? board : 0, side, z - board), 0.006f, Edges.Top, Faces.Bottom | Faces.Front | Faces.Back, 2, p => p with { X = p.X + s * (At(p.Y) - board) })));
            m.Always(() => m.Block(m.Wood.Shade(0.7f), new(-low, floor, -z + board), new(low, floor + 0.02f, z - board), 0, Edges.None, Faces.Front | Faces.Back | Faces.Left | Faces.Right, 2));
            float brow = m.On("hood") ? m.H : m.H * 0.995f, foot = m.H * 0.80f;
            End(-z + board / 2, brow, m.On("hood"));
            End(z - board / 2, foot, false);

            if (m.On("hood"))
            {
                // Boards over the head: two slopes and a flat one between them.
                float deep = m.D * 0.32f;
                Vector2[] roof = [new(At(side) - 0.004f, side - 0.01f), new(high * 0.90f, m.H * 0.80f), new(high * 0.42f, m.H - 0.004f), new(-high * 0.42f, m.H - 0.004f), new(-high * 0.90f, m.H * 0.80f), new(-At(side) + 0.004f, side - 0.01f)];
                for (int i = 0; i < 5; i++)
                {
                    Vector3 a = new(roof[i], -z), b = new(roof[i + 1], -z), d = new(0, 0, deep);
                    Vector3 inwards = Geo.Normal(new Vector3((a.Y - b.Y), b.X - a.X, 0)) * board;
                    if (inwards.Y > 0 || i is 0 or 4 && inwards.X * a.X > 0) inwards = -inwards;
                    m.Always(() => m.Face(m.Boards, a + d, a, b, b + d));
                    m.Always(() => m.Face(m.Boards.Shade(0.6f), b + d + inwards, b + inwards, a + inwards, a + d + inwards));
                    m.Face(m.Wood, a + d, b + d, b + d + inwards, a + d + inwards);
                }
            }
            if (!m.On("bedding")) return;
            float bed = floor + (side - floor) * 0.42f, wide = At(bed) - board - 0.004f, top = MathF.Min(side + 0.02f, bed + m.H * 0.20f);
            m.Use("sleep", new(0, top, 0), Vector3.UnitZ);
            if (m.Level == 2)
            {
                float mid = -z + m.D * 0.32f;
                m.Always(() => m.Face(m.Linen, new(-wide, top, mid), new(wide, top, mid), new(wide, top, -z + board), new(-wide, top, -z + board)));
                m.Always(() => m.Face(m.Cloth, new(-wide, top, z - board), new(wide, top, z - board), new(wide, top, mid), new(-wide, top, mid)));
                return;
            }
            m.Always(() => m.Cushion(m.Linen, new(-wide, bed, -z + board + 0.01f), new(wide, top, -z + m.D * 0.34f), 4, 3));
            m.Always(() => m.Cushion(m.Cloth, new(-wide - 0.01f, bed, -z + m.D * 0.26f), new(wide + 0.01f, top, z - board - 0.005f), 4, 4));

            // A board across the head or the foot, higher in its middle.
            void End(float pz, float to, bool hooded) => m.Always(() => m.At(0, 0, pz, () => m.Sawn(m.Boards,
                hooded ? [(low, floor), (At(side), side), (high * 0.90f, m.H * 0.80f), (high * 0.42f, to - 0.004f)]
                    : [(low, floor), (At(side) + 0.006f, side + 0.015f), (At(side) * 0.80f, Geo.Lerp(side, to, 0.55f)), (x * 0.36f, to)], board, 0.004f, true)));
        },
    };

    public static readonly PropType SpinningWheel = new("spinning_wheel", "Spinning wheel", Category.Household)
    {
        About = "Its wheel turns. The spinner sits in front of it.",
        Size = new(0.90f, 0.94f, 0.50f), Min = new(0.5f, 0.55f, 0.28f), Max = new(1.6f, 1.6f, 0.9f), Budget = 760,
        Settings =
        [
            Setting.Choice("fibre", "On the distaff", new("flax", "Flax"), new("wool", "Wool"), new("nothing", "Nothing", 2)),
            Setting.Number("spokes", "Spokes", 8, 6, 12, 2), Setting.Switch("treadle", "Treadle", true), Common.Wood,
        ],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, thick = MathF.Min(0.05f, m.H * 0.055f), r = MathF.Min(m.H * 0.29f, m.W * 0.29f), hub = x - r - 0.012f, axle = m.H * 0.94f - r, left = -x * 0.86f, right = x * 0.90f;
            // The bench slopes down to the spinner's left hand.
            float Bench(float px) => Geo.Lerp(m.H * 0.40f, m.H * 0.50f, (px + x) / m.W) - r * 0.28f;
            m.Always(() => m.Beam(m.Wood, new(left, Bench(left), 0), new(right, Bench(right), 0), Vector3.UnitY, m.D * 0.30f, thick, 0.008f, Edges.AlongX));
            // One leg on the left and two on the right.
            foreach (var (px, pz) in ((float, float)[])[(left + 0.07f, 0), (right - 0.07f, 1), (right - 0.07f, -1)])
                m.Always(() => m.Beam(m.Wood, new(px, Bench(px) - thick * 0.4f, pz * m.D * 0.09f), new(px + (pz == 0 ? -0.05f : 0.05f), 0.004f, pz * (z - 0.02f)), Vector3.UnitZ, 0.034f, 0.034f, 0.006f, Edges.AlongX, Faces.Left, 0.75f));

            // Two uprights hold the axle.
            float gap = MathF.Min(0.05f, m.D * 0.11f);
            Maker.Sides(s => m.Always(() => m.Beam(m.Wood, new(hub, Bench(hub), s * (gap + 0.012f)), new(hub, axle + 0.04f, s * (gap + 0.012f)), Vector3.UnitZ, 0.030f, 0.022f, 0.005f, Edges.AlongX, Faces.Left)));
            m.Hinged("wheel", new(hub, axle, 0), Vector3.UnitZ, 360, 0, () => m.At(hub, axle, 0, () => Wheel(m, r, gap * 0.9f)));

            // The spindle between two maidens, with the yarn on it.
            float head = left + m.W * 0.17f, spindle = Bench(head) + m.H * 0.22f, reach = m.D * 0.13f;
            m.Always(() => m.Beam(m.Wood, new(head, Bench(head) + thick / 2 + 0.012f, -reach - 0.02f), new(head, Bench(head) + thick / 2 + 0.012f, reach + 0.02f), Vector3.UnitY, 0.034f, 0.026f));
            Maker.Sides(s => m.At(head, Bench(head) + thick / 2 + 0.02f, s * reach, () => m.Lathe(m.Wood, [(0.012f, 0), (0.015f, m.H * 0.09f), (0.010f, m.H * 0.18f), (0.015f, m.H * 0.23f), (0, m.H * 0.25f)], 5, crease: 80)));
            m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(head, spindle, 0), () => m.Always(() => m.Lathe(m.Linen, [(0.010f, -reach), (0.026f, -reach * 0.55f), (0.026f, reach * 0.4f), (0.010f, reach)], 6, crease: 80)));

            // The cord runs around the wheel and the spindle.
            if (m.Close) foreach (var (way, low) in ((float, float)[])[(1, 0.014f), (-1, -0.014f)])
                    m.Tube(m.Rope, [new(head, spindle + low, 0.004f), new(hub - r * 0.30f, axle + way * r * 0.925f, 0.004f)], 0.0035f, 3);

            if (m.On("treadle"))
            {
                float y = m.H * 0.055f;
                m.Block(m.Wood, new(hub - m.W * 0.26f, y, z * 0.05f), new(hub + m.W * 0.10f, y + 0.018f, z * 0.62f), 0.004f, Edges.Top, Faces.None, 0);
                m.Beam(m.Wood, new(hub + m.W * 0.07f, y, z * 0.35f), new(hub, axle - 0.01f, gap + 0.030f), Vector3.UnitZ, 0.012f, 0.012f);
            }

            // The distaff stands at the left end.
            float staff = left + 0.05f, puff = MathF.Min(m.H * 0.095f, staff + x);
            m.At(staff, 0, 0, () =>
            {
                m.Always(() => m.Beam(m.Wood, new(0, Bench(staff), 0), new(0, m.H - 0.004f, 0), Vector3.UnitZ, 0.018f, 0.018f, 0, Edges.None, Faces.Left));
                string fibre = m.Choice("fibre");
                if (fibre == "nothing") return;
                var f = fibre == "flax" ? new Finish(Bands.Hay, new(1, 0.96f, 0.84f)) : new Finish(Bands.Plaster, new(0.96f, 0.92f, 0.84f));
                float low = m.H * 0.70f, tall = m.H * 0.27f;
                (float, float)[] shape = fibre == "flax" ? [(puff * 0.75f, low), (puff, low + tall * 0.30f), (puff * 0.55f, low + tall * 0.75f), (0, low + tall)] : [(puff * 0.35f, low), (puff, low + tall * 0.28f), (puff * 0.85f, low + tall * 0.68f), (0, low + tall * 0.95f)];
                m.Always(() => m.Lathe(f, shape, 8, true, 80, bottom: true));
                if (fibre == "flax") m.Hoop(m.Cloth, puff * 0.86f, low + tall * 0.44f, puff * 0.76f, low + tall * 0.54f, 8);
            });
            m.Use("work", new(-m.W * 0.1f, 0, z + 0.4f), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, m.H * 0.5f, z));
            m.Bump(new(hub - r, axle - r, -0.05f), new(hub + r, axle + r, 0.05f));
        },
    };

    /// <summary>A light wheel around the Z axis, its middle at the origin.</summary>
    private static void Wheel(Maker m, float r, float thick)
    {
        float t = thick / 2, inner = r * 0.87f;
        m.At(Matrix4x4.CreateRotationX(MathF.PI / 2), () =>
        {
            // From afar the inner side is left out, and the rest is in pieces, because a thin ring would be simplified to nothing.
            if (m.Level == 2) foreach (var (a, b) in ((Vector2, Vector2)[])[(new(inner, -t), new(r, -t)), (new(r, -t), new(r, t)), (new(r, t), new(inner, t))]) m.Always(() => m.Lathe(m.Wood, [a, b], 14));
            else m.Lathe(m.Wood, m.Level == 0 ? [(inner, -t), (r, -t), (r * 0.965f, 0), (r, t), (inner, t), (inner, -t)] : [(inner, -t), (r, -t), (r, t), (inner, t), (inner, -t)], 14, crease: 30);
            m.Lathe(m.Wood.Shade(0.85f), [(r * 0.09f, -t * 1.5f), (r * 0.14f, 0), (r * 0.09f, t * 1.5f)], 6, crease: 80, top: true, bottom: true);
            int spokes = m.Level == 2 ? 2 : (int)m.Number("spokes");
            for (int i = 0; i < spokes; i++)
            {
                float a = (m.Level == 2 ? MathF.PI : MathF.Tau) * i / spokes;
                Vector3 way = new(MathF.Sin(a), 0, MathF.Cos(a));
                m.Always(() => m.Beam(m.Wood, way * (m.Level == 2 ? -inner : r * 0.09f), way * (inner + 0.004f), Vector3.UnitY, r * 0.065f, r * 0.065f, 0, Edges.None, Faces.Left | Faces.Right));
            }
        });
    }

    public static readonly PropType Mat = new("floor_mat", "Mat", Category.Household)
    {
        About = "A rug or a mat of straw, for sitting or kneeling on. As large as wanted.",
        Size = new(1.64f, 0.10f, 0.50f), Min = new(0.4f, 0.02f, 0.3f), Max = new(4.0f, 0.3f, 3.0f), Budget = 130, Aliases = ["rug", "carpet"],
        Settings = [Setting.Choice("made", "Made of", new("wool", "Woven wool", 0.2f), new("straw", "Plaited straw", 0, 0.4f)), Setting.Switch("cushion", "Cushion", true), Setting.Switch("fringe", "Fringe", true), Common.Cloth],
        Make = m =>
        {
            bool wool = m.Choice("made") == "wool", fringe = wool && m.On("fringe");
            float x = m.W / 2, z = m.D / 2, y = MathF.Min(0.012f, m.H), knots = fringe ? MathF.Min(0.05f, m.W * 0.04f) : 0, end = x - knots;
            var ground = wool ? m.Cloth : m.Burlap.Shade(1.05f);
            var dark = wool ? m.Cloth.Shade(0.55f) : m.Cloth;
            // Stripes across both ends; the numbers are where they stop.
            (float To, Finish F)[] stripes = [(0.045f, dark), (0.075f, wool ? m.Linen : ground), (0.135f, dark), (0.16f, wool ? m.Linen : ground), (0.84f, ground), (0.865f, wool ? m.Linen : ground), (0.925f, dark), (0.955f, wool ? m.Linen : ground), (1, dark)];
            float from = 0;
            foreach (var (to, f) in m.Level == 2 ? [(0.135f, dark), (0.865f, ground), (1, dark)] : stripes)
            {
                float a = Geo.Lerp(-end, end, from), b = Geo.Lerp(-end, end, to);
                m.Always(() => m.Sheet(f, 1, 1, new(b - a, m.D), (u, v) => new(Geo.Lerp(a, b, u), y, Geo.Lerp(z, -z, v))));
                from = to;
            }
            // The edge, so that it doesn't float.
            if (m.Close)
            {
                m.Face(dark, new(-end, 0, z), new(end, 0, z), new(end, y, z), new(-end, y, z));
                m.Face(dark, new(end, 0, -z), new(-end, 0, -z), new(-end, y, -z), new(end, y, -z));
                Maker.Sides(s => m.Face(dark, new(s * end, 0, s * z), new(s * end, 0, -s * z), new(s * end, y, -s * z), new(s * end, y, s * z)));
                int threads = Math.Clamp((int)(m.D / 0.055f), 5, 16);
                if (fringe) Maker.Sides(s =>
                {
                    for (int i = 0; i < threads; i++)
                    {
                        float a = s * Geo.Lerp(z, -z, i / (float)threads), b = s * Geo.Lerp(z, -z, (i + 1f) / threads);
                        m.Face(m.Linen, new(s * end, y * 0.7f, a), new(s * x, 0.002f, (a + b) / 2), new(s * end, y * 0.7f, b));
                    }
                });
            }
            if (m.On("cushion") && m.H > 0.04f)
            {
                float half = MathF.Min(MathF.Min(0.22f, m.W * 0.3f), m.D * 0.42f);
                m.Always(() => m.Cushion(wool ? m.Linen : m.Cloth, new(-half, y - 0.004f, -half * 0.85f), new(half, m.H, half * 0.85f)));
            }
            m.Use("sit", new(0, m.On("cushion") ? m.H : y, 0), Vector3.UnitZ);
        },
    };

    public static readonly PropType Throne = new("throne", "Throne", Category.Furniture)
    {
        About = "The high seat of a hall, of wood or stone.",
        Size = new(1.0f, 2.06f, 0.84f), Min = new(0.65f, 1.2f, 0.55f), Max = new(1.8f, 3.4f, 1.6f), Budget = 520, Aliases = ["high_seat"],
        Settings =
        [
            Setting.Choice("made", "Made of", new("wood", "Wood"), new("stone", "Stone", 2)), Setting.Switch("step", "Step", true), Setting.Switch("hanging", "Hanging", true, "A cloth on the back"), Setting.Switch("cushion", "Cushion", true),
            Setting.Choice("knobs", "Knobs", new("gold", "Gold", 0.35f), new("iron", "Iron", 0, 0.5f)), Common.Wood, Common.Cloth,
        ],
        Make = m =>
        {
            bool stone = m.Choice("made") == "stone";
            var body = stone ? m.Stone : m.Wood;
            var gold = m.Choice("knobs") == "gold" ? new Finish(Bands.Metal, new(1, 0.78f, 0.28f)) : m.Iron;
            float x = m.W / 2, z = m.D / 2, step = m.On("step") ? MathF.Min(0.13f, m.H * 0.07f) : 0, seat = step + Math.Clamp(m.H * 0.22f, 0.36f, 0.50f), post = stone ? 0.13f : 0.09f, thick = stone ? 0.13f : 0.07f;
            float w = m.On("step") ? x * 0.80f : x - 0.012f, back = -z, front = m.On("step") ? z * 0.62f : z - 0.012f, arm = seat + 0.24f, top = m.H * 0.92f, inner = w - post;
            if (m.On("step")) m.Always(() => m.Block(stone ? m.Stone.Shade(0.92f) : m.Wood, new(-x, 0, -z), new(x, step, z), 0.014f, Edges.Top, Faces.Bottom, 0));
            // The box of the seat.
            m.Always(() => { if (stone) m.Block(body, new(-inner, step, back + thick), new(inner, seat, front - 0.02f), 0.012f, Edges.Top, Faces.Back | Faces.Bottom | Faces.Left | Faces.Right, 0); else m.Panelled(body, new(-inner, step, front - 0.06f), new(inner, seat - 0.035f, front - 0.03f), 0.07f, 0.014f); });
            if (!stone) m.Always(() => m.Block(body, new(-inner, seat - 0.035f, back + thick), new(inner, seat, front), 0.010f, Edges.Front | Edges.Top, Faces.Back | Faces.Left | Faces.Right, 0));
            Maker.Sides(s =>
            {
                float a = s > 0 ? inner : -w, b = s > 0 ? w : -inner;
                // Tall posts at the back, short ones in front, an arm between them.
                m.Always(() => m.Block(body, new(a, step, back), new(b, top, back + post), 0.012f, Edges.AlongY | Edges.Top, Faces.Bottom, 1));
                m.Always(() => m.Block(body, new(a, step, front - post), new(b, arm, front), 0.012f, Edges.AlongY, Faces.Bottom | Faces.Top, 1));
                m.Always(() => m.Block(body, new(a - 0.012f, arm, back + post), new(b + 0.012f, arm + 0.055f, front + 0.012f), 0.012f, Edges.Top | Edges.Front, Faces.Back, 2));
                m.Always(() => m.Block(body.Shade(0.92f), new((a + b) / 2 - 0.02f, step, back + post), new((a + b) / 2 + 0.02f, stone ? arm : seat, front - post), 0, Edges.None, Faces.Front | Faces.Back | Faces.Top | Faces.Bottom, 2));
                float k = post * 0.52f, room = m.H - top;
                m.Always(() => m.At((a + b) / 2, top, back + post / 2, () => m.Lathe(gold, [(k * 0.5f, 0), (k * 0.5f, room * 0.18f), (k, room * 0.52f), (k * 0.6f, room * 0.86f), (0, room)], 7, crease: 80)));
                m.At((a + b) / 2, arm + 0.055f, front - post / 2, () => m.Lathe(gold, [(k * 0.7f, 0), (k * 0.75f, k * 0.6f), (0, k * 1.1f)], 7, crease: 80));
            });

            // The back rises to a point between the posts.
            float shoulder = top - m.H * 0.10f;
            // It ends just before them: corners inside the posts would be shaded as covered.
            m.Always(() => m.At(0, 0, back + thick / 2 + 0.004f, () => m.Sawn(stone ? body : m.Boards, [(inner - 0.001f, step + 0.001f), (inner - 0.001f, shoulder), (inner * 0.62f, shoulder + m.H * 0.055f), (inner * 0.20f, top + m.H * 0.03f)], thick, 0.008f, true)));
            float cloth = back + thick + 0.014f, half = inner * 0.70f, low = seat + 0.10f, high = shoulder - 0.02f;
            if (m.On("hanging"))
            {
                m.Always(() => m.Face(m.Cloth, new(-half, low, cloth), new(0, low - 0.07f, cloth), new(half, low, cloth), new(half, high, cloth), new(-half, high, cloth)));
                m.Block(gold, new(-half - 0.02f, high - 0.012f, cloth - 0.008f), new(half + 0.02f, high + 0.012f, cloth + 0.014f), 0, Edges.None, Faces.Back);
            }
            if (m.On("cushion")) m.Always(() => m.Cushion(m.Cloth, new(-inner + 0.015f, seat - 0.004f, back + thick + 0.02f), new(inner - 0.015f, seat + 0.07f, front - 0.02f)));
            float sit = seat + (m.On("cushion") ? 0.066f : 0);
            m.Use("sit", new(0, sit, (back + thick + front) / 2), Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, step + 0.01f, z));
            m.Bump(new(-w, step, back), new(w, seat, front));
            m.Bump(new(-w, seat, back), new(w, top, back + thick));
            Maker.Sides(s => m.Bump(new(s > 0 ? inner : -w, seat, back + thick), new(s > 0 ? w : -inner, arm + 0.055f, front)));
        },
    };
}
