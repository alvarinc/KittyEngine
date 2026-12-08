using KittyEngine.Core.Services.Logging;
using KittyEngine.Game.Math;
using KittyEngine.Core.Physics;

namespace KittyEngine.Core.Server.Behaviors.Commands
{
    public class JumpBehavior : ServerBehavior
    {
        private ILogger _logger;

        public JumpBehavior(ILogger logger)
        {
            _logger = logger;
        }

        public override GameCommandResult OnCommandReceived(GameCommandContext context, GameCommandInput input)
        {
            var results = new GameCommandResult();

            if (input.Command != GameCommandInput.Jump)
            {
                return results;
            }

            if (!input.TryGetArgument("direction", out var directionValue) ||
                !GameVector3.TryParse(directionValue, out var direction))
            {
                return results;
            }

            var playerState = context.GameState.Players[context.Player.PeerId];
            if (!playerState.IsGrounded)
            {
                return results;
            }

            playerState.Velocity = direction;
            playerState.VerticalVelocity = 60;
            playerState.IsGrounded = false;

            _logger.Log(LogLevel.Info, $"[Server] Player {context.Player.PeerId} : {playerState.Name} jump");

            results.StateUpdated = true;
            return results;
        }
    }
}
