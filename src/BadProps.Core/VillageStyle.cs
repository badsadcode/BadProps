using System.Numerics;

namespace BadProps.Core;

/// <summary>
/// The colours of one kind of village, so that its props look as if they were made there. The names are the ones BadVillages writes into the tags of a place.
/// All colours are sRGB, as in its list.
/// </summary>
/// <param name="Wood">What good furniture is made of.</param>
/// <param name="Boards">Plainer and mostly lighter wood.</param>
/// <param name="Accent">The colour people like best for cloth.</param>
/// <param name="Second">Another one, from doors and shutters.</param>
public sealed record VillageStyle(string Id, string Label, uint Wood, uint Boards, uint Stone, uint Accent, uint Second)
{
    // Another style is another line here.
    public static IReadOnlyList<VillageStyle> All { get; } =
    [
        new("alpine", "Alpine", 0x5b3a23, 0x8a5a36, 0xc4bfb2, 0xa63327, 0x2f5d3a),
        new("cabins", "Log cabins", 0x6b4828, 0x7b5c40, 0x8b8781, 0x8a2f26, 0x2f5540),
        new("english", "Medieval English", 0x33291f, 0x4d4238, 0xaaa38f, 0xa13229, 0x4a5a48),
        new("highland", "Highland", 0x57483a, 0x74624f, 0x9a9486, 0x5a3f63, 0x2f5568),
        new("japanese", "Feudal Japanese", 0x3d2c20, 0x594636, 0x8f8f88, 0xb03a24, 0x6a5038),
        new("medieval", "Medieval European", 0x4f3a2a, 0x6e5641, 0xa09a8a, 0x8f3a2a, 0x5d7050),
        new("mediterranean", "Mediterranean", 0x6a4c33, 0x8a6b4c, 0xbfae8e, 0xa8442f, 0x3f7f8c),
        new("mudhuts", "Mud huts", 0x6a4a2f, 0x8a6642, 0xa08a6c, 0xb0482a, 0x2f6470),
        new("nordic", "Nordic", 0x5a4534, 0xa18569, 0x878a8b, 0x9c3a2b, 0x35586b),
        new("oasis", "Arabian oasis", 0x6b4a2e, 0x87633f, 0xc2a47a, 0xa8442f, 0x2f6f86),
        new("savanna", "African savanna", 0x6b4c30, 0x8a6844, 0x9d7a58, 0xa8452a, 0x7a3b22),
        new("slavic", "Slavic", 0x6b4e34, 0x7d6248, 0x8d8a80, 0xb8452f, 0x3d7a9c),
        new("stonehuts", "Stone huts", 0x54432f, 0x6c5a46, 0x8e8a80, 0x7a3b2a, 0x3f5a5c),
        new("vietnamese", "Vietnamese", 0x54321f, 0x7a5638, 0xa2937c, 0xb5301f, 0x3f6b54),
        new("viking", "Viking", 0x543d29, 0x7d6148, 0x83847f, 0xa8322a, 0x6e2f22),
        new("vikingturf", "Viking turf houses", 0x57432f, 0x75604b, 0x74757a, 0xa8322a, 0x7a3a28),
        new("wildwest", "Wild West", 0x6f5137, 0xa98d6c, 0xa8896a, 0xa8412a, 0x7a2f22),
    ];

    /// <summary>The style with this name, or null for "", which is none.</summary>
    public static VillageStyle? Find(string id) => id == "" ? null : All.FirstOrDefault(s => s.Id == id)
        ?? throw new FormatException($"There is no village style '{id}'. There are: {string.Join(", ", All.Select(s => s.Id))}.");

    /// <summary>What a band has to be multiplied with to look like a colour as a whole.</summary>
    /// <param name="full">1 is the very colour. Less is milder: dark ones stay readable, and grey stone doesn't turn blue against a warm texture.</param>
    internal static Vector3 Tint(uint color, Band band, float full)
    {
        Vector3 tint = Linear(new Vector3(color >> 16 & 255, color >> 8 & 255, color & 255) / 255) / band.Average;
        // A tint can only darken. Cutting off one channel would change the hue, so all go down together.
        tint /= MathF.Max(1, MathF.Max(tint.X, MathF.Max(tint.Y, tint.Z)));
        return new(MathF.Pow(tint.X, full), MathF.Pow(tint.Y, full), MathF.Pow(tint.Z, full));
    }

    internal static Vector3 Linear(Vector3 c) => new(MathF.Pow(c.X, 2.2f), MathF.Pow(c.Y, 2.2f), MathF.Pow(c.Z, 2.2f));
}
