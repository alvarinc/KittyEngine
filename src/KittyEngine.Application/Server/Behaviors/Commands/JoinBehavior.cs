using KittyEngine.Application.Server;
using KittyEngine.Contracts.Services.Logging;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Server.Behaviors.Commands
{
    public class JoinBehavior : ServerBehavior
    {
        private ILogger _logger;

        public JoinBehavior(ILogger logger)
        {
            _logger = logger;
        }

        public override GameCommandResult OnCommandReceived(IServerCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return GameCommandResult.None;
            }

            if (input.Command != GameCommandInput.Join)
            {
                return GameCommandResult.None;
            }

            if (!input.TryGetArgument("guid", out var guid) ||
                !input.TryGetArgument("name", out var name) ||
                string.IsNullOrWhiteSpace(guid) ||
                string.IsNullOrWhiteSpace(name))
            {
                return GameCommandResult.None;
            }

            var player = coreContext.Player;
            player.Guid = guid;
            player.Name = name;

            var playerState = new PlayerState(player.PeerId);
            playerState.Name = player.Name;
            playerState.Guid = player.Guid;
            playerState.IsGrounded = true;
            playerState.Position = new GamePoint3(
                coreContext.GameState.Map.PlayerPosition.X,
                coreContext.GameState.Map.PlayerPosition.Y,
                coreContext.GameState.Map.PlayerPosition.Z);
            playerState.LookDirection = new GameVector3(
                coreContext.GameState.Map.PlayerLookDirection.X,
                coreContext.GameState.Map.PlayerLookDirection.Y,
                coreContext.GameState.Map.PlayerLookDirection.Z);

            coreContext.GameState.Players[player.PeerId] = playerState;

            _logger.Log(LogLevel.Info, $"[Server] Player {player.PeerId} : {player.Name} joined the game");

            var command = new GameCommandInput("joined")
              .WithArgument("guid", player.Guid)
              .WithArgument("name", player.Name);

            coreContext.SendMessage(player.PeerId, command);

            return new GameCommandResult
            {
                StateUpdated = true,
                PeerInitializated = true,
            };
        }
    }
}
