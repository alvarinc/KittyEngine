using KittyEngine.Application.Graphics.Assets.Maps;
using KittyEngine.Contracts.Services.IoC;

namespace KittyEngine.Infrastructure.Server
{
    public sealed class ServerApplication : IDisposable
    {
        private readonly IServiceContainer _services;
        private readonly ServerApplicationOptions _options;

        private Thread _serverThread;

        internal ServerApplication(
            IServiceContainer services,
            ServerApplicationOptions options)
        {
            _services = services;
            _options = options;
        }
        public static ServerApplicationBuilder CreateBuilder()
        {
            var builder = new ServerApplicationBuilder();
            return builder;
        }

        public static ServerApplication Create(ServerApplicationBuilder builder)
        {
            foreach (var behavior in builder.CompositionBehaviors)
            {
                behavior.OnStartup(builder.Services);
            }

            foreach (var behavior in builder.CompositionBehaviors)
            {
                behavior.OnConfigureServices(builder.Services);
            }

            builder.Services.Get<IMapBuilderFactory>().RegisterMapsFromAssets();

            return new ServerApplication(builder.Services, builder.Options);
        }

        public void Run(CancellationToken cancellationToken = default)
        {
            if (_serverThread != null)
            {
                throw new InvalidOperationException("The server has already been started.");
            }

            var server = _services.Get<KittyEngine.Application.Server.IServerThread>();

            _serverThread = new Thread(() => server.Run(_options.Port, cancellationToken));
            _serverThread.Name = "GameServer";
            _serverThread.Start();

            _serverThread.Join();
        }

        public void Dispose()
        {
            // Libération des ressources
        }
    }
}
