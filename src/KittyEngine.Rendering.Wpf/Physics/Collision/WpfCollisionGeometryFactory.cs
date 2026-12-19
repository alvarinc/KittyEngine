using KittyEngine.Rendering.Wpf.Graphics.Models.Builders;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Domain.Geometry;
using KittyEngine.Domain.Math;
using System.Windows.Media.Media3D;
using DomainCollisionGeometry = KittyEngine.Domain.Physics.CollisionGeometry;

namespace KittyEngine.Rendering.Wpf.Physics.Collision;

public sealed class WpfCollisionGeometryFactory : ICollisionGeometryFactory
{
    private readonly ILayeredModel3DFactory _layeredModel3DFactory;

    public WpfCollisionGeometryFactory(ILayeredModel3DFactory layeredModel3DFactory)
    {
        _layeredModel3DFactory = layeredModel3DFactory;
    }

    public DomainCollisionGeometry Create(ModelBaseDefinition definition, bool addTextures = false)
    {
        var layeredModel = _layeredModel3DFactory.Build(definition, addTextures);
        var bounds = layeredModel.GetModel().Content.Bounds;

        var triangles = WpfTriangleExtractor.CreateTriangles(layeredModel.Children)
            .Select(triangle =>
            {
                var points = new[]
                {
                    new Point3D(triangle.Positions[0].X, triangle.Positions[0].Y, triangle.Positions[0].Z),
                    new Point3D(triangle.Positions[1].X, triangle.Positions[1].Y, triangle.Positions[1].Z),
                    new Point3D(triangle.Positions[2].X, triangle.Positions[2].Y, triangle.Positions[2].Z)
                };

                layeredModel.Transform(points);
                return new GameTriangle3(
                    new GamePoint3(points[0].X, points[0].Y, points[0].Z),
                    new GamePoint3(points[1].X, points[1].Y, points[1].Z),
                    new GamePoint3(points[2].X, points[2].Y, points[2].Z));
            })
            .ToList();

        foreach (var triangle in triangles)
        {
            _ = triangle.FaceNormal;
        }

        return new DomainCollisionGeometry
        {
            Source = layeredModel,
            Bounds = new GameBounds3(bounds.X, bounds.Y, bounds.Z, bounds.SizeX, bounds.SizeY, bounds.SizeZ),
            Triangles = triangles
        };
    }
}
