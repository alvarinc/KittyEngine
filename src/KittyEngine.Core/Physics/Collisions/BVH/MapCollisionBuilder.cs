using KittyEngine.Domain.Physics;
using KittyEngine.Core.Graphics.Models.Definitions;
namespace KittyEngine.Core.Physics.Collisions.BVH;

public sealed class MapCollisionBuilder : IMapCollisionBuilder
{
    private readonly ICollisionGeometryFactory _collisionGeometryFactory;

    public MapCollisionBuilder(ICollisionGeometryFactory collisionGeometryFactory)
    {
        _collisionGeometryFactory = collisionGeometryFactory;
    }

    public bool TryBuild(KittyEngine.Domain.State.GameState gameState)
    {
        ArgumentNullException.ThrowIfNull(gameState);

        var coreMap = MapDefinitionMapper.ToCoreMapDefinition(gameState.Map);

        var volumes = coreMap?.Volumes;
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
