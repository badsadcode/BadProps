using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What holds up a mine of the space age, and what lights it.</summary>
internal static class SpaceMine
{
    static readonly Setting Lamp = Setting.Choice("light", "Light", new("white", "White"), new("amber", "Amber", 2), new("red", "Red", 2), new("green", "Green", 2), new("blue", "Blue", 2));

    /// <summary>
    /// A steel beam along a line in the XY plane, with a broad flange on both sides of a web. Its pieces meet at an angle, without gaps.
    /// </summary>
    static void Girder(Maker m, Finish f, float tall, float deep, params Vector2[] line)
    {
        for (int i = 0; i + 1 < line.Length; i++)
        {
            Vector2 a = line[i], way = line[i + 1] - a;
            float length = way.Length(), angle = MathF.Atan2(way.Y, way.X);
            // How much the ends lean, for a cut halfway to the next piece.
            float Lean(int k) { if (k <= 0 || k >= line.Length - 1) return 0; Vector2 p = line[k] - line[k - 1], q = line[k + 1] - line[k]; return MathF.Tan((MathF.Atan2(p.X * q.Y - p.Y * q.X, Vector2.Dot(p, q))) / 2); }
            float from = Lean(i), to = Lean(i + 1);
            Vector3 Cut(Vector3 p) => p with { X = p.X + (p.X < length / 2 ? p.Y * from : -p.Y * to) };
            bool first = i == 0, last = i == line.Length - 2;
            Faces ends = (first ? 0 : Faces.Left) | (last ? 0 : Faces.Right);
            m.At(Matrix4x4.CreateRotationZ(angle) * Matrix4x4.CreateTranslation(a.X, a.Y, 0), () => m.Always(() =>
            {
                float t = tall / 2, z = deep / 2, flange = tall * 0.26f;
                if (m.Level == 2) { m.Box(f, 0, -t, -z, length, t, z, 0, ends, Cut); return; }
                m.Box(f, 0, t - flange, -z, length, t, z, 0, ends, Cut);
                m.Box(f, 0, -t, -z, length, -t + flange, z, 0, ends, Cut);
                m.Box(f.Shade(0.7f), 0, -t + flange, -z * 0.45f, length, t - flange, z * 0.45f, 0, Faces.Left | Faces.Right | Faces.Top | Faces.Bottom, Cut);
            }));
        }
    }

    /// <summary>Boxes to bump into along a line. What slants gets several.</summary>
    static void Solid(Maker m, float tall, float deep, params Vector2[] line)
    {
        for (int i = 0; i + 1 < line.Length; i++)
        {
            Vector2 a = line[i], b = line[i + 1], d = Vector2.Abs(b - a);
            int n = MathF.Min(d.X, d.Y) < 0.12f ? 1 : Math.Clamp((int)MathF.Ceiling(MathF.Min(d.X, d.Y) / 0.4f), 1, 5);
            Vector2 wide = new(d.Y > d.X ? tall / 2 : 0, d.Y > d.X ? 0 : tall / 2);
            for (int k = 0; k < n; k++)
            {
                Vector2 p = Vector2.Lerp(a, b, k / (float)n), q = Vector2.Lerp(a, b, (k + 1f) / n), low = Vector2.Min(p, q) - wide, high = Vector2.Max(p, q) + wide;
                m.Bump(new(low.X, MathF.Max(0, low.Y), -deep / 2), new(high.X, high.Y, deep / 2));
            }
        }
    }

    public static readonly PropType Support = Type("scifi_mine_support", "Mine support, sci-fi", Category.Mining, V(3, 2.8f, 0.3f), 330, "A frame or an arch of broad steel beams for a gallery. One walks through along Z. It can be bent by the rock, or broken.",
        [Setting.Choice("shape", "Shape", new("frame", "Frame"), new("arch", "Arch", 2)), Setting.Choice("state", "State", new("intact", "Intact"), new("bent", "Bent", 2), new("broken", "Broken", 2))], m =>
    {
        // Wider galleries get thicker beams.
        float t = Math.Clamp((m.W + m.H) * 0.035f, 0.13f, 0.30f), deep = m.D * 0.86f, off = t / 2 + 0.020f, x = m.W / 2 - off, h = m.H - off, foot = 0.07f;
        bool arch = m.Choice("shape") == "arch"; string state = m.Choice("state");
        Finish hull = Hull(m), frame = Frame(m).Shade(1.25f), trim = Trim(m), steel = frame.Shade(0.8f);
        static Vector2 P(float x, float y) => new(x, y);
        // The line from the left foot over the top to the right one. A half of an arch has three pieces above its post.
        float rise = MathF.Min(m.W * 0.42f, m.H * 0.55f);
        Vector2[] half = arch ? [.. Enumerable.Range(0, 4).Select(i => { float a = MathF.PI / 2 * i / 3; return P(MathF.Cos(a) * x, h - rise + MathF.Sin(a) * rise); })] : [P(x, h), P(0, h)];
        Vector2[] left = [P(-x, foot), .. half.Select(p => p with { X = -p.X })], right = [.. half.Reverse(), P(x, foot)];
        float sag = m.H * (0.07f + 0.05f * m.Random("sag").Next()), push = m.W * (0.05f + 0.03f * m.Random("push").Next());
        if (state == "bent")
        {
            // The rock came down right of the middle and from the right side.
            Vector2 Bend(Vector2 p)
            {
                float above = Math.Clamp((p.Y - m.H * 0.5f) / (m.H * 0.5f), 0, 1), near = MathF.Max(0, 1 - MathF.Abs(p.X - x * 0.15f) / (x * 1.1f));
                return new(p.X - (p.X > x * 0.5f ? push * 0.5f * above : 0), p.Y - sag * above * near);
            }
            if (!arch) { left = [P(-x, foot), P(-x, h), P(-x * 0.45f, h)]; right = [P(-x * 0.45f, h), P(x * 0.2f, h), P(x, h), P(x - push, m.H * 0.48f), P(x, foot)]; }
            else right = [.. half.Reverse(), P(x - push, m.H * 0.34f), P(x, foot)];
            left = [.. left.Select(Bend)]; right = [.. right.Select(Bend)];
        }
        Vector2[] stump = [], fallen = [];
        if (state == "broken")
        {
            // The left side stands with a piece of the top. The right post has snapped, and the rest leans and lies there.
            left = arch ? [.. left.Take(3), Vector2.Lerp(left[2], left[3], 0.7f)] : [P(-x, foot), P(-x, h), P(-x * 0.30f, h - sag * 0.3f), P(-x * 0.06f, h - sag * 1.3f)];
            stump = [P(x, foot), P(x, m.H * 0.24f), P(x - push * 0.7f, m.H * 0.36f)];
            right = [P(x * 0.16f, off), P(x * 0.60f, m.H * 0.30f), P(x * 0.80f, m.H * 0.60f)];
            fallen = [P(-x * 0.62f, off), P(-x * 0.04f, off)];
        }
        void Beam(string name, Finish f, Vector2[] line) { m.Lump(name, 2, () => Girder(m, f, t, deep, line)); Solid(m, t, deep, line); }
        if (state == "broken") { Beam("side_left", frame, left); Beam("stump", frame, stump); Beam("rest", frame, right); Beam("fallen", steel, fallen); }
        else if (m.Broken) { Beam("side_left", frame, left); Beam("side_right", frame, right); }
        else Beam("beam", frame, [.. left, .. right.Skip(1)]);
        // Feet, and a plate with the owner's stripe around each post at the height of a hand.
        Maker.Sides(s => m.Lump(s < 0 ? "foot_left" : "foot_right", 0.5f, () =>
        {
            float outer = s * m.W / 2, low = MathF.Min(1.0f, m.H * (arch ? 0.24f : 0.36f));
            m.Always(() => m.Box(hull.Shade(0.75f), outer, 0, -m.D / 2, s * (m.W / 2 - t * 1.9f), foot, m.D / 2, 0, Faces.Bottom));
            if (m.Level < 2 && !m.Broken && !(state != "intact" && s > 0)) m.Always(() => m.Box(Warning(m), s * (x + t / 2 + 0.008f), low, -deep / 2 - 0.008f, s * (x - t / 2 - 0.008f), low + m.H * 0.13f, deep / 2 + 0.008f, 0, Faces.None));
        }));
        // Plates where the beams are joined: in the corners of a frame, at the joints of an arch.
        m.Lump("plates", 1, () => Maker.Sides(s =>
        {
            if (state == "broken" && s > 0) return;
            if (arch)
            {
                var side = s < 0 ? left : [.. right.Reverse()];
                for (int i = 1; i < (m.Level == 2 ? 2 : 3); i++)
                {
                    int at = i + (state == "bent" && s > 0 ? 1 : 0); if (at + 1 >= side.Length) break;
                    Vector2 p = side[at], way = Vector2.Normalize(side[at + 1] - side[at - 1]);
                    m.At(Matrix4x4.CreateRotationZ(MathF.Atan2(way.Y, way.X)) * Matrix4x4.CreateTranslation(p.X, p.Y, 0), () => m.Always(() => m.Box(i == 1 ? trim : hull, -t * 0.75f, -t / 2 - 0.012f, -m.D / 2, t * 0.75f, t / 2 + 0.008f, m.D / 2, m.Close ? 0.01f : 0)));
                }
                return;
            }
            // A knee of three corners on the front and the back, thick enough to be seen from the side.
            float reach = MathF.Min(m.W * 0.17f, m.H * 0.2f) + t, top = m.H - 0.006f, edge = m.W / 2 - 0.006f - (state == "bent" && s > 0 ? push * 0.5f : 0);
            m.Always(() => m.Box(hull, s * edge, top - reach, -deep / 2 - 0.012f, s * (edge - reach), top, deep / 2 + 0.012f, 0, Faces.None, p =>
            {
                bool inner = s * p.X < edge - reach / 2;
                return inner && p.Y < top - reach / 2 ? new(s * (edge - t * 1.1f), top - reach + 0.001f, p.Z) : inner ? p : p;
            }));
            if (m.Close) m.Always(() => m.Box(trim, s * (edge - reach * 0.18f), top - reach * 0.42f, -deep / 2 - 0.02f, s * (edge - reach * 0.46f), top - reach * 0.18f, deep / 2 + 0.02f, 0));
        }));
        m.Weighs(45 * (m.W + m.H * 2), Material.Metal, @fixed: true);
    }, breaks: true, min: V(1.4f, 1.6f, 0.12f), max: V(7, 5.5f, 0.8f), @for: ("mine_support", "scifi"));

    public static readonly PropType Junction = Type("scifi_mine_junction", "Mine junction, sci-fi", Category.Mining, V(3, 2.8f, 3), 620, "Four posts and a roof of beams where galleries meet. Sides without a gallery are closed with plates.",
        [Setting.Choice("shape", "Shape", new("crossing", "Crossing"), new("branch", "Branch", 2), new("corner", "Corner", 2))], m =>
    {
        float t = Math.Clamp((m.W + m.H) * 0.035f, 0.13f, 0.30f), x = m.W / 2, z = m.D / 2, h = m.H, p = t * 1.25f;
        Finish hull = Hull(m), frame = Frame(m).Shade(1.25f), trim = Trim(m);
        string shape = m.Choice("shape");
        Maker.Sides(s => m.Lump(s < 0 ? "posts_left" : "posts_right", 2, () =>
        {
            foreach (int d in (int[])[-1, 1])
            {
                m.Always(() => m.Box(frame, s * (x - 0.014f), 0.06f, d * (z - 0.014f), s * (x - p), h - t, d * (z - p), m.Close ? 0.02f : 0, Faces.Top | Faces.Bottom));
                m.Always(() => m.Box(hull.Shade(0.75f), s * x, 0, d * z, s * (x - p * 1.5f), 0.07f, d * (z - p * 1.5f), 0, Faces.Bottom));
                if (m.Level < 2) m.Always(() => m.Box(Warning(m), s * (x - 0.006f), MathF.Min(1, h * 0.36f), d * (z - 0.006f), s * (x - p - 0.008f), MathF.Min(1, h * 0.36f) + h * 0.13f, d * (z - p - 0.008f)));
                m.Bump(new(MathF.Min(s * x, s * (x - p)), 0, MathF.Min(d * z, d * (z - p))), new(MathF.Max(s * x, s * (x - p)), h, MathF.Max(d * z, d * (z - p))));
            }
        }));
        m.Lump("roof", 3, () =>
        {
            Maker.Sides(s => m.Always(() => m.Box(frame, -x + 0.006f, h - t, s * (z - 0.006f), x - 0.006f, h - 0.004f, s * (z - p), 0)));
            Maker.Sides(s => m.Always(() => m.Box(frame, s * (x - 0.006f), h - t, -z + p, s * (x - p), h - 0.004f, z - p, 0, Faces.Front | Faces.Back)));
            // Plates carry the rock between two beams.
            m.Always(() => m.Box(frame.Shade(0.8f), -t / 2, h - t * 0.9f, -z + p, t / 2, h - t * 0.25f, z - p, 0, Faces.Front | Faces.Back));
            for (int i = 0; i < 4; i++) { float a = Geo.Lerp(-z + p, z - p, i / 4f) + 0.02f, b = Geo.Lerp(-z + p, z - p, (i + 1) / 4f) - 0.02f; if (m.Level == 2 && i > 0) break; if (m.Level == 2) b = z - p; m.Always(() => m.Box(hull.Shade(0.8f - 0.06f * (i % 2)), -x + p, h - t * 0.25f, a, x - p, h - 0.01f, b, 0, Faces.Left | Faces.Right)); }
            if (!m.Broken) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () =>
            {
                // A knee beside every post.
                float wide = i % 2 == 0 ? x : z, far = i % 2 == 0 ? z : x, r = MathF.Min(wide, h) * 0.22f;
                if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(trim, s * (wide - p), h - t - r, far - p * 0.75f, s * (wide - p - r), h - t, far - p * 0.35f, 0, Faces.Top, q => s * q.X < wide - p - r / 2 && q.Y < h - t - r / 2 ? q with { X = s * (wide - p - 0.01f) } : q)));
            });
        });
        // The back is closed for a branch, and the left too for a corner.
        void Closed(string name, float turn, float wide, float far) => m.Lump(name, 1.5f, () => m.At(Matrix4x4.CreateRotationY(turn), () =>
        {
            for (int i = 0; i < 3; i++) { float y0 = Geo.Lerp(0.07f, h - t, i / 3f) + 0.03f, y1 = Geo.Lerp(0.07f, h - t, (i + 1) / 3f) - 0.03f; m.Always(() => m.Box(hull.Shade(0.86f - 0.07f * (i % 2)), -wide + p * 0.8f, y0, far - p * 0.62f, wide - p * 0.8f, y1, far - p * 0.38f, m.Close ? 0.01f : 0)); }
            m.Bump(new(-wide, 0, far - p * 0.7f), new(wide, h - t, far - p * 0.3f));
        }));
        if (shape != "crossing") Closed("wall_back", MathF.PI, x, z);
        if (shape == "corner") Closed("wall_left", -MathF.PI / 2, z, x);
        m.Bump(new(-x, h - t, -z), new(x, h, z));
        m.Weighs(60 * (m.W + m.D + m.H * 2), Material.Metal, @fixed: true);
    }, breaks: true, min: V(1.4f, 1.6f, 1.4f), max: V(7, 5.5f, 7), @for: ("mine_junction", "scifi"));

    public static readonly PropType WallLamp = Type("wall_lamp", "Wall lamp", Category.Lighting, V(0.46f, 0.30f, 0.20f), 260, "Thick glass behind two bars, under a hood.", [Lamp, Lit], m =>
    {
        // On a wall the middle of its height is at 0.
        float x = m.W / 2, y = m.H / 2, d = m.D, end = x * 0.24f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        m.Always(() => m.Box(frame, -x, -y, 0, x, y, d * 0.24f, m.Level < 2 ? 0.014f : 0, Faces.Back));
        m.Lamp("lamp", V(-x + end, -y * 0.56f, d * 0.2f), V(x - end, y * 0.52f, d * 0.74f), m.Choice("light"), m.On("lit"), 7);
        Maker.Sides(s => m.Always(() => m.Box(hull, s * x * 0.96f, -y * 0.74f, d * 0.2f, s * (x - end), y * 0.74f, d * 0.86f, m.Level < 2 ? 0.014f : 0, Faces.Back)));
        m.Always(() => m.Box(hull, -x * 0.96f, y * 0.56f, d * 0.2f, x * 0.96f, y * 0.92f, d, m.Close ? 0.012f : 0, Faces.Back, p => p.Z > d * 0.5f ? p with { Y = p.Y - y * 0.14f } : p));
        if (m.Level < 2) foreach (float at in (float[])[-0.30f, 0.14f]) m.Always(() => m.Box(frame, -x + end, y * at - 0.009f, d * 0.76f, x - end, y * at + 0.009f, d * 0.84f, 0, Faces.Left | Faces.Right));
        if (m.Close)
        {
            m.Always(() => m.Box(trim, -x * 0.5f, -y * 0.90f, d * 0.22f, x * 0.5f, -y * 0.68f, d * 0.30f, 0, Faces.Back));
            m.Always(() => m.Rod(Maker.Rubber, 0.012f, new(x * 0.7f, y * 0.9f, d * 0.12f), new(x * 0.7f, y - 0.012f, d * 0.12f)));
        }
        m.Weighs(4, Material.Metal, @fixed: true, hazard: Hazard.Electric);
    }, mounts: [Mount.Wall], max: V(1.4f, 0.7f, 0.5f));

    public static readonly PropType CageLamp = Type("cage_lamp", "Cage lamp", Category.Lighting, V(0.34f, 0.9f, 0.34f), 300, "It hangs from a ceiling on a cable. What hangs is a node that swings.", [Lamp, Lit], m =>
    {
        // Below a ceiling the top is at 0. The lamp keeps its shape; the cable takes up the rest.
        float a = MathF.Min(m.W, m.D) / 2, r = a / 0.924f, tall = MathF.Min(a * 2.3f, m.H * 0.72f), low = -m.H, top = low + tall, glass0 = low + tall * 0.12f, glass1 = low + tall * 0.62f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        int light = Array.IndexOf(["red", "green", "blue", "amber", "white"], m.Choice("light"));
        var color = Bands.SignalColor(light);
        m.Always(() => m.Box(frame, -a * 0.42f, -0.05f, -a * 0.42f, a * 0.42f, 0, a * 0.42f, m.Close ? 0.01f : 0, Faces.Top));
        m.Hinged("swing", new(0, -0.05f, 0), Vector3.UnitZ, 20, 0, () =>
        {
            m.Always(() => m.Box(Maker.Rubber, -0.013f, top - 0.01f, -0.013f, 0.013f, -0.04f, 0.013f, 0, Faces.Top | Faces.Bottom));
            // A wide hat with the lamp below it.
            m.Always(() => m.Lathe(hull, [(r * 0.62f, glass1), (r, glass1 + tall * 0.03f), (r * 0.98f, glass1 + tall * 0.10f), (r * 0.40f, low + tall * 0.90f)], 8, facets: true, top: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false));
            m.Always(() => m.Box(trim, -a * 0.20f, low + tall * 0.88f, -a * 0.20f, a * 0.20f, top, a * 0.20f));
            m.Always(() => m.Lathe(Maker.Pvc(color.X * 0.45f + 0.05f, color.Y * 0.45f + 0.05f, color.Z * 0.45f + 0.05f), [(r * 0.50f, glass0), (r * 0.50f, glass1 + 0.004f)], 8, facets: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false));
            if (m.On("lit")) m.Glowing("lamp", new(0, (glass0 + glass1) / 2, 0), () =>
            {
                m.At(Matrix4x4.CreateRotationY(MathF.PI / 8), () => GlowingDrum(m, r * 0.51f, glass0 - 0.002f, glass1 + 0.002f, 8, light));
                // Most people look at it from below.
                float s = a * 0.36f; m.Picture(new(Bands.Signal, Vector3.One), new(-s, glass0 - 0.004f, -s), new(s * 2, 0, 0), new(0, 0, s * 2), light / 5f + 0.04f, light / 5f + 0.16f);
            });
            // Four bars in the corners of a square, and a ring around them.
            if (m.Level < 2) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i + MathF.PI / 4), () =>
            {
                float o = a * 0.90f, w = 0.011f;
                m.Always(() => m.Box(frame, -w, low, o - w * 2, w, glass1 + tall * 0.02f, o, 0, Faces.Top));
                m.Always(() => m.Box(frame, -w, low, 0, w, low + w * 2, o - w * 2, 0, Faces.Back | Faces.Front));
            });
            if (m.Level < 2) for (int i = 0; i < 4; i++) m.At(Matrix4x4.CreateRotationY(MathF.PI / 2 * i), () =>
            {
                float q = a * 0.90f * 0.7071f - 0.008f, y = Geo.Lerp(low, glass1, 0.5f);
                m.Always(() => m.Box(frame, -q, y, q - 0.014f, q, y + 0.022f, q, 0, Faces.Left | Faces.Right));
            });
            m.Shine("light", new(0, (glass0 + glass1) / 2, 0), m.On("lit") ? color : default, m.On("lit") ? 8 : 0);
            m.Bump(new(-a, low, -a), new(a, top, a), round: true, moves: true);
        });
        m.Weighs(3, Material.Metal, hazard: Hazard.Electric);
    }, mounts: [Mount.Ceiling], max: V(1, 4, 1));

    public static readonly PropType WorkLight = Type("work_light", "Work light", Category.Lighting, V(1, 1.9f, 1), 380, "One strong lamp on three legs, with a battery below. The head turns and tilts.", [Setting.Number("tilt", "Tilt", 10, 0, 50, 1), Lamp, Lit], m =>
    {
        float a = MathF.Min(m.W, m.D) / 2, h = m.H, hub = h * 0.50f, neck = h * 0.72f, y = h * 0.86f, tall = h - y - 0.02f;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m);
        for (int i = 0; i < 3; i++) m.Lump("leg_" + (i + 1), 1, () => m.At(Matrix4x4.CreateRotationY(MathF.Tau / 3 * i), () =>
        {
            m.Always(() => m.Beam(frame, new(0, 0.05f, a * 0.90f), new(0, hub, 0.05f), Vector3.UnitX, 0.045f, 0.045f));
            m.Always(() => m.Box(trim, -0.045f, 0, a * 0.82f, 0.045f, 0.045f, a * 0.985f, 0, Faces.Bottom));
        }));
        m.Lump("post", 1, () =>
        {
            m.Always(() => m.Box(hull, -0.07f, hub - 0.08f, -0.07f, 0.07f, hub + 0.05f, 0.07f, m.Close ? 0.015f : 0));
            m.Always(() => m.Box(frame, -0.028f, h * 0.24f, -0.028f, 0.028f, neck, 0.028f, 0, m.Broken ? Faces.None : Faces.Top));
        });
        m.Lump("battery", 2, () =>
        {
            float w = MathF.Min(a * 0.30f, 0.15f);
            m.Always(() => m.Box(hull, -w, h * 0.10f, -w * 0.8f, w, h * 0.25f, w * 0.8f, m.Level < 2 ? 0.02f : 0));
            if (m.Close && !m.Broken) m.Always(() => m.Box(trim, -w * 0.6f, h * 0.14f, w * 0.8f - 0.004f, w * 0.6f, h * 0.20f, w * 0.8f + 0.01f, 0, Faces.Back));
        });
        if (m.Close && !m.Broken) m.Always(() => m.Rod(Maker.Rubber, 0.011f, new(0.05f, h * 0.24f, -0.05f), new(0.10f, h * 0.45f, -0.10f), new(0.03f, neck + 0.02f, -0.05f)));
        m.Hinged("head", new(0, neck, 0), Vector3.UnitY, 360, 0, () =>
        {
            float x = a * 0.62f;
            m.Lump("fork", 1, () =>
            {
                m.Always(() => m.Box(frame, -x, neck - 0.01f, -0.03f, x, neck + 0.04f, 0.03f));
                Maker.Sides(s => m.Always(() => m.Box(frame, s * x, neck + 0.03f, -0.03f, s * (x - 0.035f), y + 0.03f, 0.03f, 0, Faces.Bottom)));
            });
            m.Hinged("lamp_head", new(0, y, 0), Vector3.UnitX, 50, m.Number("tilt") / 50, () => m.Lump("lamp", 2, () =>
            {
                float w = x - 0.045f, v = tall * 0.92f, f = tall * 0.62f;
                m.Always(() => m.Box(hull, -w, y - v, -f, w, y + v, f * 0.7f, m.Level < 2 ? 0.02f : 0, Faces.None, p => p.Z < 0 ? new(p.X * 0.72f, y + (p.Y - y) * 0.66f, p.Z) : p));
                m.Always(() => m.Box(frame, -w * 0.96f, y - v * 0.94f, f * 0.6f, w * 0.96f, y + v * 0.94f, f * 0.84f, 0, m.Broken ? Faces.None : Faces.Back));
                if (m.Broken) return;
                int i = Array.IndexOf(["red", "green", "blue", "amber", "white"], m.Choice("light")); var c = Bands.SignalColor(i);
                m.Always(() => m.Front(Maker.Pvc(c.X * 0.45f + 0.05f, c.Y * 0.45f + 0.05f, c.Z * 0.45f + 0.05f), -w * 0.84f, y - v * 0.78f, w * 0.84f, y + v * 0.78f, f * 0.84f + 0.003f));
                if (m.On("lit")) m.Glowing("lamp", new(0, y, f * 0.84f), () => m.Front(new(Bands.Signal, Vector3.One), -w * 0.84f, y - v * 0.78f, w * 0.84f, y + v * 0.78f, f * 0.84f + 0.006f, i / 5f + 0.04f, i / 5f + 0.16f));
                if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(frame, s * w * 0.32f - 0.008f, y - v * 0.86f, f * 0.84f, s * w * 0.32f + 0.008f, y + v * 0.86f, f * 0.84f + 0.02f, 0, Faces.Back)));
                var ahead = Vector3.TransformNormal(Vector3.UnitZ, Matrix4x4.CreateRotationX(Geo.Radians(m.Number("tilt"))));
                m.Shine("light", new Vector3(0, y, 0) + ahead * f, m.On("lit") ? c : default, m.On("lit") ? 16 : 0, ahead);
            }));
        });
        m.Weighs(14, Material.Metal, hazard: Hazard.Electric);
        m.Bump(new(-a * 0.6f, 0, -a * 0.6f), new(a * 0.6f, hub, a * 0.6f)); m.Bump(new(-a * 0.62f, hub, -0.15f), new(a * 0.62f, h, 0.15f));
    }, breaks: true, max: V(2, 3.4f, 2));
}
