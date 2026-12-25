using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>What is inside a mill.</summary>
internal static class Mill
{
    private static readonly Finish Grain = new(Bands.Burlap, new(1, 0.86f, 0.58f)), Meal = new(Bands.Plaster, Vector3.One);

    public static readonly PropType Millworks = new("millworks", "Millworks", Category.Workshop)
    {
        About = "Grain runs from the hopper between the stones, and meal comes out in front. The axle of the water wheel comes in from the back.",
        Size = new(1.9f, 2.17f, 1.6f), Min = new(1.2f, 1.5f, 1.05f), Max = new(3.0f, 3.2f, 2.6f), Budget = 1300,
        Settings =
        [
            Setting.Choice("below", "Below", new("gears", "Gears"), new("boards", "Boarded up", 0.4f)),
            Setting.Choice("stones", "Stones", new("bare", "Bare", 0, 0.55f), new("cased", "In a casing", 0.4f)),
            Setting.Choice("meal", "Meal into", new("bin", "A bin"), new("sack", "A sack")),
            Setting.Number("grain", "Grain", 0.75f, 0, 1, 0.05f, "How full the hopper is"), Common.Wood,
        ],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, floor = m.H * 0.55f, thick = 0.05f, beam = Math.Clamp(m.W * 0.075f, 0.08f, 0.17f), post = beam;
            // The platform leaves room in front for the meal.
            float front = z - m.D * 0.21f, back = -z, middle = (front + back) / 2, under = floor - thick, low = under - beam;
            float r = MathF.Min((front - back) / 2 - 0.05f, x * 0.68f), px = x - 0.03f - post / 2, fz = front - 0.03f - post / 2, bz = back + 0.03f + post / 2;

            Frame(m, x, px, bz, fz, back, front, floor, thick, beam, post);
            bool boards = m.Choice("below") == "boards";
            if (boards)
            {
                float g = post * 0.25f;
                var inside = m.Level == 2 ? Faces.Back : Faces.None;
                m.Always(() => m.Block(m.Boards, new(-px + post / 2, 0, fz - g), new(px - post / 2, low, fz + g), 0, Edges.None, Faces.All & ~(Faces.Front | Faces.Back) | inside, 1));
                Maker.Sides(s => m.Always(() => m.Block(m.Boards, new(s * px - g, 0, bz + post / 2), new(s * px + g, low, fz - post / 2), 0, Edges.None, Faces.All & ~(Faces.Left | Faces.Right), 1)));
            }
            // From afar it is dark in there.
            else if (m.Level < 2) Gears(m, middle, bz, px, post, low, under);

            float top = floor + m.H * 0.16f;
            Stones(m, middle, r, floor, top, m.Choice("stones") == "cased");
            Hopper(m, middle, r, top, MathF.Min(front - back, m.W) * 0.31f);
            Spout(m, x, z, middle, r, front, floor);

            m.Use("work", new(-m.W * 0.15f, 0, z + 0.35f), -Vector3.UnitZ);
            m.Bump(new(-x, 0, back), new(x, floor, front));
            m.Bump(new(-r, floor, middle - r), new(r, top, middle + r), true);
        },
    };

    /// <summary>Four posts with beams and braces, strong enough for two stones.</summary>
    private static void Frame(Maker m, float x, float px, float bz, float fz, float back, float front, float floor, float thick, float beam, float post)
    {
        float under = floor - thick, low = under - beam, h = post / 2, brace = MathF.Min(low * 0.3f, px * 0.45f);
        m.Planking(new(-x, under, back), new(x, floor, front), 0, 2, Math.Clamp((int)MathF.Round((front - back) / 0.22f), 3, 8), 0.008f, Edges.Top);
        foreach (float pz in (float[])[bz, fz])
        {
            m.Always(() => m.Block(m.Wood, new(-x + 0.03f, low, pz - h), new(x - 0.03f, under, pz + h), 0.012f, Edges.Bottom, Faces.Top, 0));
            Maker.Sides(s =>
            {
                m.Always(() => m.Block(m.Wood, new(s * px - h, 0, pz - h), new(s * px + h, low, pz + h), 0.012f, Edges.AlongY, Faces.Bottom | Faces.Top, 1));
                if (pz == fz) m.Beam(m.Wood, new(s * (px - h), low - brace, pz), new(s * (px - h - brace), low, pz), Vector3.UnitZ, post * 0.55f, post * 0.6f, 0.008f, Edges.AlongX, Faces.Left | Faces.Right);
            });
        }
        Maker.Sides(s => m.Block(m.Wood, new(s * px - h, low, bz + h), new(s * px + h, under, fz - h), 0.012f, Edges.Bottom, Faces.Top | Faces.Front | Faces.Back, 2));
    }

    /// <summary>The upright wheel on the axle of the water wheel turns a small lantern wheel, which carries the upper stone.</summary>
    private static void Gears(Maker m, float middle, float bz, float px, float post, float low, float under)
    {
        float lantern = MathF.Min(low * 0.15f, (middle - bz) * 0.26f), cog = lantern * 0.42f, t = MathF.Min(0.045f, cog * 0.8f), at = middle - lantern - cog * 0.8f - t;
        float r = MathF.Min(low * 0.41f, px - post), axle = r + low * 0.06f, mesh = axle + r * 0.90f, tall = r * 0.42f, foot = mesh - tall / 2;
        // The axle lies on a sill and ends in front of it.
        float sill = at + t + 0.01f, log = r * 0.17f;
        m.Always(() => m.Block(m.Wood, new(-px + post * 0.4f, axle - log - post * 0.8f, sill), new(px - post * 0.4f, axle - log, sill + post * 0.8f), 0.01f, Edges.AlongX, Faces.Left | Faces.Right, 0));
        // Another one carries the spindle, and a broad post on each side carries both.
        float bridge = foot - 0.03f;
        Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s * px - post * 0.4f, 0, sill - 0.01f), new(s * px + post * 0.4f, low, middle + post * 0.35f + 0.01f), 0, Edges.None, Faces.Bottom | Faces.Top, 1)));
        m.Always(() => m.Block(m.Wood, new(-px + post * 0.4f, bridge - post * 0.6f, middle - post * 0.35f), new(px - post * 0.4f, bridge, middle + post * 0.35f), 0.01f, Edges.AlongX, Faces.Left | Faces.Right, 0));

        m.Hinged("wheel", new(0, axle, at), Vector3.UnitZ, 360, 0, () => m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(0, axle, at), () =>
        {
            float inner = r * 0.80f, back = -m.D / 2 - at, end = sill - at + post * 0.8f + 0.03f;
            m.Always(() => m.Lathe(m.Wood, [(inner, -t), (r, -t), (r, t), (inner, t), (inner, -t)], 16, crease: 30));
            m.Always(() => m.Lathe(m.Wood.Shade(0.9f), [(log, back), (log, end)], 8, true, 50, top: true));
            m.Hoop(m.Iron, log, end - 0.05f, log, end - 0.015f, 8);
            // Aslant, so that the beams in front do not hide them.
            for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * (i + 0.5f)), () => m.Always(() => m.Block(m.Wood, new(log * 0.92f, -t * 0.7f, -r * 0.075f), new(inner, t * 0.7f, r * 0.075f), 0.006f, Edges.AlongX, Faces.Left | Faces.Right, 0)));
            const int cogs = 16;
            if (m.Close) for (int i = 0; i < cogs; i++)
                    m.At(Matrix4x4.CreateRotationY(MathF.Tau * i / cogs), () => m.Block(m.Wood.Shade(1.15f), new(r * 0.86f, t, -r * 0.05f), new(r * 0.95f, t + cog, r * 0.05f), 0, Edges.None, Faces.Bottom, 1));
        }));

        m.Hinged("spindle", new(0, mesh, middle), Vector3.UnitY, 360, 0, () => m.At(0, 0, middle, () =>
        {
            float disc = 0.018f;
            foreach (float y in (float[])[foot, foot + tall - disc]) m.Lathe(m.Wood, [(lantern, y), (lantern, y + disc)], 10, top: true, bottom: true);
            for (int i = 0; i < 8; i++)
                {
                    float a = MathF.Tau * i / 8;
                    Vector3 p = new(MathF.Sin(a) * lantern * 0.82f, foot + disc, MathF.Cos(a) * lantern * 0.82f);
                    m.Tube(m.Wood.Shade(1.15f), [p, p with { Y = foot + tall - disc }], lantern * 0.13f, 3);
                }
            m.Always(() => m.Tube(m.Iron, [new(0, foot + tall, 0), new(0, under, 0)], 0.022f, 5));
            m.Tube(m.Iron, [new(0, bridge, 0), new(0, foot, 0)], 0.022f, 5);
        }));
    }

    private static void Stones(Maker m, float middle, float r, float floor, float top, bool cased) => m.At(0, 0, middle, () =>
    {
        const int sides = 16;
        float h = top - floor, eye = r * 0.17f;
        if (m.Level == 2)
        {
            m.Always(() => m.Lathe(cased ? m.Boards : m.Stone, [(r * 0.97f, floor), (r * 0.97f, top)], sides, true));
            m.Always(() => m.Lathe(cased ? m.Boards : m.Stone, [(r * 0.97f, top), (0, top)], sides, heap: true));
            return;
        }
        if (cased)
        {
            m.Always(() => m.Lathe(m.Boards, [(r, floor), (r * 0.985f, top - 0.012f)], sides, true));
            m.Always(() => m.Lathe(m.Boards.Shade(0.95f), [(r * 0.985f, top - 0.012f), (r * 0.965f, top), (eye, top)], sides, crease: 50, heap: true));
            m.Lathe(m.Boards.Shade(0.45f), [(eye, top), (eye, top - 0.05f), (0, top - 0.05f)], 10);
            foreach (float t in (float[])[0.12f, 0.72f]) m.Hoop(m.Iron, r * Geo.Lerp(1, 0.985f, t), floor + h * t, r * Geo.Lerp(1, 0.985f, t + 0.13f), floor + h * (t + 0.13f), sides, 0.005f);
            return;
        }
        float split = floor + h * 0.44f, gap = 0.014f, small = r * 0.90f;
        // The lower stone lies still in a ring of boards that catches the meal.
        m.Always(() => m.Lathe(m.Boards, [(r, floor), (r, floor + h * 0.34f), (r * 0.955f, floor + h * 0.34f), (r * 0.955f, floor + h * 0.12f)], sides, crease: 30));
        m.Lathe(Meal, [(r * 0.955f, floor + h * 0.14f), (small, floor + h * 0.20f)], sides, heap: true);
        m.Always(() => m.Lathe(m.Stone.Shade(0.85f), [(small, floor + h * 0.12f), (small, split - gap), (small * 0.965f, split - gap)], sides));
        m.Hinged("stone", new(0, split, 0), Vector3.UnitY, 360, 0, () =>
        {
            float b = 0.012f;
            m.Always(() => m.Lathe(m.Stone, [(small * 0.965f, split), (small, split + b), (small, top - b), (small - b, top), (eye, top - 0.004f)], sides, crease: 50));
            m.Lathe(m.Stone.Shade(0.5f), [(eye, top - 0.004f), (eye, split), (0, split)], 10);
            m.Hoop(m.Iron, small, split + h * 0.18f, small, split + h * 0.32f, sides, 0.005f);
            // The iron across the eye hangs the stone on its spindle.
            m.Block(m.Iron, new(-eye, top - 0.05f, -0.025f), new(eye, top - 0.025f, 0.025f), 0, Edges.None, Faces.Left | Faces.Right, 0);
        });
    });

    /// <summary>A funnel of boards on a stand, with a small shoe below it that shakes the grain into the eye of the stone.</summary>
    private static void Hopper(Maker m, float middle, float r, float top, float half) => m.At(0, 0, middle, () =>
    {
        float low = Geo.Lerp(top, m.H, 0.30f), narrow = half * 0.20f, stand = r * 0.58f, wood = Math.Clamp(r * 0.085f, 0.03f, 0.075f), rim = 0.022f, board = 0.02f, high = m.H - 0.004f;
        // The stand holds it where it is as wide as the stand.
        float hold = Geo.Lerp(low, high, Math.Clamp((stand - wood / 2 - narrow) / (half - narrow), 0.3f, 0.85f));
        Maker.Sides(s => Maker.Sides(t => m.Always(() => m.Block(m.Wood, new(s * stand - wood / 2, top, t * stand - wood / 2), new(s * stand + wood / 2, hold, t * stand + wood / 2), 0.006f, Edges.AlongY | Edges.Top, Faces.Bottom, 1))));
        Maker.Sides(s =>
        {
            m.Block(m.Wood, new(-stand + wood / 2, hold - wood, s * stand - wood * 0.4f), new(stand - wood / 2, hold - 0.004f, s * stand + wood * 0.4f), 0.005f, Edges.AlongX, Faces.Left | Faces.Right, 0);
            m.Block(m.Wood, new(s * stand - wood * 0.4f, hold - wood, -stand + wood / 2), new(s * stand + wood * 0.4f, hold - 0.004f, stand - wood / 2), 0.005f, Edges.AlongX, Faces.Front | Faces.Back, 2);
        });

        m.Always(() => m.Hood(m.Boards, new(0, low, 0), new(narrow * 2), new(0, high, 0), new(half * 2), true));
        float full = m.Number("grain"), level = Geo.Lerp(low, high, 0.10f + 0.80f * full), inner = half - board, wide = Geo.Lerp(narrow, half, 0.10f + 0.80f * full) - board;
        for (int i = 0; i < 4; i++)
            m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () =>
            {
                m.Always(() => m.Face(m.Boards.Shade(0.8f), new(-wide, level, -wide), new(wide, level, -wide), new(inner, high, -inner), new(-inner, high, -inner)));
                if (m.Level < 2) m.Always(() => m.Face(m.Wood, new(-half, high, half), new(half, high, half), new(inner, high, inner), new(-inner, high, inner)));
                // A batten around the outside of the rim.
                m.Block(m.Wood, new(-half, high - rim * 2, half - 0.012f), new(half, m.H, half + 0.010f), 0.004f, Edges.Front, Faces.None, 0);
            });
        m.Always(() => m.Face(full > 0.02f ? Grain : m.Boards.Shade(0.5f), new(-wide, level, wide), new(wide, level, wide), new(wide, level, -wide), new(-wide, level, -wide)));
        if (full > 0.02f) m.Lathe(Grain, [(1, 0), (0.5f, 0.6f), (0, 1)], 8, crease: 90, heap: true, warp: p => new(p.X * wide * 0.85f, level + p.Y * MathF.Min(wide * 0.25f, high - level), p.Z * wide * 0.85f));

        // The shoe hangs a little askew, and the iron rod from the stone knocks against it.
        float shoe = low - 0.012f, deep = MathF.Min(0.06f, (low - top) * 0.4f);
        m.Block(m.Boards, new(-narrow * 1.25f, shoe - deep, -narrow * 1.5f), new(narrow * 1.25f, shoe, narrow * 1.9f), 0.005f, Edges.Bottom, Faces.None, 2, p => p.Z > 0 && p.Y < shoe - deep / 2 ? p with { Y = p.Y + deep * 0.4f } : p);
        m.Tube(m.Iron, [new(0, top - 0.03f, 0), new(0, shoe - deep * 0.8f, 0)], 0.012f, 4);
    });

    /// <summary>A spout from the stones over the edge of the platform, a sleeve of linen, and what the meal falls into.</summary>
    private static void Spout(Maker m, float x, float z, float middle, float r, float front, float floor)
    {
        float room = z - front, cx = x * 0.42f, half = MathF.Min(0.09f, room * 0.3f), from = middle + MathF.Sqrt(MathF.Max(r * r - (cx - half) * (cx - half), 0)) - 0.02f, centre = front + room * 0.52f, to = centre + half * 0.95f, tall = half * 0.9f;
        float binTop = floor * 0.40f;
        m.Always(() => m.Block(m.Boards, new(cx - half, floor + 0.004f, from), new(cx + half, floor + 0.004f + tall, to), 0.006f, Edges.Top, Faces.Back, 2, p => p.Z > front ? p with { Y = p.Y - tall * 0.05f } : p));
        bool sack = m.Choice("meal") == "sack";
        float sackTop = floor * 0.5f, end = sack ? sackTop * 0.93f : binTop + 0.01f, sleeve = half * 0.85f;
        m.At(cx, 0, centre, () => m.Always(() => m.Lathe(m.Linen, [(sleeve * 0.75f, end), (sleeve * 0.62f, Geo.Lerp(end, floor, 0.45f)), (sleeve, floor)], 7, true, 80, warp: p => p.Y < floor - 0.01f ? new(p.X + 0.01f * MathF.Sin(p.Y * 14), p.Y, p.Z) : p)));
        if (sack)
        {
            float wide = room * 0.52f;
            m.At(cx, 0, centre - room * 0.02f, () => m.Always(() => Storage.Sack(m, MathF.Min(wide, 0.24f), sackTop, 2, "flour")));
            return;
        }
        float left = cx - m.W * 0.17f, right = MathF.Min(cx + m.W * 0.17f, x - 0.02f), a = front + 0.012f, b = z - 0.004f, board = 0.024f, level = binTop - 0.05f;
        if (m.Level == 2) m.Always(() => m.Block(m.Boards, new(left, 0, a), new(right, level, b), 0, Edges.None, Faces.Bottom | Faces.Top, 0));
        else Maker.Sides(s =>
        {
            m.Always(() => m.Block(m.Boards, new(left, 0, s > 0 ? b - board : a), new(right, binTop, s > 0 ? b : a + board), 0.005f, Edges.Top, Faces.Bottom, 0));
            m.Always(() => m.Block(m.Boards, new(s > 0 ? right - board : left, 0, a + board), new(s > 0 ? right : left + board, binTop, b - board), 0.005f, Edges.Top, Faces.Bottom | Faces.Front | Faces.Back, 2));
        });
        float rim = m.Level == 2 ? 0 : board;
        m.Always(() => m.Face(Meal, new(left + rim, level, b - rim), new(right - rim, level, b - rim), new(right - rim, level, a + rim), new(left + rim, level, a + rim)));
        if (m.Level < 2) m.At(cx, level, centre, () => m.Lathe(Meal, [(1, 0), (0.45f, 0.6f), (0, 1)], 8, crease: 90, heap: true, warp: p => new(p.X * (right - left) * 0.36f, p.Y * 0.045f, p.Z * (b - a - board * 2) * 0.46f)));
        m.Bump(new(left, 0, a), new(right, binTop, b));
    }
}
