extends "res://yard.gd"
## Three rooms of a ship with the pieces from outpost/, which examples/scifi.ps1 makes with -Out godot/outpost.
##   godot --path godot res://ship.tscn

func _ready() -> void:
	folder = "res://outpost"
	_scenery()
	for ground: Node3D in find_children("*", "MeshInstance3D", true, false): ground.position.y -= 0.06
	_world.environment.background_color = Color("10141a")
	for i in 4: _wall(Vector3(-6 + i * 4 if i < 3 else 6, 1.35, 0), Vector3(0.1, 2.7, 4))
	_wall(Vector3(0, 1.35, -2.05), Vector3(12.1, 2.7, 0.1))
	for x in 10: for z in 4: _put("floor_grate", Vector3(-5.4 + x * 1.2, -0.05, -1.4 + z * 1.2))
	for i in 3: _put("ceiling_light" if i != 2 else "ceiling_light_red", Vector3(-4 + i * 4, 2.7, 0))
	# Quarters
	_put("bunk", Vector3(-4.85, 0, -1.5))
	_put("trooper_locker_double", Vector3(-3.1, 0, -1.75))
	_put("trooper_locker", Vector3(-2.3, 0, -1.7), 0)
	_put("mess_table", Vector3(-4.2, 0, 0.7))
	_put("vending_machine", Vector3(-2.45, 0, 0.2), -90)
	# Sick bay
	_put("medical_bed", Vector3(-1.2, 0, -0.95))
	_put("clone_tank", Vector3(0.25, 0, -1.35))
	_put("clone_tank_empty", Vector3(1.4, 0, -1.35))
	_put("tool_cart", Vector3(-1.65, 0, 0.8), 90)
	_put("fire_extinguisher", Vector3(1.94, 1.1, 0.6), -90)
	# Briefing room
	_put("scifi_weapon_rack", Vector3(2.95, 0, -1.8))
	_put("wall_console", Vector3(4.7, 0, -1.67))
	_put("chair_swivel", Vector3(4.7, 0, -0.85), 160)
	_put("briefing_table", Vector3(4, 0, 0.75))
	for i in 2: _put("crash_seat", Vector3(5.6, 0, 0.1 + i * 0.9), -90)
	_put("wall_pipes", Vector3(4, 2.25, -2))
	_put("cargo_net", Vector3(8.5, 0, 0))
	_sun.light_energy = 0.25
	_world.environment.ambient_light_energy = 0.35
	for lamp in _lamps: lamp.visible = true; lamp.light_energy = 1.2
	_camera.fov = 50
	_camera.look_at_from_position(Vector3(0, 4.6, 9.6), Vector3(0, 0.8, 0))
	await _shot("ship_rooms")
	for i in 3:
		_camera.fov = 70
		_camera.look_at_from_position(Vector3(-4 + i * 4, 1.7, 2.9), Vector3(-4 + i * 4, 1.0, -1))
		await _shot("ship_" + ["quarters", "sick_bay", "briefing"][i])
	get_tree().quit()

func _wall(at: Vector3, size: Vector3) -> void:
	var wall := MeshInstance3D.new()
	wall.mesh = BoxMesh.new()
	wall.mesh.size = size
	wall.mesh.material = StandardMaterial3D.new()
	wall.mesh.material.albedo_color = Color("6b7178")
	add_child(wall)
	wall.position = at
