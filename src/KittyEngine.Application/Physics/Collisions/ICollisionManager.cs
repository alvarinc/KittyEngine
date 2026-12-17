
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics.Collisions
{
    public interface ICollisionManager
    {
        CollisionResult DetectCollisions(CollisionDetectionParameters parameters);

        StairClimbingResult ComputeStairClimbing(CollisionDetectionParameters parameters, CollisionResult collisionResult);

        WallSlidingResult ComputeWallSliding(CollisionDetectionParameters parameters, CollisionResult collisionResult);

        List<GamePoint3> GetCollidedPoints(CollisionDetectionParameters parameters, CollisionResult collisionResult);
    }
}
