def find_moves(start_state, target_state, neighbors, fixed):
    queue = [start_state]
    next_index = 0
    previous = {start_state: None}
    best_state = start_state
    best_score = -1
    max_score = len(target_state) - target_state.count(None)

    # запоминаем только пустую клетку и фишки которые сейчас ставим
    while next_index < len(queue):
        state = queue[next_index]
        next_index += 1

        score = 0
        for i in range(len(state)):
            if state[i] == target_state[i]:
                score += 1
        if score > best_score:
            best_state = state
            best_score = score
        if score == max_score:
            break

        empty = state[0]
        for cell in neighbors[empty]:
            if cell in fixed:
                continue

            # если на клетке есть нужная фишка она переходит на место пустой
            positions = list(state)
            positions[0] = cell
            for i in range(1, len(state)):
                if state[i] == cell:
                    positions[i] = empty
                    break
            next_state = tuple(positions)
            if next_state not in previous:
                previous[next_state] = state
                queue.append(next_state)

    moves = []
    while previous[best_state] is not None:
        moves.append(best_state[0])
        best_state = previous[best_state]
    moves.reverse()
    return moves, best_score


def solve(n, board):
    moves = []
    fixed = set()
    neighbors = []
    for cell in range(n * n):
        row, column = divmod(cell, n)
        adjacent = []
        if row > 0:
            adjacent.append(cell - n)
        if row + 1 < n:
            adjacent.append(cell + n)
        if column > 0:
            adjacent.append(cell - 1)
        if column + 1 < n:
            adjacent.append(cell + 1)
        neighbors.append(adjacent)

    def place_tiles(targets, empty_target=None):
        empty = board.index(0)
        positions = [empty]
        for cell in targets:
            positions.append(board.index(cell + 1))
        start_state = tuple(positions)
        target_state = (empty_target,) + targets
        path, score = find_moves(start_state, target_state, neighbors, fixed)
        if empty_target is None and score < len(targets):
            raise ValueError("Не получилось поставить фишки на место")

        for cell in path:
            board[empty], board[cell] = board[cell], board[empty]
            moves.append((cell // n + 1, cell % n + 1))
            empty = cell

        fixed.update(targets)

    # две фишки в конце ряда ставим сразу чтобы не зажать последнюю
    for row in range(n - 2):
        start = row * n
        for column in range(n - 2):
            place_tiles((start + column,))
        place_tiles((start + n - 2, start + n - 1))

    last_row = n * (n - 1)
    for column in range(n - 2):
        place_tiles((last_row - n + column, last_row + column))

    if n >= 2:
        targets = (last_row - 2, last_row - 1, n * n - 2)
        place_tiles(targets, empty_target=n * n - 1)

    return moves


for test in range(1, 4):
    with open(f"task{test}.txt", encoding="utf-8-sig") as file:
        words = file.read().split()

    n = int(words[0])
    board = []
    for word in words[1:]:
        board.append(int(word))

    moves = solve(n, board)
    with open(f"ans{test}.txt", "w", encoding="utf-8") as file:
        print(len(moves), file=file)
        for row, column in moves:
            print(row, column, file=file)
