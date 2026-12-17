using KittyEngine.Application.Client;
using KittyEngine.Application.Server;
using KittyEngine.Application.Physics.Collisions.BVH;
using KittyEngine.Application.Services.Logging;
using KittyEngine.Domain.State;
using Microsoft.AspNetCore.JsonPatch;
using Newtonsoft.Json;

namespace KittyEngine.Core.Client.Behaviors.Commands
{
    internal class SynchronizeBehavior : ClientBehavior
    {
        private ILogger _logger;
        private IMapCollisionBuilder _mapCollisionBuilder;

        public SynchronizeBehavior(ILogger logger, IMapCollisionBuilder mapCollisionBuilder)
        {
            _logger = logger;
            _mapCollisionBuilder = mapCollisionBuilder;

        }
        public override void OnCommandReceived(IClientCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return;
            }

            if (input.Command != "sync")
            {
                return;
            }

            if (!input.TryGetArgument("entity", out var entity) ||
                !input.TryGetArgument("mode", out var mode) ||
                !input.TryGetArgument("value", out var value) ||
                entity != "gamestate")
            {
                _logger.Log(LogLevel.Warn, "[Client] Ignored invalid synchronization command.");
                return;
            }

            try
            {
                if (mode == "full")
                {
                    var gameState = JsonConvert.DeserializeObject<GameState>(value);
                    if (gameState == null)
                    {
                        _logger.Log(LogLevel.Warn, "[Client] Ignored empty full synchronization state.");
                        return;
                    }

                    coreContext.AuthoritativeGameState = gameState;
                    coreContext.State.AuthoritativeGameState = gameState;
                    coreContext.StateUpdated = true;
                }
                else if (mode == "patch")
                {
                    if (coreContext.AuthoritativeGameState == null)
                    {
                        _logger.Log(LogLevel.Warn, "[Client] Ignored patch synchronization without an authoritative game state.");
                        return;
                    }

                    var jsonPatch = JsonConvert.DeserializeObject<JsonPatchDocument>(value);
                    if (jsonPatch == null)
                    {
                        _logger.Log(LogLevel.Warn, "[Client] Ignored empty synchronization patch.");
                        return;
                    }

                    var patchError = false;
                    jsonPatch.ApplyTo(coreContext.AuthoritativeGameState, error =>
                    {
                        patchError = true;
                        _logger.Log(LogLevel.Error, $"[Client] Synchronization patch failed: {error.ErrorMessage}");
                    });

                    if (patchError)
                    {
                        return;
                    }

                    coreContext.State.AuthoritativeGameState = coreContext.AuthoritativeGameState;
                    coreContext.StateUpdated = true;
                }
                else
                {
                    _logger.Log(LogLevel.Warn, $"[Client] Ignored unknown synchronization mode: {mode}");
                    return;
                }
            }
            catch (Exception exception)
            {
                _logger.Log(LogLevel.Error, $"[Client] Synchronization failed: {exception.Message}");
                return;
            }

            var connectedUserGuid = coreContext.State.ConnectedUser?.Guid;
            if (string.IsNullOrWhiteSpace(connectedUserGuid))
            {
                _logger.Log(LogLevel.Info, "[Client] Synchronization applied. No connected user yet.");
                return;
            }

            var player = coreContext.AuthoritativeGameState?.Players.Values.FirstOrDefault(x => x.Guid == connectedUserGuid);
            if (player != null)
            {
                _logger.Log(LogLevel.Info, $"[Client] {player.PeerId} ({player.Name}) : Position: {player.Position.X}, {player.Position.Y}, {player.Position.Z}");
            }
            else
            {
                _logger.Log(LogLevel.Info, $"[Client] Connected. No position yet.");
            }
        }
    }
}
