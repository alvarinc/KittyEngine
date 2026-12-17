
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Application.Physics.Collisions.BVH;
using KittyEngine.Domain.Physics;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics
{
    public class PhysicsEngine : KittyEngine.Domain.Physics.IPhysicsEngine
    {
        private ICollisionManager _collisionManager;

        public PhysicsEngine(ICollisionManager collisionManager)
        {
            _collisionManager = collisionManager;
        }

        public bool UpdatePhysics(IEnumerable<IRigidBody> players, IMapCollisionIndex? mapCollisionIndex, double deltaTimeInMilliseconds)
        {
            ArgumentNullException.ThrowIfNull(players);

            var updated = false;
            double deltaTime = Math.Max(0, deltaTimeInMilliseconds) / 1000.0; // Convert milliseconds to seconds
            var zeroVector = GameVector3.Zero;
            var mapBvhTree = (mapCollisionIndex as KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter)?.RootNode;

            // Update physics here
            foreach (var player in players)
            {
                if (player.IsGrounded) 
                {
                    if (player.VerticalVelocity == 0 && player.Velocity == zeroVector)
                    {
                        continue;
                    }

                    if (player.VerticalVelocity == 0 && player.Velocity != zeroVector)
                    {
                        var groundCollisionParams = new CollisionDetectionParameters
                        {
                            RigidBody = player,
                            MoveDirection = new GameVector3(0, -1, 0),
                            MapBvhTree = mapBvhTree
                        };

                        var groundCollisionResult = _collisionManager.DetectCollisions(groundCollisionParams);

                        if (groundCollisionResult.HasCollision)
                        {
                            var points = _collisionManager.GetCollidedPoints(groundCollisionParams, groundCollisionResult);
                            var highestY = points.Count > 0 ? points.Max(x => x.Y) : groundCollisionParams.RigidBody.Position.Y;

                            player.Position = new GamePoint3(player.Position.X, highestY + .1, player.Position.Z);
                            player.Velocity = zeroVector;
                        }

                        player.IsGrounded = groundCollisionResult.HasCollision;
                        updated = true;
                    }

                    if (player.VerticalVelocity != 0)
                    {
                        player.IsGrounded = false;
                        updated = true;
                    }
                }

                if (!player.IsGrounded)
                {
                    // Apply gravity
                    player.VerticalVelocity += PhysicsConstants.Gravity * deltaTime;

                    if (player.Velocity != zeroVector)
                    {
                        player.Velocity *= .99;

                        if (player.Velocity.Length < .1)
                        {
                            player.Velocity = zeroVector;
                        }
                    }

                    // Clamp to terminal velocity
                    if (player.VerticalVelocity < PhysicsConstants.MaxFallSpeed)
                    {
                        player.VerticalVelocity = PhysicsConstants.MaxFallSpeed;
                    }

                    // Update vertical position
                    var verticalMove = new GameVector3(0, player.VerticalVelocity * deltaTime, 0);

                    // Perform collision detection for vertical movement
                    var collisionParams = new CollisionDetectionParameters
                    {
                        RigidBody = player,
                        MoveDirection = verticalMove + player.Velocity,
                            MapBvhTree = mapBvhTree
                    };
                    var collisionResult = _collisionManager.DetectCollisions(collisionParams);

                    if (collisionResult.HasCollision && player.VerticalVelocity > 0)
                    {
                        player.VerticalVelocity = PhysicsConstants.Gravity * deltaTime;
                        player.Velocity = zeroVector;
                    }
                    else if (collisionResult.HasCollision && player.VerticalVelocity < 0)
                    {
                        // Resolve collision: Set grounded state and stop vertical velocity
                        player.IsGrounded = true;
                        player.VerticalVelocity = 0;
                        player.Velocity = zeroVector;

                        var points = _collisionManager.GetCollidedPoints(collisionParams, collisionResult);
                        var highestY = points.Count > 0 ? points.Max(x => x.Y) : collisionParams.RigidBody.Position.Y;

                        // Adjust position to rest on the ground
                        player.Position = new GamePoint3(player.Position.X, highestY + .1, player.Position.Z);
                    }
                    else
                    {
                        // Update player's position
                        player.Position += verticalMove + player.Velocity;
                        player.IsGrounded = false;
                    }

                    updated = true;
                }
            }

            return updated;
        }
    }
}
