using System.Numerics;
using BadProps.Core;
using BadProps.Rendering;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using CoreImage = BadProps.Core.Image;

namespace BadProps.Cli;

/// <summary>Renders pictures through a hidden window, with the renderer of the app.</summary>
internal sealed unsafe class Snapshot : IDisposable
{
    private readonly IWindow _window;
    private readonly GL _gl;
    private readonly PropRenderer _renderer;

    public Snapshot()
    {
        _window = Window.Create(WindowOptions.Default with { IsVisible = false, Size = new Vector2D<int>(64, 64), API = new GraphicsAPI(ContextAPI.OpenGL, new APIVersion(3, 3)) });
        _window.Initialize();
        _gl = _window.CreateOpenGL();
        _renderer = new PropRenderer(name => _window.GLContext!.TryGetProcAddress(name, out nint address) ? address : 0, false);
    }

    public (CoreImage Picture, FrameStats Stats) Take(IReadOnlyList<Placed> scene, View view)
    {
        _renderer.Show(scene);
        uint width = (uint)view.Width, height = (uint)view.Height, color = _gl.GenRenderbuffer(), frame = _gl.GenFramebuffer();
        _gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, color);
        _gl.RenderbufferStorage(RenderbufferTarget.Renderbuffer, InternalFormat.Rgba8, width, height);
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, frame);
        _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, RenderbufferTarget.Renderbuffer, color);
        var stats = _renderer.Render(view with { Framebuffer = frame });
        var raw = new byte[width * height * 4];
        fixed (byte* p = raw) _gl.ReadPixels(0, 0, width, height, PixelFormat.Rgba, PixelType.UnsignedByte, p);
        _gl.DeleteFramebuffer(frame);
        _gl.DeleteRenderbuffer(color);
        // GL starts at the bottom.
        var picture = new CoreImage((int)width, (int)height);
        for (int y = 0; y < height; y++) Array.Copy(raw, (height - 1 - y) * width * 4, picture.Pixels, y * width * 4, width * 4);
        return (picture, stats);
    }

    /// <summary>One prop, filling the picture.</summary>
    public CoreImage Portrait(Prop prop, int width, int height, float yaw = 0.6f, float pitch = 0.36f, int level = 0, float open = 0, ViewMode mode = ViewMode.Shaded, bool dusk = false)
    {
        var (min, max) = prop.Bounds;
        if (open > 0)
            foreach (var part in prop.Levels[level].Parts.Where(p => p.Motion is not null))
                foreach (var v in part.Mesh.Vertices) { var p = Vector3.Transform(v.Position, part.Place(p => open * p.Motion?.Max)); (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p)); }
        var parts = open > 0 ? prop.Levels[level].Parts.Where(p => p.Motion is not null).ToDictionary(p => p.Name, _ => open) : null;
        return Take([new(prop, Matrix4x4.Identity, parts)], View.Of(min, max, width, height, yaw, pitch) with { Level = level, Mode = mode, Wall = prop.Recipe.Mount == Mount.Wall, Dusk = dusk }).Picture;
    }

    public void Dispose()
    {
        _renderer.Dispose();
        _window.Dispose();
    }
}
