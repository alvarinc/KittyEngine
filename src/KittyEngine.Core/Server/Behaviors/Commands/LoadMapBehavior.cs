using KittyEngine.Application.Server;
using KittyEngine.Core.Graphics.Assets.Maps;
using KittyEngine.Core.Graphics.Models.Definitions;
using KittyEngine.Core.Physics.Collisions.BVH;
using KittyEngine.Core.Services.Logging;
using KittyEngine.Domain.State;
namespace KittyEngine.Core.Server.Behaviors.Commands
{
    public class LoadMapBehavior : ServerBehavior
    {
        private ILogger _logger;
        private IMapBuilderFactory _mapBuilderFactory;
        private IMapCollisionBuilder _mapCollisionBuilder;

        public LoadMapBehavior(ILogger logger, IMapBuilderFactory mapBuilderFactory, IMapCollisionBuilder mapCollisionBuilder)
        {
            _logger = logger;
            _mapBuilderFactory = mapBuilderFactory;
            _mapCollisionBuilder = mapCollisionBuilder;
        }

        public override GameCommandResult OnCommandReceived(IServerCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return GameCommandResult.None;
            }

            if (input.Command != "loadmap")
            {
                return GameCommandResult.None;
            }

            var _mapName = input.Args["name"];

            if (coreContext.Player != null)
            {
                _logger.Log(LogLevel.Info, $"[Server] Loadmap can only be executed at server level.");
                return GameCommandResult.None;
            }

            var factory = _mapBuilderFactory.Get(_mapName);
            var maps = _mapBuilderFactory.GetMaps();
            coreContext.GameState.Map = MapDefinitionMapper.ToDomainMapDefinition(factory.CreateMap());

            _mapCollisionBuilder.TryBuild(coreContext.GameState);

            coreContext.GameState.Status = GameStatus.Created;
            _logger.Log(LogLevel.Info, $"[Server] Loaded map <{coreContext.GameState.Map.Name}>. {maps.Length} maps");

            return new GameCommandResult
            {
                StateUpdated = true,
                PeerInitializated = true,
            };
        }
    }
}
