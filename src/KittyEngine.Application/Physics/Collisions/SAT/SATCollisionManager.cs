using KittyEngine.Domain.Geometry;

namespace KittyEngine.Application.Physics.Collisions.SAT
{
    public class SATCollisionManager
    {
        public SATCollisionResult DetectCollisionsWithInfos(List<GameTriangle3> a, List<GameTriangle3> b)
        {
            var results = new SATCollisionResult();
            var trianglesA = a.ToArray();

            foreach (var triangleB in b)
            {
                if (GameSatCollision.Intersects(trianglesA, new[] { triangleB }))
                {
                    results.Intersections.Add(triangleB);
                }
            }

            return results;
        }

        public bool DetectCollisions(List<GameTriangle3> a, List<GameTriangle3> b)
        {
            var trianglesA = a.ToArray();
            var trianglesB = b.ToArray();
            return GameSatCollision.Intersects(trianglesA, trianglesB);
        }
    }
}
