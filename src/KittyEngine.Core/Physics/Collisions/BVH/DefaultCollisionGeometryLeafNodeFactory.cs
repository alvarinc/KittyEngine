using KittyEngine.Core.Graphics.Models.Definitions;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics.Collisions.BVH;

public sealed class DefaultCollisionGeometryLeafNodeFactory : IBVHLeafNodeFactory<CollisionGeometry>
{
    private readonly ICollisionGeometryFactory _collisionGeometryFactory;
    private readonly IEnumerable<ModelBaseDefinition> _objectDefinitions;

    public DefaultCollisionGeometryLeafNodeFactory(ICollisionGeometryFactory collisionGeometryFactory, IEnumerable<ModelBaseDefinition> objectDefinitions)
    {
        _collisionGeometryFactory = collisionGeometryFactory;
        _objectDefinitions = objectDefinitions;
    }

    public IEnumerable<BVHTreeNodeInfos<CollisionGeometry>> CreateLeafNodes()
    {
        foreach (var definition in _objectDefinitions)
        {
            var geometry = _collisionGeometryFactory.Create(definition, false);
            yield return new BVHTreeNodeInfos<CollisionGeometry>
            {
                Model3D = geometry,
                Bounds = new GameBounds3(
                    geometry.Bounds.X,
                    geometry.Bounds.Y,
                    geometry.Bounds.Z,
                    geometry.Bounds.Width,
                    geometry.Bounds.Height,
                    geometry.Bounds.Depth)
            };
        }
    }
}
