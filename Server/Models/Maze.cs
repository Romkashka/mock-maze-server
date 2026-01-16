namespace Server.Models;

public class Maze
{
    public MazeCell[][] Cells { get; set; } = Array.Empty<MazeCell[]>();
    public ExitInfo Exit { get; set; } = new();
    public ChestInfo? Chest { get; set; }

    public MazeCell CellAt(Coordinates coordinates)
    {
        return Cells[coordinates.Row][coordinates.Column];
    }

    public static Maze CreateEmpty(int size)
    {
        var maze = new MazeCell[size][];
        for (var i = 0; i < size; i++)
        {
            maze[i] = new MazeCell[size];
            for (var j = 0; j < size; j++)
            {
                maze[i][j] = MazeCell.Empty();
            }
        }

        return new Maze
        {
            Cells = maze,
            Exit = new ExitInfo()
            {
                Col = -1,
                Row = -1
            }
        };
    }
}
