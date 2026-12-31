using System.Buffers.Binary;
using System.IO.Compression;
using System.Numerics;

namespace BadProps.Core;

/// <summary>RGBA8, top row first.</summary>
public sealed class Image(int width, int height)
{
    private static readonly uint[] CrcTable = [.. Enumerable.Range(0, 256).Select(n => { uint c = (uint)n; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1; return c; })];

    public int Width { get; } = width;
    public int Height { get; } = height;
    public byte[] Pixels { get; } = new byte[width * height * 4];

    public void Set(int x, int y, Vector3 color, float solid = 1)
    {
        int i = (y * Width + x) * 4;
        for (int c = 0; c < 3; c++) Pixels[i + c] = (byte)Math.Clamp(color[c] * 255 + 0.5f, 0, 255);
        Pixels[i + 3] = (byte)Math.Clamp(solid * 255 + 0.5f, 0, 255);
    }

    /// <summary>Copies rows of another picture that is just as wide.</summary>
    public void Paste(Image from, int y) => from.Pixels.CopyTo(Pixels, y * Width * 4);

    /// <summary>Another picture of any size, put at a corner. What does not fit is cut off.</summary>
    public void Paste(Image from, int x, int y)
    {
        for (int row = 0; row < from.Height && row + y < Height; row++)
            Array.Copy(from.Pixels, row * from.Width * 4, Pixels, ((row + y) * Width + x) * 4, Math.Min(from.Width, Width - x) * 4);
    }

    /// <summary>An RGB file, or RGBA if there is a hole in it. The same pixels always give the same bytes.</summary>
    public byte[] ToPng()
    {
        bool holes = Enumerable.Range(0, Width * Height).Any(i => Pixels[i * 4 + 3] < 255);
        int channels = holes ? 4 : 3, stride = Width * channels;
        var rows = new byte[Height * (stride + 1)];
        for (int y = 0; y < Height; y++)
        {
            int o = y * (stride + 1);
            rows[o++] = 2; // each pixel as the difference to the one above
            for (int x = 0; x < Width; x++)
                for (int c = 0; c < channels; c++)
                {
                    int i = (y * Width + x) * 4 + c;
                    rows[o++] = (byte)(Pixels[i] - (y == 0 ? 0 : Pixels[i - Width * 4]));
                }
        }
        using var packed = new MemoryStream();
        using (var zip = new ZLibStream(packed, CompressionLevel.Optimal, true)) zip.Write(rows);

        using var file = new MemoryStream();
        file.Write([0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10]);
        var head = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(head, Width);
        BinaryPrimitives.WriteInt32BigEndian(head.AsSpan(4), Height);
        (head[8], head[9]) = (8, holes ? (byte)6 : (byte)2);
        Chunk("IHDR"u8, head);
        Chunk("IDAT"u8, packed.ToArray());
        Chunk("IEND"u8, []);
        return file.ToArray();

        void Chunk(ReadOnlySpan<byte> type, byte[] data)
        {
            var chunk = new byte[data.Length + 12];
            BinaryPrimitives.WriteInt32BigEndian(chunk, data.Length);
            type.CopyTo(chunk.AsSpan(4));
            data.CopyTo(chunk, 8);
            uint crc = uint.MaxValue;
            foreach (byte b in chunk.AsSpan(4, data.Length + 4)) crc = CrcTable[(crc ^ b) & 255] ^ (crc >> 8);
            BinaryPrimitives.WriteUInt32BigEndian(chunk.AsSpan(data.Length + 8), ~crc);
            file.Write(chunk);
        }
    }
}
