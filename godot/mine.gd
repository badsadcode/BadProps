extends "res://yard.gd"
## A gallery that opens into a hall, held up and lit with the pieces from outpost/, which examples/scifi.ps1 makes with -Out godot/outpost.
##   godot --path godot res://mine.tscn

var _noise := FastNoiseLite.new()
var _rocks := MeshInstance3D.new()

func _ready() -> void:
	folder = "res://outpost"
	_scenery()
	_sun.visible = false
	_world.environment.background_color = Color.BLACK
	_world.environment.ambient_light_energy = 0.10
	_noise.frequency = 0.35
	_rock()
	for z: float in [9.0, 6.0, 3.0]: _put("scifi_mine_support", Vector3(0, 0, z))
	_put("scifi_mine_support_bent", Vector3(0, 0, 0))
	_put("scifi_mine_support_broken", Vector3(0, 0, -3))
	_put("scifi_mine_support", Vector3(0, 0, -6))
	_put("scifi_mine_support_wide", Vector3(0, 0, -10))
	for z: float in [-14.0, -18.0, -22.0]: _put("scifi_mine_arch_wide", Vector3(0, 0, z))
	# Lamps
	_put("cage_lamp_amber", Vector3(0, 2.78, 7.5))
	_put("cage_lamp", Vector3(0, 2.78, 1.5))
	_put("wall_lamp_red", Vector3(-1.42, 1.9, -4.6), 90)
	_put("wall_lamp", Vector3(2.84, 2, -16), -90)
	_put("work_light", Vector3(-1.5, 0, -11.5), 160)
	# What they left
	_put("cable_run", Vector3(-1, 0, 4.6), 90)
	_put("cable_run", Vector3(-1, 0, 6.6), 90)
	_put("explosive_barrel", Vector3(-1, 0, 2.6), 20)
	_put("tool_cart", Vector3(1, 0, 1.3), -80)
	_put("scifi_generator", Vector3(2, 0, -14.6), -90)
	_put("weapon_crate", Vector3(-2, 0, -16), 80)
	_put("drill_rig", Vector3(0.6, -1, -21), 15)
	# Track along the right side, and a cart that did not make it
	for z: float in [9.6, 7.2]: _put("scifi_mine_rails", Vector3(0.35, 0, z))
	_put("scifi_mine_cart_crystal", Vector3(0.35, 0.12, 5))
	_put("scifi_mine_rails", Vector3(0.35, 0, 4.8))
	_put("scifi_mine_rails_end", Vector3(0.35, 0, 3.0))
	_put("scifi_mine_cart_tipped", Vector3(1.5, 0, -10.4), 25)
	for z: float in [-11.0, -13.4]: _put("scifi_mine_rails", Vector3(0, 0, z))
	_put("scifi_mine_rails_switch", Vector3(0.6, 0, -15.8))
	_put("scifi_mine_cart", Vector3(0, 0.12, -12.6))
	for lamp in _lamps: lamp.visible = true; lamp.light_energy = 1.6; lamp.shadow_enabled = true
	# A lamp on a helmet
	var head := SpotLight3D.new()
	head.light_energy = 3
	head.spot_range = 16
	head.spot_angle = 30
	head.position = Vector3(0.1, 0.12, 0)
	_camera.add_child(head)
	_camera.fov = 65
	_camera.look_at_from_position(Vector3(0.3, 1.7, 10.6), Vector3(0, 1.4, 0))
	await _shot("mine_gallery")
	_camera.look_at_from_position(Vector3(0.9, 1.7, 2.6), Vector3(-0.2, 1.2, -3))
	await _shot("mine_broken")
	_camera.look_at_from_position(Vector3(-0.6, 1.8, -7.4), Vector3(0.2, 1.6, -16))
	await _shot("mine_hall")
	# The same supports as arches, and a junction, with more light to see them by.
	_world.environment.ambient_light_energy = 0.5
	_world.environment.background_color = Color("39414a")
	_sun.visible = true
	_rocks.visible = false
	_put("scifi_mine_arch", Vector3(20, 0, 0))
	_put("scifi_mine_arch_bent", Vector3(20, 0, -3))
	_put("scifi_mine_arch_broken", Vector3(20, 0, -6))
	_put("scifi_mine_junction", Vector3(24.5, 0, -3))
	_camera.look_at_from_position(Vector3(21.2, 2, 4.4), Vector3(22.2, 1.3, -3))
	await _shot("mine_shapes")
	# A yard of track: two curves, a switch, straight pieces and an end stop that all have to meet.
	_put("scifi_mine_rails_end", Vector3(40, 0, -6.6))
	_put("scifi_mine_rails", Vector3(40, 0, -4.8))
	_put("scifi_mine_rails_switch", Vector3(40.6, 0, -2.4))
	_put("scifi_mine_rails_curve", Vector3(39.5, 0, -0.2), 180)
	_put("scifi_mine_rails_short", Vector3(42.1, 0, -0.7), 90)
	_put("scifi_mine_rails", Vector3(42.9, 0, -3.1), 90)
	_put("scifi_mine_cart", Vector3(42.9, 0.12, -3.1), 90)
	_put("scifi_mine_cart_iron", Vector3(40, 0.12, -4.9))
	_put("scifi_mine_cart_tipped_empty", Vector3(38, 0, -2), 30)
	_camera.look_at_from_position(Vector3(42.2, 3, 2.2), Vector3(40.3, 0.2, -2.4))
	await _shot("mine_rails")
	await _shaft(Vector3(80, 0, 0))
	await _portal(Vector3(120, 0, 0))
	await _machines(Vector3(160, 0, 0))
	get_tree().quit()

## A shaft of 4 x 4 m, 9 m deep, with a ladder and a lift that hangs halfway.
func _shaft(at: Vector3) -> void:
	for side: Array in [[Vector3(-5, 4.5, 0), Vector3(6, 9, 16)], [Vector3(5, 4.5, 0), Vector3(6, 9, 16)], [Vector3(0, 4.5, -5), Vector3(4, 9, 6)]]: _block(at + side[0], side[1])
	var top := at + Vector3(0, 9, 0)
	for y: float in [0.0, 3.0, 6.0]: _put("scifi_ladder", at + Vector3(-1.88, y, 0), 90)
	_put("scifi_ladder_head", top + Vector3(-2.11, 0, 0), 90)
	_put("mine_headframe", top)
	_put("mine_lift_open", at + Vector3(0.45, 4.6, 0))
	_put("scifi_railing", top + Vector3(2.1, 0, -1), 90)
	_put("scifi_railing", top + Vector3(2.1, 0, 1), 90)
	_put("scifi_railing", top + Vector3(-1, 0, -2.1))
	_put("scifi_railing", top + Vector3(1, 0, -2.1))
	_put("scifi_railing_short", top + Vector3(-2.1, 0, 1.3), 90)
	_put("scifi_railing_short", top + Vector3(-2.1, 0, -1.3), 90)
	_camera.look_at_from_position(at + Vector3(1.6, 11.5, 13), at + Vector3(0, 8, 0))
	await _shot("mine_shaft")
	_camera.look_at_from_position(top + Vector3(-1.1, 1.75, 3.6), top + Vector3(-1.4, -0.6, -0.6))
	await _shot("mine_shaft_edge")
	_camera.look_at_from_position(at + Vector3(0.1, 6.35, -0.7), at + Vector3(0.9, 5.7, 1.2))
	await _shot("mine_lift")

func _portal(at: Vector3) -> void:
	_block(at + Vector3(-7.5, 4, -3.4), Vector3(10, 8, 6))
	_block(at + Vector3(7.5, 4, -3.4), Vector3(10, 8, 6))
	_block(at + Vector3(0, 6.4, -3.4), Vector3(5, 4.4, 6))
	_put("mine_portal_sign", at)
	for z: float in [3.6, 1.2, -1.2, -3.6]: _put("scifi_mine_rails", at + Vector3(0, 0, z))
	_put("scifi_mine_cart_iron", at + Vector3(0, 0.12, 1.6))
	_put("floodlight", at + Vector3(4, 0, 2.5), 200)
	_camera.look_at_from_position(at + Vector3(4.6, 1.9, 9), at + Vector3(0, 2.3, 0))
	await _shot("mine_portal")

## Ore comes out of a heap, goes up into the crusher and away on a belt. Next to it a fan with its duct, a pump and a drill.
func _machines(at: Vector3) -> void:
	_put("ore_conveyor_ramp_iron", at + Vector3(0, 0, -3.2))
	_put("ore_crusher_iron", at + Vector3(-0.32, 0, 0))
	_put("ore_conveyor_iron", at + Vector3(0, 0, 1.9))
	_put("ore_conveyor_iron", at + Vector3(0, 0, 3.9))
	_put("ore_conveyor_end", at + Vector3(0, 0, 5.9))
	_put("scifi_pump", at + Vector3(3.2, 0, 1.2), -20)
	_put("cable_drum", at + Vector3(2.9, 0, 3.6), 30)
	_put("cable_drum_lying", at + Vector3(4.6, 0, 3.0))
	_put("mine_drill", at + Vector3(-4.2, 0, 1.5), 25)
	_put("mine_fan", at + Vector3(4.4, 0, -1.6))
	# The ducts hang 3 m up in the mine; here they go on behind the fan at its height.
	_put("mine_duct", at + Vector3(4.4, 1.49, -3.8))
	_put("mine_duct_bend", at + Vector3(4.58, 1.49, -5.9), -90)
	for n: Array in [["machines", Vector3(5.4, 3.2, 7.4), Vector3(0.1, 0.9, 0.4)], ["machines_crusher", Vector3(-2.2, 4.2, 3.2), Vector3(0.1, 1.5, 0)], ["machines_drill", Vector3(-6.4, 1.9, 4.0), Vector3(-3.9, 0.95, 1.7)], ["machines_fan", Vector3(7.6, 2.2, -1.2), Vector3(4.3, 1.0, -3.0)]]:
		_camera.look_at_from_position(at + n[1], at + n[2])
		await _shot("mine_" + n[0])

func _block(at: Vector3, size: Vector3) -> void:
	var block := MeshInstance3D.new()
	block.mesh = BoxMesh.new()
	block.mesh.size = size
	block.position = at
	block.material_override = StandardMaterial3D.new()
	block.material_override.albedo_color = Color("7a6555")
	add_child(block)

## Rough rock around the way: 3 m wide, and 6 m from z = -8 on.
func _rock() -> void:
	var tool := SurfaceTool.new()
	tool.begin(Mesh.PRIMITIVE_TRIANGLES)
	tool.set_smooth_group(-1)
	for i in 72:
		for k in 16:
			var a := _wall(i, k); var b := _wall(i, k + 1); var c := _wall(i + 1, k + 1); var d := _wall(i + 1, k)
			for p: Vector3 in [a, b, c, a, c, d]: tool.add_vertex(p)
	tool.generate_normals()
	_rocks.mesh = tool.commit()
	_rocks.material_override = StandardMaterial3D.new()
	_rocks.material_override.albedo_color = Color("7a6555")
	_rocks.material_override.cull_mode = BaseMaterial3D.CULL_DISABLED
	add_child(_rocks)

func _wall(ring: int, k: int) -> Vector3:
	var z := 12 - ring * 0.5
	var wide := lerpf(1.5, 3.0, smoothstep(-7.0, -9.0, z))
	var high := lerpf(2.8, 4.0, smoothstep(-7.0, -9.0, z))
	var turn := PI * k / 16
	# Between a circle and a box.
	var out := 1 / maxf(absf(cos(turn)), sin(turn))
	var p := Vector3(cos(turn) * out * wide, sin(turn) * out * high, z)
	var away := Vector3(p.x, p.y * 0.6, 0).normalized()
	return p + away * (0.12 + 0.35 * absf(_noise.get_noise_3dv(p * 2)))
