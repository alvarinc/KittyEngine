namespace KittyEngine.Domain.Math;

public record class GamePoint3
{
    public GamePoint3()
    {
    }

    public GamePoint3(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public static GamePoint3 Origin => new(0, 0, 0);

    public static GamePoint3 operator +(GamePoint3 point, GameVector3 vector) =>
        new(point.X + vector.X, point.Y + vector.Y, point.Z + vector.Z);

    public static GamePoint3 operator -(GamePoint3 point, GameVector3 vector) =>
        new(point.X - vector.X, point.Y - vector.Y, point.Z - vector.Z);

    public static GameVector3 operator -(GamePoint3 left, GamePoint3 right) =>
        new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
}
