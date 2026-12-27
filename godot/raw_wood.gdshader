shader_type spatial;
// Gives a piece that was exported with '--wood raw --shared' the colour of a real wood. One material for each kind of wood, any number of pieces.
// Bare wood is the upper quarter of the shared texture (docs/prop-types.md, "Woods"). Iron, cloth and dishes keep their colours.
// Works for '--look rustic' too, whose surface texture says in red where the wood has gone grey. There it is white in the neat textures, so those stay as they were.

uniform sampler2D colour_map : source_color, filter_linear_mipmap_anisotropic;
uniform sampler2D normal_map : hint_normal, filter_linear_mipmap_anisotropic;
uniform sampler2D surface_map : filter_linear_mipmap_anisotropic;
uniform vec3 board : source_color;
uniform vec3 grain : source_color;

void fragment() {
	vec3 colour = texture(colour_map, UV).rgb;
	vec3 surface = texture(surface_map, UV).rgb;
	if (UV.y < 0.25) {
		// How light the painted wood is here: 0 in the grain, 1 between it. What is darker still is a gap, a crack or a knot.
		float light = pow(colour.g, 1.0 / 2.2);
		colour = mix(grain, board, smoothstep(0.38, 0.60, light)) * min(1.0, pow(light / 0.42, 2.2));
		// Weathered wood turns silver whatever it was: darker on birch, lighter on oak.
		float silver = mix(0.30, dot(board, vec3(0.2126, 0.7152, 0.0722)), 0.35) * min(1.3, pow(light / 0.58, 2.2));
		colour = mix(colour, silver * vec3(1.06, 1.0, 0.90), (1.0 - surface.r) * 0.65);
	}
	ALBEDO = colour * COLOR.rgb;
	ROUGHNESS = surface.g;
	METALLIC = surface.b;
	NORMAL_MAP = texture(normal_map, UV).rgb;
}
