using KittyEngine.Domain.Physics;
using KittyEngine.Domain.Graphics;
using KittyEngine.Application.Graphics.Assets;
using KittyEngine.Application.Physics;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Application.Physics.Collisions.BVH;
using KittyEngine.Contracts.Services.Logging;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Contracts.Services.Configuration;
using KittyEngine.Contracts.Composition;
using KittyEngine.Infrastructure.Services.Configuration;
using KittyEngine.Infrastructure.Services.Logging.Conenctors;
using KittyEngine.Infrastructure.Services.Logging;
using KittyEngine.Application.Client;
using KittyEngine.Application.Client.Behaviors;

namespace KittyEngine.Infrastructure.Client.Behaviors.Compositions
{
    public class RegisterServicesBehavior : CompositionBehavior
    {
        private ClientType _clientType;

        public RegisterServicesBehavior(ClientType clientType)
        {
            _clientType = clientType;
        }

        public override void OnStartup(IServiceContainer container)
        {
            // IoC
            container.Register(ServiceBehavior.Scoped, () => container);

            // Configuration
            container.Register<IConfigurationService, ConfigurationService>(ServiceBehavior.Scoped);

            // Logging
            var logManager = new LoggerManager();
            logManager.AddConnector(new ConsoleConnector());
            logManager.AddConnector(new SerilogConnector());
            container.Register<ILoggerManager>(ServiceBehavior.Scoped, () => logManager);
            container.Register<ILogger, Logger>(ServiceBehavior.Scoped);

            // State
            container.Register<KittyEngine.Application.State.ClientState>(ServiceBehavior.Scoped);
            container.Register<IRenderSnapshotChannel, LatestRenderSnapshotChannel>(ServiceBehavior.Scoped);
            container.Register<IClientPerformanceMetrics, ClientPerformanceMetrics>(ServiceBehavior.Scoped);

            // Behaviors
            container.Register<IClientBehaviorContainer, ClientBehaviorContainer>(ServiceBehavior.Scoped);

            if (_clientType == ClientType.Desktop)
            {
                OnWPFStartup(container);
            }
            else
            {
                OnConsoleStartup(container);
            }

            // Physics
            container.Register<ICollisionGeometryFactory, CoreCollisionGeometryFactory>(ServiceBehavior.Scoped);
            container.Register<IPrimitiveMoveService, PrimitiveMoveService>(ServiceBehavior.Scoped);
            container.Register<ICollisionManager, CollisionManager>(ServiceBehavior.Scoped);
            container.Register<IMapCollisionBuilder, MapCollisionBuilder>(ServiceBehavior.Scoped);
            container.Register<IMovementSimulationService, MovementSimulationService>(ServiceBehavior.Scoped);

            // Maps
            container.Register<IContentService, ContentService>(ServiceBehavior.Scoped);

            // Game logic
            container.Register<IClientGameLogic, ClientGameLogic>(ServiceBehavior.Scoped);

            // Entry point
            container.Register<IClientThread, ClientThread>(ServiceBehavior.Scoped);
        }

        private void OnConsoleStartup(IServiceContainer container)
        {
            // Console-specific adapter wiring is expected from host-level composition
            // (e.g. KittyEngine.Rendering.Console.RegisterConsoleServicesBehavior).
        }

        private void OnWPFStartup(IServiceContainer container)
        {
            // WPF-specific adapter wiring is now expected from host-level composition
            // (e.g. KittyEngine.Rendering.Wpf.RegisterWpfServicesBehavior).
        }
    }
}
