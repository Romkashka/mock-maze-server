namespace Server.Models;

public class MazeCell
{
    public Dictionary<Direction, bool> Walls { get; set; }
    public Direction ExitSide { private get; set; } = Direction.Unspecified;
    
    public bool IsVisited { get; set; } = false;
    public bool HasChest { get; set; } = false;

    private MazeCell(Dictionary<Direction, bool> walls)
    {
        Walls = walls;
    }
    
    public static MazeCell Create()
    {
        var walls = new Dictionary<Direction, bool>
        {
            { Direction.Up, true },
            { Direction.Down, true },
            { Direction.Left, true },
            { Direction.Right, true }
        };

        return new MazeCell(walls);
    }

    public static MazeCell Empty()
    {
        var walls = new Dictionary<Direction, bool>
        {
            { Direction.Up, false },
            { Direction.Down, false },
            { Direction.Left, false },
            { Direction.Right, false }
        };

        return new MazeCell(walls);
    }

    public bool IsExit(Direction direction)
    {
        return ExitSide == direction;
    }

    public bool HasWall(Direction direction)
    {
        return Walls.GetValueOrDefault(direction, false);
    }

    public void SetWall(Direction direction, bool value)
    {
        Walls[direction] = value;
    }
}
