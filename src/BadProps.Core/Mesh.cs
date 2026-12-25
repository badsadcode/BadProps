using System.Numerics;
using System.Runtime.InteropServices;

namespace BadProps.Core;

/// <param name="Color">Linear RGBA8, multiplied with the texture.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct Vertex(Vector3 Position, Vector3 Normal, Vector2 Uv, uint Color);

/// <summary>Triangles whose texture coordinates are places on a band. <see cref="On"/> turns them into places on an atlas.</summary>
public sealed class MeshData(Vertex[] vertices, byte[] bands, int[] indices)
{
    public Vertex[] Vertices { get; } = vertices;
    /// <summary>For every vertex the <see cref="Band.Index"/>.</summary>
    public byte[] Bands { get; } = bands;
    public int[] Indices { get; } = indices;
    public int Triangles => Indices.Length / 3;

    public Vertex[] On(Atlas atlas) => [.. Vertices.Select((v, i) => v with { Uv = atlas.Map(Bands[i], v.Uv) })];

    public MeshData Moved(Matrix4x4 by) => new([.. Vertices.Select(v => v with { Position = Vector3.Transform(v.Position, by), Normal = Vector3.TransformNormal(v.Normal, by) })], Bands, Indices);

    public static MeshData Join(IReadOnlyList<MeshData> meshes)
    {
        var indices = new List<int>();
        int start = 0;
        foreach (var m in meshes) { indices.AddRange(m.Indices.Select(i => i + start)); start += m.Vertices.Length; }
        return new([.. meshes.SelectMany(m => m.Vertices)], [.. meshes.SelectMany(m => m.Bands)], [.. indices]);
    }

    public static uint Pack(Vector3 linear)
    {
        static uint Byte(float v) => (uint)Math.Clamp(v * 255 + 0.5f, 0, 255);
        return Byte(linear.X) | Byte(linear.Y) << 8 | Byte(linear.Z) << 16 | 0xFF000000;
    }

    public static Vector3 Linear(Vector3 srgb) => new(MathF.Pow(MathF.Max(srgb.X, 0), 2.2f), MathF.Pow(MathF.Max(srgb.Y, 0), 2.2f), MathF.Pow(MathF.Max(srgb.Z, 0), 2.2f));
}
