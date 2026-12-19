using KittyEngine.Application.Graphics.Assets;
using KittyEngine.Application.Graphics.Assets.Maps;
using KittyEngine.Application.Physics;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Application.Physics.Collisions.BVH;
using KittyEngine.Application.Server;
using KittyEngine.Application.Server.Behaviors;
using KittyEngine.Contracts.Composition;
using KittyEngine.Contracts.Services.Configuration;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Contracts.Services.Logging;
using KittyEngine.Contracts.Synchronization;
using KittyEngine.Domain.Physics;
using KittyEngine.Infrastructure.Services.Configuration;
using KittyEngine.Infrastructure.Services.Logging;
using KittyEngine.Infrastructure.Services.Logging.Conenctors;
using KittyEngine.Infrastructure.Synchronization;

namespace KittyEngine.Infrastructure.Server.Behaviors.Compositions
{
    public class RegisterServicesBehavior : CompositionBehavior
    {
        public override void OnStartup(IServiceContainer container)
        {
            // IoC
            container.Register<IServiceContainer>(ServiceBehavior.Scoped, () => container);

            // Configuration
            container.Register<IConfigurationService, ConfigurationService>(ServiceBehavior.Scoped);

            // Logging
            var logManager = new LoggerManager();
            logManager.AddConnector(new ConsoleConnector());
            logManager.AddConnector(new SerilogConnector());
            container.Register<ILoggerManager>(ServiceBehavior.Scoped, () => logManager);
            container.Register<ILogger, Logger>(ServiceBehavior.Scoped);

            // Physics
            container.Register<IPhysicsEngine, PhysicsEngine>(ServiceBehavior.Scoped);

            // State
            container.Register<KittyEngine.Application.State.ServerState>(ServiceBehavior.Scoped);
            container.Register<IStateSynchronizerFactory, StateSynchronizerFactory>(ServiceBehavior.Scoped);

            // Behaviors
            container.Register<IServerBehaviorContainer, ServerBehaviorContainer>(ServiceBehavior.Scoped);

            // Maps
            container.Register<IContentService, ContentService>(ServiceBehavior.Scoped);
            container.Register<IMapBuilderFactory, MapBuilderFactory>(ServiceBehavior.Scoped);

            // Game logic
            container.Register<IGameCommandValidator, GameCommandValidator>(ServiceBehavior.Scoped);
            container.Register<IServerGameLogic, ServerGameLogic>(ServiceBehavior.Scoped);
            container.Register<ICollisionGeometryFactory, CoreCollisionGeometryFactory>(ServiceBehavior.Scoped);
            container.Register<ICollisionManager, CollisionManager>(ServiceBehavior.Scoped);
            container.Register<IMovementSimulationService, MovementSimulationService>(ServiceBehavior.Scoped);
            container.Register<IMapCollisionBuilder, MapCollisionBuilder>(ServiceBehavior.Scoped);

            // Entry point
            container.Register<IServerThread, ServerThread>(ServiceBehavior.Scoped);
        }
    }
}
