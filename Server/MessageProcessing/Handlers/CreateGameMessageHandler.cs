using System.Text.Json;

namespace Server.MessageProcessing.Handlers;

public class CreateGameMessageHandler(ILogger<BaseMessageHandler> logger) : BaseMessageHandler(logger)
{
    public override string MessageType => "CreateGame";
    protected override IReadOnlyCollection<string> HandleInternal(string message)
    {
        var request = JsonSerializer.Deserialize<Request>(message);
        
        Logger.LogInformation($"Received request: {request}");

        return [];
    }

    private record Request
    {
        public required string MessageType { get; init; }
        public required Payload Payload { get; init; }
    }

    private record Payload
    {
        public required string RoomName { get; init; }
        public required string Password { get; init; }
        public required int Size { get; init; }
        public required int PlayerCount { get; init; }
        public required bool HasAdditionalChest { get; init; }
        public required bool ArePositionsRandom { get; init; }
    }
}