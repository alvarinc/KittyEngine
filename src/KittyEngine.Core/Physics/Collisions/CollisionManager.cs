using KittyEngine.Core.Physics.Collisions.SAT;
using KittyEngine.Core.Graphics;
using System.Windows.Media.Media3D;
using KittyEngine.Core.Graphics.Models.Builders;
using KittyEngine.Core.Services.Logging;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics.Collisions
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
            var movedBodyTriangles = Triangle3DHelper.CreateTriangles(movedBodyRect3D);

            var moveDirection = ToMediaVector(parameters.MoveDirection);
            moveDirection.Normalize();

            var objectCounter = 0;
            foreach (var obj in collidedObjects)
            {
                objectCounter++;
                var collidedObjectTriangles = CreateTrianglesAndTransform(obj.Model3D);
                var collisionResults = manager.DetectCollisionsWithInfos(movedBodyTriangles, collidedObjectTriangles);

                if (collisionResults.HasIntersect)
                {
                    result.Collisions.Add(new CollisionDetail
                    {
                        CollidedTriangles = collisionResults.Intersections,
                        CollidedObject = obj.Model3D
                    });
                }
            }

            return result;
        }

        public List<GamePoint3> GetCollidedPoints(CollisionDetectionParameters parameters, CollisionResult collisionResult)
        {
            var collidedTriangles = collisionResult.Collisions.SelectMany(x => x.CollidedTriangles).ToList();
            var movedBodyRect3D = parameters.RigidBody.GetBounds(parameters.RigidBody.Position + parameters.MoveDirection);

            var mediaBounds = ToMediaBounds(movedBodyRect3D);
            var intersectionPoints = Intersections.GetIntersectionPoints(mediaBounds, collidedTriangles);
            var insideVertices = Intersections.GetVerticesInsideRect3D(mediaBounds, collidedTriangles);
            var points = intersectionPoints.Union(insideVertices)
                .Distinct()
                .Select(point => new GamePoint3(point.X, point.Y, point.Z))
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
                var normal = new GameVector3(triangle.FaceNormal.X, triangle.FaceNormal.Y, triangle.FaceNormal.Z);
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

        private bool IsSlidableTriangle(Triangle3D triangle, GameVector3 moveDirection)
        {
            var normal = new GameVector3(triangle.FaceNormal.X, triangle.FaceNormal.Y, triangle.FaceNormal.Z);
            var collisionAngle = Math.Round(GameVector3.AngleBetween(normal, moveDirection));
            return collisionAngle < 90;
        }

        private static Vector3D ToMediaVector(GameVector3 vector) =>
            new(vector.X, vector.Y, vector.Z);

        private static Rect3D ToMediaBounds(GameBounds3 bounds) =>
            new(bounds.X, bounds.Y, bounds.Z, bounds.Width, bounds.Height, bounds.Depth);

        private List<Triangle3D> CreateTrianglesAndTransform(LayeredModel3D model)
        {
            var objectTriangles = Triangle3DHelper.CreateTriangles(model.Children);
            foreach (var triangle in objectTriangles)
            {
                model.Transform(triangle.Positions);
                triangle.ComputeNormalAndEdges();
            }

            return objectTriangles;
        }
    }
}
