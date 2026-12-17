using KittyEngine.Domain.Geometry;

namespace KittyEngine.Core.Physics.Collisions.SAT
{
    public class SATCollisionResult
    {
        public bool HasIntersect => Intersections.Any();
        public List<GameTriangle3> Intersections { get; set; } = new List<GameTriangle3>();
    }
}
