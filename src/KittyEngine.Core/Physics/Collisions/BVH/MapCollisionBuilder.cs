using KittyEngine.Core.Graphics.Models.Builders;
using KittyEngine.Core.State;
using KittyEngine.Core.Graphics;

namespace KittyEngine.Core.Physics.Collisions.BVH;

public sealed class MapCollisionBuilder : IMapCollisionBuilder
{
    private readonly ILayeredModel3DFactory _layeredModel3DFactory;

    public MapCollisionBuilder(ILayeredModel3DFactory layeredModel3DFactory)
    {
        _layeredModel3DFactory = layeredModel3DFactory;
    }

    public bool TryBuild(GameState gameState)
    {
        ArgumentNullException.ThrowIfNull(gameState);

        var volumes = gameState.Map?.Volumes;
        if (volumes == null || volumes.Count == 0)
        {
            gameState.MapBvhTree = null;
            return false;
        }

        var leafNodeFactory = new DefaultBVHLeafNodeFactory(_layeredModel3DFactory, volumes);
        gameState.MapBvhTree = new BVHTreeBuilder<LayeredModel3D>().Build(leafNodeFactory);
        return true;
    }
}
