using System.Numerics;
using static BadProps.Core.Types.SciFi;

namespace BadProps.Core.Types;

/// <summary>What came down on a planet, and what was left there.</summary>
internal static class PlanetWrecks
{
    public static readonly PropType Debris = Type("crash_debris", "Crash debris", Category.Cargo, V(2.4f, 1, 1.8f), 530, "Torn off a ship: a plate of its hull, a bent strut or an engine.", [Setting.Choice("kind", "Kind", new("plate", "Hull plate"), new("strut", "Strut", 2), new("engine", "Engine", 2))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish hull = Hull(m).Shade(0.85f), frame = Frame(m), trim = Trim(m).Shade(0.85f), burnt = frame.Shade(0.55f);
        switch (m.Choice("kind")) { case "plate": Plate(); break; case "strut": Strut(); break; default: Engine(); break; }
        m.Weighs(55 * m.W * h * m.D, Material.Metal);

        void Plate()
        {
            // It rises from the front to the back. Strips of different length make the torn edges.
            float t = 0.07f, lift = h - t - 0.05f;
            Vector3 Rise(Vector3 p) => p with { Y = p.Y + (z - p.Z) / m.D * lift };
            float[] at = [-1, -0.62f, -0.30f, 0.12f, 0.50f, 1], back = [-0.55f, -0.92f, -0.74f, -1, -0.70f, -0.86f], front = [0.80f, 1, 0.72f, 0.94f, 0.62f, 0.88f];
            for (int i = 0; i < 5; i++)
            {
                int n = i;
                float a = x * at[i], b = x * at[i + 1];
                Vector3 Torn(Vector3 p) { int k = p.X < (a + b) / 2 ? n : n + 1; return Rise(p with { Z = z * (p.Z < 0 ? back[k] : front[k]) }); }
                m.Always(() => m.Box(i == 3 ? trim : hull, a, 0, -z, b, t, z, 0, (i > 0 ? Faces.Left : 0) | (i < 4 ? Faces.Right : 0), Torn));
            }
            // Ribs below, a cross rib above that broke off, and what holds it up.
            foreach (float r in (float[])[-0.72f, -0.1f, 0.66f]) m.Always(() => m.Box(burnt, x * r - 0.05f, -0.10f, -z * 0.80f, x * r + 0.05f, 0.01f, z * 0.45f, 0, Faces.Top, Rise));
            m.Always(() => m.Box(burnt, -x * 0.94f, t - 0.01f, -z * 0.42f, x * 0.80f, t + 0.05f, -z * 0.30f, 0, Faces.Bottom, Rise));
            m.Always(() => m.Beam(frame, new(-x * 0.55f, 0.04f, -z * 0.40f), new(-x * 0.42f, h * 0.66f, -z * 0.55f), Vector3.UnitZ, 0.12f, 0.08f));
            m.Always(() => m.Beam(frame, new(x * 0.62f, 0.04f, -z * 0.75f), new(x * 0.40f, h * 0.70f, -z * 0.62f), Vector3.UnitZ, 0.12f, 0.08f));
            if (m.Close)
            {
                m.Always(() => m.Box(Maker.DarkGlass, -x * 0.56f, t, -z * 0.05f, -x * 0.34f, t + 0.012f, z * 0.35f, 0, Faces.Bottom, Rise));
                m.Always(() => m.Rod(Maker.Rubber, 0.018f, new(x * 0.70f, h * 0.60f, -z * 0.55f), new(x * 0.78f, h * 0.30f, -z * 0.80f), new(x * 0.84f, 0.03f, -z * 0.62f)));
                m.Always(() => m.Rod(trim, 0.014f, new(-x * 0.1f, h * 0.66f, -z * 0.60f), new(-x * 0.05f, h * 0.34f, -z * 0.86f), new(-x * 0.18f, h * 0.20f, -z * 0.80f)));
            }
            m.Bump(new(-x, 0, 0), new(x, h * 0.5f, z)); m.Bump(new(-x, 0, -z), new(x, h, 0));
        }

        void Strut()
        {
            // Four rails with braces between them. Behind the kink it points up.
            float w = 0.075f, low = h * 0.55f, kink = x * 0.10f, up = h - low;
            Vector3 At(float along, bool top, int side) { float p = along * x; return new(p, (top ? low - w / 2 : w / 2) + (p > kink ? (p - kink) / (x - kink) * up : 0), side * (z - w / 2)); }
            float[] ends = [0.97f, 0.72f, 0.86f, 0.60f]; int n = 0;
            foreach (int s in (int[])[-1, 1]) foreach (bool top in (bool[])[true, false])
                {
                    float end = ends[n++];
                    m.Always(() => m.Beam(top ? hull : frame, At(-1, top, s), At(0.10f, top, s), Vector3.UnitY, w, w));
                    m.Always(() => m.Beam(top ? hull : frame, At(0.08f, top, s), At(end, top, s), Vector3.UnitY, w, w));
                }
            float[] posts = [-0.92f, -0.30f, 0.30f];
            for (int i = 0; i < 3; i++)
            {
                float a = posts[i], b = i < 2 ? posts[i + 1] : 0.58f;
                foreach (int s in (int[])[-1, 1])
                {
                    if (m.Level < 2 || i != 1) m.Always(() => m.Beam(frame, At(a, false, s), At(a, true, s), Vector3.UnitX, w * 0.8f, w * 0.8f));
                    if (m.Level < 2 && !(s > 0 && i == 1)) m.Always(() => m.Beam(i == 0 ? trim : frame, At(a, i % 2 == 0, s), At(b, i % 2 != 0, s), Vector3.UnitZ, w * 0.6f, w * 0.7f));
                }
                m.Always(() => m.Beam(frame, At(a, true, -1), At(a, true, 1), Vector3.UnitY, w * 0.8f, w * 0.8f));
                if (m.Level == 2) continue;
                m.Always(() => m.Beam(frame, At(a, false, -1), At(a, false, 1), Vector3.UnitY, w * 0.8f, w * 0.8f));
            }
            m.Always(() => m.Box(hull, -x * 0.88f, low, -z * 0.8f, -x * 0.34f, low + 0.03f, z * 0.7f, 0, Faces.None, p => p.Z > 0 && p.X > -x * 0.5f ? p with { Y = p.Y + h * 0.10f, Z = p.Z * 0.6f } : p));
            m.Bump(new(-x, 0, -z), new(kink, low, z)); m.Bump(new(kink, up * 0.3f, -z), new(x * 0.9f, h, z));
        }

        void Engine()
        {
            float r = MathF.Min(h / 2, z * 0.9f), cy = r, throat = r * 0.34f, from = -x * 0.10f, length = x - from;
            int sides = m.Level == 2 ? 6 : 10;
            // The bell lies on its side, open to the right.
            m.Always(() => m.Lying(true, from, cy, 0, () => m.Lathe(burnt.Shade(1.5f), [(throat, 0), (r * 0.62f, length * 0.28f), (r * 0.86f, length * 0.62f), (r, length), (r * 0.93f, length), (r * 0.76f, length * 0.60f), (throat * 0.7f, length * 0.08f)], sides, facets: true, top: true, open: (_, _) => false)));
            m.Always(() => m.Lying(true, from - x * 0.42f, cy, 0, () => m.Lathe(hull, [(r * 0.40f, 0), (r * 0.60f, x * 0.08f), (r * 0.60f, x * 0.34f), (throat, x * 0.44f)], m.Level == 2 ? 6 : 8, facets: true, top: true, bottom: true, open: (_, _) => false)));
            if (m.Level < 2) foreach (float k in (float[])[0.30f, 0.64f]) m.Always(() => m.Lying(true, from + length * k, cy, 0, () => { float o = k < 0.5f ? r * 0.72f : r * 0.93f; m.Lathe(trim, [(o - 0.05f, 0), (o, 0), (o, 0.06f), (o - 0.05f, 0.06f)], sides, facets: true, open: (_, _) => false); }));
            // The pumps, and the piece of the ship that came off with it.
            m.Always(() => m.Box(frame, -x * 0.96f, h * 0.10f, -r * 0.62f, from - x * 0.40f, h * 0.86f, r * 0.50f, m.Level < 2 ? 0.04f : 0));
            m.Always(() => m.Box(hull, -x, 0, -z, -x * 0.42f, 0.09f, z, 0, Faces.Bottom, p => p.X > -x * 0.7f ? p with { X = p.X - (p.Z > 0 ? x * 0.30f : 0), Y = p.Y } : p));
            m.Always(() => m.Beam(frame, new(-x * 0.88f, 0.08f, z * 0.84f), new(-x * 0.66f, h * 0.70f, r * 0.46f), Vector3.UnitX, 0.09f, 0.09f));
            m.Always(() => m.Beam(frame, new(-x * 0.80f, 0.08f, -z * 0.84f), new(-x * 0.66f, h * 0.62f, -r * 0.58f), Vector3.UnitX, 0.09f, 0.09f));
            if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Rod(s > 0 ? trim : frame.Shade(1.5f), 0.045f, new(-x * 0.55f, cy + r * 0.40f, s * r * 0.42f), new(-x * 0.20f, cy + r * 0.80f, s * r * 0.40f), new(from + length * 0.30f, cy + r * 0.62f, s * r * 0.30f))));
            if (m.Close) m.Always(() => m.Rod(Maker.Rubber, 0.022f, new(-x * 0.90f, h * 0.70f, r * 0.48f), new(-x * 0.98f + 0.03f, h * 0.30f, z * 0.60f), new(-x * 0.60f, 0.12f, z * 0.74f)));
            m.Bump(new(-x, 0, -r), new(from, h * 0.9f, r)); m.Bump(new(from, 0, -r), new(x, h, r));
        }
    }, max: V(6, 3, 5));

    public static readonly PropType Gear = Type("dead_trooper_gear", "Fallen trooper's gear", Category.Military, V(1, 0.5f, 0.62f), 520, "A helmet and a pack, and nobody in them. The lamp on the pack still blinks for whoever looks for it.", [Lit], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish hull = Hull(m), frame = Frame(m), trim = Trim(m), dark = Padding(m, "dark");
        m.Loose("pack", new(-x * 0.5f, 0, -z * 0.3f), () =>
        {
            float l = -x, r = -x * 0.08f, c = (l + r) / 2, half = (r - l) / 2, front = z * 0.10f;
            m.Always(() => m.Box(hull, l + half * 0.14f, h * 0.04f, -z * 0.86f, r - half * 0.14f, h * 0.90f, front, m.Level < 2 ? 0.04f : 0, Faces.None, p => p.Y > h * 0.5f ? p with { Z = p.Z - (p.Z > 0 ? 0.03f : 0) } : p));
            m.Always(() => m.Box(frame, c - half * 0.62f, h * 0.12f, front - 0.03f, c + half * 0.62f, h * 0.46f, front + 0.07f, m.Level < 2 ? 0.02f : 0));
            m.Always(() => m.Box(trim, c - half * 0.40f, h * 0.58f, front - 0.05f, c + half * 0.40f, h * 0.66f, front - 0.004f, 0, Faces.Back));
            Maker.Sides(s => m.Always(() => m.Box(frame, c + s * half, 0, -z * 0.70f, c + s * half * 0.80f, h * 0.62f, -z * 0.02f, m.Close ? 0.02f : 0)));
            m.Always(() => m.Box(frame, c - half * 0.70f, h * 0.86f, -z * 0.80f, c + half * 0.70f, h, -z * 0.30f, m.Level < 2 ? 0.02f : 0, Faces.Bottom));
            m.Lamp("light", V(c + half * 0.30f, h * 0.72f, front - 0.05f), V(c + half * 0.56f, h * 0.80f, front - 0.012f), "red", m.On("lit"), 1.5f);
            // Its straps lie on the ground in front.
            if (m.Level < 2) Maker.Sides(s =>
            {
                float at = c + s * half * 0.42f, w = half * 0.11f;
                m.Always(() => m.Box(dark, at - w, 0, front - 0.02f, at + w, 0.016f, z * 0.62f, 0, Faces.Bottom | Faces.Back, p => p with { X = p.X + s * MathF.Max(0, p.Z - front) * 0.30f }));
                m.Always(() => m.Box(dark, at - w, 0, z * 0.62f, at + w, 0.016f, z, 0, Faces.Bottom | Faces.Back, p => p with { X = p.X + s * ((z * 0.62f - front) * 0.30f - (p.Z - z * 0.62f) * 0.5f) }));
            });
        });
        // The helmet has rolled away and lies tilted.
        float size = MathF.Min(x * 0.36f, h * 0.36f), hx = x - size * 1.18f;
        m.Loose("helmet", new(hx, 0, z * 0.15f), () => m.At(Matrix4x4.CreateRotationZ(-0.16f) * Matrix4x4.CreateRotationY(0.45f) * Matrix4x4.CreateTranslation(hx, size * 0.17f, z * 0.15f), () =>
        {
            float a = size * 0.96f;
            m.Always(() => m.Lathe(hull, [(a * 0.86f, 0), (a, a * 0.40f), (a * 0.98f, a * 1.05f), (a * 0.72f, a * 1.62f), (a * 0.36f, a * 1.78f)], 8, facets: true, top: true, bottom: true, turn: MathF.PI / 8, open: (_, _) => false));
            // A wide visor in a dark frame, ear pieces and a ridge.
            m.Always(() => m.Box(frame, -a * 0.66f, a * 0.52f, a * 0.30f, a * 0.66f, a * 1.20f, a * 1.00f, m.Close ? 0.015f : 0, Faces.Back));
            m.Always(() => m.Box(Maker.DarkGlass, -a * 0.56f, a * 0.62f, a * 0.8f, a * 0.56f, a * 1.10f, a * 1.03f, 0, Faces.Back));
            m.Always(() => m.Box(frame, -a * 0.34f, a * 0.06f, a * 0.6f, a * 0.34f, a * 0.44f, a * 1.02f, m.Close ? 0.015f : 0, Faces.Back));
            m.Always(() => m.Box(trim, -a * 0.14f, a * 1.2f, -a * 0.70f, a * 0.14f, a * 1.84f, a * 0.62f, 0, Faces.Bottom, p => p.Y > a * 1.5f ? p with { Z = p.Z * 0.6f } : p));
            if (m.Level < 2) Maker.Sides(s => m.Always(() => m.Box(frame, s * a * 0.88f, a * 0.45f, -a * 0.30f, s * a * 1.02f, a * 1.0f, a * 0.20f, 0, s > 0 ? Faces.Left : Faces.Right)));
        }));
        m.Use("open", new(-x * 0.5f, h * 0.5f, z * 0.2f), Vector3.UnitZ);
        m.Weighs(60 * m.W * h * m.D, Material.Metal);
        m.Bump(new(-x, 0, -z), new(-x * 0.08f, h, z * 0.2f)); m.Bump(new(hx - size, 0, z * 0.15f - size), new(x, size * 2, z * 0.15f + size));
    });

    public static readonly PropType Parachute = Type("supply_parachute", "Supply parachute", Category.Cargo, V(4.6f, 0.65f, 3.8f), 420, "Fallen in a heap beside its cargo, or open above it. The open one hangs from its lowest point, and wants a place about as high as it is wide.", [Setting.Choice("state", "State", new("fallen", "Fallen"), new("open", "Open", 2))], m =>
    {
        float x = m.W / 2, z = m.D / 2, h = m.H;
        Finish light = Padding(m, "white"), color = Padding(m, "accent"), frame = Frame(m), line = Maker.Rubber.Shade(2.2f);
        const int gores = 12;
        Finish Gore(int i) => i % 3 == 0 ? color : light.Shade(i % 2 == 0 ? 1 : 0.92f);
        float Angle(int i) => MathF.Tau * i / gores;
        if (m.Choice("state") == "open")
        {
            float rim = h * 0.58f;
            int rows = m.Level == 0 ? 4 : m.Level == 1 ? 3 : 2;
            // From the rim, which is drawn in between the lines, up to a hole in the middle.
            Vector3 At(int i, float k) { float up = k * 1.42f, wide = MathF.Cos(up) * (k == 0 ? 0.94f : 1); return new(MathF.Sin(Angle(i)) * x * wide, rim + MathF.Sin(up) / MathF.Sin(1.42f) * (h - rim), MathF.Cos(Angle(i)) * z * wide); }
            float K(int k) => k == 0 ? 0 : 0.10f + 0.90f * (k - 1f) / (rows - 1);
            for (int i = 0; i < gores; i++)
            {
                for (int k = 0; k < rows; k++)
                {
                    Vector3 a = At(i, K(k)), b = At(i + 1, K(k)), c = At(i + 1, K(k + 1)), d = At(i, K(k + 1));
                    m.Always(() => { Canvas(m, Gore(i), a, b, c, d); Canvas(m, Gore(i).Shade(0.62f), d, c, b, a); });
                }
                if (m.Level < 2 || i % 2 == 0) m.Always(() => m.Beam(line, new(MathF.Sin(Angle(i)) * 0.06f, h * 0.06f, MathF.Cos(Angle(i)) * 0.06f), At(i, 0), V(MathF.Cos(Angle(i)), 0, -MathF.Sin(Angle(i))), 0.018f, 0.018f, 0, Edges.None, Faces.Left | Faces.Right));
            }
            m.Always(() => m.Box(frame, -0.10f, 0, -0.10f, 0.10f, h * 0.06f + 0.03f, 0.10f, m.Close ? 0.02f : 0));
            m.Anchor(new(0, 0, 0), -Vector3.UnitY);
            m.Weighs(14, Material.Cloth);
            m.Bump(new(-x, rim, -z), new(x, h, z), round: true);
            return;
        }
        // A heap: folds run from the middle outwards, and some air is still caught on the left.
        float cz = -z * 0.28f, deep = z * 0.72f;
        int steps = m.Level == 0 ? 24 : 12;
        float[] ring = m.Level == 2 ? [1, 0.55f] : [1, 0.82f, 0.56f, 0.22f];
        var random = m.Random("folds");
        float[] fold = [.. Enumerable.Range(0, 24).Select(_ => random.Next())];
        Vector3 On(int i, int k)
        {
            i = i % steps * (24 / steps);
            float a = MathF.Tau * i / 24, r = ring[k], s = MathF.Sin(a), c = MathF.Cos(a), edge = i % 6 == 0 ? 1 : 0.68f + 0.30f * fold[i], ridge = i % 2 == 0 ? 0.75f + 0.5f * fold[(i + 5) % 24] : 0.10f + 0.35f * fold[i];
            float puff = Geo.Lerp(0.45f, 1, (1 - s) / 2), y = k == 0 ? 0.01f : MathF.Min(h * puff * MathF.Pow(1 - r, 0.8f) * Geo.Lerp(0.95f, ridge, MathF.Min(1, r * 1.5f)) + 0.025f, h * 0.93f);
            return new(s * r * x * edge - (1 - r) * x * 0.25f, y, cz + c * r * deep * edge);
        }
        Vector3 top = new(-x * 0.25f, h, cz);
        for (int i = 0; i < steps; i++)
        {
            var f = Gore(i * gores / steps);
            for (int k = 0; k + 1 < ring.Length; k++) { Vector3 a = On(i, k), b = On(i + 1, k), c = On(i + 1, k + 1), d = On(i, k + 1); m.Always(() => { Canvas(m, f, a, b, c); Canvas(m, f, a, c, d); }); }
            Vector3 p = On(i, ring.Length - 1), q = On(i + 1, ring.Length - 1);
            m.Always(() => Canvas(m, f, p, q, top));
        }
        // The lines run together to what the cargo hung from.
        Vector3 knot = new(x * 0.62f, 0.05f, z - 0.16f);
        for (int i = 0; i < (m.Level == 2 ? 3 : 7); i++)
        {
            // Slack, so each of them winds along the ground in its own way.
            float a = -1.15f + i * (m.Level == 2 ? 1.1f : 0.38f), bend = (i % 2 == 0 ? 1 : -1) * (0.16f + 0.05f * i);
            Vector3 from = new(MathF.Sin(a) * x * 0.62f, 0, cz + MathF.Cos(a) * deep * 0.62f), way = knot - from, side = Vector3.Normalize(new(-way.Z, 0, way.X));
            Vector3 Slack(float t, float off) => (from + way * t + side * off) with { Y = 0.012f };
            Vector3[] path = m.Level == 0 ? [Slack(0, 0), Slack(0.35f, bend), Slack(0.62f, -bend * 0.7f), Slack(0.85f, bend * 0.4f), Slack(1, 0)] : [Slack(0, 0), Slack(0.5f, bend), Slack(1, 0)];
            m.Always(() => m.Strap(line, path, [.. path.Select(_ => Vector3.UnitY)], 0.022f, 0.01f));
        }
        m.Always(() => m.Box(frame, knot.X - 0.16f, 0, knot.Z - 0.16f, knot.X + 0.16f, 0.12f, z, m.Close ? 0.025f : 0, Faces.Bottom));
        m.Always(() => m.Box(Trim(m), knot.X - 0.08f, 0.115f, knot.Z - 0.08f, knot.X + 0.08f, 0.15f, knot.Z + 0.08f, 0, Faces.Bottom));
        m.Weighs(14, Material.Cloth);
        m.Bump(new(-x * 0.7f, 0, cz - deep * 0.6f), new(x * 0.4f, h * 0.55f, cz + deep * 0.6f), round: true);
    }, min: V(2, 0.4f, 2), max: V(12, 14, 12));
}
