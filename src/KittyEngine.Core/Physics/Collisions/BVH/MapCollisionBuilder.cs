using KittyEngine.Core.State;

namespace KittyEngine.Core.Physics.Collisions.BVH;

public sealed class MapCollisionBuilder : IMapCollisionBuilder
{
    private readonly ICollisionGeometryFactory _collisionGeometryFactory;

    public MapCollisionBuilder(ICollisionGeometryFactory collisionGeometryFactory)
    {
        _collisionGeometryFactory = collisionGeometryFactory;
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

        var leafNodeFactory = new DefaultCollisionGeometryLeafNodeFactory(_collisionGeometryFactory, volumes);
        gameState.MapBvhTree = new BVHTreeBuilder<CollisionGeometry>().Build(leafNodeFactory);
        return true;
    }
}
