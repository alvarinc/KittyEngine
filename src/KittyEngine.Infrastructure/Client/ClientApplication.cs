using KittyEngine.Application.Client;
using KittyEngine.Contracts.Services.Configuration;
using KittyEngine.Contracts.Services.IoC;

namespace KittyEngine.Infrastructure.Client
{
    public class ClientApplication
    {
        private readonly IServiceContainer _services;
        private readonly ClientApplicationOptions _options;
        private readonly IClientApplicationHost _host;

        private Thread _clientThread;

        internal ClientApplication(IServiceContainer services, ClientApplicationOptions options, IClientApplicationHost host)
        {
            _services = services;
            _options = options;
            _host = host;
        }

        public static ClientApplicationBuilder CreateBuilder()
        {
            return new ClientApplicationBuilder();
        }

        public static ClientApplication Create(ClientApplicationBuilder builder)
        {
            foreach (var behavior in builder.CompositionBehaviors)
            {
                behavior.OnStartup(builder.Services);
            }

            foreach (var behavior in builder.CompositionBehaviors)
            {
                behavior.OnConfigureServices(builder.Services);
            }

            builder.Host.Attach();

            return new ClientApplication(builder.Services, builder.Options, builder.Host);
        }

        public void Run(CancellationToken cancellationToken = default)
        {
            if (_clientThread != null)
            {
                throw new InvalidOperationException("The client has already been started.");
            }

            var configuration = _services.Get<IConfigurationService>();
            var client = _services.Get<IClientThread>();

            _options.Server ??= configuration.GetDefaultServer();

            _clientThread = new Thread(() =>
            {
                client.Run(_options.Player, _options.Server, cancellationToken);

                _host.OnTerminated();
            });

            _clientThread.Name = "GameClient";
            _clientThread.Start();
        }
    }
}
