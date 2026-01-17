using System.Net.WebSockets;
using System.Text;
using Server.MessageProcessing;

namespace Server.Services;

public class WebSocketHandler(
    MessageProcessor messageProcessor,
    WebSocketConnectionManager connectionManager,
    MessageSender messageSender)
{
    private readonly MessageProcessor _messageProcessor = messageProcessor;
    private readonly WebSocketConnectionManager _connectionManager = connectionManager;
    private readonly MessageSender _messageSender = messageSender;

    public async Task HandleAsync(WebSocket webSocket)
    {
        var buffer = new byte[1024 * 4];
        string? connectionId = null;

        try
        {
            // Регистрируем подключение
            connectionId = _connectionManager.AddConnection(webSocket);

            while (webSocket.State == WebSocketState.Open)
            {
                var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    Console.WriteLine($"Received: {message}");

                    var responses = _messageProcessor.Process(message);
                    if (responses.Count == 0)
                    {
                        return;
                    }

                    foreach (var response in responses)
                    {
                        await _messageSender.SendMessage(response);
                        // var responseBytes = Encoding.UTF8.GetBytes(response);
                        // await webSocket.SendAsync(new ArraySegment<byte>(responseBytes), WebSocketMessageType.Text, true, CancellationToken.None);
                    }
                }
                else if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed by client", CancellationToken.None);
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WebSocket error: {ex.Message}");
        }
        finally
        {
            if (!string.IsNullOrEmpty(connectionId))
            {
                _connectionManager.RemoveConnection(connectionId);
            }

            if (webSocket.State == WebSocketState.Open)
            {
                await webSocket.CloseAsync(WebSocketCloseStatus.InternalServerError, "Server error", CancellationToken.None);
            }
            webSocket.Dispose();
        }
    }
}
