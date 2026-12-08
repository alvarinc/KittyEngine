using KittyEngine.Core.Graphics.Models.Builders;
using KittyEngine.Core.Physics.Collisions.BVH;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics.Collisions
{
    public class CollisionDetectionParameters
    {
        public BVHTreeNode<LayeredModel3D> MapBvhTree { get; set; }

        public IRigidBody RigidBody { get; set; }
        public GameVector3 MoveDirection { get; set; }
    }
}
