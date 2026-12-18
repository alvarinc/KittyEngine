using KittyEngine.Application.Client;
using KittyEngine.Application.Client.Behaviors.Compositions;
using KittyEngine.Contracts.Client.Model;
using KittyEngine.Contracts.Composition;
using KittyEngine.Contracts.Services.Configuration;
using KittyEngine.Infrastructure.Services.IoC;
using KittyEngine.Infrastructure.Client.Behaviors.Compositions;

namespace KittyEngine.Rendering.Wpf;

public static class WpfEngine
{
    public static bool ShowLoginDialog(out LoginResult? loginResult)
    {
        return WpfUiBridge.ShowLoginDialog(out loginResult);
    }

    public static void RunClient(PlayerInput player, ServerInput? server = null, object? placeholder = null, Action<List<CompositionBehavior>>? onloadBehaviors = null, Action? onTerminate = null)
    {
        StartClient(player, server, placeholder, onloadBehaviors, onTerminate).Join();
    }

    public static Thread StartClient(PlayerInput player, ServerInput? server = null, object? placeholder = null, Action<List<CompositionBehavior>>? onloadBehaviors = null, Action? onTerminate = null, CancellationToken cancellationToken = default)
    {
        var container = ContainerBuilder.CreateContainer();
        var compositionBehaviors = new List<CompositionBehavior>()
            .AddClientBehavior(new RegisterServicesBehavior(ClientType.Desktop))
            .AddFpsClientBehaviors()
            .AddComposer(new RegisterWpfServicesBehavior());

        if (onloadBehaviors != null)
        {
            onloadBehaviors(compositionBehaviors);
        }

        foreach (var behavior in compositionBehaviors)
        {
            behavior.OnStartup(container);
        }

        foreach (var behavior in compositionBehaviors)
        {
            behavior.OnConfigureServices(container);
        }

        if (placeholder == null)
        {
            throw new ArgumentNullException(nameof(placeholder));
        }

        WpfUiBridge.AttachHost(container, placeholder);

        var configuration = container.Get<IConfigurationService>();
        var client = container.Get<IClientThread>();

        server ??= configuration.GetDefaultServer();

        var thread = new Thread(() =>
        {
            client.Run(player, server, cancellationToken);

            if (onTerminate != null)
            {
                WpfUiBridge.InvokeOnPlaceholder(placeholder, onTerminate);
            }
        });

        thread.Name = "GameClient";
        thread.Start();

        return thread;
    }
}
