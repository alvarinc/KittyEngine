namespace KittyEngine.Core.Physics.Collisions.BVH;

public interface IMapCollisionBuilder
{
    bool TryBuild(KittyEngine.Domain.State.GameState gameState);
}
