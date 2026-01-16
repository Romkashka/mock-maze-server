namespace Server.Models;

public class PlayerInfo(Coordinates coordinates, Maze knownMaze)
{
    private static readonly Random Random = new();
    public Coordinates Coordinates { get; set; } = coordinates;
    public Dictionary<Coordinates, HashSet<Direction>> PathNodes { get; init; } = [];
    public Maze KnownMaze { get; set; } = knownMaze;

    public static PlayerInfo CreateRandom(int size)
    {
        var start = new Coordinates(Random.Next(1, size), Random.Next(1, size));
        return new PlayerInfo(start, Maze.CreateEmpty(size));
    }

    public static PlayerInfo CreateRandom(int size, Maze knownMaze)
    {
        var start = new Coordinates(Random.Next(1, size), Random.Next(1, size));
        return new PlayerInfo(start, knownMaze);
    }

    public void AddPathNode(Coordinates coordinates, Direction direction)
    {
        if (PathNodes.ContainsKey(coordinates) == false)
        {
            PathNodes.Add(coordinates, []);
        }
        
        PathNodes[coordinates].Add(direction);
    }
}