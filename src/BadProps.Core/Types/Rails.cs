using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Wooden rails and what rolls on them. All pieces fit together: the same gauge and the same height. Those of steel in <see cref="SpaceRails"/> follow the same lines.</summary>
internal static class Rails
{
    /// <summary>The upper side of the rails is this high above the floor, if the place allows it. Carts stand there.</summary>
    internal const float Top = 0.12f;
    private const float RailWide = 0.06f, Beyond = 0.20f;
    internal static readonly Setting Gauge = Setting.Number("gauge", "Gauge", 0.6f, 0.4f, 1.0f, 0.05f, "Metres between the middles of the rails. Give a cart the same");
    private static readonly Setting Iron = Setting.Choice("rails", "Rails", new("wood", "Bare wood", 0, 0.5f), new("strapped", "Iron on top", 0.4f));

    /// <summary>Half the length of a sleeper, which is also how far the middle of the track lies from the side of a curve.</summary>
    private static float Half(float gauge) => gauge / 2 + Beyond;

    private static void Rail(Maker m, float top, params Vector3[] path)
    {
        if (m.Era == Era.SciFi) { SpaceRails.Rail(m, top, path); return; }
        bool iron = m.Choice("rails") == "strapped";
        for (int i = 0; i + 1 < path.Length; i++)
        {
            Vector3 a = path[i] with { Y = top - 0.035f }, b = path[i + 1] with { Y = top - 0.035f };
            var hide = Faces.Bottom | (i > 0 ? Faces.Left : Faces.None) | (i + 2 < path.Length ? Faces.Right : Faces.None);
            m.Always(() => m.Beam(m.Wood.Shade(1.05f), a, b, Vector3.UnitY, RailWide, 0.07f, 0, Edges.None, hide));
            if (iron && m.Level < 2) m.Always(() => m.Strap(m.Iron, [a with { Y = top - 0.007f }, b with { Y = top - 0.007f }], [Vector3.UnitY, Vector3.UnitY], RailWide * 0.8f, 0.007f));
        }
    }

    /// <param name="middle">Of the track, which is not always that of the sleeper.</param>
    private static void Sleeper(Maker m, Vector3 left, Vector3 right, Vector3 middle, float gauge, float top, float shade)
    {
        if (m.Era == Era.SciFi) { SpaceRails.Sleeper(m, left, right, middle, gauge, top, shade); return; }
        float high = top - 0.055f;
        m.Always(() => m.Beam(m.Wood.Shade(shade), left with { Y = high / 2 }, right with { Y = high / 2 }, Vector3.UnitY, 0.13f, high, m.Close ? 0.012f : 0, Edges.AlongX, Faces.Bottom));
    }

    /// <summary>Track along Z. Its sleepers keep their distance over the joint to the next piece.</summary>
    internal static void Straight(Maker m, float x, float back, float front, float gauge, float top, Func<float, float>? longer = null)
    {
        var random = m.Random("sleepers");
        float half = Half(gauge);
        int count = Math.Max(1, (int)MathF.Round((front - back) / 0.6f));
        for (int i = 0; i < count; i++)
        {
            float z = Geo.Lerp(back, front, (i + 0.5f) / count), skew = random.Around(0.03f), shade = random.Between(0.68f, 0.9f), cut = random.Next() * 0.03f, right = x + half - random.Next() * 0.03f;
            if (longer is not null) right = MathF.Max(right, longer(z));
            if (m.Level == 2 && i % 2 == 1) continue;
            Sleeper(m, new(x - half + cut, 0, z - skew), new(right, 0, z + skew), new(x, 0, z), gauge, top, shade);
        }
        Maker.Sides(s => Rail(m, top, new(x + s * gauge / 2, 0, back), new(x + s * gauge / 2, 0, front)));
    }

    /// <summary>A quarter circle from the front to one side, and straight on from its ends to the edge of the place.</summary>
    private static void Curve(Maker m, int side, float gauge, float top, float from)
    {
        float half = Half(gauge), r = MathF.Min(m.W, m.D) - half, x = -side * (m.W / 2 - half), z = -m.D / 2 + half;
        Vector3 On(float a, float off) => new(x + side * (r - (r + off) * MathF.Cos(a)), 0, z + r - (r + off) * MathF.Sin(a));
        int steps = m.Level switch { 0 => 7, 1 => 4, _ => 2 };
        foreach (float off in (float[])[-gauge / 2, gauge / 2])
        {
            List<Vector3> path = [.. Enumerable.Range(0, steps + 1).Select(i => On(MathF.PI / 2 * i / steps, off))];
            if (m.D / 2 - path[0].Z > 0.01f) path.Insert(0, path[0] with { Z = m.D / 2 });
            if (m.W / 2 - side * path[^1].X > 0.01f) path.Add(path[^1] with { X = side * m.W / 2 });
            Rail(m, top, [.. path]);
        }
        var random = m.Random("curve");
        int count = Math.Max(2, (int)MathF.Round(r * MathF.PI / 2 / 0.55f));
        for (int i = 0; i < count; i++)
        {
            float a = MathF.PI / 2 * (i + 0.5f) / count, shade = random.Between(0.68f, 0.9f);
            if (a < from || m.Level == 2 && i % 2 == 1) continue;
            Sleeper(m, On(a, -half), On(a, half - 0.02f), On(a, 0), gauge, top, shade);
        }
        for (float at = z + r + 0.3f; at < m.D / 2 - 0.1f && from == 0; at += 0.6f) Sleeper(m, new(x - half, 0, at), new(x + half, 0, at), new(x, 0, at), gauge, top, 0.8f);
        for (float at = r + 0.3f; at < m.W - half - 0.1f; at += 0.6f) Sleeper(m, new(x + side * at, 0, z - half), new(x + side * at, 0, z + half), new(x + side * at, 0, z), gauge, top, 0.8f);
    }

    internal static float Fit(Maker m, float room) => MathF.Min(m.Number("gauge"), room - Beyond * 2);

    public static readonly PropType Track = new("mine_rails", "Rails", Category.Mining)
    {
        About = "A straight piece of track along its depth. Pieces laid end to end look like one.",
        Size = new(1.0f, 0.12f, 2.4f), Min = new(0.8f, 0.10f, 0.6f), Max = new(1.4f, 0.2f, 4.0f), Budget = 115, Joins = true, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["rails", "track"], Settings = [Gauge, Iron, Common.Wood],
        Make = m =>
        {
            float gauge = Fit(m, m.W), z = m.D / 2;
            Straight(m, 0, -z, z, gauge, m.H);
            Maker.Sides(s => m.Use("track", new(0, m.H, s * z), new(0, 0, s)));
            m.Bump(new(-Half(gauge), 0, -z), new(Half(gauge), m.H, z));
        },
    };

    public static readonly PropType Bend = new("mine_rails_curve", "Rails, curve", Category.Mining)
    {
        About = "A quarter turn from the front to one side.",
        Size = new(2.0f, 0.12f, 2.0f), Min = new(1.3f, 0.10f, 1.3f), Max = new(5.0f, 0.2f, 5.0f), Budget = 310, Joins = true, Eras = [Era.Medieval, Era.Fantasy], For = ("mine_rails", "curve"),
        Settings = [Setting.Choice("side", "Turns to", new("right", "The right"), new("left", "The left", 2)), Gauge, Iron, Common.Wood],
        Make = m =>
        {
            int side = m.Choice("side") == "left" ? -1 : 1;
            float gauge = Fit(m, MathF.Min(m.W, m.D) * 0.62f), half = Half(gauge);
            Curve(m, side, gauge, m.H, 0);
            m.Use("track", new(-side * (m.W / 2 - half), m.H, m.D / 2), Vector3.UnitZ);
            m.Use("track", new(side * m.W / 2, m.H, -m.D / 2 + half), new(side, 0, 0));
            m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, m.H, m.D / 2));
        },
    };

    public static readonly PropType Switch = new("mine_rails_switch", "Rails, switch", Category.Mining)
    {
        About = "A track straight on and another that turns off to one side. The tongue moves.",
        Size = new(2.2f, 0.12f, 2.4f), Min = new(1.4f, 0.10f, 1.4f), Max = new(5.0f, 0.2f, 5.0f), Budget = 370, Joins = true, Eras = [Era.Medieval, Era.Fantasy], For = ("mine_rails", "switch"),
        Settings = [Setting.Choice("side", "Turns to", new("right", "The right"), new("left", "The left", 2)), Gauge, Iron, Common.Wood],
        Make = m =>
        {
            int side = m.Choice("side") == "left" ? -1 : 1;
            float gauge = Fit(m, MathF.Min(m.W, m.D) * 0.62f), half = Half(gauge), z = m.D / 2, x = m.W / 2 - half, r = MathF.Min(m.W, m.D) - half;
            // Long sleepers carry both tracks until they are far enough apart.
            const float apart = 0.85f;
            float centre = -z + half + r, until = centre - r * MathF.Sin(apart);
            float Reach(float at) { float dz = Math.Clamp((centre - at) / r, 0, 1); return MathF.Min(m.W / 2, -x + r - r * MathF.Sqrt(1 - dz * dz) + half); }
            m.At(Matrix4x4.CreateRotationY(side > 0 ? 0 : MathF.PI), () => Straight(m, -x, -z, z, gauge, m.H, at => (side > 0 ? at : -at) > until ? Reach(side > 0 ? at : -at) : float.MinValue));
            Curve(m, side, gauge, m.H - 0.004f, apart);
            // The tongue lies inside the rail that the branch leaves, and turns towards it.
            float tx = -side * x + side * (gauge / 2 - RailWide * 1.15f), length = MathF.Min(0.7f, m.D * 0.3f), back = z - length - 0.06f;
            m.Hinged("tongue", new(tx, m.H - 0.02f, back), new(0, side, 0), 9, 0, () => m.Beam(m.Era == Era.SciFi ? SpaceRails.Steel : m.Iron, new(tx, m.H - 0.02f, back), new(tx, m.H - 0.02f, z - 0.06f), Vector3.UnitY, 0.035f, 0.045f, 0, Edges.None, Faces.Bottom, 0.5f));
            m.Use("track", new(-side * x, m.H, z), Vector3.UnitZ);
            m.Use("track", new(-side * x, m.H, -z), -Vector3.UnitZ);
            m.Use("track", new(side * m.W / 2, m.H, -z + half), new(side, 0, 0));
            m.Bump(new(-m.W / 2, 0, -z), new(m.W / 2, m.H, z));
        },
    };

    public static readonly PropType End = new("mine_rails_end", "Rails, end stop", Category.Mining)
    {
        About = "The track ends at the back, at a beam that stops the carts.",
        Size = new(1.0f, 0.75f, 1.2f), Min = new(0.8f, 0.45f, 0.8f), Max = new(1.4f, 1.3f, 4.0f), Budget = 150, Joins = true, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["buffer_stop"], For = ("mine_rails", "end"), Settings = [Gauge, Iron, Common.Wood],
        Make = m =>
        {
            float gauge = Fit(m, m.W), z = m.D / 2, t = 0.13f, at = -z + MathF.Min(0.42f, m.D * 0.4f), y = m.H - 0.10f;
            Straight(m, 0, at - t, z, gauge, Top);
            Maker.Sides(s =>
            {
                m.Always(() => m.Block(m.Wood, new(s * gauge / 2 - t / 2, 0, at - t), new(s * gauge / 2 + t / 2, m.H, at), 0.012f, Edges.Top | Edges.AlongY, Faces.Bottom, 1));
                Mine.Piece(m, new(s * gauge / 2, 0.05f, -z + 0.07f), new(s * gauge / 2, m.H * 0.72f, at - t * 0.6f), 0.10f, false, 0.9f);
            });
            m.Always(() => m.Block(m.Wood.Shade(1.06f), new(-m.W / 2, y - 0.19f, at), new(m.W / 2, y, at + 0.10f), 0.014f, Edges.Front | Edges.AlongX, Faces.None, 0));
            m.Use("track", new(0, Top, z), Vector3.UnitZ);
            m.Bump(new(-m.W / 2, 0, -z), new(m.W / 2, m.H, at + 0.10f));
        },
    };

    public static readonly PropType Cart = new("mine_cart", "Mine cart", Category.Mining)
    {
        About = "Its wheels turn and fit the rails: the origin goes on top of them, 12 cm above the floor. Tipped over, it lies on its right side with the load in front of it.",
        Size = new(0.85f, 0.95f, 1.3f), Min = new(0.6f, 0.5f, 0.7f), Max = new(2.2f, 1.6f, 2.2f), Budget = 890, Eras = [Era.Medieval, Era.Fantasy], Aliases = ["minecart", "ore_cart"],
        Settings =
        [
            Setting.Choice("state", "State", new("standing", "On its wheels"), new("tipped", "Tipped over", 2)),
            Setting.Choice("load", "Load", new("empty", "Empty"), new("copper", "Copper"), new("tin", "Tin"), new("iron", "Iron"), new("silver", "Silver", 0.7f), new("gold", "Gold", 0.8f), new("coal", "Coal", 2), new("rock", "Plain rock")), Gauge, Common.Wood,
        ],
        Make = m =>
        {
            string load = m.Choice("load");
            if (m.Choice("state") != "tipped") { Body(m, m.Size, load); m.Bump(new(-m.W / 2, 0, -m.D / 2), new(m.W / 2, m.H, m.D / 2)); return; }
            // Lying down, its height goes to the left and its width upwards.
            float wide = m.H, high = MathF.Min(m.W * 0.64f, wide * 1.15f), x = m.W / 2;
            m.At(Matrix4x4.CreateRotationZ(MathF.PI / 2) * Matrix4x4.CreateTranslation(x, wide / 2, 0), () => Body(m, new(wide, high, m.D), "empty"));
            m.Bump(new(x - high, 0, -m.D / 2), new(x, wide, m.D / 2));
            if (load != "empty") Rocks.Pile(m, new(-x + (m.W - high * 0.72f) / 2, 0, m.D * 0.05f), new((m.W - high * 0.72f) / 2, m.H * 0.42f, m.D * 0.42f), load, 13);
        },
    };

    private static void Body(Maker m, Vector3 size, string load)
    {
        float x = size.X / 2, z = size.Z / 2, wheel = Math.Clamp(size.Y * 0.16f, 0.09f, 0.2f), gauge = MathF.Min(m.Number("gauge"), size.X - 0.10f), floor = wheel * 1.75f, rim = load == "empty" ? size.Y : size.Y * 0.87f, axle = z * 0.52f, board = 0.03f, ends = z - 0.05f;
        foreach (int s in (int[])[1, -1])
            m.Hinged(s > 0 ? "wheels_front" : "wheels_back", new(0, wheel, s * axle), Vector3.UnitX, 360, 0, () =>
            {
                if (m.Level < 2) m.Tube(m.Iron, [new(-gauge / 2, wheel, s * axle), new(gauge / 2, wheel, s * axle)], 0.018f, 4);
                Maker.Sides(k => m.At(Matrix4x4.CreateRotationZ(k * MathF.PI / 2) * Matrix4x4.CreateTranslation(k * gauge / 2, wheel, s * axle), () =>
                {
                    // Seen from the middle of the cart: the hub, the flange that keeps it on the rail, and the tread. The turn makes the inside point up.
                    if (m.Level == 2) m.Always(() => m.Lathe(m.Iron, [(wheel, -0.03f), (wheel, 0.03f)], 8, top: true, bottom: true));
                    else m.Always(() => m.Lathe(m.Iron, [(wheel * 0.3f, -0.036f), (wheel, -0.026f), (wheel, 0.018f), (wheel + 0.010f, 0.022f), (wheel + 0.010f, 0.036f)], 10, crease: 30, top: true, bottom: true));
                }));
            });
        // Two beams carry the box. Their ends are the buffers.
        Maker.Sides(s => m.Always(() => m.Block(m.Wood.Shade(0.8f), new(s * x * 0.42f - 0.035f, floor - 0.075f, -z), new(s * x * 0.42f + 0.035f, floor, z), 0.008f, Edges.AlongZ, Faces.None, 2)));

        float low = MathF.Min(x * 0.80f, x - 0.02f), lowZ = ends * 0.90f;
        Vector3[] a = [new(-low, floor, -lowZ), new(low, floor, -lowZ), new(low, floor, lowZ), new(-low, floor, lowZ)], b = [new(-x, rim, -ends), new(x, rim, -ends), new(x, rim, ends), new(-x, rim, ends)];
        var inside = m.Boards.Shade(0.72f);
        m.Face(m.Boards.Shade(0.6f), a[0], a[1], a[2], a[3]);
        if (load == "empty") m.Face(inside, a[3], a[2], a[1], a[0]);
        for (int i = 0; i < 4; i++)
        {
            int k = (i + 1) % 4;
            m.Face(m.Boards, a[k], a[i], b[i], b[k]);
            static Vector3 In(Vector3 p) => new(p.X - MathF.Sign(p.X) * 0.03f, p.Y, p.Z - MathF.Sign(p.Z) * 0.03f);
            if (load == "empty" || m.Close) m.Face(inside, In(a[i]), In(a[k]), In(b[k]), In(b[i]));
            m.Face(m.Iron, b[k], b[i], In(b[i]), In(b[k]));
            // Iron bands around the corners and up the sides.
            Vector3 way = Vector3.Normalize(a[k] - a[i]), out_ = Vector3.Normalize(Vector3.Cross(b[i] - a[i], way) is var n && Vector3.Dot(n, a[i] + a[k]) > 0 ? n : -n);
            foreach (float t in i % 2 == 0 ? (float[])[0.06f, 0.94f] : [0.05f, 0.36f, 0.64f, 0.95f])
                if (m.Level < 2) m.Always(() => m.Strap(m.Iron, [Vector3.Lerp(a[i], a[k], t), Vector3.Lerp(b[i], b[k], t)], [out_, out_], 0.05f, 0.006f));
        }
        if (m.Close) Maker.Sides(s => m.Tube(m.Iron, [new(-0.05f, floor - 0.03f, s * (z - 0.015f)), new(-0.04f, floor - 0.11f, s * (z - 0.012f)), new(0.04f, floor - 0.11f, s * (z - 0.012f)), new(0.05f, floor - 0.03f, s * (z - 0.015f))], 0.010f, 4));
        if (load != "empty") Rocks.Pile(m, new(0, rim - 0.06f, 0), new(x - board, size.Y - rim + 0.06f, ends - board), load, 12, 1, 0.35f);
    }
}
