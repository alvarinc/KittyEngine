using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Geometry;

public static class GameTriangle3Helper
{
    public static GameVector3 Positivise(GameVector3 vector)
    {
        var negativeDimensions =
            (vector.X < 0 ? 1 : 0) +
            (vector.Y < 0 ? 1 : 0) +
            (vector.Z < 0 ? 1 : 0);

        return negativeDimensions > 1 ? -vector : vector;
    }
}
