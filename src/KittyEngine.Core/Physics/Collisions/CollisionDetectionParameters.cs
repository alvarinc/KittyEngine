using KittyEngine.Domain.Physics;
using KittyEngine.Domain.State;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics.Collisions
{
    public class CollisionDetectionParameters
    {
        public BVHTreeNode<CollisionGeometry> MapBvhTree { get; set; }

        public IRigidBody RigidBody { get; set; }
        public GameVector3 MoveDirection { get; set; }
    }
}
