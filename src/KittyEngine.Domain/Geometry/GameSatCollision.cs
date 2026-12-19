using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Geometry;

public static class GameSatCollision
{
    public static bool Intersects(
        IReadOnlyList<GameTriangle3> first,
        IReadOnlyList<GameTriangle3> second)
    {
        var verticesFirst = first.SelectMany(triangle => triangle.PositionsAsVectors).ToArray();
        var axesFirst = GetAxes(first);
        var verticesSecond = second.SelectMany(triangle => triangle.PositionsAsVectors).ToArray();
        var axesSecond = GetAxes(second);

        return !axesFirst.Concat(axesSecond)
            .Concat(axesFirst.SelectMany(firstAxis => axesSecond.Select(secondAxis => firstAxis.Cross(secondAxis))))
            .Any(axis => IsSeparated(verticesFirst, verticesSecond, axis));
    }

    private static IReadOnlyList<GameVector3> GetAxes(IEnumerable<GameTriangle3> triangles) =>
        triangles
            .SelectMany(triangle => triangle.EdgesAxes.Append(triangle.FaceNormal))
            .Select(GameTriangle3Helper.Positivise)
            .Distinct()
            .ToArray();

    private static bool IsSeparated(
        IReadOnlyList<GameVector3> first,
        IReadOnlyList<GameVector3> second,
        GameVector3 axis)
    {
        if (axis == GameVector3.Zero)
        {
            return false;
        }

        var firstProjection = first.Select(vertex => vertex.Dot(axis));
        var secondProjection = second.Select(vertex => vertex.Dot(axis));
        var firstMin = firstProjection.Min();
        var firstMax = firstProjection.Max();
        var secondMin = secondProjection.Min();
        var secondMax = secondProjection.Max();

        return firstMax < secondMin || secondMax < firstMin;
    }
}
