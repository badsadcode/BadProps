extends "res://yard.gd"
## An outpost from the pieces in outpost/, which examples/scifi.ps1 makes with -Out godot/outpost. Every wall begins where the one before ends.
##   godot --path godot res://outpost.tscn

func _ready() -> void:
	folder = "res://outpost"
	_scenery()
	# The walls: posts of 0.7 m on a grid of 5.6 m.
	for i in 3: _put(["scifi_wall_sign", "scifi_wall_gate", "scifi_wall"][i], Vector3(-5.6 + i * 5.6, 0, 6))
	for i in 2: _put("scifi_wall_between", Vector3(-2.8 + i * 5.6, 0, 6))
	_put("scifi_wall_corner", Vector3(-8.4, 0, 6), 90)
	_put("scifi_wall_end", Vector3(8.4, 0, 6))
	for i in 3: _put(["scifi_wall", "scifi_wall_breach", "scifi_wall"][i], Vector3(-8.4, 0, 3.2 - i * 5.6), 90)
	for i in 2: _put("scifi_wall_between", Vector3(-8.4, 0, 0.4 - i * 5.6), 90)
	# Two habitats in one, and what stands around them.
	_put("habitat_module_right", Vector3(-3.6, 0, -6.5))
	_put("habitat_module_left", Vector3(2.4, 0, -6.5))
	_put("watchtower", Vector3(8.6, 0, -6))
	_put("beacon_mast", Vector3(6.2, 0, -1.6))
	_put("scifi_container", Vector3(9.5, 0, 0.6), 90)
	_put("scifi_container_passage", Vector3(9.5, 2.6, 0.6), 90)
	_put("command_post", Vector3(0, 0, -1.2))
	_put("ammo_station", Vector3(-3.2, 0, -2.4), 15)
	_put("scifi_generator", Vector3(3.2, 0, -2.6), -10)
	_put("fuel_cell_rack", Vector3(5.0, 0, -3.6), -10)
	_put("floodlight", Vector3(-6.4, 0, -2.6), 40)
	_put("turret_base", Vector3(-5.6, 0, 1.6))
	_put("antenna_dish", Vector3(6.4, 0, 2.6), 30)
	_put("sensor_pole", Vector3(3.8, 0, 0.6))
	_put("supply_case", Vector3(-2.0, 0, -2.6), -20)
	for i in 2: _put("scifi_barrier", Vector3(-3.2 + i * 6.2, 0, 2.6), 0)
	_put("scifi_barrier_folding", Vector3(0, 0, 9.4), 8)
	_put("cable_run", Vector3(-2.2, 0, -0.4))
	_put("cable_run_corner", Vector3(-3.5, 0, -0.4))
	for i in 2: _put(["pipe_run", "pipe_run_valve"][i], Vector3(-1.5 + i * 3, 0, -9.4))
	_put("pipe_run_corner", Vector3(-3.5, 0, -9.4))
	for i in 8: _put("boundary_light", Vector3(-7 + i * 2, 0, 11))
	for i in 3: _put("landing_pad_light", Vector3(-9 + i * 9, 0, 13))
	# Supplies, along the front wall and around a pod.
	_put("supply_pod_open", Vector3(-3.6, 0, 12.9))
	_put("supply_pod", Vector3(4.8, 0, 13.4), 20)
	var supplies := ["weapon_crate", "medical_crate", "grenade_crate", "ammo_box", "data_core", "sample_canister", "sample_canister_red", "fuel_cell", "explosive_barrel", "demolition_charge"]
	var along := [-2.6, -1.55, -0.75, -0.1, 0.4, 0.85, 1.2, 1.7, 2.5, 3.2]
	for i in supplies.size(): _put(supplies[i], Vector3(along[i], 0, 15.5 if i % 2 == 0 else 15.8), 12 - i * 3)
	_camera.look_at_from_position(Vector3(11, 9, 23), Vector3(0.5, 1.2, 0))
	await _shot("outpost_day")
	_camera.look_at_from_position(Vector3(0.8, 2.3, 21.4), Vector3(0.5, 1.05, 14.5))
	await _shot("outpost_supplies")
	_camera.look_at_from_position(Vector3(1.6, 1.7, 4.4), Vector3(-1.5, 1.1, -3))
	await _shot("outpost_inside")
	_camera.look_at_from_position(Vector3(-5.6, 1.75, -6.8), Vector3(4, 1.3, -6.3))
	await _shot("outpost_habitat")
	_camera.look_at_from_position(Vector3(-4, 1.7, 1.6), Vector3(-9, 1.0, -3.4))
	await _shot("outpost_breach")
	_sun.light_energy = 0.05
	_world.environment.background_color = Color("0c1220")
	_world.environment.ambient_light_energy = 0.12
	for lamp in _lamps: lamp.visible = true
	_camera.look_at_from_position(Vector3(11, 9, 23), Vector3(0.5, 1.2, 0))
	await _shot("outpost_night")
	get_tree().quit()
