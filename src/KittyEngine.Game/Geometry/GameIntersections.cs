using KittyEngine.Game.Math;

namespace KittyEngine.Game.Geometry;

public static class GameIntersections
{
    public static bool IntersectsPlane(
        GamePlane3 plane,
        GameTriangle3 triangle,
        out List<GamePoint3> intersectionPoints)
    {
        intersectionPoints = [];
        var distances = triangle.Positions.Select(plane.Distance).ToArray();
        var hasPositive = distances.Any(distance => distance > 0);
        var hasNegative = distances.Any(distance => distance < 0);

        if (!hasPositive || !hasNegative)
        {
            return false;
        }

        for (var index = 0; index < triangle.Positions.Length; index++)
        {
            var start = triangle.Positions[index];
            var end = triangle.Positions[(index + 1) % triangle.Positions.Length];
            var startDistance = distances[index];
            var endDistance = distances[(index + 1) % distances.Length];

            if (startDistance * endDistance >= 0)
            {
                continue;
            }

            var factor = startDistance / (startDistance - endDistance);
            intersectionPoints.Add(new GamePoint3(
                start.X + factor * (end.X - start.X),
                start.Y + factor * (end.Y - start.Y),
                start.Z + factor * (end.Z - start.Z)));
        }

        return intersectionPoints.Count > 0;
    }

    public static bool IsPointInside(GameBounds3 bounds, GamePoint3 point) =>
        bounds.Contains(point);

    public static List<GamePoint3> GetVerticesInside(
        GameBounds3 bounds,
        IEnumerable<GameTriangle3> triangles) =>
        triangles
            .SelectMany(triangle => triangle.Positions)
            .Where(bounds.Contains)
            .Distinct()
            .ToList();
}