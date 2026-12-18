using KittyEngine.Application.Server;
using KittyEngine.Contracts.Services.Logging;

namespace KittyEngine.Application.Server.Behaviors.Commands
{
    internal class ExitBehavior : ServerBehavior
    {
        private ILogger _logger;

        public ExitBehavior(ILogger logger)
        {
            _logger = logger;
        }

        public override GameCommandResult OnCommandReceived(IServerCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return GameCommandResult.None;
            }

            if (input.Command != GameCommandInput.Exit)
            {
                return GameCommandResult.None;
            }

            _logger.Log(LogLevel.Info, $"[Server] Player {coreContext.Player.PeerId} : {coreContext.Player.Name} requested to stop. Remove from game.");
            coreContext.GameState.Players.Remove(coreContext.Player.PeerId);

            return new GameCommandResult
            {
                StateUpdated = true,
                PeerInitializated = false,
            };
        }
    }
}
