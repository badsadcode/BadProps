extends "res://yard.gd"
## Three corners of an island, from the pieces in yard/: a village, a harbour, and an airfield with a checkpoint.
##   godot --path godot res://island.tscn

func _ready() -> void:
	_scenery()
	# name, x, z, turn, y
	_place(0, [
		["utility_pole", -9, -5], ["transformer_can", -8.65, -5, 90, 4.2], ["utility_pole_concrete", 9, -5], ["bus_stop", 5.4, -4.4], ["phone_booth", 2.9, -4.6], ["mailbox", 1.7, -4], ["billboard", -3, -9], ["road_sign_triangle", 8, -2.2], ["park_bench", 0.2, -4.4],
		["modern_market_stall", -5.6, -2.6, 12], ["food_cart", -1.9, -1.4, -15], ["plastic_table", 1.4, 0.4], ["plastic_chair", 0.4, 0.6, 80], ["plastic_chair", 2.4, 0.2, -100], ["drinks_cooler", -3.6, -3.6], ["bicycle", 3.9, -2.2, 70], ["fire_hydrant", 6.9, 0.2],
		["rubbish_bin", 6.6, -1.6, 10], ["rubbish_heap", 8.4, 1.4], ["fridge_dumped", 7.9, 3.0, 30], ["washing_machine_junk", 6.5, 2.4, -20], ["sofa", 4.4, 3.2, -160], ["barbecue", 2.6, 3.4, 20], ["gas_bottle", 1.7, 3.6], ["tyre_pot", -0.4, 3.4],
		["clothes_line", -6.4, 2.4, 25], ["hammock", -3.2, 3.8, 10], ["water_tank_blue", -8.4, 0.2], ["modern_bucket", -5.0, 3.9], ["fan", 5.7, 3.9, 160], ["roadside_shrine", -9.2, 3.2, 40], ["traffic_cone", 5.2, 0.8], ["modern_awning", 11.5, 0.5]])
	_place(100, [
		["quay_crane", -5, -3], ["boat_cradle", 0.5, -4.5, 90], ["container_20ft", 6.5, -5, 90], ["container_40ft", 6, -8, 90], ["fuel_pump_marine", -8, -2], ["life_ring_post", -1.7, 1.0], ["bollard", -6, 3.4], ["bollard", 0, 3.4], ["bollard", 6, 3.4], ["dock_cleat", 3, 3.6],
		["cargo_pallet", 2.6, -1.4, 10], ["cargo_pallet_film", 4.4, -1.8, -5], ["pallet_stack", 6.2, -1.2, 8], ["shipping_crate_low", -2.8, -1.0, 15], ["shipping_crate", -0.6, -1.4, -5], ["drum_pallet", 8.2, -1.6], ["ibc_tank", 9.8, -1.4, 5], ["tarp_pile", 8.6, 1.2],
		["modern_lobster_pot", -4.4, 1.6, 20], ["modern_lobster_pot", -4.3, 1.5, 5, 0.36], ["modern_net_pile", -2.9, 2.2], ["modern_rope_coil", 1.2, 2.6], ["ice_box", 2.4, 1.6, -15], ["plastic_crate_fruit", 3.4, 1.8, 10], ["outboard_motor", 5.0, 1.6, 20], ["modern_anchor", 7.0, 2.6, 60],
		["buoy", -9.2, 0.4], ["buoy_net", -6.9, 1.4], ["channel_marker", -10.5, -3], ["jerry_can", -7.2, -1.2], ["plastic_drum", 9.8, 0.8]])
	_place(200, [
		["windsock", -10, -7], ["radar_dish", 9, -9], ["boarding_stairs", -5, -4, 20], ["fuel_tank", 0, -7.5, 90], ["ground_power_unit", -2.4, -2.6, -20], ["baggage_cart", -7.6, -0.6, 70], ["engine_stand", 0.4, -2.6, 25], ["tool_trolley", 1.8, -2.4, -10], ["wheel_chocks", -3.6, -0.8],
		["guard_booth", 5.2, -1.6], ["barrier_gate", 7.6, 0.4], ["gabion_barrier", 11, -2.5], ["concrete_barrier", 3.4, 0.8], ["concrete_barrier_striped", 1.4, 0.8], ["razor_wire", -1.2, 1.2], ["tank_trap", 0.6, 3.0, 30], ["tank_trap", 2.4, 3.2, -10],
		["military_tent", 5.5, -7], ["satellite_dish", 1.8, -5.4, -20], ["searchlight", 3.6, -2.6], ["ammo_crate", -3.2, 2.6, 15], ["ammo_crate_steel", -4.2, 2.2, -5], ["field_radio", -3.2, 2.6, 15, 0.42], ["runway_light", -8, 3.2], ["runway_light", -5.5, 3.6], ["siren", 7.4, -4.4], ["generator", 9.6, -4.6, -30]])
	# Two sections of the mast on top of each other.
	_put("radio_mast_section", Vector3(192, 0, -12))
	_put("radio_mast_top", Vector3(192, _top("radio_mast_section"), -12))
	for shot in [["island_village", 0, 6, 16], ["island_harbour", 100, 5.5, 16], ["island_airfield", 200, 5.5, 17]]:
		_camera.look_at_from_position(Vector3(shot[1] + 4, shot[2], shot[3]), Vector3(shot[1] + 0.5, 1.7, -1.5))
		await _shot(shot[0])
	_sun.light_energy = 0.06
	_world.environment.background_color = Color("0c1220")
	_world.environment.ambient_light_energy = 0.12
	for lamp in _lamps: lamp.visible = true
	_camera.look_at_from_position(Vector3(4, 6, 16), Vector3(0.5, 1.7, -1.5))
	await _shot("island_night")
	get_tree().quit()

func _place(x: float, pieces: Array) -> void:
	for p in pieces: _put(p[0], Vector3(x + p[1], p[4] if p.size() > 4 else 0.0, p[2]), p[3] if p.size() > 3 else 0.0)

func _top(piece: String) -> float:
	return JSON.parse_string(FileAccess.get_file_as_string("res://yard/%s.prop.json" % piece)).bounds.max[1]
