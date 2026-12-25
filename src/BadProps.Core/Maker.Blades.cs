using System.Numerics;
using static BadProps.Core.Geo;

namespace BadProps.Core;

/// <summary>Flat pieces of metal, for tools.</summary>
public sealed partial class Maker
{
    /// <summary>
    /// A plate that lies in the plane of X and Y and goes from rib to rib: axe bits, saws, shovels. Every rib has one point on the back and one on the edge.
    /// </summary>
    /// <param name="thick">Along Z at the back.</param>
    /// <param name="thin">The same at the edge. 0 is sharp.</param>
    /// <param name="ground">How much of it, from the edge on, is ground bright.</param>
    /// <param name="warp">Bends it.</param>
    public void Blade(Finish f, (Vector2 Back, Vector2 Edge)[] ribs, float thick, float thin = 0, float ground = 0, Func<Vector3, Vector3>? warp = null)
    {
        // From afar only some of the ribs are left, always with both ends.
        int step = Level == 0 || ribs.Length < 4 ? 1 : Level == 1 && ribs.Length < 7 ? 2 : Level == 1 || ribs.Length > 7 ? 3 : ribs.Length;
        if (step > 1) ribs = [.. ribs[..^1].Where((_, i) => i % step == 0 || step == ribs.Length && i == ribs.Length / 2), ribs[^1]];
        if (!Close) ground = 0;

        Vector3 P(int i, float t, int side) { var p = new Vector3(Vector2.Lerp(ribs[i].Back, ribs[i].Edge, t), side * Lerp(thick, thin, t) / 2); return warp is null ? p : warp(p); }
        var along = new float[ribs.Length];
        for (int i = 1; i < ribs.Length; i++) along[i] = along[i - 1] + Vector3.Distance(P(i - 1, 0.5f, 0), P(i, 0.5f, 0));
        var (v0, v1) = Strip(f.Band, ribs.Max(r => Vector2.Distance(r.Back, r.Edge)), P(0, 0, 0));
        var bright = f.Band == Bands.Iron ? Steel : f.Shade(1.25f);
        int last = ribs.Length - 1;
        for (int i = 0; i < last; i++)
        {
            foreach (int side in (int[])[-1, 1])
            {
                Side(f, 0, 1 - ground);
                if (ground > 0) Side(bright, 1 - ground, 1);
                void Side(Finish g, float from, float to) => Piece(g, (i, from, side), (i, to, side), (i + 1, to, side), (i + 1, from, side), P(i, 0, side) - P(i, 0, -side) + P(i + 1, 0, side) - P(i + 1, 0, -side));
            }
            var across = P(i, 1, 0) - P(i, 0, 0) + P(i + 1, 1, 0) - P(i + 1, 0, 0);
            Piece(f, (i, 0, -1), (i, 0, 1), (i + 1, 0, 1), (i + 1, 0, -1), -across);
            if (thin > 0) Piece(f, (i, 1, -1), (i, 1, 1), (i + 1, 1, 1), (i + 1, 1, -1), across);
        }
        Piece(f, (0, 0, -1), (0, 0, 1), (0, 1, 1), (0, 1, -1), P(0, 0.5f, 0) - P(1, 0.5f, 0));
        Piece(f, (last, 0, -1), (last, 0, 1), (last, 1, 1), (last, 1, -1), P(last, 0.5f, 0) - P(last - 1, 0.5f, 0));

        void Piece(Finish g, (int I, float T, int Side) a, (int I, float T, int Side) b, (int I, float T, int Side) c, (int I, float T, int Side) d, Vector3 outside)
        {
            var n = Vector3.Cross(At(c) - At(a), At(d) - At(b));
            if (n.LengthSquared() < 1e-14f) return;
            n = Normal(Vector3.Dot(n, outside) < 0 ? -n : n);
            Quad(V(a), V(b), V(c), V(d), n);
            Vector3 At((int I, float T, int Side) p) => P(p.I, p.T, p.Side);
            int V((int I, float T, int Side) p) => Vertex(g, At(p), n, new(along[p.I] / g.Band.Length, Lerp(v0, v1, p.T)), g.Tint);
        }
    }

    /// <summary>Teeth of a saw between two points in the plane of X and Y, pointing to the right of the way from one to the other. Only seen from close by.</summary>
    public void Teeth(Finish f, Vector2 from, Vector2 to, int count, float depth)
    {
        if (!Close) return;
        Vector2 way = (to - from) / count, @out = Vector2.Normalize(new(way.Y, -way.X)) * depth;
        for (int i = 0; i < count; i++)
        {
            Vector3 a = new(from + way * i, 0), b = new(from + way * (i + 1), 0), tip = new(from + way * (i + 0.5f) + @out, 0);
            foreach (int side in (int[])[-1, 1])
            {
                var n = Vector3.UnitZ * side;
                int[] v = [.. new[] { a, tip, b }.Select((p, k) => Vertex(f, p, n, new(k * 0.01f, 0.5f), f.Tint))];
                if (side > 0) Triangle(v[0], v[1], v[2]); else Triangle(v[0], v[2], v[1]);
            }
        }
    }
}
