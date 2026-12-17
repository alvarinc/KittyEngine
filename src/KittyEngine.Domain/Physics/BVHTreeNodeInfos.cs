using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Physics;

public class BVHTreeNodeInfos<TModel3DReference>
{
    public GameBounds3 Bounds { get; set; }
    public TModel3DReference Model3D { get; set; }
}
