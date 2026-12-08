using KittyEngine.Core.State;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics;

public interface IMovementSimulationService
{
    GameVector3? ApplyMovement(GameState gameState, PlayerState player, GameVector3 direction);
}
