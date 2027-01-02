extends Node3D
## Loads every export in props/, compares it with its JSON and takes pictures.
##   godot --path godot --import   and then   godot --path godot
## With a model from BadVillages it takes pictures of its rooms, then fills every place for a prop with 'badprops slot' and takes them again:
##   godot --path godot -- <House_inside.glb> <path of badprops.exe>

var failures := 0
var camera := Camera3D.new()
var sun := DirectionalLight3D.new()
var world := WorldEnvironment.new()
var ground := MeshInstance3D.new()

func _ready() -> void:
	DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path("res://shots"))
	_scenery()
	var args := OS.get_cmdline_user_args()
	if args.size() == 2: await _village(args[0], args[1])
	else:
		var found := 0
		for file in DirAccess.get_files_at("res://props"):
			if file.ends_with(".prop.json"):
				found += 1
				await _check(file)
			elif file.ends_with(".set.json"):
				found += 1
				await _check_set(file)
		_expect(found > 0, "there is nothing in props/")
		print("%d exports" % found)
	print("RESULT %s, %d problems" % ["ok" if failures == 0 else "FAILED", failures])
	get_tree().quit(0 if failures == 0 else 1)

func _expect(ok: bool, text: String) -> void:
	if ok: return
	failures += 1
	print("  PROBLEM ", text)

func _vector(a: Array) -> Vector3: return Vector3(a[0], a[1], a[2])

func _read(path: String) -> Dictionary: return JSON.parse_string(FileAccess.get_file_as_string(path))

func _count(model: Node) -> Dictionary:
	var triangles := 0
	var materials := {}
	var box := AABB()
	var first := true
	for m: MeshInstance3D in model.find_children("*", "MeshInstance3D", true, false):
		triangles += m.mesh.get_faces().size() / 3
		materials[m.mesh.surface_get_material(0)] = true
		# Corner by corner: the box around a turned box would be too large.
		for p in m.mesh.get_faces():
			box = AABB(m.global_transform * p, Vector3.ZERO) if first else box.expand(m.global_transform * p)
			first = false
	return {"triangles": triangles, "materials": materials.keys(), "box": box}

func _check(file: String) -> void:
	var d := _read("res://props/" + file)
	var id := file.trim_suffix(".prop.json")
	for level: int in d.levels.size():
		var told: Dictionary = d.levels[level]
		var model: Node3D = load("res://props/" + told.model).instantiate()
		add_child(model)
		# The bounds are those with everything closed.
		for part: String in d.get("parts", {}):
			var node: Node3D = model.find_child(part, true, false)
			if node and d.parts[part].kind == "turn": node.rotation = Vector3.ZERO
		var real := _count(model)
		_expect(real.triangles == int(told.triangles), "%s: %d triangles, the json says %d" % [told.model, real.triangles, told.triangles])
		_expect(real.materials.size() == 1, "%s has %d materials" % [told.model, real.materials.size()])
		var material: BaseMaterial3D = real.materials[0]
		_expect(material.albedo_texture != null and material.normal_texture != null and material.roughness_texture != null, told.model + " lost a texture")
		_expect(material.texture_repeat, told.model + " does not repeat its texture")
		_expect(material.vertex_color_use_as_albedo, told.model + " lost its vertex colours")
		var root := _prop_nodes(model)
		_expect(root.size() == 1 and root[0].get_meta("extras").prop.type == d.prop.type, told.model + " does not say what it is")
		if level == 0:
			_expect(real.box.position.distance_to(_vector(d.bounds.min)) < 0.01 and real.box.end.distance_to(_vector(d.bounds.max)) < 0.01, "%s has other bounds: %s" % [id, real.box])
			for part: String in d.get("parts", {}): _part(model, id, part, d.parts[part])
			_expect(model.find_children("*", "CollisionShape3D", true, false).size() > 0, id + " has no collision")
			var shown := model.find_children("*", "StaticBody3D", true, false)
			_expect(shown.size() > 0, id + " is no static body")
			ground.visible = d.prop.mount in ["floor", "surface"]
			await _shot_of(real.box, id)
		model.free()
	print("%s: %s" % [id, " / ".join(d.levels.map(func(l: Dictionary) -> String: return str(int(l.triangles))))])

## The hinge has to be in the origin of the node and the part has to stay whole when it moves.
func _part(model: Node3D, id: String, part: String, moves: Dictionary) -> void:
	var node := model.find_child(part, true, false) as Node3D
	if node == null: _expect(false, "%s has no node %s" % [id, part]); return
	_expect(node.get_meta("extras", {}).has("moves"), "%s: %s does not say how it moves" % [id, part])
	var before := _count(node).box as AABB
	if moves.kind == "turn": node.rotate(_vector(moves.axis).normalized(), deg_to_rad(minf(moves.max, 180))) # a wheel that turns all the way would be back where it was
	else: node.position += _vector(moves.axis) * moves.max
	var after := (node.global_transform * (node as MeshInstance3D).get_aabb()) as AABB
	_expect(after.get_center().distance_to(before.get_center()) > 0.02, "%s: %s does not move" % [id, part])

func _check_set(file: String) -> void:
	var d := _read("res://props/" + file)
	var model: Node3D = load("res://props/" + file.replace(".set.json", ".glb")).instantiate()
	add_child(model)
	var real := _count(model)
	var told := 0
	for id: String in d.props: told += int(d.props[id].levels[0].triangles)
	_expect(real.triangles == told, "the set has %d triangles, the json says %d" % [real.triangles, told])
	_expect(real.materials.size() == 1, "the set has %d materials" % real.materials.size())
	_expect(_prop_nodes(model).size() == d.props.size(), "the set does not have all its props")
	print("%s: %d props, %d triangles, %d material" % [file, d.props.size(), told, real.materials.size()])
	model.free()

func _prop_nodes(model: Node) -> Array[Node]:
	return model.find_children("*", "Node3D", true, false).filter(func(n: Node) -> bool: return n.get_meta("extras", {}).has("prop"))

# ---------------------------------------------------------------- a house

func _open(path: String) -> Node3D:
	var document := GLTFDocument.new()
	var state := GLTFState.new()
	if document.append_from_file(path, state) != OK: _expect(false, "cannot open " + path); return Node3D.new()
	var model := document.generate_scene(state)
	# The importer makes smaller versions of the textures, loading at run time does not.
	for m: MeshInstance3D in model.find_children("*", "MeshInstance3D", true, false):
		for i in m.mesh.get_surface_count():
			var material := m.mesh.surface_get_material(i) as BaseMaterial3D
			if material == null: continue
			for kind: String in ["albedo_texture", "normal_texture", "roughness_texture", "metallic_texture", "emission_texture"]:
				var texture := material.get(kind) as Texture2D
				if texture == null or texture.get_image().has_mipmaps(): continue
				var image := texture.get_image()
				image.generate_mipmaps()
				material.set(kind, ImageTexture.create_from_image(image))
			material.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC
	return model

func _village(path: String, badprops: String) -> void:
	ground.visible = false
	# Inside it is lit by a lamp at the camera, the same for both pictures.
	world.environment.ambient_light_energy = 0.55
	var house := _open(path)
	add_child(house)
	var name_ := path.get_file().get_basename()
	var places := _prop_nodes(house)
	var views: Array = []
	for place: Node3D in places:
		var type: String = place.get_meta("extras").prop.type
		if type in ["fireplace", "table_set", "bed", "cupboard", "chest", "shelf", "stove", "barrel", "crate", "forge"] and not views.any(func(v: Array) -> bool: return v[1] == type):
			views.append([place, type])
	for m: MeshInstance3D in house.find_children("*", "MeshInstance3D", true, false): if not m in places or m.get_meta("extras").prop.type in ["fireplace", "stove"]: m.create_trimesh_collision()
	await get_tree().physics_frame
	await get_tree().physics_frame
	for v: Array in views: v.append(_viewpoint(v[0]))
	for v: Array in views: await _room(v, name_ + "_" + v[1] + "_village")
	var out := ProjectSettings.globalize_path("res://shots/filled")
	var before := 0
	var after := 0
	var middle := 0
	for place: Node3D in places:
		var slot: Dictionary = place.get_meta("extras").prop
		var said: Array = []
		var id := str(place.name).to_lower()
		# As a file, because quotes do not survive every way of starting a program.
		var file := FileAccess.open("res://shots/slot.json", FileAccess.WRITE)
		file.store_string(JSON.stringify({"prop": slot}))
		file.close()
		if OS.execute(badprops, ["slot", ProjectSettings.globalize_path("res://shots/slot.json"), "--name", id, "--out", out, "--collision", "no"], said, true) != 0:
			var words := "".join(said).strip_edges()
			_expect(words.begins_with("There is no prop called"), "%s: %s" % [id, words])
			print("  %-16s stays, not made yet" % slot.type)
			continue
		var prop := _open(out + "/" + id + ".glb")
		var old := (place as MeshInstance3D).mesh.get_faces().size() / 3
		(place as MeshInstance3D).mesh = null
		place.add_child(prop)
		var box := place.global_transform.affine_inverse() * (_count(prop).box as AABB)
		var size := _vector(slot.size)
		_expect(box.size.x < size.x + 0.02 and box.size.y < size.y + 0.02 and box.size.z < size.z + 0.02 and box.position.y > -0.02, "%s is larger than its place: %s in %s" % [id, box.size, size])
		var new_: int = _count(prop).triangles
		before += old
		after += new_
		var second := int(_read(out + "/" + id + ".prop.json").levels[1].triangles)
		middle += second
		print("  %-16s %4d -> %4d triangles, %4d in the middle distance" % [slot.type, old, new_, second])
	print("%s: %d places, %d -> %d triangles, %d in the middle distance" % [name_, places.size(), before, after, middle])
	for v: Array in views: await _room(v, name_ + "_" + v[1] + "_badprops")

## In front of the prop if there is room, otherwise beside it, and never behind a wall.
func _viewpoint(place: Node3D) -> Vector3:
	var size := _vector(place.get_meta("extras").prop.size)
	var far := size.z / 2 + maxf(size.x, size.y) * 0.75 + 0.55
	var from := place.global_position + Vector3(0, size.y + 0.1 if size.y < 1.5 else 1.5, 0) + place.global_basis * Vector3(0, 0, size.z / 2 + 0.05)
	var best := Vector3.ZERO
	var most := 0.0
	for way: Vector3 in [Vector3(size.x * 0.55 + 0.25, 0, far), Vector3(-size.x * 0.55 - 0.25, 0, far), Vector3(size.x / 2 + 1.3, 0, 0.6), Vector3(-size.x / 2 - 1.3, 0, 0.6)]:
		var at := place.global_position + place.global_basis * way + Vector3(0, minf(1.75, size.y * 0.5 + 0.95), 0)
		var hit := get_world_3d().direct_space_state.intersect_ray(PhysicsRayQueryParameters3D.create(from, at))
		var free := 1.0 if hit.is_empty() else from.distance_to(hit.position) / from.distance_to(at) - 0.12
		if free > most + 0.15:
			most = free
			best = from.lerp(at, free)
	return best

func _room(v: Array, name_: String) -> void:
	var place: Node3D = v[0]
	var size := _vector(place.get_meta("extras").prop.size)
	await _shot(v[2], place.global_position + Vector3(0, minf(size.y * 0.42, 0.95), 0), name_, 60)

# ---------------------------------------------------------------- pictures

func _shot_of(box: AABB, name_: String) -> void:
	var way := Vector3(0.55, 0.4, 0.85).normalized()
	await _shot(box.get_center() + way * box.size.length() * 1.55, box.get_center(), name_, 40)

func _shot(eye: Vector3, target: Vector3, name_: String, angle: float) -> void:
	camera.fov = angle
	camera.look_at_from_position(eye, target)
	for i in 4: await get_tree().process_frame
	await RenderingServer.frame_post_draw
	get_viewport().get_texture().get_image().save_png("res://shots/%s.png" % name_)

func _scenery() -> void:
	var plane := PlaneMesh.new()
	plane.size = Vector2(40, 40)
	ground.mesh = plane
	var floor_ := StandardMaterial3D.new()
	floor_.albedo_color = Color(0.42, 0.44, 0.46)
	ground.material_override = floor_
	ground.position.y = -0.002
	add_child(ground)
	sun.rotation_degrees = Vector3(-48, 34, 0)
	sun.shadow_enabled = true
	sun.directional_shadow_max_distance = 12
	add_child(sun)
	world.environment = Environment.new()
	world.environment.background_mode = Environment.BG_COLOR
	world.environment.background_color = Color(0.45, 0.48, 0.52)
	world.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	world.environment.ambient_light_color = Color(0.85, 0.9, 1)
	world.environment.ambient_light_energy = 0.5
	world.environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	add_child(world)
	add_child(camera)
	camera.near = 0.03
	var lamp := OmniLight3D.new()
	lamp.position = Vector3(-0.6, 0.5, 0.2)
	lamp.omni_range = 9
	lamp.light_energy = 0.75
	lamp.light_color = Color(1, 0.93, 0.82)
	lamp.shadow_enabled = true
	camera.add_child(lamp)
