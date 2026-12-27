using System.Numerics;

namespace BadProps.Core.Types;

/// <summary>Where wood gets its shape.</summary>
internal static class WoodStations
{
    private static readonly Era[] Eras = [Era.Medieval, Era.Fantasy];

    public static readonly PropType Bench = new("carpenter_bench", "Carpenter's bench", Category.Workshop)
    {
        About = "A thick top with a row of dogs, a face vice on the left and a tail vice on the right. The top is free for the work.",
        Size = new(1.8f, 0.86f, 0.7f), Min = new(1.0f, 0.55f, 0.42f), Max = new(3.2f, 1.2f, 1.2f), Budget = 480, Eras = Eras, Aliases = ["joiners_bench"], Settings = [Setting.Switch("shelf", "Shelf below", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, dog = 0.022f, top = m.H - dog, thick = m.H * 0.12f, under = top - thick, front = z - 0.115f, right = x - 0.13f, leg = 0.10f, lx = x * 0.66f, lz = (front + z) / 2 - leg * 0.6f, mid = (front - z) / 2;
            m.Always(() => m.Planking(new(-x, under, -z), new(right, top, front), 0, 2, 2, 0.010f, Edges.Top));
            // Two trestles, wedged together by a beam.
            Maker.Sides(s =>
            {
                Maker.Sides(t => m.Always(() => m.SquareLeg(new(s * lx, 0.06f, mid + t * lz), new(s * lx, under, mid + t * lz * 0.86f), leg)));
                m.Always(() => m.Block(m.Wood, new(s * lx - leg * 0.6f, 0, -z + 0.01f), new(s * lx + leg * 0.6f, 0.075f, front - 0.01f), 0.012f, Edges.Top, Faces.Bottom, 2));
            });
            float low = m.H * 0.24f;
            m.Block(m.Wood, new(-lx - 0.09f, low - 0.13f, mid - 0.022f), new(lx + 0.09f, low - 0.02f, mid + 0.022f), 0.006f, Edges.AlongX, Faces.None, 0);
            if (m.On("shelf"))
            {
                m.Planking(new(-lx, low - 0.02f, mid - lz * 0.86f), new(lx, low + 0.005f, mid + lz * 0.86f), 0, 2, 2, 0.006f, Edges.Top);
                m.Holds(new(0, low + 0.005f, mid), lx * 1.8f, lz * 1.6f, under - low - 0.03f);
            }
            // The face vice: a wide jaw, a wooden screw and a bar to turn it.
            float jaw = MathF.Min(0.21f, x * 0.26f), vx = -x + jaw + 0.02f, y = under - thick * 0.15f;
            m.Sliding("vice", new(vx, y, front), Vector3.UnitZ, 0.12f, 0, () =>
            {
                m.Always(() => m.Block(m.Wood.Shade(0.9f), new(vx - jaw, under - thick * 1.15f, front + 0.004f), new(vx + jaw, top - 0.002f, front + 0.058f), 0.012f, Edges.All, Faces.None, 0));
                m.At(Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateTranslation(vx, y, 0), () => m.Always(() => m.Lathe(m.Wood, [(0.030f, front + 0.05f), (0.030f, z - 0.05f), (0.040f, z - 0.045f), (0.040f, z)], 8, crease: 40, top: true)));
                m.Tube(m.Wood.Shade(1.1f), [new(vx - 0.13f, y - 0.05f, z - 0.024f), new(vx + 0.13f, y + 0.05f, z - 0.024f)], 0.011f, 5, ends: true);
            });
            // The tail vice moves along the bench.
            m.Sliding("tail_vice", new(right, top, front), Vector3.UnitX, 0.10f, 0, () =>
            {
                m.Always(() => m.Block(m.Wood.Shade(0.9f), new(right + 0.004f, under - 0.02f, front - m.D * 0.32f), new(right + 0.066f, top - 0.002f, front), 0.010f, Edges.All, Faces.None, 2));
                float tz = front - m.D * 0.16f, ty = (under + top) / 2;
                m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(0, ty, tz), () => m.Lathe(m.Wood, [(0.026f, right + 0.06f), (0.026f, x - 0.034f), (0.034f, x - 0.030f), (0.034f, x)], 7, crease: 40, top: true));
                m.Tube(m.Wood.Shade(1.1f), [new(x - 0.016f, ty - 0.10f, tz - 0.03f), new(x - 0.016f, ty + 0.05f, tz + 0.03f)], 0.009f, 4, ends: true);
            });
            int dogs = Math.Clamp((int)(m.W / 0.30f), 3, 7);
            for (int i = 0; i < dogs; i++) { float at = Geo.Lerp(vx + jaw + 0.05f, right - 0.06f, i / (dogs - 1f)); m.Block(m.Wood.Shade(0.6f), new(at - 0.014f, top - 0.002f, front - 0.075f), new(at + 0.014f, i % 3 == 1 ? m.H : top + 0.003f, front - 0.047f), 0, Edges.None, Faces.Bottom, 1); }
            m.Holds(new(-0.06f, top, mid - 0.03f), (right + x) * 0.94f, (front + z) * 0.74f, 0.8f);
            m.Use("work", new(0, top, z), -Vector3.UnitZ);
            m.Bump(new(-x, under, -z), new(x, top, z)); m.Bump(new(-lx - leg * 0.6f, 0, -z), new(lx + leg * 0.6f, under, front));
        },
    };

    public static readonly PropType Horse = new("shaving_horse", "Shaving horse", Category.Workshop)
    {
        About = "Whoever works sits at the left end and holds the wood under the head by pushing with the feet.",
        Size = new(1.55f, 0.90f, 0.46f), Min = new(0.9f, 0.55f, 0.28f), Max = new(2.4f, 1.4f, 0.9f), Budget = 230, Eras = Eras, Settings = [Setting.Switch("work", "Wood being worked on", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, seat = m.H * 0.52f, thick = 0.055f, wide = m.D * 0.30f;
            m.Always(() => m.Block(m.Wood, new(-x, seat - thick, -wide), new(x, seat, wide), 0.010f, Edges.Top | Edges.AlongY, Faces.None, 0, p => p with { Z = p.Z * (p.X < 0 ? 1 : 0.72f) }));
            foreach (int s in (int[])[-1, 1]) Maker.Sides(t => m.Always(() => m.Beam(m.Wood, new(s * x * 0.76f, seat - thick, t * wide * 0.5f), new(s * x * 0.90f, 0.008f, t * (z - 0.022f)), Vector3.UnitX, 0.046f, 0.040f, 0.006f, Edges.AlongX, Faces.Left, 0.75f)));
            // The ramp that carries the work, on a block at its high end.
            float low = -x * 0.10f, high = x * 0.62f, rise = m.H * 0.20f, ramp = m.H * 0.72f - seat;
            m.Always(() => m.Beam(m.Wood, new(low, seat + 0.018f, 0), new(high, seat + ramp, 0), Vector3.UnitY, wide * 1.3f, 0.032f, 0.006f));
            m.Block(m.Wood, new(high - 0.12f, seat, -wide * 0.4f), new(high - 0.05f, seat + ramp * 0.86f, wide * 0.4f), 0, Edges.None, Faces.Bottom | Faces.Top, 1);
            float ax = Geo.Lerp(low, high, 0.52f), ay = seat - thick * 0.5f, foot = m.H * 0.13f, head = m.H - 0.004f;
            m.Hinged("arm", new(ax, ay, 0), Vector3.UnitZ, 25, 0, () =>
            {
                Maker.Sides(s => m.Always(() => m.Beam(m.Wood.Shade(0.9f), new(ax + 0.03f, foot, s * (wide + 0.016f)), new(ax - 0.03f, head - 0.05f, s * (wide + 0.016f)), Vector3.UnitZ, 0.040f, 0.024f)));
                m.Always(() => m.Block(m.Wood.Shade(0.9f), new(ax - 0.085f, head - rise * 0.55f, -wide - 0.032f), new(ax + 0.055f, head, wide + 0.032f), 0.016f, Edges.All, Faces.None, 2));
                m.Tube(m.Wood.Shade(1.1f), [new(ax + 0.03f, foot + 0.02f, -z + 0.004f), new(ax + 0.03f, foot + 0.02f, z - 0.004f)], 0.017f, 5, ends: true);
            });
            if (m.On("work"))
                m.Loose("work_piece", new(ax, seat + ramp * 0.6f, 0), () => { var way = Vector3.Normalize(new(high - low, ramp, 0)); Vector3 at = new Vector3(ax, Geo.Lerp(seat + 0.018f, seat + ramp, 0.52f), 0) + new Vector3(-way.Y, way.X, 0) * 0.032f; m.Always(() => m.Beam(new(Bands.Wood, new(1, 0.96f, 0.86f), Bands.EndGrain), at - way * x * 0.34f, at + way * x * 0.52f, Vector3.UnitY, 0.045f, 0.028f)); });
            m.Use("sit", new(-x * 0.62f, seat, 0), Vector3.UnitX);
            m.Use("work", new(-x * 0.62f, seat, 0), Vector3.UnitX);
            m.Bump(new(-x, 0, -z * 0.8f), new(x, seat, z * 0.8f)); m.Bump(new(low, seat, -wide), new(high, m.H * 0.9f, wide));
        },
    };

    public static readonly PropType Lathe = new("pole_lathe", "Pole lathe", Category.Workshop)
    {
        About = "A springy pole and a treadle turn the piece back and forth. The turner stands in front.",
        Size = new(1.6f, 2.0f, 0.85f), Min = new(0.9f, 1.2f, 0.45f), Max = new(2.8f, 2.8f, 1.5f), Budget = 330, Eras = Eras, Settings = [Setting.Switch("work", "Piece on it", true), Common.Wood],
        Make = m =>
        {
            float x = m.W / 2, z = m.D / 2, bed = MathF.Min(m.H * 0.47f, 0.95f), px = x * 0.80f, leg = 0.075f, gap = 0.035f, axis = bed + MathF.Min(0.20f, m.H * 0.10f), bz = -z * 0.35f;
            foreach (int s in (int[])[-1, 1])
            {
                m.Always(() => m.SquareLeg(new(s * px, 0, bz), new(s * px, s < 0 ? m.H - 0.05f : bed, bz), leg));
                m.Always(() => m.Block(m.Wood, new(s * px - leg * 0.6f, 0, -z), new(s * px + leg * 0.6f, 0.07f, z * 0.55f), 0.010f, Edges.Top, Faces.Bottom, 2));
                m.Beam(m.Wood, new(s * px, 0.05f, z * 0.45f), new(s * px, bed * 0.72f, bz), Vector3.UnitX, 0.045f, 0.045f);
                // The bed is two beams with a slot between them.
                m.Always(() => m.Block(m.Wood, new(-x, bed - 0.09f, bz + (s < 0 ? -gap - 0.055f : gap)), new(x, bed, bz + (s < 0 ? -gap : gap + 0.055f)), 0.008f, Edges.Top, Faces.None, 0));
                float at = s * px * 0.52f;
                m.Always(() => m.Block(m.Wood.Shade(0.9f), new(at - 0.045f, bed - 0.16f, bz - gap), new(at + 0.045f, axis + 0.07f, bz + gap), 0.008f, Edges.Top | Edges.AlongY, Faces.None, 1));
                m.At(Matrix4x4.CreateRotationZ(s * MathF.PI / 2) * Matrix4x4.CreateTranslation(at - s * 0.04f, axis, bz), () => m.Lathe(m.Iron, [(0.011f, 0), (0, 0.045f)], 5));
            }
            m.Block(m.Wood, new(-px * 0.5f, axis - 0.055f, bz + 0.075f), new(px * 0.5f, axis - 0.020f, bz + 0.105f), 0.005f, Edges.Top, Faces.None, 0);
            Maker.Sides(s => m.Block(m.Wood, new(s * px * 0.36f - 0.02f, bed, bz + 0.07f), new(s * px * 0.36f + 0.02f, axis - 0.05f, bz + 0.10f), 0, Edges.None, Faces.Bottom | Faces.Top, 1));
            // The pole bends down over the work.
            m.Always(() => m.Tube(m.Wood.Shade(0.9f), [new(-x, m.H - 0.10f, bz), new(-px, m.H - 0.04f, bz), new(0, m.H - 0.03f, bz), new(x * 0.18f, m.H - 0.09f, bz)], 0.024f, 5, 0.55f, true));
            float tread = 0.05f;
            m.Tube(m.Rope, [new(x * 0.14f, m.H - 0.08f, bz), new(x * 0.02f, axis, bz + 0.03f), new(x * 0.02f, tread + 0.05f, z * 0.40f)], 0.006f, 3);
            m.Hinged("treadle", new(0, 0.02f, -z * 0.8f), -Vector3.UnitX, 12, 0, () => m.Always(() => m.Beam(m.Wood, new(x * 0.02f, 0.03f, -z * 0.8f), new(x * 0.02f, tread + 0.03f, z - 0.004f), Vector3.UnitY, 0.09f, 0.024f)));
            if (m.On("work"))
                m.Hinged("work_piece", new(0, axis, bz), Vector3.UnitX, 360, 0, () => m.At(Matrix4x4.CreateRotationZ(-MathF.PI / 2) * Matrix4x4.CreateTranslation(0, axis, bz), () =>
                {
                    float l = px * 0.52f - 0.075f, r = MathF.Min(0.042f, m.H * 0.021f);
                    m.Always(() => m.Lathe(new(Bands.Wood, new(1, 0.96f, 0.86f), Bands.EndGrain), [(r * 0.8f, -l), (r, -l * 0.7f), (r * 0.5f, -l * 0.55f), (r * 0.95f, -l * 0.2f), (r * 0.6f, l * 0.35f), (r, l * 0.6f), (r * 0.9f, l)], 8, true, 60, top: true, bottom: true));
                }));
            m.Holds(new(0, bed, bz), px, 0.12f, m.H * 0.35f);
            m.Use("work", new(0, axis, z * 0.8f), -Vector3.UnitZ);
            m.Bump(new(-x, 0, -z), new(x, axis, z * 0.3f)); m.Bump(new(-px - leg, axis, bz - leg), new(-px + leg, m.H, bz + leg));
        },
    };
}
