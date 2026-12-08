using KittyEngine.Core.Services.Logging;
using KittyEngine.Core.State;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Server.Behaviors.Commands
{
    public class JoinBehavior : ServerBehavior
    {
        private ILogger _logger;

        public JoinBehavior(ILogger logger)
        {
            _logger = logger;
        }

        public override GameCommandResult OnCommandReceived(GameCommandContext context, GameCommandInput input)
        {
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

            var player = context.Player;
            player.Guid = guid;
            player.Name = name;

            var playerState = new PlayerState(player.PeerId);
            playerState.Name = player.Name;
            playerState.Guid = player.Guid;
            playerState.IsGrounded = true;
            playerState.Position = new GamePoint3(
                context.GameState.Map.PlayerPosition.X,
                context.GameState.Map.PlayerPosition.Y,
                context.GameState.Map.PlayerPosition.Z);
            playerState.LookDirection = new GameVector3(
                context.GameState.Map.PlayerLookDirection.X,
                context.GameState.Map.PlayerLookDirection.Y,
                context.GameState.Map.PlayerLookDirection.Z);

            context.GameState.Players[player.PeerId] = playerState;

            _logger.Log(LogLevel.Info, $"[Server] Player {player.PeerId} : {player.Name} joined the game");

            var command = new GameCommandInput("joined")
              .WithArgument("guid", player.Guid)
              .WithArgument("name", player.Name);

            context.SendMessage(player.PeerId, command);

            return new GameCommandResult
            {
                StateUpdated = true,
                PeerInitializated = true,
            };
        }
    }
}
