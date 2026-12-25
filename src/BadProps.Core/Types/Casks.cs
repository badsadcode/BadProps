using System.Numerics;

namespace BadProps.Core.Types;

internal static class Casks
{
    internal static readonly ChoiceSetting Hoops = Setting.Choice("hoops", "Hoops", new("wood", "Bent wood", 0, 0.25f), new("iron", "Iron", 0.12f));
    internal static readonly Finish Water = new(Bands.Glass, new(0.23f, 0.36f, 0.40f));

    internal static Finish HoopFinish(Maker m) => m.Choice("hoops") == "iron" ? m.Iron : new Finish(Bands.Wood, m.Wood.Tint * 0.62f);

    public static readonly PropType Barrel = new("barrel", "Barrel", Category.Storage)
    {
        Size = new(0.62f, 0.86f, 0.62f), Min = new(0.2f, 0.25f, 0.2f), Max = new(1.4f, 1.8f, 1.4f), Budget = 360, Aliases = ["cask", "keg"],
        Settings =
        [
            Setting.Choice("inside", "Lid", new("closed", "Closed"), new("water", "Full of water", 2), new("empty", "Open and empty", 2)), Hoops,
            Setting.Number("belly", "Belly", 0.14f, 0, 0.3f, 0.01f, "How much wider it is in the middle"), Setting.Switch("tap", "Tap", false), Common.Wood,
        ],
        Make = m =>
        {
            float r = MathF.Min(m.W, m.D) / 2 - 0.006f, h = m.H, belly = m.Number("belly"), end = r * (1 - belly);
            const int staves = 14;
            float Radius(float y) { float t = y / h * 2 - 1; return Geo.Lerp(r, end, t * t); }
            float[] ys = [0, 0.22f, 0.5f, 0.78f, 1];
            m.Lathe(m.Boards, [.. ys.Select(t => new Vector2(Radius(t * h), t * h)), new(end - 0.02f, h), new(end - 0.028f, h - 0.035f)], staves, true, 50);
            string inside = m.Choice("inside");
            if (inside == "closed") m.Plate(new(m.Boards.Band, m.Boards.Tint), end - 0.026f, h - 0.034f, 12);
            else
            {
                float low = inside == "water" ? h * 0.86f : h * 0.12f;
                if (inside == "empty") m.Lathe(m.Boards.Shade(0.55f), [(end - 0.026f, h - 0.03f), (r - 0.03f, h / 2), (end - 0.03f, low)], staves, true, 80);
                m.Plate(inside == "water" ? Water : m.Boards.Shade(0.6f), (inside == "water" ? Radius(low) : end) - 0.026f, low, 12);
            }
            var hoop = HoopFinish(m);
            float tall = MathF.Min(0.05f, h * 0.055f);
            foreach (float t in (float[])[0.03f, 0.25f, 0.70f, 0.915f]) { float y = t * h; m.Hoop(hoop, Radius(y), y, Radius(y + tall), y + tall, staves); }
            if (m.On("tap"))
            {
                float y = h * 0.16f, z = Radius(y);
                m.Beam(m.Wood, new(0, y, z - 0.01f), new(0, y, z + 0.0f), Vector3.UnitY, 0.05f, 0.05f, 0.008f, Edges.AlongX);
            }
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
            if (inside == "closed") m.Holds(new(0, h, 0), end * 1.4f, end * 1.4f, 1); else m.Use("open", new(0, h, 0), Vector3.UnitZ);
        },
    };

    public static readonly PropType Bucket = new("bucket", "Bucket", Category.Household)
    {
        About = "Its handle swings.",
        Mounts = [Mount.Floor, Mount.Surface],
        Size = new(0.34f, 0.50f, 0.32f), Min = new(0.14f, 0.18f, 0.14f), Max = new(0.7f, 0.9f, 0.7f), Budget = 300, Aliases = ["pail"],
        Settings = [Setting.Switch("water", "Full of water", true), Hoops, Setting.Choice("handle", "Handle", new("rope", "Rope", 0, 0.3f), new("iron", "Iron", 0.15f)), Common.Wood],
        Make = m =>
        {
            float r = MathF.Min(m.W / 2 - 0.022f, m.D / 2 - 0.006f), h = m.H * 0.60f, foot = r * 0.80f;
            const int staves = 11;
            float Radius(float y) => Geo.Lerp(foot, r, y / h);
            m.Lathe(m.Boards, [(foot, 0), (r, h), (r - 0.018f, h), (r - 0.024f, h * 0.55f), (foot - 0.016f, h * 0.06f)], staves, true, 50, open: m.On("water") ? (row, _) => row == 3 : null);
            if (m.On("water")) m.Plate(Water, Radius(h * 0.78f) - 0.018f, h * 0.78f, 10); else m.Plate(m.Boards.Shade(0.6f), foot - 0.014f, h * 0.06f, 10);
            var hoop = HoopFinish(m);
            foreach (float t in (float[])[0.10f, 0.72f]) m.Hoop(hoop, Radius(t * h), t * h, Radius((t + 0.10f) * h), (t + 0.10f) * h, staves, 0.004f);
            bool rope = m.Choice("handle") == "rope";
            // Two staves stand up as ears.
            float ear = h + m.H * 0.09f;
            Maker.Sides(s => m.Always(() => m.Block(m.Wood, new(s * (r - 0.009f) - 0.010f, h * 0.6f, -r * 0.17f), new(s * (r - 0.009f) + 0.010f, ear, r * 0.17f), 0.004f, Edges.Top, Faces.Bottom, 1)));
            float hinge = Geo.Lerp(h, ear, 0.5f), reach = r + 0.012f;
            m.Hinged("handle", new(0, hinge, 0), Vector3.UnitX, 95, 0, () => m.At(0, hinge, 0, () => m.Always(() => m.Bail(rope ? m.Rope : m.Iron, reach, m.H - hinge - (rope ? 0.012f : 0.008f), rope ? 0.011f : 0.007f))));
            m.Bump(new(-r, 0, -r), new(r, h, r), true);
            m.Use("open", new(0, h, 0), Vector3.UnitZ);
        },
    };
}
