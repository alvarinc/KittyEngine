using KittyEngine.Domain.State;

namespace KittyEngine.Domain.Physics;

public interface IPhysicsEngine
{
    bool UpdatePhysics(IEnumerable<IRigidBody> players, IMapCollisionIndex? mapCollisionIndex, double deltaTimeInMilliseconds);
}
