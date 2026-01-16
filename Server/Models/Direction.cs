using System.Text.Json.Serialization;

namespace Server.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Direction
{
    Unspecified = 0,
    Left = 1,
    Right = 2,
    Up = 3,
    Down = 4
}