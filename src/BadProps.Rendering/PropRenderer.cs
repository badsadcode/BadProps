using System.Numerics;
using BadProps.Core;
using Silk.NET.OpenGL;
using CoreImage = BadProps.Core.Image;
using Vertex = BadProps.Core.Vertex;

namespace BadProps.Rendering;

/// <summary>Draws props with the look of a plain glTF material, a shadow map and 4x MSAA. Works on GL 3.3 and GLES 3.0.</summary>
public sealed unsafe class PropRenderer : IDisposable
{
    private const int ShadowSize = 2048, MostLamps = 12;
    private static readonly Vector3 Sun = Vector3.Normalize(new Vector3(-0.42f, 0.80f, 0.55f));

    private sealed record Gpu(uint Vao, uint Lines, uint[] Buffers, int Count);
    private sealed record Pictures(uint Color, uint Normal, uint Surface, uint Glow);

    private readonly GL _gl;
    private readonly bool _es;
    private readonly uint _props, _depth, _plane, _shadowMap, _shadowTarget;
    private readonly Dictionary<(uint, string), int> _uniforms = [];
    private readonly Dictionary<(Prop, int, int), Gpu> _meshes = [];
    private readonly Dictionary<Atlas, Pictures> _atlases = [];
    private readonly Gpu _ground, _box;
    private IReadOnlyList<Placed> _scene = [];
    private uint _msaa, _msaaColor, _msaaDepth;
    private (int, int) _size;

    public PropRenderer(Func<string, nint> getProcAddress, bool es)
    {
        _gl = GL.GetApi(getProcAddress);
        _es = es;
        _props = Program(Shaders.PropVertex, Shaders.PropFragment);
        _depth = Program(Shaders.PropVertex, Shaders.DepthFragment);
        _plane = Program(Shaders.PropVertex, Shaders.PlaneFragment);

        _shadowMap = _gl.GenTexture();
        _gl.BindTexture(TextureTarget.Texture2D, _shadowMap);
        _gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.DepthComponent24, ShadowSize, ShadowSize, 0, PixelFormat.DepthComponent, PixelType.UnsignedInt, null);
        Parameter(TextureParameterName.TextureMinFilter, GLEnum.Linear);
        Parameter(TextureParameterName.TextureMagFilter, GLEnum.Linear);
        Parameter(TextureParameterName.TextureWrapS, GLEnum.ClampToEdge);
        Parameter(TextureParameterName.TextureWrapT, GLEnum.ClampToEdge);
        Parameter(TextureParameterName.TextureCompareMode, GLEnum.CompareRefToTexture);
        Parameter(TextureParameterName.TextureCompareFunc, GLEnum.Lequal);
        _shadowTarget = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _shadowTarget);
        _gl.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment, TextureTarget.Texture2D, _shadowMap, 0);
        var none = GLEnum.None;
        _gl.DrawBuffers(1, &none);
        _gl.ReadBuffer(ReadBufferMode.None);
        CheckTarget();

        _ground = Create([.. new[] { new Vector3(-1, 0, 1), new(1, 0, 1), new(1, 0, -1), new(-1, 0, -1) }.Select(p => new Vertex(p, Vector3.UnitY, default, uint.MaxValue))], [0, 1, 2, 0, 2, 3]);
        Vertex[] corners = [.. Enumerable.Range(0, 8).Select(i => new Vertex(new(i & 1, i >> 1 & 1, i >> 2), Vector3.UnitY, default, uint.MaxValue))];
        _box = Create(corners, [0, 1, 0, 1, 3, 1, 3, 2, 3, 2, 0, 2, 4, 5, 4, 5, 7, 5, 7, 6, 7, 6, 4, 6, 0, 4, 0, 1, 5, 1, 2, 6, 2, 3, 7, 3]);
    }

    /// <summary>What to draw from now on. Props that stay keep their buffers.</summary>
    public void Show(IReadOnlyList<Placed> scene)
    {
        _scene = scene;
        var used = scene.Select(p => p.Prop).ToHashSet();
        foreach (var key in _meshes.Keys.Where(k => !used.Contains(k.Item1)).ToList()) { Delete(_meshes[key]); _meshes.Remove(key); }
    }

    public FrameStats Render(View v)
    {
        // Everything a frame needs is uploaded first, because that changes the bindings.
        var draws = new List<(Gpu Mesh, Matrix4x4 Model, Pictures Pictures)>();
        var lamps = new List<(Vector4, Vector3)>();
        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        int triangles = 0, shown = 0;
        foreach (var placed in _scene)
        {
            var prop = placed.Prop;
            for (int i = 0; i < 8; i++)
            {
                var (a, b) = prop.Bounds;
                var p = Vector3.Transform(new((i & 1) == 0 ? a.X : b.X, (i & 2) == 0 ? a.Y : b.Y, (i & 4) == 0 ? a.Z : b.Z), placed.Place);
                (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p));
            }
            int level = v.Level >= 0 ? v.Level : LevelFor(prop, Vector3.Distance(v.Eye, placed.Place.Translation));
            shown = level;
            var pictures = Load(Atlas.For(prop.Recipe.Era, prop.Recipe.Look));
            var parts = prop.Levels[level].Parts;
            for (int i = 0; i < parts.Count; i++)
            {
                if (!_meshes.TryGetValue((prop, level, i), out var mesh)) _meshes[(prop, level, i)] = mesh = Create(parts[i].Mesh.On(Atlas.For(prop.Recipe.Era, prop.Recipe.Look)), parts[i].Mesh.Indices);
                draws.Add((mesh, parts[i].Place(p => p.Motion is { } motion && placed.Open is not null && placed.Open.TryGetValue(p.Name, out float o) ? o * motion.Max : null) * placed.Place, pictures));
                triangles += mesh.Count / 3;
            }
            foreach (var use in prop.Uses.Where(u => u is { Color: { } c, Range: > 0 } && c != default)) lamps.Add((new(Vector3.Transform(use.At, placed.Place) + new Vector3(0, 0.02f, 0), use.Range), use.Color!.Value));
        }
        if (_scene.Count == 0) (min, max) = (default, default);
        var centre = (min + max) / 2;
        float reach = MathF.Max(Vector3.Distance(min, max) / 2 * 1.35f, 0.1f);
        EnsureTarget(v.Width, v.Height);
        Reset();

        var light = Matrix4x4.CreateLookAt(centre + Sun * reach * 3, centre, Vector3.UnitY) * Matrix4x4.CreateOrthographic(reach * 2, reach * 2, 0.01f, reach * 6);
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _shadowTarget);
        _gl.Viewport(0, 0, ShadowSize, ShadowSize);
        _gl.Clear(ClearBufferMask.DepthBufferBit);
        _gl.UseProgram(_depth);
        Set(_depth, "uViewProjection", light);
        _gl.Disable(EnableCap.CullFace);
        _gl.Enable(EnableCap.PolygonOffsetFill);
        _gl.PolygonOffset(1.5f, 3);
        Set(_depth, "uColor", 0);
        foreach (var (mesh, model, pictures) in draws) { Bind(0, pictures.Color); Set(_depth, "uModel", model); Draw(mesh.Vao, PrimitiveType.Triangles, mesh.Count); }
        _gl.Disable(EnableCap.PolygonOffsetFill);
        _gl.Enable(EnableCap.CullFace);

        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _msaa);
        _gl.Viewport(0, 0, (uint)v.Width, (uint)v.Height);
        var clear = v.Background * (v.Dusk ? 0.48f : 1);
        _gl.ClearColor(clear.X, clear.Y, clear.Z, 1);
        _gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        var projection = v.Camera * v.Projection;
        Bind(4, _shadowMap);
        if (v.Mode != ViewMode.Wireframe)
        {
            Use(_plane);
            Set(_plane, "uBackground", v.Background); Set(_plane, "uCentre", centre with { Y = v.Floor }); Set(_plane, "uReach", reach * 3);
            Set(_plane, "uModel", Matrix4x4.CreateScale(60) * Matrix4x4.CreateTranslation(0, v.Floor - 0.0005f, 0));
            if (!v.Wall) Draw(_ground.Vao, PrimitiveType.Triangles, _ground.Count);
            else
            {
                Set(_plane, "uCentre", centre with { Z = 0 });
                Set(_plane, "uModel", Matrix4x4.CreateRotationX(MathF.PI / 2) * Matrix4x4.CreateScale(60) * Matrix4x4.CreateTranslation(0, 0, -0.0005f));
                Draw(_ground.Vao, PrimitiveType.Triangles, _ground.Count);
            }
        }
        Use(_props);
        Set(_props, "uMode", (int)v.Mode switch { 0 => 0, 1 => 1, _ => 2 });
        Set(_props, "uTint", new Vector3(0.93f, 0.72f, 0.36f));
        Set(_props, "uColor", 0); Set(_props, "uNormal", 1); Set(_props, "uSurface", 2); Set(_props, "uGlow", 3);
        Pictures? bound = null;
        foreach (var (mesh, model, pictures) in draws)
        {
            if (bound != pictures) { Bind(0, pictures.Color); Bind(1, pictures.Normal); Bind(2, pictures.Surface); Bind(3, pictures.Glow); bound = pictures; }
            Set(_props, "uModel", model);
            if (v.Mode == ViewMode.Wireframe) Draw(mesh.Lines, PrimitiveType.Lines, mesh.Count * 2); else Draw(mesh.Vao, PrimitiveType.Triangles, mesh.Count);
        }
        if (v.Collision)
        {
            Set(_props, "uMode", 1);
            Set(_props, "uTint", new Vector3(0.35f, 0.85f, 0.55f));
            foreach (var placed in _scene) foreach (var s in placed.Prop.Solids) { Set(_props, "uModel", Matrix4x4.CreateScale(s.Max - s.Min) * Matrix4x4.CreateTranslation(s.Min) * placed.Place); Draw(_box.Vao, PrimitiveType.Lines, _box.Count); }
        }

        _gl.BindFramebuffer(FramebufferTarget.ReadFramebuffer, _msaa);
        _gl.BindFramebuffer(FramebufferTarget.DrawFramebuffer, v.Framebuffer);
        _gl.BlitFramebuffer(0, 0, v.Width, v.Height, 0, 0, v.Width, v.Height, ClearBufferMask.ColorBufferBit, BlitFramebufferFilter.Nearest);
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, v.Framebuffer);
        _gl.BindVertexArray(0);
        _gl.UseProgram(0);
        var error = _gl.GetError();
        if (error != GLEnum.NoError) throw new InvalidOperationException($"OpenGL error {error} while drawing.");
        return new(triangles, draws.Count, shown);

        void Use(uint program)
        {
            _gl.UseProgram(program);
            Set(program, "uViewProjection", projection); Set(program, "uLight", light); Set(program, "uSun", Sun); Set(program, "uEye", v.Eye);
            Set(program, "uTexel", reach * 2 / ShadowSize); Set(program, "uShadow", 4); Set(program, "uDay", v.Dusk ? 0f : 1f);
            int count = Math.Min(lamps.Count, MostLamps);
            Set(program, "uLamps", count);
            for (int i = 0; i < count; i++) { var (at, color) = lamps[i]; _gl.Uniform4(At(program, $"uLampAt[{i}]"), at.X, at.Y, at.Z, at.W); Set(program, $"uLampColor[{i}]", color); }
        }
    }

    public static int LevelFor(Prop prop, float distance) => distance < prop.Levels[0].Until ? 0 : distance < prop.Levels[1].Until ? 1 : 2;

    // ---------------------------------------------------------------- the API underneath

    private void Draw(uint vao, PrimitiveType kind, int count) { _gl.BindVertexArray(vao); _gl.DrawElements(kind, (uint)count, DrawElementsType.UnsignedInt, null); }

    // Avalonia shares its context, so nothing about the state can be taken for granted.
    private void Reset()
    {
        foreach (var cap in new[] { EnableCap.ScissorTest, EnableCap.StencilTest, EnableCap.Blend }) _gl.Disable(cap);
        _gl.Enable(EnableCap.DepthTest); _gl.DepthFunc(DepthFunction.Lequal); _gl.DepthMask(true); _gl.ColorMask(true, true, true, true);
        _gl.Enable(EnableCap.CullFace); _gl.CullFace(TriangleFace.Back); _gl.FrontFace(FrontFaceDirection.Ccw);
        for (uint unit = 0; unit < 5; unit++) _gl.BindSampler(unit, 0);
    }

    private Gpu Create(Vertex[] vertices, int[] indices)
    {
        var lines = new int[indices.Length * 2];
        for (int i = 0; i < indices.Length; i++) { lines[i * 2] = indices[i]; lines[i * 2 + 1] = indices[i % 3 == 2 ? i - 2 : i + 1]; }
        uint v = Buffer(BufferTargetARB.ArrayBuffer, vertices), a = Buffer(BufferTargetARB.ElementArrayBuffer, indices), b = Buffer(BufferTargetARB.ElementArrayBuffer, lines);
        return new(Vao(v, a), Vao(v, b), [v, a, b], indices.Length);
    }

    private uint Vao(uint vertices, uint indices)
    {
        uint vao = _gl.GenVertexArray();
        _gl.BindVertexArray(vao);
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, vertices);
        for (uint i = 0; i < 4; i++) _gl.EnableVertexAttribArray(i);
        uint stride = (uint)sizeof(Vertex);
        _gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, (void*)0);
        _gl.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, (void*)12);
        _gl.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, (void*)24);
        _gl.VertexAttribPointer(3, 4, VertexAttribPointerType.UnsignedByte, true, stride, (void*)32);
        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, indices);
        _gl.BindVertexArray(0);
        return vao;
    }

    private uint Buffer<T>(BufferTargetARB target, T[] data) where T : unmanaged
    {
        _gl.BindVertexArray(0);
        uint buffer = _gl.GenBuffer();
        _gl.BindBuffer(target, buffer);
        fixed (T* p = data) _gl.BufferData(target, (nuint)(data.Length * sizeof(T)), p, BufferUsageARB.StaticDraw);
        return buffer;
    }

    private Pictures Load(Atlas atlas)
    {
        if (_atlases.TryGetValue(atlas, out var known)) return known;
        return _atlases[atlas] = new(Texture(atlas.Color, true), Texture(atlas.Normal, false), Texture(atlas.Surface, false), Texture(atlas.Glow, true));
    }

    private uint Texture(CoreImage image, bool color)
    {
        uint texture = _gl.GenTexture();
        _gl.ActiveTexture(TextureUnit.Texture0);
        _gl.BindTexture(TextureTarget.Texture2D, texture);
        fixed (byte* p = image.Pixels) _gl.TexImage2D(TextureTarget.Texture2D, 0, color ? InternalFormat.Srgb8Alpha8 : InternalFormat.Rgba8, (uint)image.Width, (uint)image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, p);
        _gl.GenerateMipmap(TextureTarget.Texture2D);
        Parameter(TextureParameterName.TextureMinFilter, GLEnum.LinearMipmapLinear);
        Parameter(TextureParameterName.TextureMagFilter, GLEnum.Linear);
        Parameter(TextureParameterName.TextureWrapS, GLEnum.Repeat);
        Parameter(TextureParameterName.TextureWrapT, GLEnum.ClampToEdge);
        _gl.TexParameter(TextureTarget.Texture2D, (TextureParameterName)0x84FE, 8f); // anisotropy, which not every GLES driver knows
        _gl.GetError();
        return texture;
    }

    private void Bind(int unit, uint texture) { _gl.ActiveTexture(TextureUnit.Texture0 + unit); _gl.BindTexture(TextureTarget.Texture2D, texture); }
    private void Parameter(TextureParameterName name, GLEnum value) => _gl.TexParameter(TextureTarget.Texture2D, name, (int)value);

    private void EnsureTarget(int width, int height)
    {
        if (_size == (width, height)) return;
        ReleaseTarget();
        _size = (width, height);
        _msaaColor = Storage(InternalFormat.Rgba8);
        _msaaDepth = Storage(InternalFormat.DepthComponent24);
        _msaa = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _msaa);
        _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, RenderbufferTarget.Renderbuffer, _msaaColor);
        _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment, RenderbufferTarget.Renderbuffer, _msaaDepth);
        CheckTarget();

        uint Storage(InternalFormat format)
        {
            uint buffer = _gl.GenRenderbuffer();
            _gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, buffer);
            _gl.RenderbufferStorageMultisample(RenderbufferTarget.Renderbuffer, 4, format, (uint)width, (uint)height);
            return buffer;
        }
    }

    private void CheckTarget()
    {
        var status = _gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
        if (status != GLEnum.FramebufferComplete) throw new InvalidOperationException($"Framebuffer incomplete: {status}");
    }

    private uint Program(string vertex, string fragment)
    {
        string header = _es ? "#version 300 es\nprecision highp float;\nprecision highp int;\n" : "#version 330 core\n";
        uint program = _gl.CreateProgram();
        foreach (var (type, source) in new[] { (ShaderType.VertexShader, vertex), (ShaderType.FragmentShader, fragment) })
        {
            uint shader = _gl.CreateShader(type);
            _gl.ShaderSource(shader, header + source);
            _gl.CompileShader(shader);
            if (_gl.GetShader(shader, ShaderParameterName.CompileStatus) == 0) throw new InvalidOperationException($"{type}: {_gl.GetShaderInfoLog(shader)}");
            _gl.AttachShader(program, shader);
            _gl.DeleteShader(shader);
        }
        _gl.LinkProgram(program);
        if (_gl.GetProgram(program, ProgramPropertyARB.LinkStatus) == 0) throw new InvalidOperationException(_gl.GetProgramInfoLog(program));
        return program;
    }

    private int At(uint program, string name) => _uniforms.TryGetValue((program, name), out int at) ? at : _uniforms[(program, name)] = _gl.GetUniformLocation(program, name);
    private void Set(uint program, string name, Matrix4x4 value) => _gl.UniformMatrix4(At(program, name), 1, false, (float*)&value);
    private void Set(uint program, string name, Vector3 value) => _gl.Uniform3(At(program, name), value.X, value.Y, value.Z);
    private void Set(uint program, string name, float value) => _gl.Uniform1(At(program, name), value);
    private void Set(uint program, string name, int value) => _gl.Uniform1(At(program, name), value);

    private void Delete(Gpu mesh)
    {
        _gl.DeleteVertexArray(mesh.Vao); _gl.DeleteVertexArray(mesh.Lines);
        foreach (uint buffer in mesh.Buffers) _gl.DeleteBuffer(buffer);
    }

    private void ReleaseTarget()
    {
        if (_msaa == 0) return;
        _gl.DeleteFramebuffer(_msaa); _gl.DeleteRenderbuffer(_msaaColor); _gl.DeleteRenderbuffer(_msaaDepth);
        _msaa = 0;
    }

    public void Dispose()
    {
        foreach (var mesh in _meshes.Values.Append(_ground).Append(_box)) Delete(mesh);
        foreach (var a in _atlases.Values) foreach (uint t in new[] { a.Color, a.Normal, a.Surface, a.Glow }) _gl.DeleteTexture(t);
        ReleaseTarget();
        _gl.DeleteFramebuffer(_shadowTarget);
        _gl.DeleteTexture(_shadowMap);
        foreach (uint program in new[] { _props, _depth, _plane }) _gl.DeleteProgram(program);
    }
}
