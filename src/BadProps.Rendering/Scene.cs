using System.Numerics;
using BadProps.Core;

namespace BadProps.Rendering;

/// <summary>One prop somewhere in a picture.</summary>
/// <param name="Open">How far its moving parts are open, by name, from 0 to 1. Missing ones are as exported.</param>
public sealed record Placed(Prop Prop, Matrix4x4 Place, IReadOnlyDictionary<string, float>? Open = null);

public static class Scenes
{
    /// <summary>Many props beside each other in rows, the largest at the back.</summary>
    public static List<Placed> Rows(IReadOnlyList<Prop> props, float gap = 0.35f)
    {
        float area = props.Sum(p => (Size(p).X + gap) * (Size(p).Z + gap)), wide = MathF.Max(MathF.Sqrt(area) * 1.5f, props.Max(p => Size(p).X));
        var scene = new List<Placed>();
        float x = 0, z = 0, deep = 0;
        var row = new List<(Prop Prop, float X)>();
        foreach (var p in props.OrderByDescending(p => Size(p).Y).ThenByDescending(p => Size(p).X))
        {
            if (row.Count > 0 && x + Size(p).X > wide) End();
            row.Add((p, x + Size(p).X / 2));
            x += Size(p).X + gap;
            deep = MathF.Max(deep, Size(p).Z);
        }
        End();
        return scene;

        void End()
        {
            foreach (var (p, at) in row) scene.Add(new(p, Matrix4x4.CreateTranslation(new Vector3(at - (x - gap) / 2, 0, z + deep / 2) - new Vector3((p.Bounds.Min.X + p.Bounds.Max.X) / 2, p.Bounds.Min.Y, (p.Bounds.Min.Z + p.Bounds.Max.Z) / 2))));
            (x, z, deep) = (0, z + deep + gap, 0);
            row.Clear();
        }
        static Vector3 Size(Prop p) => p.Bounds.Max - p.Bounds.Min;
    }

    public static (Vector3 Min, Vector3 Max) Bounds(IReadOnlyList<Placed> scene)
    {
        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        foreach (var p in scene) { var (a, b) = p.Prop.Bounds; (min, max) = (Vector3.Min(min, a + p.Place.Translation), Vector3.Max(max, b + p.Place.Translation)); }
        return (min, max);
    }
}

public enum ViewMode { Shaded, Wireframe, Clay }

/// <param name="Level">Fixed level of detail, or -1 to choose by distance as a game does.</param>
public sealed record View(int Width, int Height, Vector3 Eye, Vector3 Target)
{
    public uint Framebuffer { get; init; }
    public float Angle { get; init; } = 0.6f;
    public ViewMode Mode { get; init; }
    public int Level { get; init; } = -1;
    public bool Collision { get; init; }
    /// <summary>Evening: little sun, so that candles and fires show.</summary>
    public bool Dusk { get; init; }
    /// <summary>Height of the ground; props on a wall or ceiling get a wall instead.</summary>
    public float Floor { get; init; }
    public bool Wall { get; init; }
    public Vector3 Background { get; init; } = new(0.30f, 0.315f, 0.33f);

    public Matrix4x4 Camera => Matrix4x4.CreateLookAt(Eye, Target, Vector3.UnitY);
    public Matrix4x4 Projection => Matrix4x4.CreatePerspectiveFieldOfView(Angle, Width / (float)Math.Max(1, Height), Math.Clamp(Vector3.Distance(Eye, Target) * 0.03f, 0.01f, 0.5f), 400);

    /// <summary>Far enough away to see everything in a box.</summary>
    public static View Of(Vector3 min, Vector3 max, int width, int height, float yaw = 0.6f, float pitch = 0.36f, float room = 1.06f)
    {
        const float angle = 0.6f;
        Vector3 middle = (min + max) / 2, way = new(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch));
        Vector3 right = Vector3.Normalize(Vector3.Cross(-way, Vector3.UnitY)), up = Vector3.Cross(right, -way);
        float tall = MathF.Tan(angle / 2), wide = tall * width / height, far = 0;
        for (int i = 0; i < 8; i++)
        {
            var p = new Vector3((i & 1) == 0 ? min.X : max.X, (i & 2) == 0 ? min.Y : max.Y, (i & 4) == 0 ? min.Z : max.Z) - middle;
            float near = Vector3.Dot(p, way);
            far = MathF.Max(far, near + MathF.Max(MathF.Abs(Vector3.Dot(p, right)) / wide, MathF.Abs(Vector3.Dot(p, up)) / tall) * room);
        }
        return new View(width, height, middle + way * far, middle) { Angle = angle, Floor = min.Y };
    }
}

public readonly record struct FrameStats(int Triangles, int DrawCalls, int Level);
