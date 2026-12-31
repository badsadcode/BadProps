namespace BadProps.Rendering;

internal static class Shaders
{
    public const string PropVertex = """
        layout(location=0) in vec3 aPosition; layout(location=1) in vec3 aNormal; layout(location=2) in vec2 aUv; layout(location=3) in vec4 aColor;
        uniform mat4 uViewProjection; uniform mat4 uModel;
        out vec3 vWorld; out vec3 vNormal; out vec2 vUv; out vec3 vColor;
        void main() {
            vec4 world = uModel * vec4(aPosition, 1.0);
            vWorld = world.xyz; vNormal = mat3(uModel) * aNormal; vUv = aUv; vColor = aColor.rgb;
            gl_Position = uViewProjection * world;
        }
        """;

    private const string Common = """
        uniform highp sampler2DShadow uShadow; uniform mat4 uLight; uniform vec3 uSun; uniform vec3 uEye; uniform float uTexel; uniform float uDay;
        uniform int uLamps; uniform vec4 uLampAt[12]; uniform vec3 uLampColor[12];
        float shadow(vec3 at, vec3 n) {
            vec3 s = (uLight * vec4(at + n * uTexel * 2.0, 1.0)).xyz * 0.5 + 0.5;
            if (any(lessThan(s, vec3(0.0))) || any(greaterThan(s, vec3(1.0)))) return 1.0;
            vec2 px = 1.6 / vec2(textureSize(uShadow, 0));
            float sum = 0.0;
            for (int y = -2; y <= 2; y++) for (int x = -2; x <= 2; x++) sum += texture(uShadow, vec3(s.xy + vec2(x, y) * px, s.z - 0.0008));
            return sum / 25.0;
        }
        vec3 sky(vec3 ray) {
            vec3 c = mix(vec3(0.30, 0.27, 0.24), vec3(0.62, 0.68, 0.76), smoothstep(-0.25, 0.7, ray.y));
            // A window for shiny things to reflect.
            float pane = smoothstep(0.80, 0.90, dot(ray, normalize(vec3(-0.55, 0.55, 0.62))));
            return (c + vec3(1.5, 1.45, 1.35) * pane) * mix(0.10, 1.0, uDay);
        }
        vec3 lamps(vec3 at, vec3 n, float wrap) {
            vec3 sum = vec3(0.0);
            for (int i = 0; i < uLamps; i++) {
                vec3 to = uLampAt[i].xyz - at; float far = length(to), fade = max(0.0, 1.0 - far / uLampAt[i].w);
                sum += uLampColor[i] * (max(dot(n, to / far), 0.0) * (1.0 - wrap) + wrap) * fade * fade / (0.15 + far * far * 1.6);
            }
            return sum * mix(1.5, 0.35, uDay);
        }
        vec3 finish(vec3 c) { c = (c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14); return pow(clamp(c, 0.0, 1.0), vec3(1.0 / 2.2)); }
        """;

    public const string PropFragment = "in vec3 vWorld; in vec3 vNormal; in vec2 vUv; in vec3 vColor;\n" + Common + """

        uniform sampler2D uColor; uniform sampler2D uNormal; uniform sampler2D uSurface; uniform sampler2D uGlow; uniform int uMode; uniform vec3 uTint;
        out vec4 oColor;
        void main() {
            if (uMode == 1) { oColor = vec4(uTint, 1.0); return; }
            vec3 n = normalize(vNormal), flatN = n, base = vColor, view = normalize(uEye - vWorld), glow = vec3(0.0);
            float rough = 0.8, metal = 0.0;
            if (uMode == 0) {
                vec4 c = texture(uColor, vUv); if (c.a < 0.5) discard; base *= c.rgb; glow = texture(uGlow, vUv).rgb;
                vec3 s = texture(uSurface, vUv).rgb; rough = s.g; metal = s.b;
                vec3 dx = dFdx(vWorld), dy = dFdy(vWorld); vec2 tx = dFdx(vUv), ty = dFdy(vUv);
                // V runs down the picture, green points up it.
                vec3 t = dx * ty.y - dy * tx.y, b = dx * ty.x - dy * tx.x;
                float d = tx.x * ty.y - tx.y * ty.x, size = max(dot(t, t), dot(b, b));
                if (size > 1e-22) {
                    vec3 bump = texture(uNormal, vUv).xyz * 2.0 - 1.0;
                    n = normalize(n * bump.z + (t * bump.x + b * bump.y) * sign(d) * inversesqrt(size));
                }
            } else base = vec3(0.62) * vColor / max(max(vColor.r, max(vColor.g, vColor.b)), 0.001) * (0.35 + 0.65 * max(vColor.r, max(vColor.g, vColor.b)));
            float sun = max(dot(n, uSun), 0.0) * shadow(vWorld, flatN) * mix(0.10, 1.0, uDay);
            vec3 f0 = mix(vec3(0.04), base, metal), diffuse = base * (1.0 - metal);
            vec3 ambient = mix(vec3(0.30, 0.265, 0.235), vec3(0.62, 0.67, 0.74), n.y * 0.5 + 0.5) * mix(0.10, 0.80, uDay);
            vec3 light = diffuse * (ambient + vec3(2.05, 1.86, 1.58) * sun + lamps(vWorld, n, 0.12));
            float a = rough * rough, a2 = a * a; vec3 h = normalize(view + uSun);
            float nh = max(dot(n, h), 0.0), q = nh * nh * (a2 - 1.0) + 1.0, nv = max(dot(n, view), 0.02);
            float spec = a2 / (3.1416 * q * q) * 0.25 / mix(max(dot(n, uSun), 0.1) * nv + 0.05, 1.0, a);
            vec3 fresnel = f0 + (max(vec3(1.0 - rough), f0) - f0) * pow(1.0 - nv, 5.0);
            light += min(spec, 12.0) * f0 * vec3(2.05, 1.86, 1.58) * sun + sky(reflect(-view, n)) * fresnel * (1.0 - rough * 0.65);
            oColor = vec4(finish(light + glow * glow * 1.9), 1.0);
        }
        """;

    public const string DepthFragment = "in vec2 vUv; uniform sampler2D uColor; void main() { if (texture(uColor, vUv).a < 0.5) discard; }";

    /// <summary>Ground or wall: a soft grey that only shows shadows and light.</summary>
    public const string PlaneFragment = "in vec3 vWorld; in vec3 vNormal; in vec2 vUv; in vec3 vColor;\n" + Common + """

        uniform vec3 uBackground; uniform vec3 uCentre; uniform float uReach;
        out vec4 oColor;
        void main() {
            vec3 n = normalize(vNormal), base = pow(uBackground, vec3(2.2));
            float lit = shadow(vWorld, n), fade = 1.0 - smoothstep(0.4, 1.0, distance(vWorld, uCentre) / uReach);
            vec3 c = base * mix(1.0, mix(0.34, 1.0, lit), fade) * mix(0.20, 1.0, uDay) + base * lamps(vWorld, n, 0.0) * 0.8 * fade;
            oColor = vec4(pow(clamp(c, 0.0, 1.0), vec3(1.0 / 2.2)), 1.0);
        }
        """;
}
