extends RefCounted

const WIDTH := 7
const HEIGHT := 8
const TYPES := 6
const EMPTY := -1
const INVALID := Vector2i(-1, -1)
const AXES := [Vector2i.RIGHT, Vector2i.DOWN]

var cells := PackedInt32Array()
var rng := RandomNumberGenerator.new()


func start(seed_value: int) -> void:
	rng.seed = seed_value
	cells.resize(WIDTH * HEIGHT)
	reshuffle()


func reshuffle() -> void:
	while true:
		cells.fill(EMPTY)
		for y in HEIGHT:
			for x in WIDTH:
				var cell := Vector2i(x, y)
				var value := rng.randi_range(0, TYPES - 1)
				while _creates_line(cell, value):
					value = rng.randi_range(0, TYPES - 1)
				set_cell(cell, value)
		if has_move():
			return


func in_bounds(cell: Vector2i) -> bool:
	return cell.x >= 0 and cell.y >= 0 and cell.x < WIDTH and cell.y < HEIGHT


func at(cell: Vector2i) -> int:
	return cells[cell.y * WIDTH + cell.x] if in_bounds(cell) else EMPTY


func set_cell(cell: Vector2i, value: int) -> void:
	cells[cell.y * WIDTH + cell.x] = value


func swap(first: Vector2i, second: Vector2i) -> void:
	var prev := at(first)
	set_cell(first, at(second))
	set_cell(second, prev)


func matches() -> Array[Vector2i]:
	var matched := {}
	for y in HEIGHT:
		for x in WIDTH:
			var cell := Vector2i(x, y)
			var value := at(cell)
			if value == EMPTY:
				continue
			for axis: Vector2i in AXES:
				if at(cell - axis) == value:
					continue
				var end := cell + axis
				while at(end) == value:
					end += axis
				if end.distance_squared_to(cell) >= 9:
					var member := cell
					while member != end:
						matched[member] = true
						member += axis
	var result: Array[Vector2i] = []
	result.assign(matched.keys())
	return result


func has_move() -> bool:
	for y in HEIGHT:
		for x in WIDTH:
			var first := Vector2i(x, y)
			for axis: Vector2i in AXES:
				var second := first + axis
				if not in_bounds(second) or at(first) == at(second):
					continue
				swap(first, second)
				var legal := _belongs_to_line(first) or _belongs_to_line(second)
				swap(first, second)
				if legal:
					return true
	return false


func burst(origin: Vector2i) -> Array[Vector2i]:
	var result: Array[Vector2i] = []
	for y in range(origin.y - 1, origin.y + 2):
		for x in range(origin.x - 1, origin.x + 2):
			var cell := Vector2i(x, y)
			if in_bounds(cell):
				result.append(cell)
	return result


func remove(cleared: Array[Vector2i]) -> void:
	for cell in cleared:
		set_cell(cell, EMPTY)


# Rows above the board describe where new pieces enter the animation.
func refill() -> Array[Dictionary]:
	var falls: Array[Dictionary] = []
	for x in WIDTH:
		var target_y := HEIGHT - 1
		for y in range(HEIGHT - 1, -1, -1):
			var from := Vector2i(x, y)
			var value := at(from)
			if value == EMPTY:
				continue
			var target := Vector2i(x, target_y)
			if from != target:
				set_cell(target, value)
				set_cell(from, EMPTY)
				falls.append({"from": from, "to": target, "value": value})
			target_y -= 1
		for y in range(target_y, -1, -1):
			var target := Vector2i(x, y)
			var value := rng.randi_range(0, TYPES - 1)
			set_cell(target, value)
			falls.append({"from": Vector2i(x, y - target_y - 1), "to": target, "value": value})
	return falls


func _creates_line(cell: Vector2i, value: int) -> bool:
	for axis: Vector2i in AXES:
		if at(cell - axis) == value and at(cell - axis * 2) == value:
			return true
	return false


func _belongs_to_line(cell: Vector2i) -> bool:
	var value := at(cell)
	if value == EMPTY:
		return false
	for axis: Vector2i in AXES:
		var before := at(cell - axis) == value
		var after := at(cell + axis) == value
		if before and (after or at(cell - axis * 2) == value):
			return true
		if after and at(cell + axis * 2) == value:
			return true
	return false
