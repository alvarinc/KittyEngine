using KittyEngine.Core.Graphics.Models.Definitions;

namespace KittyEngine.Core.Physics.Collisions;

public interface ICollisionGeometryFactory
{
    CollisionGeometry Create(ModelBaseDefinition definition, bool addTextures = false);
}
