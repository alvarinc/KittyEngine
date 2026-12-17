using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Geometry;

public sealed class GamePlane3
{
    public GamePlane3(GamePoint3 point, GameVector3 normal)
    {
        Point = point;
        Normal = normal.Normalize();
    }

    public GamePlane3(GameTriangle3 triangle)
        : this(triangle.Positions[0], triangle.FaceNormal)
    {
    }

    public GamePoint3 Point { get; }

    public GameVector3 Normal { get; }

    public double Distance(GamePoint3 point) => Normal.Dot(point - Point);
}
