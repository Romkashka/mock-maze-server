namespace Server.Controllers.Models;

public record ControlsAvailabilityRequest
{
    public required bool IsEnabled { get; init; }
}