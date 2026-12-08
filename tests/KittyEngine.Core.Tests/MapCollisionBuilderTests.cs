using KittyEngine.Core.Graphics;
using KittyEngine.Core.Graphics.Models.Builders;
using KittyEngine.Core.Graphics.Models.Definitions;
using KittyEngine.Core.Physics.Collisions.BVH;
using KittyEngine.Core.State;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class MapCollisionBuilderTests
{
    [Fact]
    public void TryBuild_ReturnsFalseAndClearsTreeForEmptyMap()
    {
        var state = new GameState
        {
            Map = new MapDefinition { Volumes = new List<VolumeDefinition>() }
        };
        var builder = new MapCollisionBuilder(new ThrowingModelFactory());

        var result = builder.TryBuild(state);

        Assert.False(result);
        Assert.Null(state.MapBvhTree);
    }

    private sealed class ThrowingModelFactory : ILayeredModel3DFactory
    {
        public LayeredModel3D Build(ModelBaseDefinition definition, bool addTextures = true, System.Windows.Media.Media3D.Transform3D transform = null) =>
            throw new InvalidOperationException("No model should be built for an empty map.");
    }
}
