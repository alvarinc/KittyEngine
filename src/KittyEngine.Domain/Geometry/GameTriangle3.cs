using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Geometry;

public sealed class GameTriangle3
{
    public GameTriangle3(GamePoint3 a, GamePoint3 b, GamePoint3 c)
    {
        Positions = new[] { a, b, c };
        ComputeNormalAndEdges();
    }

    public GamePoint3[] Positions { get; }

    public GameVector3[] PositionsAsVectors { get; private set; } = [];

    public GameVector3 FaceNormal { get; private set; }

    public GameVector3[] EdgesAxes { get; private set; } = [];

    public GamePoint3 HighestPoint => Positions.MaxBy(point => point.Y);

    private void ComputeNormalAndEdges()
    {
        var a = Positions[0];
        var b = Positions[1];
        var c = Positions[2];

        PositionsAsVectors =
        [
            new GameVector3(a.X, a.Y, a.Z),
            new GameVector3(b.X, b.Y, b.Z),
            new GameVector3(c.X, c.Y, c.Z)
        ];

        FaceNormal = (b - a).Cross(a - c).Normalize();
        EdgesAxes = [b - a, c - b, a - c];
    }
}
