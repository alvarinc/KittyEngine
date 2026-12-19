using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Physics;

public class BVHTreeNode<TModel3DReference>
{
    public GameBounds3 Bounds { get; set; }
    public GamePoint3 Center { get; set; }
    public TModel3DReference Model3D { get; set; }

    public BVHTreeNode<TModel3DReference> Left { get; set; }
    public BVHTreeNode<TModel3DReference> Right { get; set; }

    public BVHTreeNode()
    {
    }

    public BVHTreeNode(BVHTreeNodeInfos<TModel3DReference> infos)
    {
        Bounds = infos.Bounds;
        Model3D = infos.Model3D;
        Center = infos.Bounds.Center;
    }

    public List<BVHTreeNode<TModel3DReference>> GetIntersected(GameBounds3 rect)
    {
        var list = new List<BVHTreeNode<TModel3DReference>>();
        if (rect.IntersectsWith(Bounds))
        {
            if (Model3D != null)
            {
                list.Add(this);
            }
            else
            {
                if (Left != null)
                {
                    list.AddRange(Left.GetIntersected(rect));
                }

                if (Right != null)
                {
                    list.AddRange(Right.GetIntersected(rect));
                }
            }
        }

        return list;
    }
}
