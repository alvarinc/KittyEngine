using KittyEngine.Core.Server;
using KittyEngine.Core.Physics.Collisions.BVH;
using KittyEngine.Core.Services.Logging;
using KittyEngine.Core.State;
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
        public override void OnCommandReceived(GameCommandContext context, GameCommandInput input)
        {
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

                    context.State.AuthoritativeGameState = gameState;
                    context.StateUpdated = true;
                }
                else if (mode == "patch")
                {
                    if (context.State.AuthoritativeGameState == null)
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
                    jsonPatch.ApplyTo(context.State.AuthoritativeGameState, error =>
                    {
                        patchError = true;
                        _logger.Log(LogLevel.Error, $"[Client] Synchronization patch failed: {error.ErrorMessage}");
                    });

                    if (patchError)
                    {
                        return;
                    }

                    context.StateUpdated = true;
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

            var player = context.State.AuthoritativeGameState?.Players.Values.FirstOrDefault(x => x.Guid == context.State.ConnectedUser.Guid);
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
