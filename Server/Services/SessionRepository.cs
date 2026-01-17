using Server.Models;

namespace Server.Services;

public class SessionRepository(MazeGenerator mazeGenerator)
{
    private readonly MazeGenerator _mazeGenerator = mazeGenerator;
    private List<Session> _sessions = [];

    public void AddSession()
    {
        var session = new Session
        {
            Maze = _mazeGenerator.Generate(5)
        };
        
        session.Players.Add(PlayerInfo.CreateRandom(5, session.Maze));

        session.Players.Add(PlayerInfo.CreateRandom(3));
        session.Players.Add(PlayerInfo.CreateRandom(5));
        session.Players.Add(PlayerInfo.CreateRandom(5));
        session.Players.Add(PlayerInfo.CreateRandom(5));
        session.Players.Add(PlayerInfo.CreateRandom(5));
        session.Players.Add(PlayerInfo.CreateRandom(5));
        
        _sessions.Add(session);
    }

    public Session GetSession()
    {
        return _sessions[0];
    }
}