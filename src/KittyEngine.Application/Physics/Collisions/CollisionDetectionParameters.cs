using KittyEngine.Domain.Physics;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics.Collisions
{
    public class CollisionDetectionParameters
    {
        public BVHTreeNode<CollisionGeometry> MapBvhTree { get; set; }

        public IRigidBody RigidBody { get; set; }
        public GameVector3 MoveDirection { get; set; }
    }
}
