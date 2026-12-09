using KittyEngine.Core.Client;
using KittyEngine.Core.Client.Behaviors.Compositions;
using KittyEngine.Core.Client.Input;
using KittyEngine.Core.Client.Model;
using KittyEngine.Core.Client.Outputs;
using KittyEngine.Core.Graphics.Assets.Maps;
using KittyEngine.Core.Server.Behaviors.Compositions;
using KittyEngine.Core.Services.Configuration;
using KittyEngine.Core.Services.IoC;
using KittyEngine.Core.State;

namespace KittyEngine.Core
{
    /// <summary>
    /// Bootstrapper for starting game client and game server
    /// </summary>
    public static class Engine
    {
        private static Func<IServiceContainer> _containerBuilder = () => new DependencyInjectionServiceContainer();

        /// <summary>
        /// Use a custom build logic for Dependencies Injection containers
        /// </summary>
        /// <param name="containerBuilder">Custom build logic for Dependencies Injection containers</param>
        public static void SetContainerBuilder(Func<IServiceContainer> containerBuilder)
        {
            _containerBuilder = containerBuilder;
        }

        /// <summary>
        /// Create a Dependencies Injection container
        /// </summary>
        /// <returns>Created container</returns>
        public static IServiceContainer CreateContainer()
        {
            return _containerBuilder();
        }

        /// <summary>
        /// Display the login dialog to connect to the Game server
        /// </summary>
        /// <param name="loginResult">login result</param>
        /// <returns>returns true when login succeed</returns>
        public static bool ShowLoginDialog(out LoginResult loginResult)
        {
            var bridgeType = Type.GetType("KittyEngine.Rendering.Wpf.WpfUiBridge, KittyEngine.Rendering.Wpf");
            var showLoginDialogMethod = bridgeType?.GetMethod("ShowLoginDialog", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            var parameters = new object?[] { null };

            if (showLoginDialogMethod != null && showLoginDialogMethod.Invoke(null, parameters) is bool result && result)
            {
                loginResult = (LoginResult)parameters[0]!;
                return true;
            }

            loginResult = null;
            return false;
        }

        /// <summary>
        /// Run Game Client thread
        /// </summary>
        /// <param name="player">Player informations</param>
        /// <param name="server">Server connexion infos. If not set or null, get default values</param>
        /// <param name="onloadBehaviors">Custom behavior configuration</param>
        public static void RunConsoleClient(PlayerInput player, ServerInput server = null, Action<List<CompositionBehavior>> onloadBehaviors = null)
        {
            StartConsoleClient(player, server, onloadBehaviors).Join();
        }

        /// <summary>
        /// Run Game Client thread
        /// </summary>
        /// <param name="player">Player informations</param>
        /// <param name="server">Server connexion infos. If not set or null, get default values</param>
        /// <param name="placeholder">Desktop UI placeholder for host game</param>
        /// <param name="onloadBehaviors">Custom behavior configuration</param>
        public static void RunWPFClient(PlayerInput player, ServerInput server = null, object placeholder = null, Action<List<CompositionBehavior>> onloadBehaviors = null)
        {
            StartWPFClient(player, server, placeholder, onloadBehaviors).Join();
        }

        /// <summary>
        /// Run Game Server thread
        /// </summary>
        /// <param name="port">Server connexion infos. If not set or null, get default values</param>
        /// <param name="onloadBehaviors">Custom behavior configuration</param>
        public static void RunServer(int port = 0, Action<List<CompositionBehavior>> onloadBehaviors = null)
        {
            StartServer(port, onloadBehaviors).Join();
        }

        /// <summary>
        /// Start Game Client thread
        /// </summary>
        /// <param name="player">Player informations</param>
        /// <param name="server">Server connexion infos. If not set or null, get default values</param>
        /// <param name="onloadBehaviors">Custom behavior configuration</param>
        /// <returns>Client thread</returns>
        public static Thread StartConsoleClient(PlayerInput player, ServerInput server, Action<List<CompositionBehavior>> onloadBehaviors = null, CancellationToken cancellationToken = default)
        {
            var container = _containerBuilder();
            var compositionBehaviors = new List<CompositionBehavior>()
                .AddClientBehavior(new Client.Behaviors.Compositions.RegisterServicesBehavior(ClientType.Console))
                .AddFpsClientBehaviors();

            // Update list of startup behaviors if needed
            if (onloadBehaviors != null)
            {
                onloadBehaviors(compositionBehaviors);
            }

            // Call Startup 
            foreach (var behavior in compositionBehaviors)
            {
                behavior.OnStartup(container);
            }

            // Call OnConfigure services
            foreach (var behavior in compositionBehaviors)
            {
                behavior.OnConfigureServices(container);
            }

            // Start client
            var configuration = container.Get<IConfigurationService>();
            var client = container.Get<Core.Client.Client>();

            if (server == null)
            {
                server = configuration.GetDefaultServer();
            }

            var thread = new Thread(() => client.Run(player, server, cancellationToken));
            thread.Name = "GameClient";
            thread.Start();

            return thread;
        }

        /// <summary>
        /// Start Game Client thread
        /// </summary>
        /// <param name="player">Player informations</param>
        /// <param name="server">Server connexion infos. If not set or null, get default values</param>
        /// <param name="placeholder">Desktop UI placeholder for host game</param>
        /// <param name="onloadBehaviors">Custom behavior configuration</param>
        /// <returns>Client thread</returns>
        public static Thread StartWPFClient(PlayerInput player, ServerInput server = null, object placeholder = null, Action<List<CompositionBehavior>> onloadBehaviors = null, Action onTerminate = null, CancellationToken cancellationToken = default)
        {
            var container = _containerBuilder();
            var compositionBehaviors = new List<CompositionBehavior>()
                .AddClientBehavior(new Client.Behaviors.Compositions.RegisterServicesBehavior(ClientType.Desktop))
                .AddFpsClientBehaviors();

            // Update list of startup behaviors if needed
            if (onloadBehaviors != null)
            {
                onloadBehaviors(compositionBehaviors);
            }

            // Call Startup 
            foreach (var behavior in compositionBehaviors)
            {
                behavior.OnStartup(container);
            }

            // Call OnConfigure services
            foreach (var behavior in compositionBehaviors)
            {
                behavior.OnConfigureServices(container);
            }

            AttachWpfHost(container, placeholder);

            // Start client
            var configuration = container.Get<IConfigurationService>();
            var client = container.Get<Core.Client.Client>();

            if (server == null)
            {
                server = configuration.GetDefaultServer();
            }

            var thread = new Thread(() =>
            {
                client.Run(player, server, cancellationToken);

                if (onTerminate != null)
                {
                    InvokeOnWpfPlaceholder(placeholder, onTerminate);
                }
            });

            thread.Name = "GameClient";
            thread.Start();

            return thread;
        }

        private static void AttachWpfHost(IServiceContainer container, object placeholder)
        {
            var bridgeType = Type.GetType("KittyEngine.Rendering.Wpf.WpfUiBridge, KittyEngine.Rendering.Wpf");
            var method = bridgeType?.GetMethod("AttachHost", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (method == null)
            {
                throw new InvalidOperationException("WPF UI bridge is not available. Ensure KittyEngine.Rendering.Wpf is referenced by the host application.");
            }

            method.Invoke(null, new object[] { container, placeholder });
        }

        private static void InvokeOnWpfPlaceholder(object placeholder, Action callback)
        {
            var bridgeType = Type.GetType("KittyEngine.Rendering.Wpf.WpfUiBridge, KittyEngine.Rendering.Wpf");
            var method = bridgeType?.GetMethod("InvokeOnPlaceholder", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (method == null)
            {
                throw new InvalidOperationException("WPF UI bridge is not available. Ensure KittyEngine.Rendering.Wpf is referenced by the host application.");
            }

            method.Invoke(null, new object[] { placeholder, callback });
        }

        /// <summary>
        /// Start Game Server thread
        /// </summary>
        /// <param name="port">Server connexion infos. If not set or null, get default values</param>
        /// <param name="onloadBehaviors">Custom behavior configuration</param>
        /// <returns>Server thread</returns>
        public static Thread StartServer(int port = 0, Action<List<CompositionBehavior>> onloadBehaviors = null, CancellationToken cancellationToken = default)
        {
            var container = _containerBuilder();
            var compositionBehaviors = new List<CompositionBehavior>()
                .AddComposer<Server.Behaviors.Compositions.RegisterServicesBehavior>()
                .AddFpsServerBehaviors();

            // Update list of startup behaviors if needed
            if (onloadBehaviors != null)
            {
                onloadBehaviors(compositionBehaviors);
            }

            // Call Startup 
            foreach (var behavior in compositionBehaviors)
            {
                behavior.OnStartup(container);
            }

            // Call OnConfigure services
            foreach (var behavior in compositionBehaviors)
            {
                behavior.OnConfigureServices(container);
            }

            // Register maps from loaded assets
            container.Get<IMapBuilderFactory>().RegisterMapsFromAssets();

            // Start server
            var server = container.Get<Core.Server.Server>();

            var thread = new Thread(() => server.Run(port, cancellationToken));
            thread.Name = "GameServer";
            thread.Start();

            return thread;
        }
    }
}
