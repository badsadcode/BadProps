using System.Numerics;

namespace BadProps.Core.Types;

internal static class Beds
{
    public static readonly PropType Bed = new("bed", "Bed", Category.Furniture)
    {
        About = "The head is at the back.",
        Size = new(1.1f, 0.95f, 2.0f), Min = new(0.6f, 0.45f, 1.2f), Max = new(2.2f, 2.4f, 2.5f), Budget = 450,
        Settings =
        [
            Setting.Choice("style", "Style", new("boards", "Boards", 0, 0.5f), new("posts", "Posts and panels", 0.35f)),
            Setting.Switch("canopy", "Canopy", false, "Needs a place higher than 1.7 m"), Setting.Switch("made", "Made", true, "Off leaves the blanket turned back"), Common.Wood, Common.Cloth,
        ],
        Make = Build,
    };

    public static readonly PropType Bedding = new("bedding", "Bedding", Category.Furniture)
    {
        About = "Mattress, pillow and blanket for a bunk that is there already. The head is at the back.",
        Mounts = [Mount.Surface, Mount.Floor],
        Size = new(0.9f, 0.18f, 1.9f), Min = new(0.4f, 0.08f, 0.9f), Max = new(2.2f, 0.45f, 2.4f), Budget = 170,
        Settings = [Setting.Switch("made", "Made", true, "Off leaves the blanket turned back"), Common.Cloth],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, thick = m.H * 0.56f, inner = x - 0.014f, from = -z + (m.On("made") ? 0.24f : 0.52f) * m.D, wave = m.Random("blanket").Next() * 6;
            m.Block(m.Wealth < 0.3f ? m.Burlap : m.Linen, new(-inner, 0, -z), new(inner, thick, z - 0.012f), 0.03f, Edges.Top | Edges.AlongY, Faces.Bottom, 2);
            int pillows = m.W > 1.25f ? 2 : 1;
            float wide = inner * 2 / pillows, deep = MathF.Min(0.40f, m.D * 0.21f);
            for (int i = 0; i < pillows; i++) m.Cushion(m.Linen, new(-inner + wide * (i + 0.06f), thick - 0.01f, -z + 0.02f), new(-inner + wide * (i + 0.94f), m.H, -z + 0.02f + deep));
            Cover(m.Cloth, x - 0.004f, from, z, m.H * 0.09f, 0.01f, 5);
            Cover(m.Linen, x, from - 0.03f, from + 0.13f, m.H * 0.15f, thick * 0.45f, 1);
            m.Use("sleep", new(0, thick, 0), Vector3.UnitZ);

            void Cover(Finish cloth, float side, float a, float b, float puff, float hem, int along) => m.Sheet(cloth, 5, along, new(m.W + thick * 2, b - a), (u, v) =>
            {
                // The first two rows are the end that hangs down at the foot of the bed.
                float zz = along == 1 ? Geo.Lerp(b, a, v) : v < 0.01f ? b : Geo.Lerp(b - 0.014f, a, (v * along - 1) / (along - 1)), ripple = 0.5f + 0.5f * MathF.Sin(zz * 10 + wave), corner = MathF.Max(thick * 0.75f, thick - 0.02f), top = thick + puff * (0.6f + 0.4f * ripple);
                if (along > 1 && v < 0.01f) top = hem;
                return (int)MathF.Round(u * 5) switch
                {
                    0 => new(-side, hem, zz), 1 => new(-side + 0.003f * ripple, MathF.Min(top, corner), zz), 2 => new(-side + 0.05f, top, zz),
                    3 => new(side - 0.05f, top, zz), 4 => new(side - 0.003f * ripple, MathF.Min(top, corner), zz), _ => new(side, hem, zz),
                };
            });
        },
    };

    private static void Build(Maker m)
    {
        float w = m.W, d = m.D, x = w / 2, z = d / 2;
        bool canopy = m.On("canopy") && m.H > 1.7f, posts = m.Choice("style") == "posts" || canopy;
        float head = canopy ? MathF.Min(1.2f, m.H * 0.55f) : m.H, foot = MathF.Min(head * 0.68f, 0.68f), rail = Math.Clamp(head * 0.42f, 0.26f, 0.42f), post = posts ? 0.075f : 0.055f;

        foreach (int s in (int[])[-1, 1])
        {
            float px = s * (x - post / 2);
            foreach (int e in (int[])[-1, 1])
            {
                float high = canopy ? m.H - 0.05f : e < 0 ? head : foot, pz = e * (z - post / 2);
                if (posts)
                {
                    float knob = canopy ? 0 : 0.07f;
                    m.Block(m.Wood, new(px - post / 2, 0, pz - post / 2), new(px + post / 2, high - knob, pz + post / 2), 0.011f, Edges.AlongY | Edges.Top, Faces.Bottom);
                    if (!canopy) m.Lathe(m.Wood, [(post * 0.26f, high - knob), (post * 0.5f, high - knob * 0.45f), (post * 0.32f, high - knob * 0.08f), (0, high)], 7, crease: 85, warp: p => p + new Vector3(px, 0, pz));
                }
                else m.Block(m.Wood, new(px - post / 2, 0, pz - post / 2), new(px + post / 2, high, pz + post / 2), 0.009f, Edges.AlongY | Edges.Top, Faces.Bottom);
            }
            m.Block(m.Wood, new(px - 0.018f, rail - 0.17f, -z + post), new(px + 0.018f, rail, z - post), 0.009f, Edges.Top, Faces.Front | Faces.Back);
        }
        End(-z + post / 2, head - (posts ? 0.1f : 0.04f), true);
        End(z - post / 2, foot - (posts ? 0.1f : 0.04f), false);
        if (canopy) Canopy(m, x, z, post);

        // Mattress, pillows and a blanket that hangs over both rails.
        float inner = x - post * 0.5f, top = rail + 0.09f, z0 = -z + post, z1 = z - post;
        var ticking = m.Wealth < 0.3f ? m.Burlap : m.Linen;
        m.Block(ticking, new(-inner + 0.03f, rail - 0.1f, z0), new(inner - 0.03f, top, z1), 0.045f, Edges.Top, Faces.Bottom | Faces.Front | Faces.Back, 2);
        int pillows = w > 1.25f ? 2 : 1;
        float wide = (inner * 2 - 0.12f) / pillows;
        for (int i = 0; i < pillows; i++)
        {
            float px = -inner + 0.06f + wide * (i + 0.5f);
            m.Cushion(m.Linen, new(px - wide * 0.46f, top - 0.012f, z0 + 0.02f), new(px + wide * 0.46f, top + 0.11f, z0 + 0.38f));
        }
        var random = m.Random("blanket");
        float from = z0 + (m.On("made") ? 0.42f : 0.95f), drop = MathF.Min(0.2f, rail * 0.6f), wave = random.Next() * 6;
        Blanket(m.Cloth, from, z1 - 0.005f, 0.012f, drop);
        // The sheet folded over the edge of the blanket.
        Blanket(m.Linen, from - 0.04f, from + 0.15f, 0.024f, drop * 0.62f, 1, 0.006f);

        m.Use("sleep", new(0, top, 0), Vector3.UnitZ);
        m.Bump(new(-x, 0, -z), new(x, top, z));
        m.Bump(new(-x, 0, -z), new(x, head, -z + post));

        void End(float at, float high, bool isHead)
        {
            float half = x - post, y0 = rail - 0.2f;
            if (posts) m.At(0, 0, at, () => m.Panelled(m.Wood, new(-half, y0, -0.02f), new(half, high, 0.02f), 0.075f, 0.016f, true));
            else m.Planking(new(-half, y0, at - 0.017f), new(half, high, at + 0.017f), 0, 1, isHead ? 3 : 2, 0.007f, Edges.Front);
        }

        void Blanket(Finish cloth, float a, float b, float thick, float hang, int along = 4, float proud = 0)
        {
            // Across: hem, edge, three points on top, edge, hem.
            float outer = x + proud - 0.004f, y = top + thick;
            m.Sheet(cloth, 6, along, new(w + hang * 2, b - a), (u, v) =>
            {
                float zz = Geo.Lerp(b, a, v), ripple = MathF.Sin(zz * 11 + wave) * 0.5f + 0.5f;
                int i = (int)MathF.Round(u * 6);
                float side = i < 3 ? -1 : 1, puff = 0.018f * MathF.Sin(zz * 5 + wave) * (i == 3 ? 1 : 0.4f);
                return i switch
                {
                    0 or 6 => new(side * (outer - 0.002f * ripple), y - hang * (0.9f + 0.1f * ripple) - 0.03f, zz),
                    1 or 5 => new(side * (outer - 0.002f - 0.004f * (1 - ripple)), y - 0.045f, zz),
                    2 or 4 => new(side * (outer - 0.085f), y + 0.004f, zz),
                    _ => new(0, y + 0.022f + puff, zz),
                };
            });
        }
    }

    private static void Canopy(Maker m, float x, float z, float post)
    {
        float y = m.H, beam = 0.07f;
        Maker.Sides(s =>
        {
            m.Block(m.Wood, new(s * (x - post / 2) - 0.022f, y - beam, -z), new(s * (x - post / 2) + 0.022f, y, z), 0.008f, Edges.Bottom | Edges.Top, Faces.None, 2);
            m.Block(m.Wood, new(-x + post, y - beam, s * (z - post / 2) - 0.022f), new(x - post, y, s * (z - post / 2) + 0.022f), 0.008f, Edges.Bottom | Edges.Top, Faces.Left | Faces.Right, 0);
        });
        m.Block(m.Cloth, new(-x + 0.02f, y - 0.02f, -z + 0.02f), new(x - 0.02f, y - 0.008f, z - 0.02f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Front | Faces.Back, 2);
        // Curtains gathered at the four posts, as soft columns.
        foreach (int s in (int[])[-1, 1])
            foreach (int e in (int[])[-1, 1])
                m.At(s * (x - post * 1.0f), 0, e * (z - post * 1.9f), () => m.Lathe(m.Cloth, [(0.07f, 0.14f), (0.045f, y * 0.48f), (0.075f, y - beam)], 7, true, 80, warp: p => new(p.X * 0.6f, p.Y, p.Z * 1.25f)));
    }
}
