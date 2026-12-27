using System.Numerics;
using static BadProps.Core.Geo;

namespace BadProps.Core;

/// <summary>Ready-made parts that several types use. A part that a second type needs moves here.</summary>
public sealed partial class Maker
{
    // ---------------------------------------------------------------- wood

    /// <summary>Boards side by side. Unless the detail is rich they are one block that shows the same boards in its texture.</summary>
    /// <param name="grain">0, 1 or 2: the axis the boards run along.</param>
    /// <param name="across">The axis on which they lie side by side.</param>
    /// <param name="edges">Where they face: Top for a floor or table, Front for a door.</param>
    public void Planking(Vector3 min, Vector3 max, int grain, int across, int count, float bevel, Edges edges, Faces hide = Faces.None, Finish? finish = null)
    {
        var one = finish ?? Wood;
        if (Rustic && !Rich && Close && max[across] - min[across] > _diagonal * 0.11f) { RoughPlanking(one, min, max, grain, across, count, bevel, edges, hide); return; }
        if (!Rich || count == 1) { Block(count == 1 ? one : new(Bands.Boards, one.Tint, one.End), min, max, bevel, edges, hide, grain); return; }
        var random = Random("planking" + min);
        float width = (max[across] - min[across]) / count;
        int thin = 3 - grain - across;
        for (int i = 0; i < count; i++)
        {
            Vector3 a = min, b = max;
            a[across] = min[across] + width * i;
            b[across] = a[across] + width;
            // Old boards have sunk a little and are not all as long.
            b[thin] -= random.Next() * bevel * (0.2f + Wear * 0.8f);
            float shorter = random.Next() * Wear * 0.012f;
            a[grain] += shorter; b[grain] -= shorter;
            Faces inner = Faces.None;
            if (i > 0) inner |= (Faces)(1 << (across * 2 + 1));
            if (i < count - 1) inner |= (Faces)(1 << (across * 2));
            Block(one, a, b, bevel, edges, hide | inner, grain);
        }
    }

    /// <summary>Two or three pieces that show the boards in their texture. They are not as wide as each other, and where it shows not as long or as high either.</summary>
    private void RoughPlanking(Finish f, Vector3 min, Vector3 max, int grain, int across, int count, float bevel, Edges edges, Faces hide)
    {
        var random = Random("rough" + min);
        float whole = max[across] - min[across], from = min[across], sum = 0;
        int pieces = Math.Clamp((int)MathF.Round(whole / (Stylized ? 0.26f : 0.20f)), 1, Stylized && !edges.HasFlag(Edges.Top) ? 2 : 3), thin = 3 - grain - across;
        if (count == 1 && !edges.HasFlag(Edges.Top)) pieces = 1;
        float[] parts = [.. Enumerable.Range(0, pieces).Select(_ => random.Between(0.7f, 1.3f))];
        for (int i = 0; i < pieces; i++)
        {
            sum += parts[i];
            Vector3 a = min, b = max;
            a[across] = from;
            b[across] = from = i == pieces - 1 ? max[across] : min[across] + whole * sum / parts.Sum();
            if (Stylized)
            {
                // Bent boards would leave holes, so they lie a little over each other.
                float over = MathF.Min(0.014f, whole / pieces * 0.09f);
                if (i > 0) a[across] -= over;
                if (i < pieces - 1) b[across] += over;
                b[thin] -= random.Next() * MathF.Min(0.003f, (max[thin] - min[thin]) * 0.2f);
            }
            if (edges.HasFlag(Edges.Top))
            {
                b[thin] -= random.Next() * MathF.Min(0.005f, (max[thin] - min[thin]) * 0.2f);
                float most = MathF.Min(Stylized ? 0.030f : 0.014f, (max[grain] - min[grain]) * (Stylized ? 0.03f : 0.015f));
                if (!hide.HasFlag((Faces)(2 << (grain * 2)))) a[grain] += random.Next() * most;
                if (!hide.HasFlag((Faces)(1 << (grain * 2)))) b[grain] -= random.Next() * most;
            }
            // On a wall of boards the gaps between them are enough.
            Block(new(Bands.Boards, f.Tint, f.End), a, b, Stylized && !edges.HasFlag(Edges.Top) ? 0 : bevel, Stylized ? Edges.TopAlong : pieces > 1 && edges != Edges.None ? grain switch { 0 => Edges.AlongX, 1 => Edges.AlongY, _ => Edges.AlongZ } : edges, hide, grain);
        }
    }

    /// <summary>A single thick board to sit or work on. The rustic one is made of what was at hand.</summary>
    public void Slab(Finish f, Vector3 min, Vector3 max, float bevel, Faces hide, int grain)
    {
        if (Rustic) Planking(min, max, grain, 2 - grain, 1, bevel, Edges.Top, hide, f); else Block(f, min, max, bevel, Edges.Top, hide, grain);
    }

    /// <summary>A square leg with its edges planed off.</summary>
    public void SquareLeg(Vector3 foot, Vector3 top, float thick, float taper = 1)
    {
        Beam(Wood, top, Stray(foot, top.Y - foot.Y), Vector3.UnitZ, thick, thick, thick * 0.16f, Edges.AlongX, Faces.Left | Faces.Right, taper);
    }

    /// <summary>Where a leg meets the floor. Whoever made the rustic one had a good eye but no plumb line.</summary>
    public Vector3 Stray(Vector3 foot, float height) => !Rustic ? foot
        : foot - new Vector3(MathF.Sign(foot.X) * Rng.At(Vector3.Transform(foot, _transform), 7), 0, MathF.Sign(foot.Z) * Rng.At(Vector3.Transform(foot, _transform), 8)) * MathF.Min(0.024f, height * 0.045f) * (Stylized ? 1.4f : 1);

    /// <summary>A leg from the lathe, with a square block at the top where the rails go in.</summary>
    /// <param name="sides">Six look round enough on a leg.</param>
    public void TurnedLeg(Vector3 foot, float height, float thick, int sides = 6)
    {
        float r = thick / 2, block = MathF.Min(height * 0.24f, 0.16f), y = height - block;
        At(foot.X, foot.Y, foot.Z, () =>
        {
            Block(Wood, new(-r, y, -r), new(r, height, r), r * 0.2f, Edges.AlongY | Edges.Bottom, Faces.Top, 1);
            Lathe(Wood, [(r * 0.62f, 0), (r * 0.98f, y * 0.09f), (r * 0.52f, y * 0.20f), (r * 0.94f, y * 0.60f), (r * 0.56f, y * 0.88f), (r * 0.9f, y * 0.94f), (r * 0.8f, y)], sides, true, 80);
        });
    }

    /// <summary>A leg or foot sawn from a board, narrower in the middle. It stands in the plane of X and Y and is <paramref name="thick"/> along Z.</summary>
    public void SawnBoard(Finish f, float width, float waist, float y0, float y1, float thick)
        => Sawn(f, [(width / 2, y0), (width / 2 * Lerp(1, waist, 0.75f), Lerp(y0, y1, 0.3f)), (width / 2 * waist, Lerp(y0, y1, 0.55f)), (width / 2 * Lerp(waist, 0.92f, 0.45f), Lerp(y0, y1, 0.82f)), (width / 2 * 0.92f, y1)], thick, thick * 0.18f);

    /// <summary>A frame with a sunken panel, as on doors and good chests. It lies in the plane of X and Y and faces +Z.</summary>
    public void Panelled(Finish f, Vector3 min, Vector3 max, float frame, float sunk, bool back = false)
    {
        float bevel = MathF.Min(sunk * 0.6f, frame * 0.2f);
        var hide = back ? Faces.None : Faces.Back;
        if (Level == 2) { Block(f, min, max, 0, Edges.None, hide, 1); return; }
        if (!Rich) { Panel(f, min, max, frame, sunk, hide); return; }
        Block(f, min, new(min.X + frame, max.Y, max.Z), bevel, Edges.Front, hide, 1);
        Block(f, new(max.X - frame, min.Y, min.Z), max, bevel, Edges.Front, hide, 1);
        Block(f, new(min.X + frame, min.Y, min.Z), new(max.X - frame, min.Y + frame, max.Z), bevel, Edges.Front, hide | Faces.Left | Faces.Right, 0);
        Block(f, new(min.X + frame, max.Y - frame, min.Z), new(max.X - frame, max.Y, max.Z), bevel, Edges.Front, hide | Faces.Left | Faces.Right, 0);
        // The panel rises towards its middle.
        Vector3 low = new(min.X + frame, min.Y + frame, min.Z), high = new(max.X - frame, max.Y - frame, max.Z - sunk * 0.25f);
        Block(f.Shade(1.06f), low, high, MathF.Min(sunk * 0.75f, (high.Z - low.Z) * 0.44f), Edges.Front, hide | Faces.Left | Faces.Right | Faces.Top | Faces.Bottom, 1, p => p.Z > high.Z - 1e-4f ? new(Lerp((low.X + high.X) / 2, p.X, 0.82f), Lerp((low.Y + high.Y) / 2, p.Y, 0.88f), p.Z) : p);
    }

    /// <summary>The same with one slab for frame and panel, and a slope between them.</summary>
    private void Panel(Finish f, Vector3 min, Vector3 max, float frame, float sunk, Faces hide)
    {
        Block(f, min, max, 0, Edges.None, hide | Faces.Front, 1);
        float slope = MathF.Min(frame * 0.35f, 0.02f), z = max.Z, deep = z - sunk;
        Vector3 a = new(min.X, min.Y, z), b = new(max.X, max.Y, z), c = new(min.X + frame, min.Y + frame, z), d = new(max.X - frame, max.Y - frame, z), e = new(c.X + slope, c.Y + slope, deep), g = new(d.X - slope, d.Y - slope, deep);
        Finish light = f.Shade(1.12f), dark = f.Shade(0.72f);
        Sides(s => Flat(f, 1, s < 0 ? [a, c with { Y = a.Y }, c with { Y = b.Y }, a with { Y = b.Y }] : [d with { Y = a.Y }, b with { Y = a.Y }, b, d with { Y = b.Y }]));
        Flat(f, 0, c with { Y = a.Y }, d with { Y = a.Y }, d with { Y = c.Y }, c);
        Flat(f, 0, c with { Y = d.Y }, d, d with { Y = b.Y }, c with { Y = b.Y });
        Flat(light, 0, c, d with { Y = c.Y }, g with { Y = e.Y }, e);
        Flat(dark, 0, e with { Y = g.Y }, g, d, c with { Y = d.Y });
        Flat(dark, 1, c, e, e with { Y = g.Y }, c with { Y = d.Y });
        Flat(light, 1, g with { Y = e.Y }, d with { Y = c.Y }, d, g);
        Flat(f.Shade(1.05f), 1, e, g with { Y = e.Y }, g, e with { Y = g.Y });
    }

    // ---------------------------------------------------------------- iron

    /// <summary>A hoop around a barrel or bucket, from one radius and height to another.</summary>
    public void Hoop(Finish f, float r0, float y0, float r1, float y1, int sides, float thick = 0.005f) => Lathe(f, [(r0 + thick, y0), (r1 + thick, y1)], sides);

    /// <summary>The head of a big nail. Only seen from close by.</summary>
    public void Stud(Finish f, Vector3 at, Vector3 @out, float radius)
    {
        if (!Rich) return;
        Vector3 side = Normal(Vector3.Cross(@out, MathF.Abs(@out.Y) > 0.9f ? Vector3.UnitX : Vector3.UnitY)), other = Vector3.Cross(@out, side);
        int tip = Vertex(f, at + @out * radius * 0.7f, @out, new(0.5f, 0.5f), f.Tint * 1.2f);
        var rim = Enumerable.Range(0, 4).Select(i => { var d = i switch { 0 => side, 1 => other, 2 => -side, _ => -other }; return Vertex(f, at + d * radius, Normal(d + @out * 0.6f), new(0.5f + 0.01f * i, 0.8f), f.Tint); }).ToArray();
        for (int i = 0; i < 4; i++) Triangle(tip, rim[i], rim[(i + 1) % 4]);
    }

    /// <summary>A ring to pull at, hanging from a plate. Faces +Z.</summary>
    public void RingPull(Finish f, Vector3 at, float radius)
    {
        if (!Close) return;
        if (!Rich) { Tube(f, [at, at + new Vector3(-radius, -radius, radius * 0.3f), at + new Vector3(0, -radius * 1.9f, radius * 0.4f), at + new Vector3(radius, -radius, radius * 0.3f), at], radius * 0.2f, 3); return; }
        Block(f, at + new Vector3(-radius * 0.4f, -radius * 0.3f, 0), at + new Vector3(radius * 0.4f, radius * 0.7f, radius * 0.28f), radius * 0.14f, Edges.Front, Faces.Back);
        Tube(f, [.. Enumerable.Range(0, 7).Select(i => { float a = MathF.Tau * i / 6; return at + new Vector3(MathF.Sin(a) * radius, -radius * 0.9f + MathF.Cos(a) * radius, radius * 0.34f); })], radius * 0.17f, 3);
    }

    /// <summary>A half ring from one ear to the other, standing up or hanging down. It lies in the plane of X and Y.</summary>
    public void Bail(Finish f, float half, float rise, float radius, int steps = 6)
        => Tube(f, [.. Enumerable.Range(0, steps + 1).Select(i => { float a = MathF.PI * i / steps; return new Vector3(-MathF.Cos(a) * half, MathF.Sin(a) * rise, 0); })], radius, 4);

    /// <summary>A chain, as links that stand crosswise to each other. A straight rod unless the detail is rich.</summary>
    public void Chain(Finish f, Vector3 from, Vector3 to, float width)
    {
        float length = Vector3.Distance(from, to);
        int links = Math.Clamp((int)(length / (width * 1.9f)), 1, 14);
        if (!Rich) { Always(() => Tube(f, [from, to], width * 0.22f, 3)); return; }
        for (int i = 0; i < links; i++)
        {
            Vector3 a = Vector3.Lerp(from, to, i / (float)links), b = Vector3.Lerp(from, to, (i + 1) / (float)links), side = (i % 2 == 0 ? Vector3.UnitX : Vector3.UnitZ) * width / 2, along = (b - a) * 0.12f, half = (b - a) / 2;
            Tube(f, [a - along, a + half * 0.5f + side, b - half * 0.5f + side, b + along, b - half * 0.5f - side, a + half * 0.5f - side, a - along], width * 0.15f, 3);
        }
    }

    // ---------------------------------------------------------------- wax and fire

    /// <summary>A flame as a node of its own, so that a game can put it out. <paramref name="at"/> is its root.</summary>
    public void Flame(string name, Vector3 at, float height, float range)
    {
        Loose(name, at, () => Always(() => Tongue(at, height, height * 0.21f, 0.1f, 5)));
        Shine("light", at + new Vector3(0, height * 0.5f, 0), new(1, 0.62f, 0.27f), range);
    }

    private void Tongue(Vector3 at, float height, float radius, float lean, int sides, float turn = 0)
    {
        var f = new Finish(Bands.Flame, Vector3.One);
        At(Place(at, turn), () => Lathe(f, [(radius * 0.35f, 0), (radius, height * 0.24f), (radius * 0.66f, height * 0.55f), (0, height)], sides, warp: p => { float t = p.Y / height; return new(p.X + MathF.Sin(t * 4.2f) * lean * height * t, p.Y, p.Z); }));
    }

    /// <summary>A candle with a hollow around its wick and wax running down.</summary>
    public void Candle(Vector3 at, float height, float radius, int sides = 7)
    {
        var random = Random("candle" + at);
        float lean = random.Around(0.03f), low = random.Next() * MathF.Tau;
        At(at.X, at.Y, at.Z, () =>
        {
            // One side of the rim has melted lower than the other.
            Lathe(Wax, [(radius * 1.12f, 0), (radius * 0.96f, height * 0.16f), (radius, height * 0.9f), (radius * 0.86f, height), (radius * 0.25f, height - radius * 0.35f)], sides, true, 50,
                warp: p => p.Y > height * 0.85f ? new(p.X, p.Y - radius * 0.35f * (1 + MathF.Cos(MathF.Atan2(p.X, p.Z) - low)), p.Z) : p, top: true);
            if (Close) Tube(Soot, [new(0, height - radius * 0.5f, 0), new(lean * radius, height + radius * 0.3f, 0)], radius * 0.1f, 3);
        });
    }

    /// <summary>A log with its bark on, cut at both ends.</summary>
    public void Log(Vector3 from, Vector3 to, float radius, int sides = 6, bool burnt = false)
    {
        float length = Vector3.Distance(from, to);
        Vector3 y = Normal(to - from), x = Normal(Vector3.Cross(y, MathF.Abs(y.Y) > 0.9f ? Vector3.UnitX : Vector3.UnitY)), z = Vector3.Cross(x, y);
        var bark = burnt ? new Finish(Bands.Soot, new(1.0f, 0.9f, 0.8f), Bands.Embers) : new Finish(Bands.Wood, new(0.62f, 0.54f, 0.48f), Bands.EndGrain);
        float flat = 0.8f + 0.25f * Rng.At(from, 9);
        At(new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, from.X, from.Y, from.Z, 1), () =>
            Lathe(bark, [(radius, 0), (radius * 0.92f, length)], sides, true, top: true, bottom: Rich || burnt, warp: p => new(p.X, p.Y, p.Z * flat)));
    }

    /// <summary>
    /// A wood fire on the ground of a hearth: a heap of embers, logs across it and flames. The flames are the node "fire".
    /// </summary>
    /// <param name="burning">0 is cold ash, 1 embers, 2 flames.</param>
    public void Fire(Vector3 at, float width, float depth, float height, int burning, float range, Vector3? facing = null)
    {
        var random = Random("fire");
        float w = width / 2, d = depth / 2, heap = MathF.Min(width, depth) * 0.16f, r = MathF.Min(width, depth) * 0.115f;
        var bed = burning > 0 ? new Finish(Bands.Embers, Vector3.One) : new Finish(Bands.Soot, new(3.2f, 3.1f, 3.0f));
        At(at.X, at.Y, at.Z, () =>
        {
            Lathe(bed, [(1, 0), (0.62f, heap * 0.75f), (0.0f, heap)], 8, crease: 80, warp: p => new(p.X * w, p.Y, p.Z * d), heap: true);
            if (burning == 0) return;
            Log(new(-w * 0.80f, heap * 0.55f + r, d * 0.34f), new(w * 0.72f, heap * 0.75f + r, d * 0.12f), r, burnt: false);
            Log(new(-w * 0.66f, heap * 0.8f + r, -d * 0.42f), new(w * 0.82f, heap * 0.5f + r, -d * 0.25f), r * 0.9f, burnt: true);
            Log(new(w * 0.62f, heap + r * 1.7f, d * 0.40f), new(w * 0.30f, heap + r * 2.4f, -d * 0.52f), r * 0.85f);
        });
        Shine("fire", at + new Vector3(0, height * (burning == 2 ? 0.5f : 0.2f), 0), burning == 0 ? Vector3.Zero : new Vector3(1, 0.50f, 0.18f) * (burning == 2 ? 1 : 0.4f), burning == 0 ? 0 : range, facing);
        if (burning < 2) return;
        Loose("fire", at, () => At(at.X, at.Y, at.Z, () =>
        {
            int count = Rich ? 5 : Level == 0 ? 4 : Level == 1 ? 3 : 1;
            for (int i = 0; i < count; i++)
            {
                float x = i switch { 0 => 0, 1 => -0.42f, 2 => 0.40f, 3 => -0.16f, _ => 0.2f }, z = i switch { 0 => 0.02f, 1 => 0.14f, 2 => 0.05f, 3 => 0.42f, _ => -0.4f }, tall = i switch { 0 => 1, 1 => 0.70f, 2 => 0.78f, 3 => 0.52f, _ => 0.86f };
                Always(() => Tongue(new(x * w * 1.1f, heap * 0.6f, z * d), (height - heap) * tall * random.Between(0.92f, 1), w * 0.27f * (0.7f + tall * 0.4f), i % 2 == 0 ? 0.09f : -0.1f, 5, random.Next() * 0.8f));
            }
        }));
    }

    /// <summary>Charcoal glowing in the middle, as on a forge. Like <see cref="Fire"/> without the logs, and with small flames.</summary>
    public void Coals(Vector3 at, float radius, float height, int burning, float range, Vector3? facing = null)
    {
        var random = Random("coals");
        float heap = radius * 0.42f;
        At(at.X, at.Y, at.Z, () =>
        {
            Lathe(new(Bands.Soot, new(1.9f, 1.8f, 1.75f)), [(radius, 0), (radius * 0.72f, heap * 0.7f), (0, heap)], 9, crease: 60, heap: true, warp: p => new(p.X, p.Y * (0.9f + 0.1f * MathF.Sin(p.X * 40 + p.Z * 31)), p.Z));
            if (burning > 0) Lathe(new(Bands.Embers, Vector3.One), [(radius * 0.60f, heap * 0.72f), (radius * 0.34f, heap * 1.12f), (0, heap * 1.18f)], 8, crease: 80, heap: true);
        });
        Shine("fire", at + new Vector3(0, heap * 1.5f, 0), burning == 0 ? Vector3.Zero : new Vector3(1, 0.45f, 0.15f) * (burning == 2 ? 1 : 0.4f), burning == 0 ? 0 : range, facing);
        if (burning < 2) return;
        Loose("fire", at, () => At(at.X, at.Y + heap * 0.9f, at.Z, () =>
        {
            for (int i = 0; i < (Close ? 3 : 1); i++)
            {
                float a = i * 2.2f + random.Next(), far = i == 0 ? 0 : radius * 0.30f, tall = (height - heap) * (i == 0 ? 1 : random.Between(0.5f, 0.75f));
                Always(() => Tongue(new(MathF.Sin(a) * far, 0, MathF.Cos(a) * far), tall, tall * 0.24f, i % 2 == 0 ? 0.1f : -0.1f, 5, a));
            }
        }));
    }

    /// <summary>An iron pot with stew, hanging from its handle. Its top is 2.13 times <paramref name="r"/> above <paramref name="at"/>. A node of its own.</summary>
    public void Kettle(Vector3 at, float r) => Loose("kettle", at + new Vector3(0, r * 2, 0), () => At(at.X, at.Y, at.Z, () =>
    {
        Lathe(Iron, [(r * 0.25f, 0), (r * 0.80f, r * 0.24f), (r, r * 0.72f), (r * 0.86f, r * 1.22f), (r * 0.98f, r * 1.34f), (r * 0.80f, r * 1.32f), (r * 0.74f, r * 1.05f)], 11, crease: 50);
        Lathe(new(Bands.Clay, new(0.66f, 0.48f, 0.32f)), [(r * 0.80f, r * 1.1f), (0, r * 1.12f)], 8);
        At(0, r * 1.28f, 0, () => Bail(Iron, r * 0.94f, r * 0.85f, 0.007f));
    }));

    // ---------------------------------------------------------------- stone

    /// <summary>One hewn stone. No two are quite alike.</summary>
    public void Hewn(Finish f, Vector3 min, Vector3 max, float bevel, Faces hide = Faces.None, float rough = 0.012f, int grain = 0)
    {
        var shade = f.Shade(0.86f + 0.24f * Rng.At(min + max, 11));
        Block(shade, min, max, bevel, Close ? Edges.Top | Edges.Front : Edges.None, hide, grain, p =>
            Close ? p + (new Vector3(Rng.At(p, 12), Rng.At(p, 13), Rng.At(p, 14)) - new Vector3(0.5f)) * rough * 2 : p);
    }

    /// <summary>An arch of wedge stones in the plane of X and Y, facing +Z. Its feet stand at <paramref name="spring"/>.</summary>
    /// <param name="half">Half the width of the opening.</param>
    /// <param name="rise">How high the opening rises over its feet.</param>
    /// <param name="ring">How far the stones reach outwards.</param>
    public void Arch(Finish f, float spring, float half, float rise, float ring, float z0, float z1, int stones, float bevel = 0.012f, float centre = 0)
    {
        if (Level == 2) return;
        float length = MathF.PI * (half + rise + ring) / 2, one = length / stones;
        for (int i = 0; i < stones; i++)
        {
            float from = i * one, proud = i == stones / 2 && stones % 2 == 1 ? 0.012f : 0;
            var shade = f.Shade(0.88f + 0.2f * Rng.At(new(i, stones, 0), 21));
            Block(shade, new(from, 0, z0), new(from + one, ring + proud * 1.5f, z1 + proud), bevel, Edges.Front, Faces.Back | Faces.Left | Faces.Right, 1, p =>
            {
                float a = MathF.PI * p.X / length;
                return new(centre - MathF.Cos(a) * (half + p.Y), spring + MathF.Sin(a) * (rise + p.Y), p.Z);
            });
        }
    }

    /// <summary>
    /// A wall with an arched mouth in it, facing +Z, and the dark hole behind the mouth. X runs from <paramref name="x0"/> to <paramref name="x1"/>.
    /// </summary>
    public void Mouth(Finish wall, Finish inside, float x0, float x1, float y0, float y1, float z, float half, float sill, float spring, float rise, float deep, int steps = 8, float centre = 0)
    {
        steps = Level switch { 0 => steps, 1 => Math.Max(2, steps / 2), _ => 1 };
        var arch = Enumerable.Range(0, steps + 1).Select(i => { float a = MathF.PI * i / steps; return new Vector3(centre - MathF.Cos(a) * half, spring + MathF.Sin(a) * rise, z); }).ToArray();
        // From afar the arch is a rectangle.
        if (Level == 2) arch = [new(centre - half, spring + rise, z), new(centre + half, spring + rise, z)];
        float left = centre - half, right = centre + half;
        Face(wall, new(x0, y0, z), new(left, y0, z), new(left, y1, z), new(x0, y1, z));
        Face(wall, new(right, y0, z), new(x1, y0, z), new(x1, y1, z), new(right, y1, z));
        if (sill > y0) Face(wall, new(left, y0, z), new(right, y0, z), new(right, sill, z), new(left, sill, z));
        for (int i = 0; i < arch.Length - 1; i++) Face(wall, arch[i], arch[i + 1], arch[i + 1] with { Y = y1 }, arch[i] with { Y = y1 });

        Vector3 back = new(0, 0, -deep);
        Vector3[] ring = [new(left, sill, z), .. arch, new(right, sill, z)];
        for (int i = 0; i < ring.Length - 1; i++) Face(inside, ring[i], ring[i] + back, ring[i + 1] + back, ring[i + 1]);
        Face(inside, new(left, sill, z), new(right, sill, z), new Vector3(right, sill, z) + back, new Vector3(left, sill, z) + back);
        for (int i = 0; i < arch.Length - 1; i++) Face(inside, arch[i] with { Y = sill } + back, arch[i + 1] with { Y = sill } + back, arch[i + 1] + back, arch[i] + back);
    }

    /// <summary>A round shaft of bricks or tiles whose rows keep their height, however tall it is.</summary>
    public void Shaft(Finish f, float r0, float y0, float r1, float y1, int sides, Func<int, int, bool>? open = null)
    {
        int rows = Level == 2 ? 1 : Math.Max(1, (int)MathF.Round((y1 - y0) / f.Band.Width));
        for (int i = 0; i < rows; i++)
        {
            float a = i / (float)rows, b = (i + 1f) / rows;
            Always(() => Lathe(f, [(Lerp(r0, r1, a), Lerp(y0, y1, a)), (Lerp(r0, r1, b), Lerp(y0, y1, b))], sides, open: open));
        }
    }

    /// <summary>Four sloping walls from one rectangle up to another, like the hood over a fire. Both have their middle, width and depth.</summary>
    public void Hood(Finish f, Vector3 low, Vector2 lowSize, Vector3 high, Vector2 highSize, bool back = false)
    {
        Vector3[] a = Ring(low, lowSize), b = Ring(high, highSize);
        for (int i = back ? 0 : 1; i < 4; i++) { int k = (i + 1) % 4; Face(f, a[i], a[k], b[k], b[i]); }
        static Vector3[] Ring(Vector3 c, Vector2 s) => [c + new Vector3(s.X, 0, -s.Y) / 2, c + new Vector3(-s.X, 0, -s.Y) / 2, c + new Vector3(-s.X, 0, s.Y) / 2, c + new Vector3(s.X, 0, s.Y) / 2];
    }

    // ---------------------------------------------------------------- soft and round things

    /// <summary>A stuffed cushion that bulges in the middle. Its underside is left out.</summary>
    public void Cushion(Finish f, Vector3 min, Vector3 max, int across = 4, int along = 4)
    {
        Vector3 size = max - min;
        Sheet(f, across, along, new(size.X, size.Z), (u, v) =>
        {
            float x = u * 2 - 1, z = 1 - v * 2, dome = MathF.Sqrt(MathF.Max(0, (1 - MathF.Pow(MathF.Abs(x), 3)) * (1 - MathF.Pow(MathF.Abs(z), 3))));
            float pinch = 1 - 0.06f * (1 - MathF.Abs(x * z)); // corners stick out
            return new((min.X + max.X) / 2 + x * size.X / 2 * (MathF.Abs(x) > 0.99f ? pinch : 1), min.Y + size.Y * dome, (min.Z + max.Z) / 2 + z * size.Z / 2 * (MathF.Abs(z) > 0.99f ? pinch : 1));
        });
    }

    /// <summary>A jug or pot with a handle and maybe a spout, standing at <paramref name="at"/>.</summary>
    /// <param name="shape">Radius and height from foot to rim, both as parts of <paramref name="radius"/> and <paramref name="height"/>.</param>
    public void Pot(Finish f, Vector3 at, float radius, float height, (float R, float Y)[] shape, int sides = 9, int handles = 0, float spout = 0, float turn = 0)
    {
        At(Place(at, turn), () =>
        {
            float rim = shape[^1].R * radius, y = shape[^1].Y * height, neck = shape.Length > 1 ? shape[^2].R * radius : rim;
            // Over the rim and a little way down the dark inside.
            bool simple = !Rich && Small(radius);
            (float, float)[] profile = [.. shape.Select(s => (s.R * radius, s.Y * height)), .. simple ? new[] { (0f, y - height * 0.16f) } : [(rim * 0.84f, y - 0.004f), (neck * 0.8f, y - height * 0.16f), (0, y - height * 0.2f)]];
            Lathe(f, profile, sides, crease: 46, warp: p =>
            {
                if (spout <= 0 || p.Y < y - height * 0.17f || p.Z <= 0 || MathF.Abs(p.X) > rim * 0.75f) return p;
                float pull = 1 - MathF.Abs(p.X) / (rim * 0.75f);
                return new(p.X * (1 - 0.3f * pull), p.Y + spout * 0.12f * pull * radius, p.Z + spout * pull * radius * (p.Y > y - 0.01f ? 1 : 0.3f));
            });
            if (Level > 0) return;
            for (int h = 0; h < handles; h++)
                At(Matrix4x4.CreateRotationY(handles == 1 ? MathF.PI : MathF.PI / 2 + MathF.PI * h), () =>
                {
                    float belly = Across(shape, 0.52f) * radius, top = y - height * 0.05f;
                    Tube(f, [new(0, top, rim * 0.92f), new(0, top + height * 0.03f, rim + radius * 0.32f), new(0, Lerp(top, height * 0.52f, 0.4f), rim + radius * 0.52f), new(0, height * 0.5f, belly * 0.95f)], radius * 0.10f, 4);
                });
        });

        static float Across((float R, float Y)[] line, float y)
        {
            for (int i = 1; i < line.Length; i++) if (line[i].Y >= y) return Lerp(line[i - 1].R, line[i].R, (y - line[i - 1].Y) / MathF.Max(line[i].Y - line[i - 1].Y, 1e-6f));
            return line[^1].R;
        }
    }

    /// <summary>A shallow bowl or plate with something in it, if <paramref name="food"/> is given.</summary>
    public void Bowl(Finish f, Vector3 at, float radius, float height, Finish? food = null, int sides = 9, bool covered = false)
        => At(at.X, at.Y, at.Z, () =>
        {
            // One that another stands in shows only its outside.
            if (covered) { Lathe(f, [(radius * 0.5f, 0), (radius * 0.86f, height * 0.5f), (radius, height)], sides, crease: 50); return; }
            float full = food is null ? 0.18f : 0.7f;
            if (!Rich && Small(radius)) { Lathe(f, [(radius * 0.5f, 0), (radius * 0.86f, height * 0.5f), (radius, height), .. food is null ? new[] { (radius * 0.5f, height * full) } : []], sides, crease: 50, top: food is null); if (food is not null) Lathe(food, [(radius, height * 0.98f), (0, height * 0.78f)], sides, crease: 90, heap: true); return; }
            Lathe(f, [(radius * 0.5f, 0), (radius * 0.86f, height * 0.5f), (radius, height), (radius * 0.88f, height * 0.97f), (radius * 0.6f, height * full)], sides, crease: 50, top: food is null);
            if (food is not null) Lathe(food, [(radius * 0.8f, height * 0.68f), (0, height * 0.76f)], sides, crease: 90, heap: true);
        });

    /// <summary>A long loaf of bread.</summary>
    public void Loaf(Vector3 at, float radius, float turn = 0)
        => At(Place(at, turn), () => Lathe(new(Bands.Clay, new(0.96f, 0.80f, 0.56f)), [(radius * 0.86f, 0), (radius, radius * 0.28f), (radius * 0.72f, radius * 0.58f), (0, radius * 0.70f)], 8, crease: 90, warp: p => new(p.X * 1.35f, p.Y, p.Z)));
}
