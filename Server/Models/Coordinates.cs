namespace Server.Models;

public record Coordinates(int Row, int Column)
{
    public static Coordinates operator +(Coordinates a, Coordinates b)
    {
        return new Coordinates(a.Row + b.Row, a.Column + b.Column);
    }
}