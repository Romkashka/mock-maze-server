namespace Server.Models;

public record PathNode
{
    public required Coordinates Coordinates { get; init; }
    public required HashSet<Direction> Directions { get; init; } = [];
}