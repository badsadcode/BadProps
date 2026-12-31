extends Node3D
## Puts the pieces from yard/, which examples/modern.ps1 makes, into a yard and takes pictures of it by day, at night, in a power cut, from afar and in pieces:
##   godot --path godot --import   and then   godot --path godot res://yard.tscn

var _sun := DirectionalLight3D.new()
var _world := WorldEnvironment.new()
var _camera := Camera3D.new()
var _lamps: Array[OmniLight3D] = []
var folder := "res://yard"

func _ready() -> void:
	_scenery()
	# A fence that turns a corner, every piece where the one before ends.
	for i in 4: _put(["chain_link_fence", "chain_link_sign", "chain_link_fence", "chain_link_gate"][i], Vector3(-6.5 + i * 3, 0, -6))
	_put("chain_link_corner", Vector3(-9, 0, -6))
	for i in 3: _put(["chain_link_fence", "chain_link_cut", "chain_link_fence"][i], Vector3(-9, 0, -3.5 + i * 3), 90)
	_put("container_20ft", Vector3(-6, 0, -2.0))
	_put("container_40ft", Vector3(-3.2, 0, -0.6 - 1))
	_put("container_20ft_open", Vector3(-6, 2.59, -2.0))
	_put("oil_drum_blue", Vector3(-1.2, 0, 1.4), 15)
	_put("oil_drum_dented", Vector3(-0.6, 0, 0.9), 150)
	_put("oil_drum_open", Vector3(-0.5, 0, 1.75))
	_put("sandbag_corner", Vector3(2, 0, 1), 0)
	_put("sandbag_wall", Vector3(4, 0, 1))
	_put("sandbag_end", Vector3(6, 0, 1))
	_put("sandbag_wall_low", Vector3(2, 0, 3), -90)
	_put("plastic_chair", Vector3(3.3, 0, 2.6), 20)
	_put("plastic_chair", Vector3(4.4, 0, 2.5), -25)
	_put("plastic_chair_stack", Vector3(5.6, 0, 2.2), -10)
	_put("street_lamp_steel", Vector3(0.4, 0, -4.5), -60)
	_put("street_lamp_double", Vector3(7.5, 0, -4), 0)
	_put("street_lamp_old", Vector3(7, 0, 2.6))
	_camera.look_at_from_position(Vector3(5.5, 4.2, 14), Vector3(-0.6, 1.7, 0))
	await _shot("yard_day")
	_sun.light_energy = 0.06
	_world.environment.background_color = Color("0c1220")
	_world.environment.ambient_light_energy = 0.10
	for lamp in _lamps: lamp.visible = true
	await _shot("yard_night")
	# The game hides whatever says that it glows.
	for lamp in _lamps: lamp.visible = false
	for m: MeshInstance3D in find_children("*", "MeshInstance3D", true, false): if m.get_meta("extras", {}).get("glows", false): m.visible = false
	await _shot("yard_power_cut")
	_sun.light_energy = 1.2
	_world.environment.background_color = Color("9fb9cc")
	_world.environment.ambient_light_energy = 0.6
	_camera.look_at_from_position(Vector3(1, 6, 45), Vector3(0, 1.5, 0))
	await _shot("yard_far")
	# Everything that can break lies in pieces, each pushed away from the middle of the prop.
	for model in get_children():
		var file := model.scene_file_path.replace(".glb", "_broken.glb")
		if model.scene_file_path == "" or not ResourceLoader.exists(file): continue
		var broken: Node3D = load(file).instantiate()
		add_child(broken)
		broken.transform = model.transform
		model.free()
		for piece: Node3D in broken.find_children("*", "MeshInstance3D", true, false):
			var out := piece.position * Vector3(0.35, 0, 0.35)
			piece.position += out + Vector3(0, 0.1, 0.25)
			piece.rotate_y(piece.position.x * 0.3)
			piece.rotate_x(0.15)
	_camera.look_at_from_position(Vector3(5.5, 4.2, 14), Vector3(-0.6, 1.7, 0))
	await _shot("yard_broken")
	get_tree().quit()

func _put(piece: String, at: Vector3, turn := 0.0) -> void:
	var model: Node3D = load("%s/%s.glb" % [folder, piece]).instantiate()
	add_child(model)
	model.position = at
	model.rotation_degrees.y = turn
	for root: Node3D in model.find_children("*", "Node3D", true, false) + [model]:
		for use: Dictionary in root.get_meta("extras", {}).get("prop", {}).get("use", []):
			if use.kind != "light" or use.range == 0: continue
			var lamp := OmniLight3D.new()
			lamp.position = Vector3(use.at[0], use.at[1], use.at[2])
			lamp.light_color = Color(use.color[0], use.color[1], use.color[2])
			lamp.omni_range = use.range
			lamp.light_energy = 5
			lamp.visible = false
			root.add_child(lamp)
			_lamps.append(lamp)

func _scenery() -> void:
	DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path("res://shots"))
	_world.environment = Environment.new()
	_world.environment.background_mode = Environment.BG_COLOR
	_world.environment.background_color = Color("9fb9cc")
	_world.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	_world.environment.ambient_light_color = Color("c8d6e8")
	_world.environment.ambient_light_energy = 0.6
	_world.environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	add_child(_world)
	_sun.rotation_degrees = Vector3(-46, 38, 0)
	_sun.light_energy = 1.2
	_sun.light_color = Color("fff0d8")
	_sun.shadow_enabled = true
	add_child(_sun)
	var ground := MeshInstance3D.new()
	ground.mesh = PlaneMesh.new()
	ground.mesh.size = Vector2(600, 600)
	ground.material_override = StandardMaterial3D.new()
	ground.material_override.albedo_color = Color("a89a80")
	add_child(ground)
	_camera.fov = 38
	add_child(_camera)

func _shot(file: String) -> void:
	for i in 6: await RenderingServer.frame_post_draw
	get_viewport().get_texture().get_image().save_png("res://shots/%s.png" % file)
