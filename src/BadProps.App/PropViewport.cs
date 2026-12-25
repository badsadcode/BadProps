using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Rendering;
using Avalonia.Threading;
using BadProps.Core;
using BadProps.Rendering;
using Rect = Avalonia.Rect;

namespace BadProps.App;

/// <summary>The live picture. It draws when something has changed and otherwise lets the graphics card rest.</summary>
public sealed class PropViewport : OpenGlControlBase, ICustomHitTest
{
    private PropRenderer? _renderer;
    private IReadOnlyList<Placed> _scene = [];
    private bool _upload;
    private float _yaw = 0.6f, _pitch = 0.34f, _distance = 3;
    private Vector3 _target, _framed;
    private Point _last;

    public event Action<FrameStats>? Drawn;
    public event Action<string>? Failed;

    /// <summary>Level, drawing, dusk and so on; the camera is filled in here.</summary>
    public View Look { get; private set; } = new(1, 1, default, default);

    public PropViewport() => Focusable = true;
    public bool HitTest(Point point) => new Rect(Bounds.Size).Contains(point);

    public void Change(Func<View, View> change) { Look = change(Look); RequestNextFrameRendering(); }

    public void Show(IReadOnlyList<Placed> scene)
    {
        _scene = scene;
        _upload = true;
        if (scene.Count > 0)
        {
            var (min, max) = Scenes.Bounds(scene);
            var size = max - min;
            // Something of another size gets a new view, small changes leave the camera alone.
            if (_framed == default || size.Length() > _framed.Length() * 1.35f || size.Length() < _framed.Length() * 0.7f) Frame();
            Look = Look with { Floor = min.Y, Wall = scene.All(p => p.Prop.Recipe.Mount == Mount.Wall) };
        }
        RequestNextFrameRendering();
    }

    public void Frame(float? yaw = null, float? pitch = null)
    {
        if (_scene.Count == 0) return;
        (_yaw, _pitch) = (yaw ?? _yaw, pitch ?? _pitch);
        var (min, max) = Scenes.Bounds(_scene);
        _framed = max - min;
        var view = View.Of(min, max, (int)Math.Max(Bounds.Width, 100), (int)Math.Max(Bounds.Height, 100), _yaw, _pitch, 1.25f);
        (_target, _distance) = (view.Target, Vector3.Distance(view.Eye, view.Target));
        RequestNextFrameRendering();
    }

    private Vector3 Way => new(MathF.Sin(_yaw) * MathF.Cos(_pitch), MathF.Sin(_pitch), MathF.Cos(_yaw) * MathF.Cos(_pitch));

    protected override void OnOpenGlInit(GlInterface gl)
    {
        try { _renderer = new PropRenderer(gl.GetProcAddress, GlVersion.Type == GlProfileType.OpenGLES); }
        catch (Exception e) { Report(e); }
        _upload = true;
    }

    protected override void OnOpenGlDeinit(GlInterface gl) { _renderer?.Dispose(); _renderer = null; }

    protected override void OnOpenGlRender(GlInterface gl, int framebuffer)
    {
        if (_renderer is null) return;
        double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        try
        {
            if (_upload) { _renderer.Show(_scene); _upload = false; }
            var stats = _renderer.Render(Look with { Width = Math.Max(1, (int)(Bounds.Width * scaling)), Height = Math.Max(1, (int)(Bounds.Height * scaling)), Eye = _target + Way * _distance, Target = _target, Framebuffer = (uint)framebuffer });
            Dispatcher.UIThread.Post(() => Drawn?.Invoke(stats));
        }
        catch (Exception e) { Report(e); _renderer = null; }
    }

    private void Report(Exception e) => Dispatcher.UIThread.Post(() => Failed?.Invoke("The picture cannot be drawn: " + e.Message));

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        // The first real size comes after the first prop.
        if (e.PreviousSize.Width < 1 || e.PreviousSize.Height < 1) Frame(); else RequestNextFrameRendering();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        Focus();
        _last = e.GetPosition(this);
        e.Pointer.Capture(this);
        if (e.ClickCount == 2) Frame();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        var p = e.GetCurrentPoint(this);
        var delta = p.Position - _last;
        _last = p.Position;
        if (p.Properties.IsLeftButtonPressed)
        {
            _yaw -= (float)delta.X * 0.008f;
            _pitch = Math.Clamp(_pitch + (float)delta.Y * 0.008f, -1.5f, 1.55f);
        }
        else if (p.Properties.IsRightButtonPressed || p.Properties.IsMiddleButtonPressed)
        {
            float scale = _distance * 2 * MathF.Tan(Look.Angle / 2) / MathF.Max((float)Bounds.Height, 1);
            Vector3 right = new(MathF.Cos(_yaw), 0, -MathF.Sin(_yaw)), up = Vector3.Cross(Way, right);
            _target += (right * (float)-delta.X + up * (float)delta.Y) * scale;
        }
        else return;
        RequestNextFrameRendering();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) => e.Pointer.Capture(null);

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        _distance = Math.Clamp(_distance * MathF.Pow(0.88f, (float)e.Delta.Y), 0.08f, 300);
        e.Handled = true;
        RequestNextFrameRendering();
    }
}
