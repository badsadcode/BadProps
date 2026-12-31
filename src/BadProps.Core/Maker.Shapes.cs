using System.Numerics;
using static BadProps.Core.Geo;

namespace BadProps.Core;

/// <summary>Which edges of a block are cut off at an angle.</summary>
[Flags]
public enum Edges { None = 0, Top = 1, Bottom = 2, AlongX = 4, AlongY = 8, AlongZ = 16, Front = 32, /** <summary>Only the two upper edges along the grain.</summary> */ TopAlong = 64, All = AlongX | AlongY | AlongZ }

/// <summary>Which faces of a block are left out, because nobody can see them.</summary>
[Flags]
public enum Faces { None = 0, Right = 1, Left = 2, Top = 4, Bottom = 8, Front = 16, Back = 32, All = 63 }

/// <summary>Basic shapes. Each leaves itself out, or loses detail, when the level of detail asks for it.</summary>
public sealed partial class Maker
{
    /// <summary>
    /// A block with its edges cut off where <paramref name="edges"/> says so. The cut edges catch light, which is what makes a block look like a thing.
    /// </summary>
    /// <param name="grain">0, 1 or 2 for the axis the grain runs along; the longest one if left out.</param>
    /// <param name="warp">Moves the corners, for tapered and crooked blocks.</param>
    public void Block(Finish f, Vector3 min, Vector3 max, float bevel = 0, Edges edges = Edges.All, Faces hide = Faces.None, int grain = -1, Func<Vector3, Vector3>? warp = null)
    {
        Vector3 size = max - min, middle = (min + max) / 2;
        float longest = MathF.Max(size.X, MathF.Max(size.Y, size.Z)), least = MathF.Min(size.X, MathF.Min(size.Y, size.Z));
        if (!Visible(longest, size.X + size.Y + size.Z - longest - least)) return;
        bool aged = Rustic && (f.Band == Bands.Wood || f.Band == Bands.Boards);
        if (grain < 0) grain = size.X >= size.Y && size.X >= size.Z ? 0 : size.Z >= size.Y ? 2 : 1;
        // Edges along one axis only are limited by the other two sizes.
        float room = edges switch { Edges.AlongX => MathF.Min(size.Y, size.Z), Edges.AlongY => MathF.Min(size.X, size.Z), Edges.AlongZ => MathF.Min(size.X, size.Y), _ => least };
        bool shows = Rich || Close && Fine || Close && size.X + size.Y + size.Z - longest - least > _diagonal * 0.11f;
        bevel = shows ? MathF.Min(bevel, room * 0.45f) : 0;
        if (bevel <= 0) edges = Edges.None;

        if (aged) { bevel = MathF.Min(bevel * (Stylized ? 2.4f : 1.7f), room * 0.45f); warp = Crooked(min, max, grain, hide, warp); }

        // The two directions across the grain: the wide faces show the band as it is, on the narrow ones it carries on from their edge.
        int wide = (grain + 1) % 3, thin = (grain + 2) % 3;
        if (size[wide] < size[thin]) (wide, thin) = (thin, wide);
        // Only the boards of the texture have chipped edges.
        if (aged && f.Band == Bands.Wood && size[wide] > 0.055f && size[thin] < size[wide] * 0.6f) f = f with { Band = Bands.Boards };
        var (v0, v1) = Strip(f.Band, size[wide], middle);
        float shift = Rng.At(Vector3.Transform(middle, _transform), 1), scale = (v1 - v0) / MathF.Max(size[wide], 1e-6f);
        Vector3 tint = Varied(f, middle), worn = tint * (f.Band.Glows ? 1 : 1.16f + Wear * 0.22f);

        bool Cut(int a, int b, Vector3 s) // whether the edge between the faces on axes a and b is cut off
        {
            if (a == b) return false;
            int along = 3 - a - b;
            if (along == grain && s.Y > 0 && edges.HasFlag(Edges.TopAlong)) return true;
            if (edges.HasFlag(along switch { 0 => Edges.AlongX, 1 => Edges.AlongY, _ => Edges.AlongZ })) return true;
            if ((a == 1 || b == 1) && edges.HasFlag(s.Y > 0 ? Edges.Top : Edges.Bottom)) return true;
            return (a == 2 || b == 2) && s.Z > 0 && edges.HasFlag(Edges.Front);
        }
        Vector3 Corner(Vector3 s) => middle + size * s / 2;
        Vector3 Inset(Vector3 at, int axis, Vector3 s) { at[axis] -= s[axis] * bevel; return at; }
        Vector3 On(int face, Vector3 s) // the corner of a face, moved away from the edges that are cut off
        {
            var at = Corner(s);
            for (int axis = 0; axis < 3; axis++) if (Cut(face, axis, s)) at = Inset(at, axis, s);
            return at;
        }
        Vector3 Warped(Vector3 at) => warp is null ? at : warp(at);
        // Long pieces are bowed. For that their sides are cut in three, and those of legs and poles in two.
        int parts = size[wide] < size[thin] * 2.2f ? 2 : 3;
        var bow = aged && Stylized && Close && size[grain] > _diagonal * 0.3f && size[wide] > _diagonal * 0.028f && size[grain] > size[wide] * 1.6f ? Bowed(min, max, grain, wide, thin, hide) : null;

        var normals = new Dictionary<(int, bool), Vector3>();
        foreach (int axis in (int[])[0, 1, 2])
            foreach (bool plus in (bool[])[true, false])
            {
                int b = (axis + 1) % 3, c = (axis + 2) % 3;
                var loop = new List<Vector3>();
                Vector3 S(int sb, int sc) { var s = Vector3.Zero; s[axis] = plus ? 1 : -1; s[b] = sb; s[c] = sc; return s; }
                Vector3[] corners = [S(-1, -1), S(1, -1), S(1, 1), S(-1, 1)];
                if (!plus) Array.Reverse(corners);
                for (int i = 0; i < 4; i++)
                {
                    var s = corners[i];
                    if (Cut(b, c, s) && !Cut(axis, b, s) && !Cut(axis, c, s))
                    {
                        int arriving = corners[(i + 3) % 4][b] != s[b] ? b : c;
                        loop.Add(Inset(Corner(s), arriving, s));
                        loop.Add(Inset(Corner(s), b + c - arriving, s));
                    }
                    else loop.Add(On(axis, s));
                }
                var points = loop.Select(Warped).ToList();
                var normal = Vector3.Zero;
                for (int i = 0; i < points.Count; i++) normal += Vector3.Cross(points[i] - points[0], points[(i + 1) % points.Count] - points[0]);
                normals[(axis, plus)] = normal = Normal(normal);
                if (hide.HasFlag((Faces)(1 << (axis * 2 + (plus ? 0 : 1))))) continue;
                if (bow is not null && axis != grain) { foreach (var piece in Bent([.. loop.Select((p, i) => (p, points[i], normal))])) Fan(piece, axis, plus, tint); continue; }
                bool end = axis == grain && f.End is not null;
                int first = -1, last = -1;
                for (int i = 0; i < points.Count; i++)
                {
                    int id = Vertex(f, points[i], normal, end ? EndUv(loop[i]) : Uv(axis, plus, loop[i]), tint, end ? f.End : null);
                    if (i == 0) first = id;
                    if (i >= 2) Triangle(first, last, id);
                    last = id;
                }
            }

        if (bevel <= 0) return;
        for (int along = 0; along < 3; along++)
        {
            int a = (along + 1) % 3, b = (along + 2) % 3;
            foreach (int sa in (int[])[-1, 1])
                foreach (int sb in (int[])[-1, 1])
                {
                    var s = Vector3.Zero;
                    (s[a], s[b], s[along]) = (sa, sb, -1);
                    var t = s;
                    t[along] = 1;
                    if (!Cut(a, b, s)) continue;
                    // Not where both neighbours are hidden: then the edge is too.
                    if (hide.HasFlag((Faces)(1 << (a * 2 + (sa > 0 ? 0 : 1)))) && hide.HasFlag((Faces)(1 << (b * 2 + (sb > 0 ? 0 : 1))))) continue;
                    Vector3 na = normals[(a, sa > 0)], nb = normals[(b, sb > 0)];
                    if (bow is not null && along == grain)
                    {
                        (Vector3, Vector3, Vector3) P(int face, Vector3 corner, Vector3 n) { var at = On(face, corner); return (at, Warped(at), n); }
                        List<(Vector3 At, Vector3 Warped, Vector3 Normal)> strip = [P(a, s, na), P(a, t, na), P(b, t, nb), P(b, s, nb)];
                        if (Vector3.Dot(Vector3.Cross(strip[2].Warped - strip[0].Warped, strip[3].Warped - strip[1].Warped), na + nb) < 0) strip.Reverse();
                        foreach (var piece in Bent(strip)) Fan(piece, a, sa > 0, worn);
                        continue;
                    }
                    int V(int face, bool plus, Vector3 corner, Vector3 n) { var at = On(face, corner); return Vertex(f, Warped(at), n, Uv(face == grain ? wide : face, face == grain || plus, at), worn); }
                    Quad(V(a, sa > 0, s, na), V(a, sa > 0, t, na), V(b, sb > 0, t, nb), V(b, sb > 0, s, nb), na + nb);
                }
        }
        for (int i = 0; i < 8; i++)
        {
            Vector3 s = new((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
            if (!Cut(0, 1, s) || !Cut(1, 2, s) || !Cut(0, 2, s)) continue;
            var ids = new int[3];
            for (int axis = 0; axis < 3; axis++) { var at = On(axis, s); ids[axis] = Vertex(f, Warped(at), normals[(axis, s[axis] > 0)], Uv(axis == grain ? wide : axis, true, at), worn); }
            if (s.X * s.Y * s.Z > 0) Triangle(ids[0], ids[1], ids[2]); else Triangle(ids[0], ids[2], ids[1]);
        }

        // Cuts a face across the grain. What lies on a cut is pushed aside, which makes the bow.
        IEnumerable<List<(Vector3 At, Vector3 Warped, Vector3 Normal)>> Bent(List<(Vector3 At, Vector3 Warped, Vector3 Normal)> loop)
        {
            for (int part = 0; part < parts; part++)
            {
                var piece = loop;
                if (part > 0) piece = Beyond(piece, part, 1);
                if (part < parts - 1) piece = Beyond(piece, part + 1, -1);
                int shown = part;
                if (piece.Count > 2) yield return [.. piece.Select(p => p with { Warped = p.Warped + Aside(p.At, shown) + Aside(p.At, shown + 1) })];
            }
        }
        Vector3 Aside(Vector3 at, int cut) => cut > 0 && cut < parts && at[grain] == CutAt(cut) ? bow!(at, cut) : default;
        float CutAt(int cut) => min[grain] + size[grain] * cut / parts;
        List<(Vector3 At, Vector3 Warped, Vector3 Normal)> Beyond(List<(Vector3 At, Vector3 Warped, Vector3 Normal)> loop, int number, int side)
        {
            float cut = CutAt(number);
            var kept = new List<(Vector3, Vector3, Vector3)>();
            for (int i = 0; i < loop.Count; i++)
            {
                var (p, q) = (loop[i], loop[(i + 1) % loop.Count]);
                float dp = (p.At[grain] - cut) * side, dq = (q.At[grain] - cut) * side;
                if (dp >= -1e-6f) kept.Add(p);
                if (dp > 1e-6f && dq < -1e-6f || dp < -1e-6f && dq > 1e-6f)
                {
                    float t = dp / (dp - dq);
                    var at = Vector3.Lerp(p.At, q.At, t);
                    at[grain] = cut;
                    kept.Add((at, Vector3.Lerp(p.Warped, q.Warped, t), Normal(Vector3.Lerp(p.Normal, q.Normal, t))));
                }
            }
            return kept;
        }
        void Fan(List<(Vector3 At, Vector3 Warped, Vector3 Normal)> loop, int axis, bool plus, Vector3 color)
        {
            var ids = loop.Select(p => Vertex(f, p.Warped, p.Normal, Uv(axis, plus, p.At), color)).ToArray();
            for (int i = 2; i < ids.Length; i++) Triangle(ids[0], ids[i - 1], ids[i]);
        }

        Vector2 EndUv(Vector3 p) => new((p[wide] - min[wide]) / f.End!.Length + shift, Math.Clamp((p[thin] - min[thin]) / f.End.Width, 0, 1));
        Vector2 Uv(int axis, bool plus, Vector3 p)
        {
            float down = max[thin] - p[thin], across = axis == wide && size[wide] > 1e-6f ? plus ? size[wide] - MathF.Min(down, size[wide]) : MathF.Min(down, size[wide]) : p[wide] - min[wide];
            return new(p[grain] / f.Band.Length + shift, v0 + across * scale);
        }
    }

    /// <summary>Moves the corners of a block a few millimetres inwards, each as far as it likes. Sides that touch something stay.</summary>
    /// <param name="warp">What the shape does to its corners. It comes first, because it may look at where exactly they are.</param>
    private Func<Vector3, Vector3>? Crooked(Vector3 min, Vector3 max, int grain, Faces hide, Func<Vector3, Vector3>? warp)
    {
        Vector3 size = max - min, place = Vector3.Transform((min + max) / 2, _transform);
        Vector3[] corners = [.. Enumerable.Range(0, 8).Select(i => new Vector3((i & 1) == 1 ? max.X : min.X, (i & 2) == 2 ? max.Y : min.Y, (i & 4) == 4 ? max.Z : min.Z)).Select(p => warp is null ? p : warp(p))];
        // A wedge has corners that meet. They have to go on doing so.
        if (corners.Where((a, i) => corners.Skip(i + 1).Any(b => Vector3.Distance(a, b) < 1e-3f)).Any()) return warp;
        var middle = corners.Aggregate((a, b) => a + b) / 8;
        var moved = new Vector3[8];
        // Straps and locks lie on the flat side of a board, so that one stays about where it was.
        float Most(int axis) => Stylized && size[axis] > MathF.Min(size.X, MathF.Min(size.Y, size.Z)) * 1.5f ? 0.016f : 0.007f;
        for (int i = 0; i < 8; i++)
            for (int axis = 0; axis < 3; axis++)
            {
                if (hide.HasFlag((Faces)(1 << (axis * 2 + 1 - (i >> axis & 1))))) continue;
                float far = middle[axis] - corners[i][axis];
                moved[i][axis] = MathF.Sign(far) * Rng.At(place, 10 + i * 3 + axis) * MathF.Min(Most(axis), MathF.Abs(far) * (axis == grain ? 0.024f : Stylized ? 0.26f : 0.18f));
            }
        return p =>
        {
            var t = Vector3.Clamp((p - min) / Vector3.Max(size, new(1e-6f)), Vector3.Zero, Vector3.One);
            var at = warp is null ? p : warp(p);
            for (int i = 0; i < 8; i++) at += moved[i] * ((i & 1) == 1 ? t.X : 1 - t.X) * ((i & 2) == 2 ? t.Y : 1 - t.Y) * ((i & 4) == 4 ? t.Z : 1 - t.Z);
            return at;
        };
    }

    /// <summary>How far a long piece of wood is off its straight line where it is cut. A free side comes in by its own measure; a piece that is nothing but long also bends as a whole.</summary>
    private Func<Vector3, int, Vector3> Bowed(Vector3 min, Vector3 max, int grain, int wide, int thin, Faces hide)
    {
        Vector3 size = max - min, place = Vector3.Transform((min + max) / 2, _transform);
        bool pole = size[wide] < size[thin] * 2.2f && size[grain] > size[wide] * 5;
        return (p, cut) =>
        {
            var off = Vector3.Zero;
            foreach (int axis in (int[])[wide, thin])
            {
                float t = (p[axis] - min[axis]) / size[axis], most = MathF.Min(axis == wide || pole ? 0.02f : 0.006f, size[axis] * (axis == wide ? 0.10f : 0.16f));
                // Both sides come in, but not at the same place: a board that was split, not sawn.
                float low = Free(axis, 0) ? Rng.At(place, 40 + axis * 4 + cut) * most : 0, high = Free(axis, 1) ? Rng.At(place, 60 + axis * 4 + cut) * most : 0;
                off[axis] = low * (1 - t) - high * t;
                if (pole) off[axis] += (Rng.At(place, 80 + axis) - 0.5f) * MathF.Min(size[axis] * 0.9f, size[grain] * 0.05f);
            }
            return off;
        };
        bool Free(int axis, int side) => !hide.HasFlag((Faces)(1 << (axis * 2 + 1 - side)));
    }

    /// <summary>
    /// A board sawn to an outline that is the same on both sides. It stands in the plane of X and Y and is <paramref name="thick"/> along Z; the grain runs up.
    /// </summary>
    /// <param name="outline">Half the width and the height, from the bottom to the top.</param>
    /// <param name="ends">Shows the cut faces at the bottom and the top.</param>
    public void Sawn(Finish f, IReadOnlyList<(float Half, float Y)> outline, float thick, float bevel = 0, bool ends = false)
    {
        float broad = outline.Max(p => p.Half), low = outline[0].Y, high = outline[^1].Y, t = thick / 2;
        if (!Visible(MathF.Max(broad * 2, high - low), MathF.Min(broad * 2, high - low))) return;
        var line = Simplify([.. outline.Select(p => new Vector3(p.Half, p.Y, 0))], Level switch { 0 => 0, 1 => broad * 0.12f, _ => broad * 0.35f });
        if (!Rich) bevel = 0;
        Vector3 middle = new(0, (low + high) / 2, 0), tint = Varied(f, middle), worn = tint * (1.16f + Wear * 0.22f);
        var (v0, v1) = Strip(f.Band, broad * 2, middle);
        float shift = Rng.At(Vector3.Transform(middle, _transform), 1);
        Vector2 Uv(float x, float y) => new(y / f.Band.Length + shift, Lerp(v0, v1, (x + broad) / (broad * 2)));
        for (int i = 0; i < line.Count - 1; i++)
        {
            Vector3 a = line[i], b = line[i + 1];
            foreach (int s in (int[])[-1, 1])
            {
                Quad(V(-a.X + bevel, a.Y, s * t, Vector3.UnitZ * s, tint), V(a.X - bevel, a.Y, s * t, Vector3.UnitZ * s, tint), V(b.X - bevel, b.Y, s * t, Vector3.UnitZ * s, tint), V(-b.X + bevel, b.Y, s * t, Vector3.UnitZ * s, tint), Vector3.UnitZ * s);
                var side = Normal(new Vector3(s * (b.Y - a.Y), a.X - b.X, 0));
                Quad(Edge(a, -1, side), Edge(a, 1, side), Edge(b, 1, side), Edge(b, -1, side), side);
                if (bevel > 0) foreach (int z in (int[])[-1, 1])
                    {
                        var n = Vector3.UnitZ * z;
                        Quad(V(s * (a.X - bevel), a.Y, z * t, n, worn), V(s * (b.X - bevel), b.Y, z * t, n, worn), V(s * b.X, b.Y, z * (t - bevel), side, worn), V(s * a.X, a.Y, z * (t - bevel), side, worn), n + side);
                    }
                // The narrow side shows the grain next to its edge.
                int Edge(Vector3 p, int z, Vector3 normal) => Vertex(f, new(s * p.X, p.Y, z * (t - bevel)), normal, new(p.Y / f.Band.Length + shift, Lerp(v0, v1, Math.Clamp(0.5f + s * 0.4f + z * t / (broad * 2), 0, 1))), tint);
            }
        }
        if (ends) foreach (int e in (int[])[0, 1])
            {
                var p = e == 0 ? line[0] : line[^1];
                var up = Vector3.UnitY * (e * 2 - 1);
                int End(float x, float z) => Vertex(f, new(x, p.Y, z), up, new(x * 0.5f / (f.End ?? f.Band).Length + shift, 0.5f + z * 0.5f / (f.End ?? f.Band).Width), tint, f.End);
                Quad(End(-p.X, -t), End(p.X, -t), End(p.X, t), End(-p.X, t), up);
            }

        int V(float x, float y, float z, Vector3 n, Vector3 color) => Vertex(f, new(x, y, z), n, Uv(x, y), color);
    }

    /// <summary>A block from one point to another. <paramref name="width"/> goes sideways to <paramref name="up"/>, <paramref name="thick"/> along it.</summary>
    public void Beam(Finish f, Vector3 from, Vector3 to, Vector3 up, float width, float thick, float bevel = 0, Edges edges = Edges.AlongX, Faces hide = Faces.None, float taper = 1)
    {
        if (Stylized && Close && f.Band == Bands.Wood && !Fine) { width *= 1.25f; thick *= 1.25f; bevel *= 1.25f; }
        float length = Vector3.Distance(from, to);
        Vector3 x = Normal(to - from), z = Normal(Vector3.Cross(x, up)), y = Vector3.Cross(z, x);
        var place = new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, from.X, from.Y, from.Z, 1);
        At(place, () => Block(f, new(0, -thick / 2, -width / 2), new(length, thick / 2, width / 2), bevel, edges, hide, 0,
            taper == 1 ? null : p => { float s = Lerp(1, taper, p.X / length); return new(p.X, p.Y * s, p.Z * s); }));
    }

    /// <summary>The part of a band that something of this width gets: whole boards where the band has boards.</summary>
    private (float From, float To) Strip(Band band, float width, Vector3 place)
    {
        if (band.Whole) return (0, 1);
        float roll = Rng.At(Vector3.Transform(place, _transform), 2);
        if (band.Planks > 1)
        {
            int count = Math.Clamp((int)MathF.Round(width / band.Width * band.Planks), 1, band.Planks), first = (int)(roll * (band.Planks - count + 1));
            return (first / (float)band.Planks, (first + count) / (float)band.Planks);
        }
        float part = MathF.Min(width / band.Width, 1), from = roll * (1 - part);
        return (from, from + part);
    }

    /// <summary>
    /// Something round, turned around the Y axis. <paramref name="profile"/> has radius and height from the bottom to the top along the outside;
    /// it may carry on over the rim and down the inside.
    /// </summary>
    /// <param name="upright">The grain runs up instead of around, as on legs and barrels.</param>
    /// <param name="crease">From this angle in degrees on, a corner of the profile is sharp.</param>
    /// <param name="facets">Every side is flat, as on a crystal.</param>
    /// <param name="open">Sides to leave out, counted from the back.</param>
    /// <param name="heap">The band lies on it as seen from above, for grain and embers.</param>
    public void Lathe(Finish f, Vector2[] profile, int sides, bool upright = false, float crease = 38, bool facets = false, bool top = false, bool bottom = false, Func<Vector3, Vector3>? warp = null, Func<int, int, bool>? open = null, float turn = 0, bool heap = false)
    {
        float radius = profile.Max(p => p.X), low = profile.Min(p => p.Y), high = profile.Max(p => p.Y);
        if (!Visible(MathF.Max(radius * 2, high - low), MathF.Min(radius * 2, high - low))) return;
        int all = sides;
        sides = open is null ? Round(sides, radius) : sides;
        if (Stylized && !f.Band.Glows && f.Band != Bands.Wood) warp = Uneven(warp, 0.02f, Vector3.Transform(default, _transform) * new Vector3(1, 0, 1));
        if (Stylized && Close && f.Band == Bands.Wood && radius < _diagonal * 0.05f && high - low > radius * 8)
        {
            // Handles and thin posts are branches: thick, and never straight.
            Vector2 aside = new(Rng.At(Vector3.Transform(new(0, low, 0), _transform), 11) - 0.5f, Rng.At(Vector3.Transform(new(0, low, 0), _transform), 12) - 0.5f);
            aside *= MathF.Min(radius * 2.6f, (high - low) * 0.05f);
            var then = warp;
            warp = p => { float bend = MathF.Sin(MathF.PI * (p.Y - low) / (high - low)); p = new(p.X * 1.18f + aside.X * bend, p.Y, p.Z * 1.18f + aside.Y * bend); return then is null ? p : then(p); };
        }
        if (Rustic && f.Band == Bands.Wood)
        {
            // Turned by eye: a little less than round, each in its own way.
            warp = Uneven(warp, Stylized ? 0.03f : 0.015f, Vector3.Transform(new(0, low, radius), _transform));
        }
        // From afar it also loses the points that hardly change the outline.
        var line = Simplify([.. profile.Select(p => new Vector3(p, 0))], Level switch { 0 => Rich || open is not null ? 0 : radius * (Small(radius) ? 0.09f : 0.03f), 1 => MathF.Max(_diagonal * 0.006f, radius * 0.06f), _ => MathF.Max(_diagonal * 0.02f, radius * 0.15f) });
        int rows = line.Count, columns = sides + 1;
        var points = new Vector3[rows, columns];
        var along = new float[rows];
        for (int r = 0; r < rows; r++)
        {
            if (r > 0) along[r] = along[r - 1] + Vector3.Distance(line[r], line[r - 1]);
            for (int c = 0; c < columns; c++)
            {
                float a = MathF.PI + turn + MathF.Tau * (c % sides) / sides;
                var p = new Vector3(MathF.Sin(a) * line[r].X, line[r].Y, MathF.Cos(a) * line[r].X);
                points[r, c] = warp is null ? p : warp(p);
            }
        }
        var sharp = new bool[rows];
        for (int r = 1; r < rows - 1; r++) sharp[r] = Vector3.Dot(Normal(line[r] - line[r - 1]), Normal(line[r + 1] - line[r])) < MathF.Cos(Radians(crease));

        Vector3 middle = new(0, (low + high) / 2, radius);
        var tint = Varied(f, middle);
        float shift = Rng.At(Vector3.Transform(middle, _transform), 1), around = radius * MathF.Tau;
        bool planks = upright && f.Band.Planks > 1;
        bool masonry = f.Band.Planks > 0;
        if (masonry && !upright) shift = 0;
        int waves = Math.Max(2, 2 * (int)MathF.Round(around / f.Band.Width / 2)), firstPlank = (int)(shift * 8);
        var (v0, v1) = masonry && !upright ? (0, 1) : Strip(f.Band, along[^1], middle);
        float girth = f.Band != Bands.Hay ? 0 : MathF.Max(1, MathF.Round(Enumerable.Range(0, rows).Max(r => Enumerable.Range(0, sides).Sum(c => Vector3.Distance(points[r, c], points[r, c + 1]))) / f.Band.Length));
        Vector2 Uv(int r, int c, int cell)
        {
            // Hay hangs down. Each row has the whole band, which stretches along the stalks.
            if (f.Band == Bands.Hay) return new(c / (float)sides * girth + shift, r % 2);
            if (heap) return new(points[r, c].X / f.Band.Length + shift, PingPong(0.5f + points[r, c].Z / f.Band.Width));
            if (planks) { int k = (firstPlank + cell * all / sides) % f.Band.Planks; return new(along[r] / f.Band.Length + shift, (k + c - cell) / (float)f.Band.Planks); }
            if (upright) return new(along[r] / f.Band.Length + shift, PingPong(c / (float)sides * waves));
            // Bricks and tiles come out even, so there is no seam.
            return new(c / (float)sides * (masonry ? MathF.Max(1, MathF.Round(around / f.Band.Length * 8)) / 8 : around / f.Band.Length) + shift, Lerp(v1, v0, along[r] / MathF.Max(along[^1], 1e-6f)));
        }
        Grid(f, points, Uv, tint, sharp, facets, true, planks, open);

        if (bottom) Disc(f, [.. Enumerable.Range(0, sides).Select(c => points[0, c])], false);
        if (top) Disc(f, [.. Enumerable.Range(0, sides).Select(c => points[rows - 1, c])], true);
    }

    /// <summary>A little less than round. What has the same <paramref name="place"/> is uneven in the same way, like a barrel and its hoops.</summary>
    private static Func<Vector3, Vector3> Uneven(Func<Vector3, Vector3>? then, float by, Vector3 place)
    {
        float roll = Rng.At(place, 9) * MathF.Tau;
        return p => { float a = MathF.Atan2(p.X, p.Z), less = 1 - by * 2 + by * MathF.Sin(a * 2 + roll) + by * MathF.Sin(a * 5 + roll * 3); p = new(p.X * less, p.Y, p.Z * less); return then is null ? p : then(p); };
    }

    public void Lathe(Finish f, (float R, float Y)[] profile, int sides, bool upright = false, float crease = 38, bool facets = false, bool top = false, bool bottom = false, Func<Vector3, Vector3>? warp = null, Func<int, int, bool>? open = null, float turn = 0, bool heap = false)
        => Lathe(f, [.. profile.Select(p => new Vector2(p.R, p.Y))], sides, upright, crease, facets, top, bottom, warp, open, turn, heap);

    /// <summary>A flat round thing that lies level: a lid, a floor, water.</summary>
    public void Plate(Finish f, float radius, float y, int sides)
    {
        if (!Visible(radius * 2, radius * 2)) return;
        sides = Round(sides, radius);
        var place = Stylized ? Uneven(null, 0.02f, Vector3.Transform(default, _transform) * new Vector3(1, 0, 1)) : p => p;
        Disc(f, [.. Enumerable.Range(0, sides).Select(c => { float a = MathF.PI + MathF.Tau * c / sides; return place(new Vector3(MathF.Sin(a) * radius, y, MathF.Cos(a) * radius)); })], true);
    }

    /// <summary>A flat round end, with the cut face of the material if it has one.</summary>
    private void Disc(Finish f, Vector3[] rim, bool up)
    {
        var band = f.End ?? f.Band;
        float minX = rim.Min(p => p.X), maxX = rim.Max(p => p.X), minZ = rim.Min(p => p.Z), depth = MathF.Max(rim.Max(p => p.Z) - minZ, 1e-6f);
        var middle = rim.Aggregate(Vector3.Zero, (a, b) => a + b) / rim.Length;
        var (v0, v1) = Strip(band, depth, middle);
        var tint = Varied(f, middle);
        var ids = rim.Select(p => Vertex(f, p, up ? Vector3.UnitY : -Vector3.UnitY, new((p.X - minX) / band.Length + Rng.At(middle, 5), v0 + (p.Z - minZ) / depth * (v1 - v0)), tint, band)).ToArray();
        for (int i = 2; i < ids.Length; i++) if (up) Triangle(ids[0], ids[i - 1], ids[i]); else Triangle(ids[0], ids[i], ids[i - 1]);
    }

    /// <summary>A net of points with smooth normals. Columns go to the right and rows go up, seen from outside.</summary>
    /// <param name="uv">Takes row, column and the column of the cell that asks.</param>
    private void Grid(Finish f, Vector3[,] points, Func<int, int, int, Vector2> uv, Vector3 tint, bool[]? sharpRows = null, bool facets = false, bool closed = false, bool splitColumns = false, Func<int, int, bool>? open = null)
    {
        int rows = points.GetLength(0), columns = points.GetLength(1);
        var group = new int[rows];
        for (int r = 1; r < rows; r++) group[r] = group[r - 1] + (sharpRows is not null && sharpRows[r] ? 1 : 0);
        var normals = new Dictionary<(int R, int C, int GroupR, int GroupC), Vector3>();
        // A closed ring starts and ends with the same column.
        (int, int, int, int) Key(int r, int c, int cellR, int cellC) => (r, closed ? c % (columns - 1) : c, group[cellR], facets ? cellC : 0);

        for (int r = 0; r < rows - 1; r++)
            for (int c = 0; c < columns - 1; c++)
            {
                var n = Vector3.Cross(points[r + 1, c + 1] - points[r, c], points[r + 1, c] - points[r, c + 1]);
                foreach (var (i, j) in Cell(r, c)) { var k = Key(i, j, r, c); normals[k] = normals.GetValueOrDefault(k) + n; }
            }
        var ids = new Dictionary<(int, int, int, int, int), int>();
        Span<int> v = stackalloc int[4];
        for (int r = 0; r < rows - 1; r++)
            for (int c = 0; c < columns - 1; c++)
            {
                if (open?.Invoke(r, c) == true) continue;
                int o = 0;
                foreach (var (i, j) in Cell(r, c))
                {
                    var (kr, _, gr, gc) = Key(i, j, r, c);
                    var id = (kr, j, gr, gc, splitColumns ? c : -1);
                    if (!ids.TryGetValue(id, out int at)) ids[id] = at = Vertex(f, points[i, j], normals[Key(i, j, r, c)], uv(i, j, c), tint);
                    v[o++] = at;
                }
                Triangle(v[0], v[1], v[2]);
                Triangle(v[0], v[2], v[3]);
            }
        static (int, int)[] Cell(int r, int c) => [(r, c), (r, c + 1), (r + 1, c + 1), (r + 1, c)];
    }

    /// <summary>Something round bent along a path: handles, hooks, ropes.</summary>
    /// <param name="taper">Thickness at the far end, compared to the near one.</param>
    /// <param name="ends">Closes both ends.</param>
    public void Tube(Finish f, IReadOnlyList<Vector3> path, float radius, int sides = 5, float taper = 1, bool ends = false)
    {
        float length = path.Zip(path.Skip(1), Vector3.Distance).Sum();
        if (!Visible(length, radius * 2)) return;
        if (!Rich && !(Fine && Close)) sides = Close && !Small(radius * 2) ? Math.Min(sides, 5) : 3;
        var line = Simplify(path, Level switch { 0 => Rich ? 0 : _diagonal * 0.005f, 1 => _diagonal * 0.012f, _ => _diagonal * 0.04f });
        int rows = line.Count;
        var points = new Vector3[rows, sides + 1];
        var along = new float[rows];
        var before = Normal(line[1] - line[0]);
        var side = Normal(Vector3.Cross(before, MathF.Abs(before.Y) > 0.9f ? Vector3.UnitZ : Vector3.UnitY));
        for (int r = 0; r < rows; r++)
        {
            if (r > 0) along[r] = along[r - 1] + Vector3.Distance(line[r], line[r - 1]);
            var way = Normal(r == 0 ? line[1] - line[0] : r == rows - 1 ? line[r] - line[r - 1] : Normal(line[r + 1] - line[r]) + Normal(line[r] - line[r - 1]));
            // Carry the sideways direction along without twisting.
            side = Normal(side - way * Vector3.Dot(side, way));
            var other = Vector3.Cross(way, side);
            float width = radius * Lerp(1, taper, along[r] / length);
            for (int c = 0; c <= sides; c++) { float a = MathF.Tau * (c % sides) / sides; points[r, c] = line[r] + (side * MathF.Cos(a) + other * MathF.Sin(a)) * width; }
        }
        var tint = Varied(f, line[0]);
        float shift = Rng.At(line[0], 1);
        Grid(f, points, (r, c, _) => new(along[r] / f.Band.Length + shift, PingPong(c * 2f / sides)), tint, null, false, true);
        if (!ends || Level > 0) return;
        foreach (int r in (int[])[0, rows - 1])
        {
            var n = Normal(r == 0 ? line[0] - line[1] : line[^1] - line[^2]);
            var ids = Enumerable.Range(0, sides).Select(c => Vertex(f, points[r, c], n, new(c * 0.02f, 0.5f), tint)).ToArray();
            for (int i = 2; i < sides; i++) if (r == 0) Triangle(ids[0], ids[i], ids[i - 1]); else Triangle(ids[0], ids[i - 1], ids[i]);
        }
    }

    /// <summary>A flat bar bent along a path, closed at both ends: the legs and arms of a plastic chair, a frame, a bracket.</summary>
    /// <param name="side">Across the bar. It is <c>Width</c> wide in this direction at every point, and <paramref name="thick"/> the other way.</param>
    public void Bar(Finish f, IReadOnlyList<(Vector3 At, float Width)> path, Vector3 side, float thick)
    {
        Vector3[] all = [.. path.Select(p => p.At)];
        float length = all.Zip(all.Skip(1), Vector3.Distance).Sum();
        if (!Visible(length, path.Max(p => p.Width))) return;
        var line = Simplify(all, Level switch { 0 => 0, 1 => _diagonal * 0.02f, _ => _diagonal * 0.05f });
        var points = new Vector3[line.Count, 5];
        var along = new float[line.Count];
        for (int r = 0; r < line.Count; r++)
        {
            if (r > 0) along[r] = along[r - 1] + Vector3.Distance(line[r], line[r - 1]);
            var way = Normal((r == 0 ? default : Normal(line[r] - line[r - 1])) + (r == line.Count - 1 ? default : Normal(line[r + 1] - line[r])));
            Vector3 x = side * path[Array.IndexOf(all, line[r])].Width / 2, z = Normal(Vector3.Cross(way, side)) * thick / 2;
            Vector3[] ring = [-x - z, x - z, x + z, -x + z];
            for (int c = 0; c < 5; c++) points[r, c] = line[r] + ring[c % 4];
        }
        var tint = Varied(f, line[0]);
        float shift = Rng.At(line[0], 1);
        Grid(f, points, (r, c, _) => new(along[r] / f.Band.Length + shift, PingPong(c * 0.5f)), tint, null, true, true);
        foreach (int r in (int[])[0, line.Count - 1])
        {
            var n = Normal(r == 0 ? line[0] - line[1] : line[^1] - line[^2]);
            var ids = Enumerable.Range(0, 4).Select(c => Vertex(f, points[r, c], n, new(shift + c * 0.02f, 0.5f), tint)).ToArray();
            Quad(ids[0], ids[1], ids[2], ids[3], n);
        }
    }

    /// <summary>A flat band of metal or leather that lies on a surface and bends with it. Its underside is left out.</summary>
    /// <param name="out">Away from the surface, for every point of the path.</param>
    public void Strap(Finish f, IReadOnlyList<Vector3> path, IReadOnlyList<Vector3> @out, float width, float thick)
    {
        float length = path.Zip(path.Skip(1), Vector3.Distance).Sum();
        if (!Visible(length, width)) return;
        bool flat = Level > 0; // from afar only the top is left
        int rows = path.Count, columns = flat ? 2 : 4;
        var points = new Vector3[rows, columns];
        var along = new float[rows];
        for (int r = 0; r < rows; r++)
        {
            if (r > 0) along[r] = along[r - 1] + Vector3.Distance(path[r], path[r - 1]);
            var way = Normal(path[Math.Min(r + 1, rows - 1)] - path[Math.Max(r - 1, 0)]);
            Vector3 n = Normal(@out[r]), left = Normal(Vector3.Cross(n, way)) * width / 2;
            if (flat) { points[r, 0] = path[r] + left + n * thick; points[r, 1] = path[r] - left + n * thick; }
            else { points[r, 0] = path[r] + left; points[r, 1] = path[r] + left * 0.86f + n * thick; points[r, 2] = path[r] - left * 0.86f + n * thick; points[r, 3] = path[r] - left; }
        }
        var tint = Varied(f, path[0]);
        var (v0, v1) = Strip(f.Band, width + thick * 2, path[0]);
        float shift = Rng.At(path[0], 1);
        Grid(f, points, (r, c, _) => new(along[r] / f.Band.Length + shift, Lerp(v0, v1, c / (columns - 1f))), tint, null, true);
    }

    /// <summary>A soft surface: <paramref name="shape"/> gives a point for U from left to right and V from bottom to top, seen from outside.</summary>
    /// <param name="mesh">Every row has the whole band, enlarged as much one way as the other. For nets.</param>
    public void Sheet(Finish f, int across, int up, Vector2 size, Func<float, float, Vector3> shape, bool[]? sharpRows = null, bool mesh = false)
    {
        if (!Visible(MathF.Max(size.X, size.Y), MathF.Min(size.X, size.Y))) return;
        if (Level > 0) { (across, up) = (Math.Max(1, across >> Level), Math.Max(1, up >> (mesh ? Level - 1 : Level))); sharpRows = null; }
        var points = new Vector3[up + 1, across + 1];
        for (int r = 0; r <= up; r++) for (int c = 0; c <= across; c++) points[r, c] = shape(c / (float)across, r / (float)up);
        var middle = points[up / 2, across / 2];
        var (v0, v1) = Strip(f.Band, size.Y, middle);
        float shift = Rng.At(middle, 1), larger = size.Y / up / f.Band.Width;
        Grid(f, points, (r, c, _) => mesh ? new(c / (float)across * size.X / f.Band.Length / larger, r % 2) : new(c / (float)across * size.X / f.Band.Length + shift, Lerp(v1, v0, r / (float)up)), Varied(f, middle), sharpRows);
    }

    /// <summary>Hay or straw that lies on something, seen from above only. Its light comes from straight up, so that it blends in with the ground.</summary>
    /// <param name="along">Its left and right edge from one end to the other. Where both are the same it is a tip.</param>
    public void Strand(Finish f, (Vector3 Left, Vector3 Right)[] along)
    {
        if (!Visible(Vector3.Distance(along[0].Left, along[^1].Left), Vector3.Distance(along[0].Left, along[0].Right))) return;
        float shift = Rng.At(along[0].Left, 3);
        int[] left = Side(p => p.Left, 0), right = Side(p => p.Right, 1);
        for (int i = 1; i < along.Length; i++)
        {
            if (along[i - 1].Left != along[i - 1].Right) Triangle(left[i - 1], left[i], right[i - 1]);
            if (along[i].Left != along[i].Right) Triangle(right[i - 1], left[i], right[i]);
        }

        int[] Side(Func<(Vector3 Left, Vector3 Right), Vector3> edge, int across) =>
            [.. along.Select((p, i) => Vertex(f, edge(p), Vector3.UnitY, new(shift + across * Vector3.Distance(along[^2].Left, along[^2].Right) / f.Band.Length, i / (along.Length - 1f)), f.Tint))];
    }

    /// <summary>
    /// A flat face with corners against the clock. Masonry carries on over all faces of a prop, and where a face is higher than the band, the band repeats.
    /// </summary>
    public void Face(Finish f, params Vector3[] corners) => Face(f, corners, false);
    /// <summary>The same for small faces: always in one piece, so that its edges meet those of its neighbours.</summary>
    public void Patch(Finish f, params Vector3[] corners) => Face(f, corners, true);

    private void Face(Finish f, Vector3[] corners, bool whole)
    {
        var n = Vector3.Zero;
        for (int i = 1; i < corners.Length - 1; i++) n += Vector3.Cross(corners[i] - corners[0], corners[i + 1] - corners[0]);
        if (n.LengthSquared() < 1e-14f) return;
        n = Normal(n);
        Vector3 up = Normal(MathF.Abs(n.Y) > 0.95f ? -Vector3.UnitZ : Vector3.UnitY - n * n.Y), right = Vector3.Cross(up, n);
        float low = corners.Min(p => Vector3.Dot(p, up)), high = corners.Max(p => Vector3.Dot(p, up)), width = f.Band.Width;
        var tint = f.Tint;
        // From afar one stretched band is enough.
        if (whole || Level == 2 || high - low < width * 0.02f) { Piece([.. corners], low, MathF.Max(high - low, width)); return; }
        for (float from = MathF.Floor(low / width + 0.02f) * width; from < high - width * 0.02f; from += width)
            Piece(Cut(Cut([.. corners], from <= low ? float.MinValue : from, 1), from + width * 1.02f >= high ? float.MaxValue : from + width, -1), from, width);

        void Piece(List<Vector3> loop, float from, float over)
        {
            if (loop.Count < 3) return;
            // Every row of folded steel is moved by whole folds, or the same rust would be above itself.
            float slip = f.Band == Bands.Corrugated ? MathF.Round(from / over * 2.4f) / 6 : 0;
            var ids = loop.Select(p => Vertex(f, p, n, new(Vector3.Dot(p, right) / f.Band.Length + slip, 1 - Math.Clamp((Vector3.Dot(p, up) - from) / over, 0, 1)), tint)).ToArray();
            for (int i = 2; i < ids.Length; i++) Triangle(ids[0], ids[i - 1], ids[i]);
        }
        List<Vector3> Cut(List<Vector3> loop, float at, int side) // keeps what is above, or below, a height
        {
            if (MathF.Abs(at) > 1e6f) return loop;
            var kept = new List<Vector3>();
            for (int i = 0; i < loop.Count; i++)
            {
                Vector3 a = loop[i], b = loop[(i + 1) % loop.Count];
                float da = (Vector3.Dot(a, up) - at) * side, db = (Vector3.Dot(b, up) - at) * side;
                if (da >= 0) kept.Add(a);
                if (da > 1e-6f && db < -1e-6f || da < -1e-6f && db > 1e-6f) kept.Add(Vector3.Lerp(a, b, da / (da - db)));
            }
            return kept;
        }
    }

    /// <summary>A flat face that is seen from both sides, like wire mesh.</summary>
    public void BothFaces(Finish f, params Vector3[] corners) { Face(f, corners); Face(f, [.. corners.Reverse()]); }

    /// <summary>A flat piece of wood that faces +Z more or less, with its grain along X (0) or Y (1).</summary>
    private void Flat(Finish f, int grain, params Vector3[] corners)
    {
        int across = 1 - grain;
        float low = corners.Min(p => p[across]), wide = MathF.Max(corners.Max(p => p[across]) - low, 1e-5f);
        var middle = corners.Aggregate(Vector3.Zero, (a, b) => a + b) / corners.Length;
        var (v0, v1) = Strip(f.Band, wide, middle);
        float shift = Rng.At(Vector3.Transform(middle, _transform), 1);
        var n = Normal(Vector3.Cross(corners[1] - corners[0], corners[2] - corners[0]));
        var tint = Varied(f, middle);
        var ids = corners.Select(p => Vertex(f, p, n, new(p[grain] / f.Band.Length + shift, Lerp(v0, v1, (p[across] - low) / wide)), tint)).ToArray();
        for (int i = 2; i < ids.Length; i++) Triangle(ids[0], ids[i - 1], ids[i]);
    }

    /// <summary>A flat face that shows a whole band from its lower to its upper edge, and U from <paramref name="u0"/> to <paramref name="u1"/>. For windows and screens.</summary>
    public void Picture(Finish f, Vector3 lowerLeft, Vector3 right, Vector3 up, float u0 = 0, float u1 = 0.25f)
    {
        // Broken pieces are closed, and a picture is not.
        if (Broken || !Visible(MathF.Max(right.Length(), up.Length()), MathF.Min(right.Length(), up.Length()))) return;
        var n = Vector3.Cross(right, up);
        int a = Vertex(f, lowerLeft, n, new(u0, 1), f.Tint), b = Vertex(f, lowerLeft + right, n, new(u1, 1), f.Tint), c = Vertex(f, lowerLeft + right + up, n, new(u1, 0), f.Tint), d = Vertex(f, lowerLeft + up, n, new(u0, 0), f.Tint);
        Triangle(a, b, c);
        Triangle(a, c, d);
    }

    /// <summary>Four walls and a top, all with <see cref="Face"/>.</summary>
    public void Masonry(Finish f, Vector3 min, Vector3 max, Faces hide = Faces.Bottom, float batter = 0)
    {
        Vector3 P(int x, int y, int z) => new(x < 0 ? min.X + y * batter : max.X - y * batter, y == 0 ? min.Y : max.Y, z < 0 ? min.Z + y * batter : max.Z - y * batter);
        if (!hide.HasFlag(Faces.Front)) Face(f, P(-1, 0, 1), P(1, 0, 1), P(1, 1, 1), P(-1, 1, 1));
        if (!hide.HasFlag(Faces.Back)) Face(f, P(1, 0, -1), P(-1, 0, -1), P(-1, 1, -1), P(1, 1, -1));
        if (!hide.HasFlag(Faces.Right)) Face(f, P(1, 0, 1), P(1, 0, -1), P(1, 1, -1), P(1, 1, 1));
        if (!hide.HasFlag(Faces.Left)) Face(f, P(-1, 0, -1), P(-1, 0, 1), P(-1, 1, 1), P(-1, 1, -1));
        if (!hide.HasFlag(Faces.Top)) Face(f, P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), P(-1, 1, -1));
        if (!hide.HasFlag(Faces.Bottom)) Face(f, P(-1, 0, -1), P(1, 0, -1), P(1, 0, 1), P(-1, 0, 1));
    }
}
