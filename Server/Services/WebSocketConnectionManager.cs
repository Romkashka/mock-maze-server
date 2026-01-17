using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;

namespace Server.Services;

public class WebSocketConnectionManager
{
    private readonly ConcurrentDictionary<string, WebSocket> _connections = new();

    public string AddConnection(WebSocket webSocket)
    {
        var connectionId = Guid.NewGuid().ToString();
        _connections.TryAdd(connectionId, webSocket);
        return connectionId;
    }

    public void RemoveConnection(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);
    } 

    public async Task SendToAllAsync(string message)
    {
        var bytes = Encoding.UTF8.GetBytes(message);
        var tasks = new List<Task>();

        foreach (var connection in _connections)
        {
            if (connection.Value.State == WebSocketState.Open)
            {
                tasks.Add(connection.Value.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
          
                     true,
                    CancellationToken.None));
            }
            else
            {
                // Удаляем закрытые подключения
                RemoveConnection(connection.Key);
            }
        }

        await Task.WhenAll(tasks);
    }

    public int GetConnectionCount()
    {
        return _connections.Count;
    }
}
