extends "res://yard.gd"
## A camp, a place to drill and a wreck, with the pieces from outpost/, which examples/scifi.ps1 makes with -Out godot/outpost.
##   godot --path godot res://planet.tscn

func _ready() -> void:
	folder = "res://outpost"
	_scenery()
	for ground: MeshInstance3D in find_children("*", "MeshInstance3D", true, false): ground.material_override.albedo_color = Color("8a5f48")
	_world.environment.background_color = Color("c9a184")
	# The camp
	_put("field_tent_scifi_open", Vector3(-5, 0, -1), 20)
	_put("camp_light", Vector3(-2.9, 0, 1.2))
	_put("camp_light_white", Vector3(-6.6, 0, 1.6))
	_put("cargo_sled", Vector3(-1.6, 0, -0.6), 35)
	_put("weather_station", Vector3(-1.6, 0, -4.2), 10)
	# Where they drill
	_put("drill_rig", Vector3(2.4, 0, -3), -15)
	_put("survey_marker", Vector3(0.6, 0, -1.6))
	_put("survey_marker", Vector3(4.6, 0, -1.2), 30)
	_put("probe", Vector3(1.2, 0, 1.2), -20)
	_put("portable_bridge", Vector3(-4.6, 0, 5.4), 8)
	# What came down
	_put("supply_pod_open", Vector3(8.6, 0, -4), 10)
	_put("supply_parachute", Vector3(12, 0, -1.4), 60)
	_put("drop_pod_open", Vector3(5.4, 0, -8), 5)
	_put("supply_pod", Vector3(7, 3, -26))
	_put("supply_parachute_open", Vector3(7, 6, -26))
	_put("crash_debris", Vector3(5.4, 0, 2.6), 25)
	_put("crash_debris_engine", Vector3(8.4, 0, 1.4), -35)
	_put("crash_debris_strut", Vector3(8.2, 0, 4.4), 15)
	_put("dead_trooper_gear", Vector3(3.3, 0, 3.9), -10)
	_put("cargo_sled_empty", Vector3(1.6, 0, 5), -60)
	_camera.look_at_from_position(Vector3(3.2, 4.6, 16.5), Vector3(2.6, 2.6, 0))
	_camera.fov = 46
	await _shot("planet_day")
	_camera.look_at_from_position(Vector3(4.2, 1.7, 8.2), Vector3(5.9, 0.6, 2.4))
	await _shot("planet_wreck")
	_camera.fov = 60
	_camera.look_at_from_position(Vector3(-0.6, 1.7, 3.2), Vector3(2.6, 1.7, -3))
	await _shot("planet_drill")
	_camera.look_at_from_position(Vector3(5.2, 1.9, -2.6), Vector3(5.4, 1.5, -8))
	await _shot("planet_drop_pod")
	_sun.light_energy = 0.12
	_sun.light_color = Color("ff9a70")
	_world.environment.background_color = Color("2a1a22")
	_world.environment.ambient_light_energy = 0.22
	for lamp in _lamps: lamp.visible = true; lamp.light_energy = 2.5
	_camera.look_at_from_position(Vector3(-2.6, 1.7, 5.2), Vector3(-4, 1.0, -1))
	await _shot("planet_camp")
	get_tree().quit()
