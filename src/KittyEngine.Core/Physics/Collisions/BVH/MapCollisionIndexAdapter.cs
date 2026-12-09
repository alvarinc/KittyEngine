using KittyEngine.Domain.Physics;

namespace KittyEngine.Core.Physics.Collisions.BVH;

public sealed class MapCollisionIndexAdapter : IMapCollisionIndex
{
    public MapCollisionIndexAdapter(BVHTreeNode<CollisionGeometry>? rootNode)
    {
        RootNode = rootNode;
    }

    public BVHTreeNode<CollisionGeometry>? RootNode { get; }
}
