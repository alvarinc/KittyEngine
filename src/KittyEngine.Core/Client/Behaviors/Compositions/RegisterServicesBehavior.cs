using KittyEngine.Core.Client.Input;
using KittyEngine.Core.Client.Outputs;
using KittyEngine.Core.GameEngine.Graphics.Assets;
using KittyEngine.Core.Graphics;
using KittyEngine.Core.Physics;
using KittyEngine.Core.Physics.Collisions;
using KittyEngine.Core.Physics.Collisions.BVH;
using KittyEngine.Core.Services.Configuration;
using KittyEngine.Core.Services.IoC;
using KittyEngine.Core.Services.Logging.Conenctors;
using KittyEngine.Core.Services.Logging;
using KittyEngine.Core.State;
using KittyEngine.Core.Terminal.Renderer;
using System.ComponentModel;

namespace KittyEngine.Core.Client.Behaviors.Compositions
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
            container.Register<ClientState>(ServiceBehavior.Scoped);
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
            container.Register<IPrimitiveMoveService, PrimitiveMoveService>(ServiceBehavior.Scoped);
            container.Register<ICollisionManager, CollisionManager>(ServiceBehavior.Scoped);
            container.Register<IMapCollisionBuilder, MapCollisionBuilder>(ServiceBehavior.Scoped);
            container.Register<IMovementSimulationService, MovementSimulationService>(ServiceBehavior.Scoped);

            // Maps
            container.Register<IContentService, ContentService>(ServiceBehavior.Scoped);

            // Game logic
            container.Register<IClientGameLogic, ClientGameLogic>(ServiceBehavior.Scoped);

            // Entry point
            container.Register<Client>(ServiceBehavior.Scoped);
        }

        private void OnConsoleStartup(IServiceContainer container)
        {
            // Console Input
            container.Register<IInputHandler, ConsoleInputHanlder>(ServiceBehavior.Scoped);

            // Console Output
            container.Register<IRenderer, TerminalRenderer>(ServiceBehavior.Scoped);
        }

        private void OnWPFStartup(IServiceContainer container)
        {
            RegisterWpfRenderingAdapter(container);
        }

        private static void RegisterWpfRenderingAdapter(IServiceContainer container)
        {
            var registrarType = Type.GetType("KittyEngine.Rendering.Wpf.WpfRenderingRegistrar, KittyEngine.Rendering.Wpf");
            var registerMethod = registrarType?.GetMethod("Register", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (registerMethod == null)
            {
                throw new InvalidOperationException("WPF rendering adapter is not available. Ensure KittyEngine.Rendering.Wpf is referenced by the host application.");
            }

            registerMethod.Invoke(null, new object[] { container });
        }
    }
}
