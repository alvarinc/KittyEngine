using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Application.Physics.Collisions.BVH;
using KittyEngine.Domain.Physics;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics;

public sealed class MovementSimulationService : KittyEngine.Domain.Physics.IMovementSimulationService
{
    private readonly ICollisionManager _collisionManager;

    public MovementSimulationService(ICollisionManager collisionManager)
    {
        _collisionManager = collisionManager;
    }

    public GameVector3? ApplyMovement(IRigidBody player, GameVector3 direction, IMapCollisionIndex? mapCollisionIndex)
    {
        ArgumentNullException.ThrowIfNull(player);

        var mapBvhTree = (mapCollisionIndex as KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter)?.RootNode;

        if (direction == GameVector3.Zero || !player.IsGrounded || mapBvhTree == null)
        {
            return null;
        }

        var parameters = new CollisionDetectionParameters
        {
            RigidBody = player,
            MoveDirection = direction,
            MapBvhTree = mapBvhTree
        };

        var collisionResult = _collisionManager.DetectCollisions(parameters);
        if (!collisionResult.HasCollision)
        {
            return Apply(player, direction);
        }

        var stairResult = _collisionManager.ComputeStairClimbing(parameters, collisionResult);
        if (stairResult.CanClimbStairs)
        {
            return Apply(player, stairResult.Direction);
        }

        var wallResult = _collisionManager.ComputeWallSliding(parameters, collisionResult);
        return wallResult.CanWallSlide ? Apply(player, wallResult.Direction) : null;
    }

    private static GameVector3 Apply(IRigidBody player, GameVector3 direction)
    {
        player.Position += direction;
        player.Velocity = direction;
        return direction;
    }
}
