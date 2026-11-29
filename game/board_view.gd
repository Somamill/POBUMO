extends Node3D

const Model = preload("res://game/board_model.gd")
const PALETTE := [
	Color("#ff65a7"), Color("#ffc65a"), Color("#49efe0"),
	Color("#a691ff"), Color("#a9ef66"), Color("#ff796a"),
]
const MAX_MOVES := 24
const GOAL := 2100
const CHARGE_GOAL := 18
const TOP := 0.15

var model := Model.new()
var pieces := {}
var meshes: Array[Mesh] = []
var materials: Array[StandardMaterial3D] = []
var camera: Camera3D
var board_root := Node3D.new()
var selection := MeshInstance3D.new()
var selected := Model.INVALID
var pressed := Model.INVALID
var finger := -1
var press_position := Vector2.ZERO
var busy := false
var armed := false
var score := 0
var moves := MAX_MOVES
var charge := 0
var score_label: Label
var status_label: Label
var burst_button: Button
var replay_button: Button


func _ready() -> void:
	_build_world()
	_build_hud()
	_reset()


func _reset() -> void:
	busy = false
	armed = false
	score = 0
	moves = MAX_MOVES
	charge = 0
	_select(Model.INVALID)
	model.start(int(Time.get_ticks_usec()))
	_rebuild_pieces()
	_update_hud("Swipe a candy to match three.")


func _unhandled_input(event: InputEvent) -> void:
	if busy or moves == 0 or score >= GOAL:
		return
	if event is InputEventScreenTouch:
		if event.pressed and finger == -1:
			finger = event.index
			_pointer_down(event.position)
		elif event.index == finger and not event.pressed:
			finger = -1
			if event.canceled:
				pressed = Model.INVALID
			else:
				_pointer_up(event.position)
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		if event.pressed:
			_pointer_down(event.position)
		else:
			_pointer_up(event.position)


func _pointer_down(position_on_screen: Vector2) -> void:
	pressed = _cell_at(position_on_screen)
	press_position = position_on_screen


func _pointer_up(position_on_screen: Vector2) -> void:
	var first := pressed
	pressed = Model.INVALID
	if first == Model.INVALID:
		return
	if armed:
		armed = false
		charge = 0
		_select(Model.INVALID)
		_resolve(model.burst(first), true)
		return
	var delta := position_on_screen - press_position
	if delta.length() >= 20.0:
		var direction := Vector2i(int(signf(delta.x)), 0)
		if absf(delta.y) > absf(delta.x):
			direction = Vector2i(0, int(signf(delta.y)))
		_attempt_swap(first, first + direction)
	elif selected != Model.INVALID and selected.distance_squared_to(first) == 1:
		_attempt_swap(selected, first)
	else:
		_select(Model.INVALID if selected == first else first)


func _attempt_swap(first: Vector2i, second: Vector2i) -> void:
	if not model.in_bounds(second):
		return
	busy = true
	_select(Model.INVALID)
	model.swap(first, second)
	var cleared := model.matches()
	await _animate_swap(first, second)
	if cleared.is_empty():
		model.swap(first, second)
		await _animate_swap(first, second)
		busy = false
		_update_hud("Match three candies of the same shape.")
		return
	moves -= 1
	await _resolve(cleared)


func _animate_swap(first: Vector2i, second: Vector2i) -> void:
	var tween := create_tween().set_parallel().set_trans(Tween.TRANS_SINE)
	var first_piece: MeshInstance3D = pieces[first]
	var second_piece: MeshInstance3D = pieces[second]
	pieces[first] = second_piece
	pieces[second] = first_piece
	tween.tween_property(first_piece, "position", _world(second), 0.15)
	tween.tween_property(second_piece, "position", _world(first), 0.15)
	await tween.finished


func _resolve(cleared: Array[Vector2i], boom := false) -> void:
	busy = true
	var wave := 0
	while not cleared.is_empty():
		wave += 1
		score += cleared.size() * 20 * wave
		if not boom or wave > 1:
			charge = mini(CHARGE_GOAL, charge + cleared.size())
		var status := "BOOM!" if boom and wave == 1 else "POP!"
		if wave > 1:
			status = "%d× CHAIN" % wave
		_update_hud(status)
		var pop := create_tween().set_parallel().set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_IN)
		for cell in cleared:
			pop.tween_property(pieces[cell], "scale", Vector3.ZERO, 0.18)
		await pop.finished
		for cell in cleared:
			pieces[cell].queue_free()
			pieces.erase(cell)
		model.remove(cleared)
		var fall := create_tween().set_parallel().set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
		for motion in model.refill():
			var from: Vector2i = motion.from
			var destination: Vector2i = motion.to
			var piece: MeshInstance3D
			if model.in_bounds(from):
				piece = pieces[from]
				pieces.erase(from)
			else:
				piece = _make_piece(from, motion.value)
			pieces[destination] = piece
			fall.tween_property(piece, "position", _world(destination), 0.24)
		await fall.finished
		cleared = model.matches()
	busy = false
	if score >= GOAL:
		_update_hud("Goal reached!")
	elif moves == 0:
		_update_hud("Out of moves. Try a new board.")
	elif not model.has_move():
		model.reshuffle()
		_rebuild_pieces()
		_update_hud("Fresh board. Same score.")
	else:
		var hint := "BOOM ready! Clear a 3 × 3 area." if charge >= CHARGE_GOAL else "Build chains to charge BOOM."
		_update_hud(hint)


func _toggle_boom() -> void:
	armed = not armed
	_select(Model.INVALID)
	_update_hud("Tap a candy to set off BOOM." if armed else "BOOM is ready.")


func _world(cell: Vector2i) -> Vector3:
	return Vector3(cell.x - (Model.WIDTH - 1) * 0.5, (Model.HEIGHT - 1) * 0.5 - cell.y + TOP, 0.0)


func _cell_at(screen: Vector2) -> Vector2i:
	var rect := get_viewport().get_visible_rect()
	if not rect.has_point(screen):
		return Model.INVALID
	var origin := camera.project_ray_origin(screen)
	var ray := camera.project_ray_normal(screen)
	var z_plane := Plane(Vector3.BACK, 0.0)
	var point: Variant = z_plane.intersects_ray(origin, ray)
	if point == null:
		return Model.INVALID
	var cell := Vector2i(roundi(point.x + (Model.WIDTH - 1) * 0.5), roundi(TOP + (Model.HEIGHT - 1) * 0.5 - point.y))
	return cell if model.in_bounds(cell) else Model.INVALID


func _select(cell: Vector2i) -> void:
	selected = cell
	selection.visible = cell != Model.INVALID
	if selection.visible:
		selection.position = _world(cell) + Vector3(0, 0, -0.14)


func _rebuild_pieces() -> void:
	for piece: MeshInstance3D in pieces.values():
		piece.queue_free()
	pieces.clear()
	for y in Model.HEIGHT:
		for x in Model.WIDTH:
			var cell := Vector2i(x, y)
			pieces[cell] = _make_piece(cell, model.at(cell))


func _make_piece(cell: Vector2i, value: int) -> MeshInstance3D:
	var piece := MeshInstance3D.new()
	piece.mesh = meshes[value]
	piece.material_override = materials[value]
	piece.position = _world(cell)
	piece.rotation_degrees = Vector3(17, 23, [-12, 10, 8, -12, -24, 14][value])
	if value == 1:
		piece.rotate_x(PI / 2.0)
	board_root.add_child(piece)
	return piece


func _build_world() -> void:
	add_child(board_root)
	camera = Camera3D.new()
	camera.projection = Camera3D.PROJECTION_ORTHOGONAL
	camera.size = 16.5
	camera.position = Vector3(0, 0, 14)
	add_child(camera)
	var light := DirectionalLight3D.new()
	light.rotation_degrees = Vector3(-34, -26, 0)
	light.light_energy = 2.0
	add_child(light)
	var environment := WorldEnvironment.new()
	environment.environment = Environment.new()
	environment.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.environment.ambient_light_color = Color("#d8ccff")
	environment.environment.ambient_light_energy = 0.65
	add_child(environment)
	var sphere := SphereMesh.new()
	sphere.radius = 0.38
	sphere.height = 0.62
	sphere.radial_segments = 24
	sphere.rings = 12
	var button := CylinderMesh.new()
	button.top_radius = 0.35
	button.bottom_radius = 0.39
	button.height = 0.32
	button.radial_segments = 24
	var diamond := PrismMesh.new()
	diamond.size = Vector3(0.76, 0.72, 0.44)
	var ring := TorusMesh.new()
	ring.inner_radius = 0.18
	ring.outer_radius = 0.38
	ring.rings = 20
	ring.ring_segments = 12
	var lozenge := CapsuleMesh.new()
	lozenge.radius = 0.24
	lozenge.height = 0.79
	lozenge.radial_segments = 20
	lozenge.rings = 8
	var cube := BoxMesh.new()
	cube.size = Vector3(0.59, 0.59, 0.49)
	meshes.assign([sphere, button, diamond, ring, lozenge, cube])
	for color: Color in PALETTE:
		materials.append(_material(color, 0.22))
	var backing := BoxMesh.new()
	backing.size = Vector3(7.37, 8.36, 0.18)
	_block(backing, _material(Color("#29174e"), 0.86), Vector3(0, TOP, -0.54))
	var tile := BoxMesh.new()
	tile.size = Vector3(0.91, 0.91, 0.12)
	var dark := _material(Color("#392367"), 0.82)
	var light_tile := _material(Color("#462979"), 0.82)
	for y in Model.HEIGHT:
		for x in Model.WIDTH:
			_block(tile, dark if (x + y) % 2 == 0 else light_tile, _world(Vector2i(x, y)) + Vector3(0, 0, -0.31))
	selection.mesh = tile
	selection.material_override = _material(Color("#be93ff"), 0.6)
	board_root.add_child(selection)


func _block(mesh: Mesh, material: Material, where: Vector3) -> void:
	var block := MeshInstance3D.new()
	block.mesh = mesh
	block.material_override = material
	block.position = where
	board_root.add_child(block)


func _material(color: Color, roughness: float) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = roughness
	return material


func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var layout := Control.new()
	layout.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	layout.mouse_filter = Control.MOUSE_FILTER_IGNORE
	layer.add_child(layout)
	var header := VBoxContainer.new()
	layout.add_child(header)
	header.set_anchors_and_offsets_preset(Control.PRESET_TOP_WIDE)
	header.offset_top = 42
	header.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_label(header, "POBUMO", 56, Color("#ffe3a5"))
	_label(header, "Pop. Match. Boom.", 22, Color("#ffc6df"))
	score_label = _label(header, "", 24, Color.WHITE)
	var footer := VBoxContainer.new()
	layout.add_child(footer)
	footer.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_WIDE)
	footer.offset_top = -172
	footer.mouse_filter = Control.MOUSE_FILTER_IGNORE
	status_label = _label(footer, "", 20, Color("#eccfff"))
	burst_button = _button(footer)
	burst_button.pressed.connect(_toggle_boom)
	replay_button = _button(footer)
	replay_button.text = "PLAY AGAIN"
	replay_button.pressed.connect(_reset)


func _label(parent: Control, value: String, size: int, color: Color) -> Label:
	var label := Label.new()
	label.text = value
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	label.add_theme_font_size_override("font_size", size)
	label.add_theme_color_override("font_color", color)
	parent.add_child(label)
	return label


func _button(parent: Control) -> Button:
	var button := Button.new()
	button.custom_minimum_size = Vector2(240, 54)
	button.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	button.add_theme_font_size_override("font_size", 23)
	parent.add_child(button)
	return button


func _update_hud(status: String) -> void:
	var done := moves == 0 or score >= GOAL
	score_label.text = "%d / %d      %d MOVES" % [score, GOAL, moves]
	status_label.text = status
	burst_button.visible = not done or busy
	burst_button.disabled = busy or charge < CHARGE_GOAL or done
	burst_button.text = "CANCEL BOOM" if armed else "BOOM   %d / %d" % [charge, CHARGE_GOAL]
	replay_button.visible = done and not busy
