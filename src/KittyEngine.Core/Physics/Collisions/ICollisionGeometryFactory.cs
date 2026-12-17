using KittyEngine.Domain.Graphics.Models.Definitions;
using DomainCollisionGeometry = KittyEngine.Domain.Physics.CollisionGeometry;
namespace KittyEngine.Core.Physics.Collisions;

public interface ICollisionGeometryFactory
{
    DomainCollisionGeometry Create(ModelBaseDefinition definition, bool addTextures = false);
}
