using System.Numerics;

namespace BadProps.Core.Types;

internal static class Storage
{
    internal static readonly NumberSetting Open = Setting.Number("open", "Open", 0, 0, 1, 0.05f, "How far it stands open in the exported file. A game can still move it.");

    public static readonly PropType Chest = new("chest", "Chest", Category.Storage)
    {
        About = "With a lid that opens and something inside, perhaps.",
        Size = new(1.0f, 0.58f, 0.54f), Min = new(0.3f, 0.2f, 0.2f), Max = new(1.8f, 1.0f, 0.9f), Budget = 560,
        Settings =
        [
            Setting.Choice("lid", "Lid", new("flat", "Flat", 0, 0.6f), new("domed", "Domed", 0.3f)), Setting.Choice("inside", "Inside", new("empty", "Empty", 0, 1), new("linen", "Linen", 2), new("coins", "Coins", 2)),
            Setting.Number("straps", "Iron straps", 2, 0, 4, 1), Open, Common.Wood, Common.Metal,
        ],
        Make = m =>
        {
            float w = m.W, d = m.D - 0.02f, x = w / 2 - (m.Wealth > 0.25f ? 0.018f : 0.009f), z = d / 2, thick = 0.028f, foot = m.H * 0.09f;
            bool domed = m.Choice("lid") == "domed";
            float lid = domed ? m.H * 0.32f : m.H * 0.17f, seam = m.H - lid;
            // Four walls of boards, so that it is hollow when the lid is up. The front has no straps in the way of the lock.
            int boards = Math.Clamp((int)MathF.Round((seam - foot) / 0.16f), 1, 3);
            m.Planking(new(-x, foot, z - thick), new(x, seam, z), 0, 1, boards, 0.007f, Edges.Front, Faces.Back | Faces.Bottom);
            m.Planking(new(-x, foot, -z), new(x, seam, -z + thick), 0, 1, 1, 0, Edges.None, Faces.Front | Faces.Bottom, m.Boards);
            Maker.Sides(s =>
            {
                m.Block(m.Boards, new(s * x - (s > 0 ? thick : 0), foot, -z + thick), new(s * x + (s > 0 ? 0 : thick), seam, z - thick), 0, Edges.None, (s > 0 ? Faces.Left : Faces.Right) | Faces.Front | Faces.Back | Faces.Bottom, 2);
                m.Block(m.Wood, new(s * (x - 0.05f) - 0.05f, 0, -z), new(s * (x - 0.05f) + 0.05f, foot + 0.004f, z), 0.008f, Edges.AlongY, Faces.Bottom, 2);
            });
            Hollow(m, new(-x + thick, foot + 0.02f, -z + thick), new(x - thick, seam, z - thick), m.Wood.Shade(0.62f), m.Choice("inside"));

            // Straps run over the front and the lid.
            int straps = (int)m.Number("straps");
            float[] at = [.. Enumerable.Range(0, straps).Select(i => straps == 1 ? 0 : Geo.Lerp(-x * 0.72f, x * 0.72f, i / (straps - 1f)))];
            float iron = MathF.Min(0.045f, w * 0.05f);
            foreach (float sx in at)
            {
                m.Strap(m.Metal, [new(sx, foot, z), new(sx, seam, z)], [Vector3.UnitZ, Vector3.UnitZ], iron, 0.005f);
                foreach (float t in (float[])[0.22f, 0.78f]) m.Stud(m.Metal, new(sx, Geo.Lerp(foot, seam, t), z + 0.005f), Vector3.UnitZ, 0.010f);
            }
            float hasp = Math.Clamp(w * 0.05f, 0.025f, 0.05f);
            m.Block(m.Metal, new(-hasp, seam - hasp * 2.6f, z), new(hasp, seam - hasp * 0.5f, z + 0.010f), 0.004f, Edges.Front, Faces.Back);
            if (m.Close) m.Lathe(m.Soot, [(hasp * 0.22f, 0), (0, 0.0008f)], 6, warp: p => new(p.X, seam - hasp * 1.7f - p.Z * 1.5f, z + 0.0102f + p.Y));
            if (m.Wealth > 0.25f)
                Maker.Sides(s => m.At(Geo.Place(s * x, Geo.Lerp(foot, seam, 0.62f), 0, s * MathF.PI / 2), () => m.RingPull(m.Metal, new(0, 0, 0), MathF.Min(0.045f, d * 0.1f))));

            m.Hinged("lid", new(0, seam, -z), -Vector3.UnitX, 105, m.Number("open"), () => Lid(m, x + 0.008f, z, seam, m.H, domed, at, iron, hasp));
            m.Use("open", new(0, seam, z), Vector3.UnitZ);
        },
    };

    private static void Lid(Maker m, float x, float z, float y0, float y1, bool domed, float[] straps, float iron, float hasp)
    {
        // The outline from the front edge over the top to the back edge.
        int steps = domed ? m.Level switch { 0 => 6, 1 => 4, _ => 2 } : 1;
        float rise = y1 - y0 - 0.005f, lip = domed ? rise * 0.34f : rise, front = z + 0.008f;
        var outline = new List<Vector2> { new(front, y0) };
        for (int i = 0; i <= steps; i++) { float a = MathF.PI * i / steps; outline.Add(domed ? new(MathF.Cos(a) * (front + z) / 2 + (front - z) / 2, y0 + lip + MathF.Sin(a) * (rise - lip)) : new(i == 0 ? front : -z, y0 + rise)); }
        outline.Add(new(-z, y0));
        if (!domed)
            m.Planking(new(-x, y0, -z), new(x, y0 + rise, front), 0, 2, 3, 0.009f, Edges.Top, Faces.Bottom);
        else
        {
            for (int i = 0; i < outline.Count - 1; i++)
            {
                Vector2 a = outline[i], b = outline[i + 1];
                Vector3 p0 = new(0, a.Y, a.X), p1 = new(0, b.Y, b.X), n = Geo.Normal(Vector3.Cross(p1 - p0, Vector3.UnitX));
                if (Vector3.Dot(n, (p0 + p1) / 2 - new Vector3(0, y0, 0)) < 0) n = -n;
                float wide = Vector3.Distance(p0, p1);
                var mid = (p0 + p1) / 2 - n * 0.009f;
                // One board for each step of the arch, its long edges planed.
                m.Beam(m.Wood, mid with { X = -x }, mid with { X = x }, n, wide, 0.018f, 0.004f, Edges.Top, Faces.Bottom | Faces.Front | Faces.Back | Faces.Left | Faces.Right);
            }
            Maker.Sides(s => m.Face(m.Wood, [.. (s < 0 ? outline : Enumerable.Reverse(outline)).Select(p => new Vector3(s * x, p.Y, p.X))]));
        }
        // The dark inside.
        float down = domed ? y0 + lip * 0.9f : y0 + rise * 0.4f;
        var dark = m.Wood.Shade(0.6f);
        if (m.Level < 2)
        {
            m.Face(dark, new(-x + 0.03f, down, front - 0.03f), new(-x + 0.03f, down, -z + 0.03f), new(x - 0.03f, down, -z + 0.03f), new(x - 0.03f, down, front - 0.03f));
            foreach (int s in (int[])[-1, 1])
            {
                m.Face(dark, s > 0 ? [new(x - 0.03f, y0, -z), new(x - 0.03f, y0, front), new(x - 0.03f, down, front), new(x - 0.03f, down, -z)] : [new(-x + 0.03f, y0, front), new(-x + 0.03f, y0, -z), new(-x + 0.03f, down, -z), new(-x + 0.03f, down, front)]);
                m.Face(m.Wood, s > 0 ? [new(x - 0.03f, y0, front), new(x - 0.03f, y0, -z), new(x, y0, -z), new(x, y0, front)] : [new(-x, y0, front), new(-x, y0, -z), new(-x + 0.03f, y0, -z), new(-x + 0.03f, y0, front)]);
            }
            m.Face(dark, new(x - 0.03f, y0, front - 0.03f), new(-x + 0.03f, y0, front - 0.03f), new(-x + 0.03f, down, front - 0.03f), new(x - 0.03f, down, front - 0.03f));
            m.Face(m.Wood, new(-x + 0.03f, y0, front), new(-x + 0.03f, y0, front - 0.03f), new(x - 0.03f, y0, front - 0.03f), new(x - 0.03f, y0, front));
        }
        foreach (float sx in straps)
        {
            var path = outline.Select(p => new Vector3(sx, p.Y, p.X)).ToList();
            var normals = new List<Vector3>();
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 before = path[Math.Max(i - 1, 0)], after = path[Math.Min(i + 1, path.Count - 1)], n = Geo.Normal(Vector3.Cross(after - before, Vector3.UnitX));
                normals.Add(i == 0 ? Vector3.UnitZ : i == path.Count - 1 ? -Vector3.UnitZ : domed ? (n.Y < 0 ? -n : n) : Geo.Normal(new(0, 1, i == 1 ? 1 : -1)));
            }
            m.Strap(m.Metal, path, normals, iron, 0.005f);
        }
        m.Block(m.Metal, new(-hasp * 0.45f, y0 - hasp * 1.1f, front), new(hasp * 0.45f, y0 + MathF.Min(rise * 0.7f, hasp * 1.2f), front + 0.012f), 0.003f, Edges.Front, Faces.Back);
    }

    /// <summary>The inside of a box, seen from above, with something in it.</summary>
    internal static void Hollow(Maker m, Vector3 min, Vector3 max, Finish wall, string inside)
    {
        if (m.Level == 2) return;
        m.Face(wall, new(min.X, min.Y, min.Z), new(max.X, min.Y, min.Z), new(max.X, max.Y, min.Z), new(min.X, max.Y, min.Z));
        m.Face(wall, new(max.X, min.Y, max.Z), new(min.X, min.Y, max.Z), new(min.X, max.Y, max.Z), new(max.X, max.Y, max.Z));
        m.Face(wall, new(max.X, min.Y, min.Z), new(max.X, min.Y, max.Z), new(max.X, max.Y, max.Z), new(max.X, max.Y, min.Z));
        m.Face(wall, new(min.X, min.Y, max.Z), new(min.X, min.Y, min.Z), new(min.X, max.Y, min.Z), new(min.X, max.Y, max.Z));
        float w = max.X - min.X, d = max.Z - min.Z, h = max.Y - min.Y;
        var random = m.Random("inside");
        switch (inside)
        {
            case "linen":
                foreach (int s in (int[])[-1, 1]) m.Cushion(s < 0 ? m.Linen : m.Cloth, new((min.X + max.X) / 2 + (s - 1) * w / 4, min.Y + h * 0.5f, min.Z), new((min.X + max.X) / 2 + (s + 1) * w / 4, min.Y + h * (0.74f + 0.04f * s), max.Z), 3, 3);
                break;
            case "coins":
                float a = random.Next() * 6;
                m.Sheet(new(Bands.Metal, new(1, 0.76f, 0.26f)), 8, 5, new(w, d), (u, v) =>
                    new(Geo.Lerp(min.X, max.X, u), min.Y + h * (0.45f + 0.28f * MathF.Sin(u * MathF.PI) * MathF.Sin(v * MathF.PI) + 0.05f * Rng.At(new(u, v, a))), Geo.Lerp(max.Z, min.Z, v)));
                break;
            default:
                m.Face(wall, new(min.X, min.Y, max.Z), new(max.X, min.Y, max.Z), new(max.X, min.Y, min.Z), new(min.X, min.Y, min.Z));
                break;
        }
    }

    public static readonly PropType Cupboard = new("cupboard", "Cupboard", Category.Storage)
    {
        About = "Doors below or all the way up. The open kind has shelves for dishes above.",
        Size = new(1.1f, 1.85f, 0.5f), Min = new(0.5f, 0.7f, 0.28f), Max = new(2.2f, 2.5f, 0.8f), Budget = 620, Aliases = ["dresser", "wardrobe"],
        Settings =
        [
            Setting.Choice("style", "Style", new("dresser", "Open shelves above", 0.1f, 0.8f), new("closed", "Doors all the way", 0.4f), new("plain", "Plain boards", 0, 0.4f), new("open", "Shelves without doors", 2)),
            Setting.Switch("filled", "Crockery", true), Setting.Switch("drawer", "Drawers", true), Open, Common.Wood, Common.Metal,
        ],
        Make = m =>
        {
            string style = m.Choice("style");
            float w = m.W, h = m.H, x = w / 2, d = m.D, z = d / 2 - 0.012f, back = -d / 2, thick = 0.03f, plinth = MathF.Min(0.09f, h * 0.08f);
            bool dresser = style == "dresser" && h > 1.3f, plain = style == "plain", open = style == "open";
            float cornice = MathF.Min(0.07f, h * 0.05f), lower = dresser ? MathF.Min(0.9f, h * 0.48f) : h - cornice, body = x - 0.02f;

            Carcass(0, lower, z);
            if (dresser)
            {
                // The worktop stands out, and the shelves above are less deep.
                m.Block(m.Wood, new(-x, lower, back), new(x, lower + 0.035f, d / 2), 0.009f, Edges.Top | Edges.Bottom, Faces.Back, 0);
                float deep = back + d * 0.56f, y0 = lower + 0.035f, y1 = h - cornice;
                Maker.Sides(s => m.Block(m.Wood, new(s * body - (s > 0 ? thick : 0), y0, back), new(s * body + (s > 0 ? 0 : thick), y1, deep), 0.007f, Edges.Front, Faces.Bottom | Faces.Top | Faces.Back, 1));
                m.Block(m.Boards.Shade(0.72f), new(-body + thick, y0, back), new(body - thick, y1, back + 0.015f), 0, Edges.None, ~Faces.Front, 1);
                Crown(y1, deep);
                int shelves = Math.Max(1, (int)((y1 - y0) / 0.36f) - 1);
                float step = (y1 - y0) / (shelves + 1);
                for (int i = 0; i <= shelves; i++)
                {
                    float y = y0 + step * i;
                    if (i > 0) m.Block(m.Wood, new(-body + thick, y - 0.022f, back + 0.015f), new(body - thick, y, deep - 0.012f), 0.005f, Edges.Front, Faces.Left | Faces.Right | Faces.Back, 0);
                    if (m.On("filled") && i > 0) Goods.Dishes(m, "shelf" + i, new(0, y, (back + deep) / 2 + 0.01f), (body - thick) * 2 - 0.08f, deep - back - 0.06f, step - 0.06f);
                    m.Holds(new(0, y, (back + deep) / 2), (body - thick) * 2, deep - back - 0.03f, step - 0.03f);
                }
                m.Bump(new(-x, lower + 0.035f, back), new(x, h, deep));
            }
            else Crown(lower, z);
            m.Bump(new(-x, 0, back), new(x, dresser ? lower + 0.035f : h, d / 2));
            if (!open) m.Use("open", new(0, MathF.Min(lower * 0.62f, 1.1f), z), Vector3.UnitZ);

            void Crown(float y, float front)
            {
                m.Block(m.Wood, new(-body, y, back), new(body, y + cornice, front), 0, Edges.None, Faces.Back | Faces.Bottom, 0, p => p.Y > y + 0.001f ? new(MathF.CopySign(x, p.X), p.Y, p.Z > back + 0.01f ? MathF.Min(p.Z + 0.02f, d / 2) : p.Z) : p);
            }

            void Carcass(float y0, float y1, float front)
            {
                Maker.Sides(s =>
                {
                    m.Block(m.Boards, new(s * body - (s > 0 ? thick : 0), y0, back), new(s * body + (s > 0 ? 0 : thick), y1, front - 0.02f), 0, Edges.None, Faces.Top | Faces.Bottom | Faces.Front | Faces.Back, 1);
                    m.Block(m.Wood, new(s * (body - 0.03f) - 0.03f, y0, front - 0.03f), new(s * (body - 0.03f) + 0.03f, y1, front), 0.007f, Edges.AlongY, Faces.Top | Faces.Bottom | Faces.Back, 1);
                });
                m.Block(m.Wood, new(-body + 0.06f, plinth * 0.35f, front - 0.028f), new(body - 0.06f, plinth, front - 0.004f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Back | (open ? Faces.None : Faces.Top), 0);
                m.Block(m.Boards, new(-body, y0, back), new(body, y1, back + 0.012f), 0, Edges.None, ~Faces.Back, 1);
                // Closed doors hide it, open ones show it.
                var dark = m.Wood.Shade(open ? 0.8f : 0.6f);
                if (m.Level == 0 || open)
                {
                    m.Face(dark, new(-body + thick, plinth, back + 0.013f), new(body - thick, plinth, back + 0.013f), new(body - thick, y1, back + 0.013f), new(-body + thick, y1, back + 0.013f));
                    m.Face(dark, new(-body + thick, plinth, front - 0.03f), new(body - thick, plinth, front - 0.03f), new(body - thick, plinth, back), new(-body + thick, plinth, back));
                    Maker.Sides(s => m.Face(dark, s < 0 ? [new(-body + thick, plinth, front - 0.02f), new(-body + thick, plinth, back), new(-body + thick, y1, back), new(-body + thick, y1, front - 0.02f)] : [new(body - thick, plinth, back), new(body - thick, plinth, front - 0.02f), new(body - thick, y1, front - 0.02f), new(body - thick, y1, back)]));
                    int inner = Math.Max(1, (int)((y1 - plinth) / 0.45f));
                    for (int i = 0; i < inner; i++)
                    {
                        float y = Geo.Lerp(plinth, y1, i / (float)inner);
                        if (i > 0) m.Block(open ? m.Wood : dark, new(-body + thick, y - 0.01f, back + 0.013f), new(body - thick, y + 0.01f, front - 0.05f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Back, 0);
                        if (!open) continue;
                        float room = (y1 - plinth) / inner, on = i > 0 ? y + 0.01f : y;
                        m.Holds(new(0, on, (back + front) / 2), (body - 0.07f) * 2, front - back - 0.07f, room - 0.03f);
                        if (m.On("filled")) Goods.Dishes(m, "shelf" + i, new(0, on, (back + front) / 2 - 0.02f), (body - 0.12f) * 2, front - back - 0.10f, room - 0.06f);
                    }
                    if (open) return;
                }
                float drawer = m.On("drawer") && !plain && y1 > 0.6f ? 0.15f : 0, doorTop = y1 - drawer, half = body - 0.06f;
                if (drawer > 0)
                {
                    m.Block(m.Wood, new(-half, doorTop - 0.018f, front - 0.028f), new(half, doorTop + 0.018f, front - 0.004f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Back, 0);
                    doorTop -= 0.018f;
                    foreach (int s in (int[])[-1, 1])
                    {
                        float a = s < 0 ? -half : 0.004f, b = s < 0 ? -0.004f : half, low = y1 - drawer + 0.02f, high = y1 - 0.012f;
                        m.Sliding(s < 0 ? "drawer_left" : "drawer_right", new((a + b) / 2, (low + high) / 2, front - 0.02f), Vector3.UnitZ, d * 0.55f, m.Number("open"), () =>
                        {
                            m.Always(() => m.Block(m.Wood, new(a + 0.003f, low, front - 0.02f), new(b - 0.003f, high, front + 0.004f), 0.008f, Edges.Front, Faces.Back, 0));
                            m.RingPull(m.Metal, new((a + b) / 2, (low + high) / 2 + 0.012f, front + 0.004f), 0.022f);
                            if (!m.Close) return;
                            float end = back + d * 0.3f;
                            Hollow(m, new(a + 0.02f, low + 0.01f, end), new(b - 0.02f, high - 0.02f, front - 0.02f), dark, "empty");
                            Maker.Sides(t => m.Block(dark, new(t < 0 ? a + 0.008f : b - 0.02f, low, end), new(t < 0 ? a + 0.02f : b - 0.008f, high - 0.02f, front - 0.02f), 0, Edges.None, Faces.Front | Faces.Bottom | (t < 0 ? Faces.Right : Faces.Left), 2));
                        });
                    }
                }
                foreach (int s in (int[])[-1, 1])
                {
                    float a = s < 0 ? -half : 0.003f, b = s < 0 ? -0.003f : half;
                    m.Hinged(s < 0 ? "door_left" : "door_right", new(s * half, plinth, front), s < 0 ? -Vector3.UnitY : Vector3.UnitY, 110, m.Number("open"), () => m.Always(() =>
                    {
                        Vector3 low = new(a, plinth + 0.006f, front - 0.024f), high = new(b, doorTop - 0.004f, front + 0.002f);
                        if (plain)
                        {
                            m.Planking(low, high, 1, 0, Math.Clamp((int)((b - a) / 0.14f), 2, 4), 0.006f, Edges.Front);
                            if (m.Close) foreach (float t in (float[])[0.16f, 0.84f]) { float y = Geo.Lerp(low.Y, high.Y, t); m.Strap(m.Metal, [new(s * half, y, front + 0.002f), new(s * half * 0.32f, y, front + 0.002f)], [Vector3.UnitZ, Vector3.UnitZ], 0.032f, 0.004f); m.Stud(m.Metal, new(s * half * 0.45f, y, front + 0.006f), Vector3.UnitZ, 0.008f); m.Stud(m.Metal, new(s * half * 0.85f, y, front + 0.006f), Vector3.UnitZ, 0.008f); }
                        }
                        else if (doorTop - plinth > 1.1f)
                        {
                            // Tall doors have two panels.
                            float cut = Geo.Lerp(plinth, doorTop, 0.45f);
                            m.Panelled(m.Wood, low, high with { Y = cut }, 0.06f, 0.012f);
                            m.Panelled(m.Wood, low with { Y = cut }, high, 0.06f, 0.012f);
                            if (m.Close) m.Face(m.Wood.Shade(0.8f), new(b, low.Y, low.Z), new(a, low.Y, low.Z), new(a, high.Y, low.Z), new(b, high.Y, low.Z));
                        }
                        else m.Panelled(m.Wood, low, high, 0.065f, 0.012f, true);
                        m.RingPull(m.Metal, new(s * 0.045f, Geo.Lerp(plinth, doorTop, 0.55f), front + 0.002f), 0.024f);
                    }));
                }
            }
        },
    };

    public static readonly PropType Shelf = new("shelf", "Shelf", Category.Storage)
    {
        About = "A rack to stand in the corner, or a board on the wall.",
        Mounts = [Mount.Floor, Mount.Wall],
        Size = new(1.0f, 1.8f, 0.36f), OtherSizes = [(Mount.Wall, new(0.9f, 0.5f, 0.24f))], Min = new(0.4f, 0.25f, 0.14f), Max = new(2.4f, 2.4f, 0.7f), Budget = 1300,
        Settings = [Setting.Number("boards", "Shelves", 4, 1, 6, 1), Setting.Choice("goods", "On it", new("pantry", "Pots, loaves and jars"), new("dishes", "Dishes", 0.4f), new("nothing", "Nothing", 2)), Common.Wood, Common.Cloth],
        Make = m =>
        {
            bool wall = m.Mount == Mount.Wall;
            float w = m.W, x = w / 2, h = m.H, d = m.D, y0 = wall ? -h / 2 : 0, y1 = y0 + h, back = wall ? 0 : -d / 2, front = back + d, thick = 0.028f;
            string goods = m.Choice("goods");
            const float post = 0.045f;
            // Never closer together than a jug is high.
            int boards = Math.Clamp((int)m.Number("boards"), 1, Math.Max(1, (int)(h / 0.24f)));
            if (wall)
            {
                boards = Math.Min(boards, Math.Max(1, (int)(h / 0.32f)));
                float foot = MathF.Min(0.16f, h * 0.35f), step = (h - foot) / boards;
                for (int i = 0; i < boards; i++) { float y = y0 + foot + step * i; Board(i, y, step, x); }
                Maker.Sides(s =>
                {
                    // A bracket: a post on the wall and a strut under the lowest board.
                    float px = s * x * 0.74f;
                    m.Block(m.Wood, new(px - 0.022f, y0, 0), new(px + 0.022f, boards > 1 ? y0 + foot + step * (boards - 1) - thick : y0 + foot - thick, 0.025f), 0.006f, Edges.Front, Faces.Back | Faces.Top, 1);
                    for (int i = 0; i < boards; i++) { float y = y0 + foot + step * i - thick; m.Beam(m.Wood, new(px, y - foot * 0.72f, 0.02f), new(px, y - 0.004f, d * 0.78f), Vector3.UnitY, 0.03f, 0.03f, 0.006f, Edges.AlongX, Faces.Left | Faces.Right); }
                });
                return;
            }
            float reach = (h - 0.12f) / boards;
            Maker.Sides(s =>
            {
                foreach (int t in (int[])[-1, 1]) m.Block(m.Wood, new(s * (x - post / 2) - post / 2, 0, t * (d / 2 - post / 2) - post / 2), new(s * (x - post / 2) + post / 2, h, t * (d / 2 - post / 2) + post / 2), 0.008f, Edges.AlongY | Edges.Top, Faces.Bottom);
                // Cross-bars at both ends keep things from falling off.
                for (int i = 1; i < boards; i++) m.Block(m.Wood, new(s * (x - post / 2) - 0.01f, 0.12f + reach * i + 0.06f, -d / 2 + post), new(s * (x - post / 2) + 0.01f, 0.12f + reach * i + 0.095f, d / 2 - post), 0, Edges.None, Faces.Front | Faces.Back);
            });
            for (int i = 0; i < boards; i++) Board(i, 0.12f + reach * i, reach, x - post - 0.002f);
            m.Beam(m.Wood, new(-x + post, 0.16f, back + 0.012f), new(x - post, h - 0.06f, back + 0.012f), Vector3.UnitZ, 0.05f, 0.014f, 0, Edges.None, Faces.Bottom | Faces.Left | Faces.Right);

            void Board(int i, float y, float room, float half)
            {
                m.Planking(new(-half, y - thick, back + 0.004f), new(half, y, front - 0.004f), 0, 2, 2, 0.006f, Edges.Top);
                if (!wall) Maker.Sides(t => m.Block(m.Wood, new(-half, y - thick - 0.03f, t * (d / 2 - post / 2) - 0.01f), new(half, y - thick, t * (d / 2 - post / 2) + 0.01f), 0, Edges.None, Faces.Left | Faces.Right | Faces.Top));
                m.Holds(new(0, y, (back + front) / 2), half * 2, d - 0.02f, room - thick);
                float z = (back + front) / 2, clear = (i == boards - 1 ? y1 - y : room - thick - 0.03f) - 0.02f;
                if (goods == "pantry") Goods.Pantry(m, "board" + i, new(0, y, z), half * 2 - 0.06f, d - 0.06f, clear, i == 0 && !wall);
                if (goods == "dishes") Goods.Dishes(m, "board" + i, new(0, y, z), half * 2 - 0.06f, d - 0.06f, clear);
            }
        },
    };

    public static readonly PropType Crate = new("crate", "Crate", Category.Storage)
    {
        Size = new(0.62f, 0.46f, 0.46f), Min = new(0.25f, 0.18f, 0.2f), Max = new(1.6f, 1.6f, 1.4f), Budget = 260, Aliases = ["box"],
        Settings = [Setting.Choice("lid", "Lid", new("closed", "Nailed shut"), new("open", "Open", 2)), Setting.Choice("inside", "Inside", new("empty", "Empty"), new("linen", "Cloth", 2)), Setting.Switch("braced", "Cross braces", false), Common.Wood, Common.Cloth],
        Make = m =>
        {
            bool open = m.Choice("lid") == "open";
            Case(m, m.Size, open, m.On("braced"));
            float inner = 0.012f + Sunk(m.Size), x = m.W / 2, z = m.D / 2, h = m.H;
            if (open) Hollow(m, new(-x + inner, 0.02f, -z + inner), new(x - inner, h - 0.004f, z - inner), m.Wood.Shade(0.65f), m.Choice("inside"));
            if (open) m.Use("open", new(0, h, 0), Vector3.UnitZ); else m.Holds(new(0, h, 0), m.W, m.D, 1);
        },
    };

    private static float Frame(Vector3 size) => Math.Clamp(MathF.Min(size.X, size.Y) * 0.13f, 0.035f, 0.11f);
    /// <summary>How far the boards lie behind the frame.</summary>
    private static float Sunk(Vector3 size) => MathF.Min(0.018f, Frame(size) * 0.35f);

    /// <summary>Boards inside a frame on all four sides, and a lid unless it is open.</summary>
    /// <param name="simple">For one of several: its boards stay in the texture whatever the detail.</param>
    internal static void Case(Maker m, Vector3 size, bool open, bool braced, bool simple = false)
    {
        float x = size.X / 2, z = size.Z / 2, h = size.Y, frame = Frame(size), sunk = Sunk(size);
        int boards = simple ? 1 : Math.Clamp((int)MathF.Round(h / 0.15f), 2, 5);
        if (m.Level == 2) { m.Block(m.Boards, new(-x, 0, -z), new(x, h, z), hide: Faces.Bottom, grain: 0); return; }
        // Boards inside a frame, on all four sides.
        for (int side = 0; side < 4; side++)
        {
            float half = side % 2 == 0 ? x : z, far = side % 2 == 0 ? z : x;
            m.At(Matrix4x4.CreateRotationY(side * MathF.PI / 2), () =>
            {
                m.Planking(new(-half + frame, frame, far - sunk - 0.012f), new(half - frame, h - frame, far - sunk), 0, 1, boards, 0.006f, Edges.Front, Faces.Back | Faces.Left | Faces.Right | Faces.Bottom | Faces.Top, m.Boards);
                Maker.Sides(s => m.Block(m.Wood, new(s * (half - frame / 2) - frame / 2, 0, far - sunk - 0.012f), new(s * (half - frame / 2) + frame / 2, h, far), 0.007f, Edges.Front, Faces.Back | Faces.Bottom, 1));
                foreach (int t in (int[])[0, 1]) m.Block(m.Wood, new(-half + frame, t * (h - frame), far - sunk - 0.012f), new(half - frame, t * (h - frame) + frame, far), 0.007f, Edges.Front, Faces.Back | Faces.Left | Faces.Right | (t == 0 ? Faces.Bottom : Faces.None), 0);
                if (braced) m.Beam(m.Wood, new(-half + frame, frame, far - sunk / 2), new(half - frame, h - frame, far - sunk / 2), Vector3.UnitZ, frame * 0.8f, sunk * 0.9f, 0.004f, Edges.Top, Faces.Bottom | Faces.Left | Faces.Right);
                if (m.Close && !braced && !simple) foreach (int s in (int[])[-1, 1]) foreach (int t in (int[])[0, 1]) m.Stud(m.Iron, new(s * (half - frame / 2), t == 0 ? frame / 2 : h - frame / 2, far), Vector3.UnitZ, 0.007f);
            });
        }
        if (!open) m.Planking(new(-x + sunk, h - sunk, -z + sunk), new(x - sunk, h - 0.003f, z - sunk), 0, 2, simple ? 1 : Math.Clamp((int)MathF.Round(size.Z / 0.15f), 2, 6), 0.006f, Edges.Top, Faces.Bottom, m.Boards);
    }

    public static readonly PropType Sacks = new("sacks", "Sacks", Category.Storage)
    {
        Size = new(1.0f, 0.75f, 0.7f), Min = new(0.25f, 0.25f, 0.25f), Max = new(2.4f, 1.4f, 1.8f), Budget = 700, Aliases = ["sack"],
        Settings = [Setting.Number("count", "How many", 3, 1, 5, 1), Setting.Choice("inside", "One stands open", new("closed", "No"), new("grain", "With grain"), new("flour", "With flour", 2))],
        Make = m =>
        {
            int count = (int)m.Number("count");
            var random = m.Random("sacks");
            string inside = m.Choice("inside");
            // Side by side, every second one further back; the last lies on its side in front.
            int standing = count > 3 ? count - 1 : count;
            float lie = count > 3 ? MathF.Min(m.D * 0.17f, m.H * 0.3f) : 0, deep = m.D - lie * 1.5f, slot = m.W / standing, r = MathF.Min(MathF.Min(slot * 0.56f, m.W / 2), deep * (standing > 1 ? 0.36f : 0.5f)), middle = -lie * 0.75f;
            for (int i = 0; i < standing; i++)
            {
                float x = standing == 1 ? 0 : Geo.Lerp(-m.W / 2 + r, m.W / 2 - r, i / (standing - 1f)), z = middle + (standing == 1 ? 0 : (i % 2 == 0 ? -1 : 1) * (deep / 2 - r)), tall = MathF.Min(m.H * (i == 0 ? 1 : random.Between(0.80f, 0.95f)), r * 2.7f), turn = random.Next() * 6;
                bool open = inside != "closed" && i == standing - 1;
                m.At(Geo.Place(x, 0, z), () => Sack(m, r, open ? tall * 0.74f : tall, turn, open ? inside : null));
                m.Bump(new(x - r * 0.9f, 0, z - r * 0.9f), new(x + r * 0.9f, tall * 0.8f, z + r * 0.9f), true);
            }
            if (count > 3) m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(-m.W * 0.36f, lie * 0.72f, m.D / 2 - lie), () => Sack(m, lie, MathF.Min(m.W * 0.6f, lie * 3.0f), 1, null, true));
        },
    };

    internal static void Sack(Maker m, float r, float h, float turn, string? inside, bool lying = false)
    {
        // Heavy at the bottom, squarish where it is full, folds where it is tied. It leans a little, each one its own way.
        float lean = lying ? 0 : 0.10f * r;
        Vector3 Sag(Vector3 p)
        {
            float a = MathF.Atan2(p.X, p.Z), t = p.Y / h, full = 1 - Geo.Smooth(0.45f, 0.8f, t), c = MathF.Cos(2 * (a + turn));
            float fold = 1 + 0.09f * c * full + 0.05f * MathF.Sin(a * 3 + turn * 5) * full + 0.17f * MathF.Cos(a * 5) * Geo.Smooth(0.5f, 0.78f, t) * (1 - Geo.Smooth(0.80f, 0.86f, t)) + 0.14f * MathF.Cos(a * 5) * Geo.Smooth(0.88f, 0.95f, t);
            fold *= 0.90f;
            return new Vector3(p.X * fold + MathF.Sin(turn * 7) * lean * t * t, p.Y - (t > 0.9f ? 0.02f * h * (1 + MathF.Sin(a + turn)) : 0), p.Z * fold + MathF.Cos(turn * 7) * lean * t * t) * (lying ? new Vector3(0.8f, 1, 1) : Vector3.One);
        }
        var tint = m.Burlap with { Tint = Vector3.Lerp(new(1, 0.93f, 0.82f), new(0.80f, 0.78f, 0.74f), m.Random("sack" + turn).Next()) };
        if (inside is not null)
        {
            // The rim is rolled down.
            m.Lathe(tint, [(r * 0.84f, 0), (r, h * 0.14f), (r * 0.98f, h * 0.45f), (r * 0.88f, h * 0.78f), (r * 0.98f, h * 0.80f), (r, h * 0.92f), (r * 0.84f, h), (r * 0.74f, h * 0.90f)], 10, crease: 75, warp: p => { var q = Sag(p with { Y = p.Y * 0.4f }); return q with { Y = p.Y }; });
            m.Lathe(inside == "flour" ? new(Bands.Plaster, Vector3.One) : new(Bands.Burlap, new(1, 0.86f, 0.58f)), [(r * 0.80f, h * 0.88f), (r * 0.4f, h * 0.97f), (0, h)], 9, crease: 90, heap: true);
            m.Use("open", new(0, h, 0), Vector3.UnitZ);
            return;
        }
        m.Lathe(tint, [(r * 0.86f, 0), (r, h * 0.10f), (r * 0.99f, h * 0.36f), (r * 0.82f, h * 0.60f), (r * 0.48f, h * 0.77f), (r * 0.18f, h * 0.845f), (r * 0.42f, h * 0.95f), (r * 0.38f, h), (r * 0.10f, h * 0.90f)], 10, crease: 80, bottom: lying, warp: Sag);
        m.Lathe(m.Rope, m.Rich ? [(r * 0.21f, h * 0.822f), (r * 0.25f, h * 0.845f), (r * 0.21f, h * 0.868f)] : [(r * 0.23f, h * 0.825f), (r * 0.23f, h * 0.865f)], 6, crease: 90, warp: Sag);
    }
}
