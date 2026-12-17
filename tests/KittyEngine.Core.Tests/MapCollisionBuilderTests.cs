using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Application.Physics.Collisions.BVH;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Physics;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class MapCollisionBuilderTests
{
    [Fact]
    public void TryBuild_ReturnsFalseAndClearsTreeForEmptyMap()
    {
        var state = new KittyEngine.Domain.State.GameState
        {
            Map = new KittyEngine.Domain.Graphics.Models.Definitions.MapDefinition
            {
                Volumes = new List<KittyEngine.Domain.Graphics.Models.Definitions.VolumeDefinition>()
            }
        };
        var builder = new MapCollisionBuilder(new ThrowingCollisionGeometryFactory());

        var result = builder.TryBuild(state);

        Assert.False(result);
        Assert.Null(state.MapBvhTree);
    }

    [Fact]
    public void CoreCollisionGeometryFactory_AppliesVolumeRotationToTriangles()
    {
        var factory = new CoreCollisionGeometryFactory();
        var geometry = factory.Create(new VolumeDefinition
        {
            Position = new KittyEngine.Domain.Math.GamePoint3(0, 0, 0),
            RotationAxisY = 45,
            Metadata = new VolumeMetadata
            {
                XSize = 10,
                YSize = 4,
                ZSize = 10
            }
        });

        Assert.NotEmpty(geometry.Triangles);
        Assert.Contains(
            geometry.Triangles,
            t => Math.Abs(t.FaceNormal.X) > 0.1 && Math.Abs(t.FaceNormal.Z) > 0.1);
    }

    private sealed class ThrowingCollisionGeometryFactory : ICollisionGeometryFactory
    {
        public CollisionGeometry Create(ModelBaseDefinition definition, bool addTextures = false) =>
            throw new InvalidOperationException("No model should be built for an empty map.");
    }
}
