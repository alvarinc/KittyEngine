using KittyEngine.Domain.Physics;

namespace KittyEngine.Application.Physics.Collisions.BVH;

public sealed class MapCollisionIndexAdapter : IMapCollisionIndex
{
    public MapCollisionIndexAdapter(BVHTreeNode<CollisionGeometry>? rootNode)
    {
        RootNode = rootNode;
    }

    public BVHTreeNode<CollisionGeometry>? RootNode { get; }
}
