using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics.Collisions
{
    public class CollisionResult
    {
        public bool HasCollision => Collisions.Count > 0;
        public List<CollisionDetail> Collisions { get; set; } = new List<CollisionDetail>();
        public bool NearestMoveComputed { get; set; }
        public GameVector3 NearestMove { get; set; }
    }
}
