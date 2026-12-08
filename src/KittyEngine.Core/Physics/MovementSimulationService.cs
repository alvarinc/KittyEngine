using KittyEngine.Core.Physics.Collisions;
using KittyEngine.Core.State;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics;

public sealed class MovementSimulationService : IMovementSimulationService
{
    private readonly ICollisionManager _collisionManager;

    public MovementSimulationService(ICollisionManager collisionManager)
    {
        _collisionManager = collisionManager;
    }

    public GameVector3? ApplyMovement(GameState gameState, PlayerState player, GameVector3 direction)
    {
        ArgumentNullException.ThrowIfNull(gameState);
        ArgumentNullException.ThrowIfNull(player);

        if (direction == GameVector3.Zero || !player.IsGrounded || gameState.MapBvhTree == null)
        {
            return null;
        }

        var parameters = new CollisionDetectionParameters
        {
            RigidBody = player,
            MoveDirection = direction,
            MapBvhTree = gameState.MapBvhTree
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

    private static GameVector3 Apply(PlayerState player, GameVector3 direction)
    {
        player.Position += direction;
        player.Velocity = direction;
        return direction;
    }
}
