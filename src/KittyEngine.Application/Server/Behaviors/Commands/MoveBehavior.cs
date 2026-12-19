using KittyEngine.Application.Server;
using KittyEngine.Domain.Physics;
using KittyEngine.Contracts.Services.Logging;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Server.Behaviors.Commands
{
    public class MoveBehavior : ServerBehavior
    {
        private ILogger _logger;
        private IMovementSimulationService _movementSimulationService;

        public MoveBehavior(ILogger logger, IMovementSimulationService movementSimulationService)
        {
            _logger = logger;
            _movementSimulationService = movementSimulationService;
        }

        public override GameCommandResult OnCommandReceived(IServerCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return GameCommandResult.None;
            }

            if (input.Command != GameCommandInput.Move && input.Command != GameCommandInput.Move3D)
            {
                return GameCommandResult.None;
            }

            if (!input.TryGetArgument("direction", out var directionValue) ||
                !GameVector3.TryParse(directionValue, out var gameDirection) ||
                gameDirection == GameVector3.Zero)
            {
                return GameCommandResult.None;
            }
            var playerState = coreContext.GameState.Players[coreContext.Player.PeerId];
            if (!playerState.IsGrounded)
            {
                return GameCommandResult.None;
            }

            var appliedDirection = _movementSimulationService.ApplyMovement(
                playerState,
                gameDirection,
                new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(coreContext.GameState.MapBvhTree));
            var playerMoved = appliedDirection != null;

            if (playerMoved)
            {
                _logger.Log(LogLevel.Info, $"[Server] Player {coreContext.Player.PeerId} : {playerState.Name} moved to: {playerState.Position}");
            }

            return new GameCommandResult { StateUpdated = playerMoved };
        }
    }
}
