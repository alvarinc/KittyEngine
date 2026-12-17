using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Geometry;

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

    public static List<GamePoint3> GetIntersectionPoints(GameBounds3 bounds, List<GameTriangle3> triangles)
    {
        var rectTriangles = CreateTriangles(bounds);
        var intersectionPoints = new List<GamePoint3>();

        foreach (var triangle in triangles)
        {
            foreach (var rectTriangle in rectTriangles)
            {
                var plane = new GamePlane3(rectTriangle);
                if (IntersectsPlane(plane, triangle, out var points))
                {
                    if (points.Count == 1 && IsPointInside(bounds, points[0]))
                    {
                        intersectionPoints.Add(points[0]);
                    }
                    else if (points.Count == 2)
                    {
                        if (HasIntersection(points[0], points[1], rectTriangle.Positions[0], rectTriangle.Positions[1], out var intersection1, out var intersection2))
                        {
                            intersectionPoints.AddRange(new[] { intersection1, intersection2 });
                        }

                        if (HasIntersection(points[0], points[1], rectTriangle.Positions[1], rectTriangle.Positions[2], out intersection1, out intersection2))
                        {
                            intersectionPoints.AddRange(new[] { intersection1, intersection2 });
                        }

                        if (HasIntersection(points[0], points[1], rectTriangle.Positions[2], rectTriangle.Positions[0], out intersection1, out intersection2))
                        {
                            intersectionPoints.AddRange(new[] { intersection1, intersection2 });
                        }
                    }
                }
            }
        }

        return intersectionPoints.Distinct().ToList();
    }

    public static bool HasIntersection(GamePoint3 p1, GamePoint3 p2, GamePoint3 q1, GamePoint3 q2, out GamePoint3 intersectionStart, out GamePoint3 intersectionEnd)
    {
        intersectionStart = GamePoint3.Origin;
        intersectionEnd = GamePoint3.Origin;

        var d1 = p2 - p1;
        var d2 = q2 - q1;

        if (d1.Cross(d2).LengthSquared < 1e-6)
        {
            if ((p2 - p1).Cross(q1 - p1).LengthSquared < 1e-6)
            {
                var minP = p1;
                var maxP = p2;
                if (ComparePoints(maxP, minP) < 0)
                {
                    (minP, maxP) = (maxP, minP);
                }

                var minQ = q1;
                var maxQ = q2;
                if (ComparePoints(maxQ, minQ) < 0)
                {
                    (minQ, maxQ) = (maxQ, minQ);
                }

                var overlapStart = Max(minP, minQ);
                var overlapEnd = Min(maxP, maxQ);
                if (ComparePoints(overlapStart, overlapEnd) <= 0)
                {
                    intersectionStart = overlapStart;
                    intersectionEnd = overlapEnd;
                    return true;
                }
            }

            return false;
        }

        var r = p1 - q1;
        var a = d1.Dot(d1);
        var b = d1.Dot(d2);
        var c = d2.Dot(d2);
        var d = d1.Dot(r);
        var e = d2.Dot(r);

        var denominator = a * c - b * b;
        if (global::System.Math.Abs(denominator) < 1e-6)
        {
            return false;
        }

        var t = (b * e - c * d) / denominator;
        var u = (a * e - b * d) / denominator;

        if (t < 0 || t > 1 || u < 0 || u > 1)
        {
            return false;
        }

        var closestPointOnLine1 = p1 + d1 * t;
        var closestPointOnLine2 = q1 + d2 * u;

        if ((closestPointOnLine1 - closestPointOnLine2).Length > 1e-6)
        {
            return false;
        }

        intersectionStart = closestPointOnLine1;
        intersectionEnd = closestPointOnLine1;
        return true;
    }

    private static List<GameTriangle3> CreateTriangles(GameBounds3 rect)
    {
        var p0 = new GamePoint3(rect.X, rect.Y, rect.Z);
        var p1 = new GamePoint3(rect.X + rect.Width, rect.Y, rect.Z);
        var p2 = new GamePoint3(rect.X + rect.Width, rect.Y, rect.Z + rect.Depth);
        var p3 = new GamePoint3(rect.X, rect.Y, rect.Z + rect.Depth);
        var p4 = new GamePoint3(rect.X, rect.Y + rect.Height, rect.Z);
        var p5 = new GamePoint3(rect.X + rect.Width, rect.Y + rect.Height, rect.Z);
        var p6 = new GamePoint3(rect.X + rect.Width, rect.Y + rect.Height, rect.Z + rect.Depth);
        var p7 = new GamePoint3(rect.X, rect.Y + rect.Height, rect.Z + rect.Depth);

        return
        [
            new GameTriangle3(p3, p2, p6),
            new GameTriangle3(p3, p6, p7),
            new GameTriangle3(p2, p1, p5),
            new GameTriangle3(p2, p5, p6),
            new GameTriangle3(p1, p0, p4),
            new GameTriangle3(p1, p4, p5),
            new GameTriangle3(p0, p3, p7),
            new GameTriangle3(p0, p7, p4),
            new GameTriangle3(p7, p6, p5),
            new GameTriangle3(p7, p5, p4),
            new GameTriangle3(p2, p3, p0),
            new GameTriangle3(p2, p0, p1)
        ];
    }

    private static int ComparePoints(GamePoint3 a, GamePoint3 b)
    {
        if (a.X < b.X) return -1;
        if (a.X > b.X) return 1;
        if (a.Y < b.Y) return -1;
        if (a.Y > b.Y) return 1;
        if (a.Z < b.Z) return -1;
        if (a.Z > b.Z) return 1;
        return 0;
    }

    private static GamePoint3 Max(GamePoint3 a, GamePoint3 b) =>
        new(global::System.Math.Max(a.X, b.X), global::System.Math.Max(a.Y, b.Y), global::System.Math.Max(a.Z, b.Z));

    private static GamePoint3 Min(GamePoint3 a, GamePoint3 b) =>
        new(global::System.Math.Min(a.X, b.X), global::System.Math.Min(a.Y, b.Y), global::System.Math.Min(a.Z, b.Z));
}