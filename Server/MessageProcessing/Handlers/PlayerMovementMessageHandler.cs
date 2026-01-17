using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Server.Models;
using Server.Services;

namespace Server.MessageProcessing.Handlers;

public class PlayerMovementMessageHandler(
    ILogger<BaseMessageHandler> logger,
    SessionRepository sessionRepository,
    SessionMessageFactory sessionMessageFactory)
    : BaseMessageHandler(logger)
{
    private readonly SessionRepository _sessionRepository = sessionRepository;
    private readonly SessionMessageFactory _sessionMessageFactory = sessionMessageFactory;

    public override string MessageType => "PlayerMovement";

    protected override IReadOnlyCollection<string> HandleInternal(string messageString)
    {
        var session = _sessionRepository.GetSession();

        var message = JsonSerializer.Deserialize<Message>(messageString);
        if (message is null)
        {
            throw new InvalidCastException($"Cant parse message {messageString}");
        }

        var coordinatesDiff = message.Payload.Direction switch
        {
            Direction.Left => new Coordinates(0, -1),
            Direction.Right => new Coordinates(0, 1),
            Direction.Up => new Coordinates(-1, 0),
            Direction.Down => new Coordinates(1, 0),
            _ => throw new ArgumentOutOfRangeException()
        };

        var player = session.Players[0];
        var currentCell = session.Maze.CellAt(player.Coordinates);

        if (currentCell.HasWall(message.Payload.Direction))
        {
            var response = new { MessageType = "MovementResult", Result = false };
            return [JsonSerializer.Serialize(response)];
        }

        player.AddPathNode(player.Coordinates, message.Payload.Direction);
        
        var exit = session.Players[0].KnownMaze.Exit;

        if (exit.Col == session.Players[0].Coordinates.Column && exit.Row == session.Players[0].Coordinates.Row &&
            exit.Direction == message.Payload.Direction)
        {
            var movementResponse = new { MessageType = "MovementResult", Result = false };
            var gameResultResponse = new { MessageType = "GameResult", Result = "Win" };
            return 
            [
                JsonSerializer.Serialize(movementResponse),
                JsonSerializer.Serialize(gameResultResponse)
            ];
        }

        var resultingCoordinates = player.Coordinates + coordinatesDiff;
        player.Coordinates = resultingCoordinates;

        var oppositeDirection = message.Payload.Direction switch
        {
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            Direction.Up => Direction.Down,
            Direction.Down => Direction.Up,
            _ => throw new ArgumentOutOfRangeException()
        };

        player.AddPathNode(player.Coordinates, oppositeDirection);

        return 
        [
            JsonSerializer.Serialize(new { MessageType = "MovementResult", Result = true }),
            _sessionMessageFactory.CreateMessage()
        ];
        
    }

    private class Message
    {
        public string MessageType { get; set; }

        public Payload Payload { get; set; }
    }

    private class Payload
    {
        public Direction Direction { get; set; }
    }
}