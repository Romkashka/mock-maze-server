using System.Text.Json;

namespace Server.Services;

public class SessionMessageFactory(SessionRepository sessionRepository)
{
    private readonly SessionRepository _sessionRepository = sessionRepository;

    public string CreateMessage()
    {
        var session = _sessionRepository.GetSession();

        var response = new
        {
            MessageType = "SessionInfo",
            Payload = new {
                CurrentPlayer = session.Players.First(),
                OtherPlayers = session.Players.Skip(1).ToList()
            }
        };
        
        return JsonSerializer.Serialize(response);
    }
}