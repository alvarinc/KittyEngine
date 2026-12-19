namespace KittyEngine.Domain.Math;

public record class GameVector3
{
    public GameVector3()
    {
    }

    public GameVector3(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public static GameVector3 Zero => new(0, 0, 0);

    public double Length => global::System.Math.Sqrt(LengthSquared);

    public double LengthSquared => X * X + Y * Y + Z * Z;

    public static GameVector3 operator +(GameVector3 left, GameVector3 right) =>
        new(left.X + right.X, left.Y + right.Y, left.Z + right.Z);

    public static GameVector3 operator -(GameVector3 left, GameVector3 right) =>
        new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);

    public static GameVector3 operator -(GameVector3 value) =>
        new(-value.X, -value.Y, -value.Z);

    public static GameVector3 operator *(GameVector3 value, double scalar) =>
        new(value.X * scalar, value.Y * scalar, value.Z * scalar);

    public static GameVector3 operator *(double scalar, GameVector3 value) => value * scalar;

    public static GameVector3 operator /(GameVector3 value, double scalar) =>
        new(value.X / scalar, value.Y / scalar, value.Z / scalar);

    public double Dot(GameVector3 other) => X * other.X + Y * other.Y + Z * other.Z;

    public GameVector3 Cross(GameVector3 other) => new(
        Y * other.Z - Z * other.Y,
        Z * other.X - X * other.Z,
        X * other.Y - Y * other.X);

    public static double AngleBetween(GameVector3 left, GameVector3 right)
    {
        var denominator = left.Length * right.Length;
        if (denominator == 0)
        {
            return 0;
        }

        var cosine = global::System.Math.Clamp(left.Dot(right) / denominator, -1, 1);
        return global::System.Math.Acos(cosine) * 180 / global::System.Math.PI;
    }

    public GameVector3 Normalize()
    {
        var length = Length;
        return length == 0 ? Zero : this / length;
    }

    public override string ToString() =>
        string.Join(",", X.ToString("R", global::System.Globalization.CultureInfo.InvariantCulture),
            Y.ToString("R", global::System.Globalization.CultureInfo.InvariantCulture),
            Z.ToString("R", global::System.Globalization.CultureInfo.InvariantCulture));

    public static bool TryParse(string? value, out GameVector3 vector)
    {
        vector = Zero;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var components = value.Split(',', StringSplitOptions.TrimEntries);
        if (components.Length != 3 ||
            !double.TryParse(components[0], global::System.Globalization.NumberStyles.Float, global::System.Globalization.CultureInfo.InvariantCulture, out var x) ||
            !double.TryParse(components[1], global::System.Globalization.NumberStyles.Float, global::System.Globalization.CultureInfo.InvariantCulture, out var y) ||
            !double.TryParse(components[2], global::System.Globalization.NumberStyles.Float, global::System.Globalization.CultureInfo.InvariantCulture, out var z))
        {
            return false;
        }

        vector = new GameVector3(x, y, z);
        return true;
    }
}
