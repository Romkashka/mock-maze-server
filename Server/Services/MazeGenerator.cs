using Server.Models;

namespace Server.Services;

public class MazeGenerator
{
    private readonly Random _random = new();

    public Maze Generate(int size)
    {
        // Инициализация: все клетки имеют все стены
        var maze = new MazeCell[size][];
        for (var i = 0; i < size; i++)
        {
            maze[i] = new MazeCell[size];
            for (var j = 0; j < size; j++)
            {
                maze[i][j] = MazeCell.Create();
            }
        }

        // Стек для backtracking
        var stack = new Stack<(int row, int col)>();
        const int startRow = 0;
        const int startCol = 0;

        // Начинаем с первой клетки
        var currentRow = startRow;
        var currentCol = startCol;
        maze[currentRow][currentCol].IsVisited = true;
        stack.Push((currentRow, currentCol));

        // Направления: вверх, вправо, вниз, влево
        var directions = new[]
        {
            (row: -1, col: 0, direction: Direction.Up, opposite: Direction.Down),
            (row: 0, col: 1, direction: Direction.Right, opposite: Direction.Left),
            (row: 1, col: 0, direction: Direction.Down, opposite: Direction.Up),
            (row: 0, col: -1, direction: Direction.Left, opposite: Direction.Right)
        };

        while (stack.Count > 0)
        {
            // Получаем непосещенных соседей
            var neighbors = new List<(int row, int col, Direction direction, Direction opposite)>();

            foreach (var dir in directions)
            {
                var newRow = currentRow + dir.row;
                var newCol = currentCol + dir.col;

                if (IsValidCell(newRow, newCol, size) && maze[newRow][newCol].IsVisited == false)
                {
                    neighbors.Add((newRow, newCol, dir.direction, dir.opposite));
                }
            }

            if (neighbors.Count > 0)
            {
                // Выбираем случайного соседа
                var next = neighbors[_random.Next(neighbors.Count)];

                // Убираем стены между текущей и следующей клеткой
                maze[currentRow][currentCol].SetWall(next.direction, false);
                maze[next.row][next.col].SetWall(next.opposite, false);

                // Переходим к следующей клетке
                currentRow = next.row;
                currentCol = next.col;
                maze[currentRow][currentCol].IsVisited = true;
                stack.Push((currentRow, currentCol));
            }
            else
            {
                // Backtracking: возвращаемся назад
                stack.Pop();
                if (stack.Count > 0)
                {
                    var previous = stack.Peek();
                    currentRow = previous.row;
                    currentCol = previous.col;
                }
            }
        }

        var exitInfo = CreateExit(maze, size);

        return new Maze
        {
            Cells = maze,
            Exit = exitInfo
        };
    }

    private static bool IsValidCell(int row, int col, int size)
    {
        return row >= 0 && row < size && col >= 0 && col < size;
    }

    private static ExitInfo CreateExit(MazeCell[][] maze, int size)
    {
        // Выход в правом нижнем углу
        var exitRow = size - 1;
        var exitCol = size - 1;

        // Убираем стену снизу или справа для выхода
        maze[exitRow][exitCol].SetWall(Direction.Down, false);
        maze[exitRow][exitCol].SetWall(Direction.Right, false);

        return new ExitInfo
        {
            Row = exitRow,
            Col = exitCol
        };
    }
}
