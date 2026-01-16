using System.Text.Json;
using System.Text.Json.Serialization;
using Server.Services;

namespace Server.MessageProcessing.Handlers;

public class GameSessionRequestMessageHandler(ILogger<BaseMessageHandler> logger, SessionMessageFactory sessionMessageFactory) : BaseMessageHandler(logger)
{
    private readonly SessionMessageFactory _sessionMessageFactory = sessionMessageFactory;
    public override string MessageType => "GameSessionRequest";
    protected override IReadOnlyCollection<string> HandleInternal(string message)
    {
        return [_sessionMessageFactory.CreateMessage()];
    }
}