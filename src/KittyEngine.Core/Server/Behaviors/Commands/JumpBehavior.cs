using KittyEngine.Application.Server;
using KittyEngine.Application.Services.Logging;
using KittyEngine.Domain.Math;
using KittyEngine.Application.Physics;

namespace KittyEngine.Core.Server.Behaviors.Commands
{
    public class JumpBehavior : ServerBehavior
    {
        private ILogger _logger;

        public JumpBehavior(ILogger logger)
        {
            _logger = logger;
        }

        public override GameCommandResult OnCommandReceived(IServerCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return GameCommandResult.None;
            }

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

            var playerState = coreContext.GameState.Players[coreContext.Player.PeerId];
            if (!playerState.IsGrounded)
            {
                return results;
            }

            playerState.Velocity = direction;
            playerState.VerticalVelocity = 60;
            playerState.IsGrounded = false;

            _logger.Log(LogLevel.Info, $"[Server] Player {coreContext.Player.PeerId} : {playerState.Name} jump");

            results.StateUpdated = true;
            return results;
        }
    }
}
