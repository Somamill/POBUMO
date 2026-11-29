extends SceneTree

const Board = preload("res://game/board_model.gd")
const Scene = preload("res://game/board.tscn")

var failures := 0


func _initialize() -> void:
	_run.call_deferred()


func _run() -> void:
	var board := Board.new()
	for seed_value in 100:
		board.start(seed_value)
		_expect(board.matches().is_empty(), "Opening board contains a match")
		_expect(board.has_move(), "Opening board has no move")
		var first := board.cells.duplicate()
		board.start(seed_value)
		_expect(board.cells == first, "Seed did not reproduce the board")

	board.cells.fill(Board.EMPTY)
	for cell in [Vector2i(2, 1), Vector2i(2, 2), Vector2i(2, 3), Vector2i(1, 2), Vector2i(3, 2)]:
		board.set_cell(cell, 2)
	_expect(board.matches().size() == 5, "Intersecting matches must count each cell once")
	_expect(board.burst(Vector2i.ZERO).size() == 4, "Corner burst must stay within the board")
	_expect(board.burst(Vector2i(3, 3)).size() == 9, "Interior burst must clear nine tiles")

	board.start(24)
	var survivor := board.at(Vector2i.ZERO)
	board.remove([Vector2i(0, 7)])
	board.refill()
	_expect(board.at(Vector2i(0, 1)) == survivor, "Gravity must preserve candy order")
	_expect(not board.cells.has(Board.EMPTY), "Refill left an empty tile")

	var game = Scene.instantiate()
	root.add_child(game)
	game.model.start(31)
	game._rebuild_pieces()
	await process_frame
	var move := _find_swap(game.model, true)
	var invalid := _find_swap(game.model, false)
	if move.is_empty() or invalid.is_empty():
		_expect(false, "Gameplay test needs legal and illegal adjacent moves")
	else:
		var start_cells: PackedInt32Array = game.model.cells.duplicate()
		await game._attempt_swap(invalid[0], invalid[1])
		_expect(game.moves == game.MAX_MOVES and game.model.cells == start_cells, "Invalid swap must roll back for free")
		await game._attempt_swap(move[0], move[1])
		_expect(game.moves == game.MAX_MOVES - 1 and game.score > 0, "A legal swap must spend a move and score")
		_expect(game.pieces.size() == Board.WIDTH * Board.HEIGHT and game.model.matches().is_empty(), "Cascades must finish on a full, settled board")
		var score_before: int = game.score
		var moves_before: int = game.moves
		await game._resolve(game.model.burst(Vector2i(3, 3)), true)
		_expect(game.score >= score_before + 180 and game.moves == moves_before, "BOOM must score without spending a move")
	game.queue_free()
	if failures == 0:
		print("PASS: 100 deterministic boards, matches, gravity, swaps, cascades, and BOOM")
	quit(1 if failures else 0)


func _find_swap(board: RefCounted, legal: bool) -> Array[Vector2i]:
	for y in Board.HEIGHT:
		for x in Board.WIDTH:
			var first := Vector2i(x, y)
			for axis: Vector2i in Board.AXES:
				var second := first + axis
				if not board.in_bounds(second):
					continue
				board.swap(first, second)
				var matches_found: bool = not board.matches().is_empty()
				board.swap(first, second)
				if matches_found == legal:
					return [first, second]
	return []


func _expect(ok: bool, message: String) -> void:
	if not ok:
		failures += 1
		push_error(message)
