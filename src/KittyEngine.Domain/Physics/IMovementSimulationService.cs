using KittyEngine.Domain.State;
using KittyEngine.Game.Math;

namespace KittyEngine.Domain.Physics;

public interface IMovementSimulationService
{
    GameVector3? ApplyMovement(IRigidBody player, GameVector3 direction, IMapCollisionIndex? mapCollisionIndex);
}
