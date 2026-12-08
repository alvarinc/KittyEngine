using KittyEngine.Core.State;

namespace KittyEngine.Core.Physics.Collisions.BVH;

public interface IMapCollisionBuilder
{
    bool TryBuild(GameState gameState);
}
