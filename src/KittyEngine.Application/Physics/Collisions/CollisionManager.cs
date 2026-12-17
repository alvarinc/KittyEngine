using KittyEngine.Application.Physics.Collisions.SAT;
using KittyEngine.Application.Services.Logging;
using KittyEngine.Domain.Geometry;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics.Collisions
{
    public class CollisionManager : ICollisionManager
    {
        private ILogger _logger;

        public CollisionManager(ILogger logger)
        {
            _logger = logger;
        }

        public CollisionResult DetectCollisions(CollisionDetectionParameters parameters)
        {
            var result = new CollisionResult();

            // Broad Phase : AABB collision with BVH Tree
            var movedBodyRect3D = parameters.RigidBody.GetBounds(parameters.RigidBody.Position + parameters.MoveDirection);
            var collidedObjects = parameters.MapBvhTree.GetIntersected(movedBodyRect3D);

            if (!collidedObjects.Any())
            {
                return result;
            }

            // Near Phase : Separate Axis Theorem
            var manager = new SATCollisionManager();
            var movedBodyTriangles = CreateTriangles(movedBodyRect3D);

            var objectCounter = 0;
            foreach (var obj in collidedObjects)
            {
                objectCounter++;
                var collidedObjectTriangles = obj.Model3D.Triangles.ToList();
                var collisionResults = manager.DetectCollisionsWithInfos(movedBodyTriangles, collidedObjectTriangles);

                if (collisionResults.HasIntersect)
                {
                    result.Collisions.Add(new CollisionDetail
                    {
                        CollidedTriangles = collisionResults.Intersections,
                        CollidedObject = obj.Model3D.Source
                    });
                }
            }

            return result;
        }

        public List<GamePoint3> GetCollidedPoints(CollisionDetectionParameters parameters, CollisionResult collisionResult)
        {
            var collidedTriangles = collisionResult.Collisions.SelectMany(x => x.CollidedTriangles).ToList();
            var movedBodyRect3D = parameters.RigidBody.GetBounds(parameters.RigidBody.Position + parameters.MoveDirection);

            var intersectionPoints = GameIntersections.GetIntersectionPoints(movedBodyRect3D, collidedTriangles);
            var insideVertices = GameIntersections.GetVerticesInside(movedBodyRect3D, collidedTriangles);
            var points = intersectionPoints.Union(insideVertices)
                .Distinct()
                .ToList();

            return points;
        }

        public StairClimbingResult ComputeStairClimbing(CollisionDetectionParameters parameters, CollisionResult collisionResult)
        {
            var maxStairHeight = 2;

            var result = new StairClimbingResult();
            var points = GetCollidedPoints(parameters, collisionResult);
            var highestY = points.Count > 0 ? points.Max(x => x.Y) : parameters.RigidBody.Position.Y;

            var heightDifference = highestY - parameters.RigidBody.Position.Y;

            if (heightDifference > 0 && heightDifference <= maxStairHeight)
            {
                // Adjust move direction to simulate climbing
                var adjustedDirection = parameters.MoveDirection + new GameVector3(0, heightDifference + .1, 0);

                // Check if the adjusted move is free of collisions
                var adjustedMoveParameters = new CollisionDetectionParameters
                {
                    MapBvhTree = parameters.MapBvhTree,
                    RigidBody = parameters.RigidBody,
                    MoveDirection = adjustedDirection
                };

                var adjustedMoveResult = DetectCollisions(adjustedMoveParameters);

                if (!adjustedMoveResult.HasCollision)
                {
                    result.CanClimbStairs = true;
                    result.Direction = adjustedDirection;
                    return result;
                }
            }

            return result;
        }

        public WallSlidingResult ComputeWallSliding(CollisionDetectionParameters parameters, CollisionResult collisionResult)
        {
            var collidedTriangles = collisionResult.Collisions.SelectMany(x => x.CollidedTriangles).ToList();
            var slidableTriangles = collidedTriangles.Where(x => IsSlidableTriangle(x, parameters.MoveDirection));
            var alternateSlidingDirection1 = parameters.MoveDirection;
            var alternateSlidingDirection2 = parameters.MoveDirection;
            foreach (var triangle in slidableTriangles)
            {
                var normal = triangle.FaceNormal;
                alternateSlidingDirection1 = alternateSlidingDirection1 - alternateSlidingDirection1.Dot(normal) * normal;

                if (alternateSlidingDirection2 == parameters.MoveDirection)
                {
                    alternateSlidingDirection2 = alternateSlidingDirection1;
                }
            }

            var result = CanWallSlide(parameters, alternateSlidingDirection1);
            if (!result.CanWallSlide)
            {
                result = CanWallSlide(parameters, alternateSlidingDirection2);
            }

            return result;
        }

        private WallSlidingResult CanWallSlide(CollisionDetectionParameters parameters, GameVector3 alternateSlidingDirection1)
        {
            var result = new WallSlidingResult();
            var slidingAngle = GameVector3.AngleBetween(parameters.MoveDirection, alternateSlidingDirection1);
            if (alternateSlidingDirection1 != parameters.MoveDirection && slidingAngle <= 90)
            {
                var nearestMoveParameters = new CollisionDetectionParameters
                {
                    MapBvhTree = parameters.MapBvhTree,
                    RigidBody = parameters.RigidBody,
                    MoveDirection = alternateSlidingDirection1
                };

                var nearestMoveResult = DetectCollisions(nearestMoveParameters);

                if (!nearestMoveResult.HasCollision)
                {
                    result.CanWallSlide = true;
                    result.Direction = alternateSlidingDirection1;
                }
            }

            return result;
        }

        private bool IsSlidableTriangle(GameTriangle3 triangle, GameVector3 moveDirection)
        {
            var collisionAngle = Math.Round(GameVector3.AngleBetween(triangle.FaceNormal, moveDirection));
            return collisionAngle < 90;
        }

        private static List<GameTriangle3> CreateTriangles(GameBounds3 rect)
        {
            var p0 = new GamePoint3(rect.X, rect.Y, rect.Z);
            var p1 = new GamePoint3(rect.X + rect.Width, rect.Y, rect.Z);
            var p2 = new GamePoint3(rect.X + rect.Width, rect.Y, rect.Z + rect.Depth);
            var p3 = new GamePoint3(rect.X, rect.Y, rect.Z + rect.Depth);
            var p4 = new GamePoint3(rect.X, rect.Y + rect.Height, rect.Z);
            var p5 = new GamePoint3(rect.X + rect.Width, rect.Y + rect.Height, rect.Z);
            var p6 = new GamePoint3(rect.X + rect.Width, rect.Y + rect.Height, rect.Z + rect.Depth);
            var p7 = new GamePoint3(rect.X, rect.Y + rect.Height, rect.Z + rect.Depth);

            return
            [
                new GameTriangle3(p3, p2, p6),
                new GameTriangle3(p3, p6, p7),
                new GameTriangle3(p2, p1, p5),
                new GameTriangle3(p2, p5, p6),
                new GameTriangle3(p1, p0, p4),
                new GameTriangle3(p1, p4, p5),
                new GameTriangle3(p0, p3, p7),
                new GameTriangle3(p0, p7, p4),
                new GameTriangle3(p7, p6, p5),
                new GameTriangle3(p7, p5, p4),
                new GameTriangle3(p2, p3, p0),
                new GameTriangle3(p2, p0, p1)
            ];
        }

    }
}
