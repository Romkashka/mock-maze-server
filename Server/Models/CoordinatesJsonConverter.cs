using System.Text.Json;
using System.Text.Json.Serialization;

namespace Server.Models;

public class CoordinatesJsonConverter : JsonConverter<Coordinates>
{
    public override Coordinates Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("Expected StartObject token");
        }

        int row = 0;
        int column = 0;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                return new Coordinates(row, column);
            }

            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var propertyName = reader.GetString();
                reader.Read();

                switch (propertyName?.ToLowerInvariant())
                {
                    case "row":
                        row = reader.GetInt32();
                        break;
                    case "column":
                    case "col":
                        column = reader.GetInt32();
                        break;
                    default:
                        reader.Skip();
                        break;
                }
            }
        }

        throw new JsonException("Unexpected end of JSON");
    }

    public override void Write(Utf8JsonWriter writer, Coordinates value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("Row", value.Row);
        writer.WriteNumber("Column", value.Column);
        writer.WriteEndObject();
    }

    public override Coordinates ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var propertyName = reader.GetString();
        if (string.IsNullOrEmpty(propertyName))
        {
            throw new JsonException("Empty property name for Coordinates");
        }

        return ParseFromString(propertyName);
    }

    public override void WriteAsPropertyName(Utf8JsonWriter writer, Coordinates value, JsonSerializerOptions options)
    {
        writer.WritePropertyName($"{value.Row},{value.Column}");
    }

    private static Coordinates ParseFromString(string str)
    {
        // Поддержка форматов: "Row,Column" или "Row,Col"
        var parts = str.Split(',');
        if (parts.Length != 2)
        {
            throw new JsonException($"Invalid Coordinates format: {str}. Expected format: 'Row,Column'");
        }

        if (int.TryParse(parts[0].Trim(), out var row) && int.TryParse(parts[1].Trim(), out var column))
        {
            return new Coordinates(row, column);
        }

        throw new JsonException($"Invalid Coordinates format: {str}. Row and Column must be integers");
    }
}
