extends Node3D
## Shows the pieces in woods/, with '-- rustic' those in woods_rustic/ or with '-- stylized' those in woods_stylized/, in every kind of wood, coloured by raw_wood.gdshader, and takes a picture of each kind and one of all planks:
##   godot --path godot --import   and then   godot --path godot res://woods.tscn

const KINDS := {
	"oak": ["b58a55", "7e5730"], "birch": ["e6d3ac", "c3a57a"], "pine": ["ddb376", "b06f36"], "spruce": ["e3c795", "be9560"], "beech": ["cd9c70", "a97048"],
	"maple": ["dcb98c", "b98f62"], "linden": ["e2cda4", "c9ae80"], "fruitwood": ["b5714b", "7f4429"], "redwood": ["a85c3c", "74341f"], "acacia": ["8e5c35", "55331c"],
}
## Name of the piece and where it stands.
const PLACES := {
	"cupboard": Vector3(-2.3, 0, -1.0), "shelf": Vector3(-1.1, 0, -1.0), "bed": Vector3(0.5, 0, -0.9), "workbench": Vector3(2.3, 0, -1.0),
	"table": Vector3(-1.5, 0, 0.7), "bench": Vector3(-1.5, 0, 1.5), "stool": Vector3(-0.2, 0, 1.2), "chest": Vector3(0.9, 0, 1.2), "plank": Vector3(2.4, 0.0175, 0.5),
}

## Empty for the neat ones.
var _look := "".join(OS.get_cmdline_user_args())

func _ready() -> void:
	var world := WorldEnvironment.new()
	world.environment = Environment.new()
	world.environment.background_mode = Environment.BG_COLOR
	world.environment.background_color = Color("50555c")
	world.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	world.environment.ambient_light_color = Color("c8d2e0")
	world.environment.ambient_light_energy = 0.55
	world.environment.tonemap_mode = Environment.TONE_MAPPER_LINEAR
	add_child(world)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, 32, 0)
	sun.shadow_enabled = true
	add_child(sun)
	var ground := MeshInstance3D.new()
	ground.mesh = PlaneMesh.new()
	ground.mesh.size = Vector2(40, 40)
	ground.material_override = StandardMaterial3D.new()
	ground.material_override.albedo_color = Color("5d6156")
	add_child(ground)
	var camera := Camera3D.new()
	camera.fov = 32
	add_child(camera)

	camera.look_at_from_position(Vector3(0.6, 2.9, 6.6), Vector3(0.1, 0.55, 0))
	for kind: String in KINDS:
		var room := Node3D.new()
		add_child(room)
		for piece: String in PLACES: _put(room, piece, kind, PLACES[piece])
		await _shot("wood_" + kind)
		room.free()
	camera.look_at_from_position(Vector3(0, 4.2, 2.4), Vector3(0, 0, 0.1))
	var i := 0
	for kind: String in KINDS:
		_put(self, "plank", kind, Vector3(0, 0.0175, (i - 4.5) * 0.24))
		i += 1
	await _shot("wood_planks")
	get_tree().quit()

func _put(parent: Node, piece: String, kind: String, at: Vector3) -> void:
	var model: Node3D = load("res://%s/%s.glb" % ["woods" if _look == "" else "woods_" + _look, piece]).instantiate()
	parent.add_child(model)
	model.position = at
	for m: MeshInstance3D in model.find_children("*", "MeshInstance3D", true, false):
		var old: BaseMaterial3D = m.mesh.surface_get_material(0)
		var wood := ShaderMaterial.new()
		wood.shader = preload("res://raw_wood.gdshader")
		wood.set_shader_parameter("colour_map", old.albedo_texture)
		wood.set_shader_parameter("normal_map", old.normal_texture)
		wood.set_shader_parameter("surface_map", old.roughness_texture)
		wood.set_shader_parameter("board", Color(KINDS[kind][0]))
		wood.set_shader_parameter("grain", Color(KINDS[kind][1]))
		m.material_override = wood

func _shot(file: String) -> void:
	for i in 4: await RenderingServer.frame_post_draw
	get_viewport().get_texture().get_image().save_png("res://shots/%s%s.png" % ["" if _look == "" else _look + "_", file])
