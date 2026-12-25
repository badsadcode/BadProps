using System.Numerics;

namespace BadProps.Core;

/// <summary>
/// Darkens the vertices that little light reaches: corners, undersides, the inside of a barrel. It costs no triangles and no texture.
/// </summary>
internal static class Occlusion
{
    private const int Rays = 28;
    private static readonly Vector3[] Hemisphere = [.. Enumerable.Range(0, Rays).Select(i =>
    {
        // Evenly spread, more of them straight up, where light counts most.
        float r = MathF.Sqrt((i + 0.5f) / Rays), a = i * 2.399963f;
        return new Vector3(r * MathF.Cos(a), r * MathF.Sin(a), MathF.Sqrt(1 - r * r));
    })];

    /// <param name="reach">How far away something can be and still cast a shadow, in metres.</param>
    /// <param name="hides">Whether light from a direction is blocked after some metres by what the prop stands on.</param>
    /// <returns>For every point how much of the light is missing, from 0 to 1.</returns>
    public static float[] Of(IReadOnlyList<Vector3> points, IReadOnlyList<Vector3> normals, IReadOnlyList<(Vector3 A, Vector3 B, Vector3 C)> blockers, float reach, Func<Vector3, Vector3, float> hides)
    {
        var missing = new float[points.Count];
        var near = new List<(Vector3 A, Vector3 AB, Vector3 AC)>();
        var known = new Dictionary<(Vector3, Vector3), float>();
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 n = normals[i], at = points[i] + n * 0.003f;
            if (known.TryGetValue((points[i], n), out missing[i])) continue;
            near.Clear();
            foreach (var (a, b, c) in blockers)
            {
                Vector3 low = Vector3.Min(a, Vector3.Min(b, c)), high = Vector3.Max(a, Vector3.Max(b, c));
                if (Vector3.DistanceSquared(Vector3.Clamp(at, low, high), at) > reach * reach) continue;
                if (Vector3.Dot(a - at, n) <= 1e-4f && Vector3.Dot(b - at, n) <= 1e-4f && Vector3.Dot(c - at, n) <= 1e-4f) continue; // behind the surface
                near.Add((a, b - a, c - a));
            }
            Vector3 side = Vector3.Normalize(Vector3.Cross(n, MathF.Abs(n.Y) > 0.9f ? Vector3.UnitX : Vector3.UnitY)), other = Vector3.Cross(n, side);
            float sum = 0;
            foreach (var h in Hemisphere)
            {
                var ray = side * h.X + other * h.Y + n * h.Z;
                float hit = MathF.Min(reach, hides(at, ray));
                foreach (var (a, ab, ac) in near) hit = MathF.Min(hit, Hit(at, ray, a, ab, ac));
                sum += 1 - hit / reach;
            }
            known[(points[i], n)] = missing[i] = sum / Rays;
        }
        return missing;
    }

    private static float Hit(Vector3 from, Vector3 ray, Vector3 a, Vector3 ab, Vector3 ac)
    {
        var p = Vector3.Cross(ray, ac);
        float d = Vector3.Dot(ab, p);
        if (MathF.Abs(d) < 1e-9f) return float.MaxValue;
        var t = from - a;
        float u = Vector3.Dot(t, p) / d;
        if (u is < 0 or > 1) return float.MaxValue;
        var q = Vector3.Cross(t, ab);
        float v = Vector3.Dot(ray, q) / d;
        if (v < 0 || u + v > 1) return float.MaxValue;
        float far = Vector3.Dot(ac, q) / d;
        return far > 1e-5f ? far : float.MaxValue;
    }
}
