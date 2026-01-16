namespace Server.Models;

public class Session
{
    public Maze Maze { get; set; }
    public List<PlayerInfo> Players { get; } = [];
}