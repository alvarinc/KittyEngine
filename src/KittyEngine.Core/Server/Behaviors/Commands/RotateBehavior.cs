using KittyEngine.Core.Services.Logging;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Server.Behaviors.Commands
{
    internal class RotateBehavior : ServerBehavior
    {
        private ILogger _logger;

        public RotateBehavior(ILogger logger)
        {
            _logger = logger;
        }

        public override GameCommandResult OnCommandReceived(GameCommandContext context, GameCommandInput input)
        {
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

            var playerState = context.GameState.Players[context.Player.PeerId];

            playerState.LookDirection = direction.Normalize();

            _logger.Log(LogLevel.Info, $"[Server] Player {context.Player.PeerId} : {playerState.Name} look to: {playerState.LookDirection}");

            return new GameCommandResult { StateUpdated = true };
        }
    }
}
