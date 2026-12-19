using KittyEngine.Domain.Graphics.Models.Definitions;
using DomainCollisionGeometry = KittyEngine.Domain.Physics.CollisionGeometry;
using KittyEngine.Domain.Geometry;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics.Collisions;

public sealed class CoreCollisionGeometryFactory : ICollisionGeometryFactory
{
    public DomainCollisionGeometry Create(ModelBaseDefinition definition, bool addTextures = false)
    {
        if (definition is not VolumeDefinition volume || volume.Metadata is null)
        {
            return new DomainCollisionGeometry
            {
                Source = definition,
                Bounds = new GameBounds3(0, 0, 0, 0, 0, 0),
                Triangles = Array.Empty<GameTriangle3>()
            };
        }

        var localBounds = new GameBounds3(
            0,
            0,
            0,
            volume.Metadata.XSize,
            volume.Metadata.YSize,
            volume.Metadata.ZSize);

        var boxTriangles = CreateTriangles(localBounds);
        var center = new GamePoint3(
            volume.Metadata.XSize / 2d,
            volume.Metadata.YSize / 2d,
            volume.Metadata.ZSize / 2d);

        var transformedTriangles = boxTriangles
            .Select(triangle =>
            {
                var p0 = RotateAroundCenter(triangle.Positions[0], center, volume.RotationAxisX, volume.RotationAxisY, volume.RotationAxisZ);
                var p1 = RotateAroundCenter(triangle.Positions[1], center, volume.RotationAxisX, volume.RotationAxisY, volume.RotationAxisZ);
                var p2 = RotateAroundCenter(triangle.Positions[2], center, volume.RotationAxisX, volume.RotationAxisY, volume.RotationAxisZ);

                p0 = new GamePoint3(p0.X + volume.Position.X, p0.Y + volume.Position.Y, p0.Z + volume.Position.Z);
                p1 = new GamePoint3(p1.X + volume.Position.X, p1.Y + volume.Position.Y, p1.Z + volume.Position.Z);
                p2 = new GamePoint3(p2.X + volume.Position.X, p2.Y + volume.Position.Y, p2.Z + volume.Position.Z);

                return new GameTriangle3(p0, p1, p2);
            })
            .ToList();

        var allPoints = transformedTriangles.SelectMany(x => x.Positions).ToList();
        var minX = allPoints.Min(p => p.X);
        var minY = allPoints.Min(p => p.Y);
        var minZ = allPoints.Min(p => p.Z);
        var maxX = allPoints.Max(p => p.X);
        var maxY = allPoints.Max(p => p.Y);
        var maxZ = allPoints.Max(p => p.Z);

        var bounds = new GameBounds3(
            minX,
            minY,
            minZ,
            maxX - minX,
            maxY - minY,
            maxZ - minZ);

        return new DomainCollisionGeometry
        {
            Source = definition,
            Bounds = bounds,
            Triangles = transformedTriangles
        };
    }

    private static GamePoint3 RotateAroundCenter(GamePoint3 point, GamePoint3 center, double xDeg, double yDeg, double zDeg)
    {
        var p = new GamePoint3(point.X - center.X, point.Y - center.Y, point.Z - center.Z);
        p = RotateX(p, xDeg);
        p = RotateY(p, yDeg);
        p = RotateZ(p, zDeg);
        return new GamePoint3(p.X + center.X, p.Y + center.Y, p.Z + center.Z);
    }

    private static GamePoint3 RotateX(GamePoint3 point, double degrees)
    {
        var radians = degrees * Math.PI / 180d;
        var cos = Math.Cos(radians);
        var sin = Math.Sin(radians);
        return new GamePoint3(
            point.X,
            point.Y * cos - point.Z * sin,
            point.Y * sin + point.Z * cos);
    }

    private static GamePoint3 RotateY(GamePoint3 point, double degrees)
    {
        var radians = degrees * Math.PI / 180d;
        var cos = Math.Cos(radians);
        var sin = Math.Sin(radians);
        return new GamePoint3(
            point.X * cos + point.Z * sin,
            point.Y,
            -point.X * sin + point.Z * cos);
    }

    private static GamePoint3 RotateZ(GamePoint3 point, double degrees)
    {
        var radians = degrees * Math.PI / 180d;
        var cos = Math.Cos(radians);
        var sin = Math.Sin(radians);
        return new GamePoint3(
            point.X * cos - point.Y * sin,
            point.X * sin + point.Y * cos,
            point.Z);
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
}
