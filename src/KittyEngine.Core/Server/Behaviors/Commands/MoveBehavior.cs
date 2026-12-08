using KittyEngine.Core.Physics;
using KittyEngine.Core.Services.Logging;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Server.Behaviors.Commands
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

        public override GameCommandResult OnCommandReceived(GameCommandContext context, GameCommandInput input)
        {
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
            var playerState = context.GameState.Players[context.Player.PeerId];
            if (!playerState.IsGrounded)
            {
                return GameCommandResult.None;
            }

            var appliedDirection = _movementSimulationService.ApplyMovement(context.GameState, playerState, gameDirection);
            var playerMoved = appliedDirection != null;

            if (playerMoved)
            {
                _logger.Log(LogLevel.Info, $"[Server] Player {context.Player.PeerId} : {playerState.Name} moved to: {playerState.Position}");
            }

            return new GameCommandResult { StateUpdated = playerMoved };
        }
    }
}
