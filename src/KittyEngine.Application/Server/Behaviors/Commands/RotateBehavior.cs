using KittyEngine.Application.Server;
using KittyEngine.Contracts.Services.Logging;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Server.Behaviors.Commands
{
    internal class RotateBehavior : ServerBehavior
    {
        private ILogger _logger;

        public RotateBehavior(ILogger logger)
        {
            _logger = logger;
        }

        public override GameCommandResult OnCommandReceived(IServerCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return GameCommandResult.None;
            }

            if (input.Command != GameCommandInput.Rotate3D)
            {
                return GameCommandResult.None;
            }

            if (!input.TryGetArgument("direction", out var directionValue) ||
                !GameVector3.TryParse(directionValue, out var direction) ||
                direction == GameVector3.Zero)
            {
                return GameCommandResult.None;
            }

            var playerState = coreContext.GameState.Players[coreContext.Player.PeerId];

            playerState.LookDirection = direction.Normalize();

            _logger.Log(LogLevel.Info, $"[Server] Player {coreContext.Player.PeerId} : {playerState.Name} look to: {playerState.LookDirection}");

            return new GameCommandResult { StateUpdated = true };
        }
    }
}
