using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Server.Controllers.Models;
using Server.Services;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessageController : ControllerBase
{
    private readonly MessageSender _messageSender;
    private readonly WebSocketConnectionManager _connectionManager;
    private readonly ILogger<MessageController> _logger;

    public MessageController(WebSocketConnectionManager connectionManager, ILogger<MessageController> logger, MessageSender messageSender)
    {
        _connectionManager = connectionManager;
        _logger = logger;
        _messageSender = messageSender;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
    {
        try
        {
            await _messageSender.SendMessage(request.MessageString);

            return Ok(new 
            { 
                success = true, 
                message = "Message sent successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message");
            return StatusCode(500, new { error = "Failed to send message", details = ex.Message });
        }
    }

    [HttpGet("connections")]
    public IActionResult GetConnections()
    {
        var count = _connectionManager.GetConnectionCount();
        return Ok(new { connections = count });
    }

    [HttpPost("ControlsAvailability")]
    public async Task<IActionResult> ControlsAvailability([FromBody] ControlsAvailabilityRequest request)
    {
        var isEnabled = request.IsEnabled ? "Enabled" : "Disabled";
        var message = new
        {
            MessageType = "ControlsAvailability",
            State = isEnabled,
        };
        
        try
        {
            await _messageSender.SendMessage(JsonSerializer.Serialize(message));

            return Ok(new 
            { 
                success = true, 
                message = "Message sent successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message");
            return StatusCode(500, new { error = "Failed to send message", details = ex.Message });
        }
    }
}

public class SendMessageRequest
{
    public required string MessageString { get; set; }
}
