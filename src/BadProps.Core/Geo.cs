using System.Numerics;

namespace BadProps.Core;

/// <summary>Small maths helpers.</summary>
public static class Geo
{
    public static float Lerp(float a, float b, float t) => a + (b - a) * t;
    public static float Smooth(float from, float to, float v) { float t = Math.Clamp((v - from) / (to - from), 0, 1); return t * t * (3 - 2 * t); }
    public static float Radians(float degrees) => degrees * MathF.PI / 180;

    /// <summary>Runs up from 0 to 1 and down again, so that a strip of texture can repeat without a seam.</summary>
    public static float PingPong(float v) { float t = v - 2 * MathF.Floor(v / 2); return t <= 1 ? t : 2 - t; }

    public static Matrix4x4 Place(float x, float y, float z, float turn = 0) => Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateTranslation(x, y, z);
    public static Matrix4x4 Place(Vector3 at, float turn = 0) => Place(at.X, at.Y, at.Z, turn);

    public static Vector3 Normal(Vector3 v) => v.LengthSquared() < 1e-14f ? Vector3.UnitY : Vector3.Normalize(v);

    /// <summary>Leaves out the points of a line that are closer to it than <paramref name="tolerance"/>.</summary>
    public static List<Vector3> Simplify(IReadOnlyList<Vector3> line, float tolerance)
    {
        var kept = new List<Vector3> { line[0] };
        Split(0, line.Count - 1);
        kept.Add(line[^1]);
        return kept;

        void Split(int a, int b)
        {
            float worst = tolerance;
            int at = -1;
            var along = line[b] - line[a];
            float length = MathF.Max(along.LengthSquared(), 1e-12f);
            for (int i = a + 1; i < b; i++)
            {
                float t = Math.Clamp(Vector3.Dot(line[i] - line[a], along) / length, 0, 1), far = Vector3.Distance(line[i], line[a] + along * t);
                if (far > worst) (worst, at) = (far, i);
            }
            if (at < 0) return;
            Split(a, at);
            kept.Add(line[at]);
            Split(at, b);
        }
    }
}

/// <summary>Random numbers from a seed. Every use has its own name, so a new one does not change the others.</summary>
public sealed class Rng(ulong seed)
{
    private ulong _state = Mix(seed + 0x9E3779B97F4A7C15);

    public static ulong Mix(ulong v)
    {
        v = (v ^ (v >> 30)) * 0xBF58476D1CE4E5B9;
        v = (v ^ (v >> 27)) * 0x94D049BB133111EB;
        return v ^ (v >> 31);
    }

    public static ulong Key(ulong seed, string name)
    {
        ulong hash = seed ^ 0xCBF29CE484222325;
        foreach (char c in name) hash = (hash ^ c) * 0x100000001B3;
        return Mix(hash);
    }

    /// <summary>A number from 0 to 1 that belongs to a place, whatever was built before it.</summary>
    public static float At(Vector3 place, int salt = 0)
    {
        static ulong Cell(float v) => (ulong)(long)MathF.Round(v * 500);
        ulong key = Mix(Cell(place.X) + Mix(Cell(place.Y) + Mix(Cell(place.Z) + Mix((ulong)salt))));
        return (key >> 40) / (float)(1 << 24);
    }

    public float Next() => ((_state = Mix(_state + 0x9E3779B97F4A7C15)) >> 40) / (float)(1 << 24);
    public float Between(float min, float max) => min + (max - min) * Next();
    /// <summary>Around zero, up to <paramref name="reach"/> either way.</summary>
    public float Around(float reach) => (Next() * 2 - 1) * reach;
    public bool Chance(float p) => Next() < p;
    public T Pick<T>(IReadOnlyList<T> list) => list[Math.Min((int)(Next() * list.Count), list.Count - 1)];
}

/// <summary>Smooth noise that repeats along x, for the textures.</summary>
public static class Noise
{
    private static float Cell(int x, int y, int seed)
    {
        uint h = (uint)x * 0x27D4EB2D ^ (uint)y * 0x165667B1 ^ (uint)seed * 0x9E3779B1;
        h = (h ^ (h >> 15)) * 0x85EBCA6B;
        h = (h ^ (h >> 13)) * 0xC2B2AE35;
        return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0xFFFFFF;
    }

    private static int Wrap(int v, int period) => ((v % period) + period) % period;

    /// <param name="period">Whole number of cells after which it repeats along x.</param>
    public static float At(float x, float y, int period, int seed)
    {
        int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
        float fx = x - x0, fy = y - y0;
        (fx, fy) = (fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy));
        int a = Wrap(x0, period), b = Wrap(x0 + 1, period);
        return Geo.Lerp(Geo.Lerp(Cell(a, y0, seed), Cell(b, y0, seed), fx), Geo.Lerp(Cell(a, y0 + 1, seed), Cell(b, y0 + 1, seed), fx), fy);
    }

    public static float Fractal(float x, float y, int period, int seed, int octaves = 4)
    {
        float sum = 0, weight = 0.5f, total = 0;
        for (int i = 0; i < octaves; i++, x *= 2, y *= 2, period *= 2, weight *= 0.5f) { sum += At(x, y, period, seed + i * 17) * weight; total += weight; }
        return sum / total;
    }

    /// <summary>Distances to the nearest and the second nearest of scattered points, and the number of the nearest.</summary>
    public static (float First, float Second, float Id) Cells(float x, float y, int period, int seed, float scatter = 0.8f)
    {
        int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
        float first = 9, second = 9, id = 0;
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                int cx = Wrap(x0 + i, period), cy = y0 + j;
                float dx = x0 + i + 0.5f + (Cell(cx, cy, seed) - 0.5f) * scatter - x, dy = cy + 0.5f + (Cell(cx, cy, seed + 1) - 0.5f) * scatter - y, d = MathF.Sqrt(dx * dx + dy * dy);
                if (d < first) (second, first, id) = (first, d, Cell(cx, cy, seed + 2));
                else if (d < second) second = d;
            }
        return (first, second, id);
    }
}
