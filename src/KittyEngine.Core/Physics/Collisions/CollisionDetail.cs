using KittyEngine.Domain.Geometry;

namespace KittyEngine.Core.Physics.Collisions
{
    public class CollisionDetail
    {
        public object CollidedObject { get; set; }
        public List<GameTriangle3> CollidedTriangles { get; set; }
    }
}
