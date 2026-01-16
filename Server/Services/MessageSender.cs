using Server.Controllers;

namespace Server.Services;

public class MessageSender(ILogger<MessageController> logger, WebSocketConnectionManager connectionManager)
{
    private readonly WebSocketConnectionManager _connectionManager = connectionManager;
    private readonly ILogger<MessageController> _logger = logger;

    public async Task SendMessage(string message)
    {
        await _connectionManager.SendToAllAsync(message);
            
        var connectionCount = _connectionManager.GetConnectionCount();
        _logger.LogInformation($"Message sent to {connectionCount} connected clients: {message}");
    }
}