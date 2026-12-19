using KittyEngine.Application.Client;
using KittyEngine.Application.Client.Behaviors.Compositions;
using KittyEngine.Contracts.Services.Configuration;
using KittyEngine.Contracts.Client.Model;
using KittyEngine.Contracts.Composition;
using KittyEngine.Infrastructure.Client.Behaviors.Compositions;
using KittyEngine.Infrastructure.Services.IoC;
using KittyEngine.Rendering.Console.Client.Behaviors.Compositions;

namespace KittyEngine.Rendering.Console;

public static class ClientEngine
{
    public static void RunConsoleClient(PlayerInput player, ServerInput? server = null, Action<List<CompositionBehavior>>? onloadBehaviors = null)
    {
        StartConsoleClient(player, server, onloadBehaviors).Join();
    }

    public static Thread StartConsoleClient(PlayerInput player, ServerInput? server = null, Action<List<CompositionBehavior>>? onloadBehaviors = null, CancellationToken cancellationToken = default)
    {
        var container = ContainerBuilder.CreateContainer();
        var compositionBehaviors = new List<CompositionBehavior>()
            .AddClientBehavior(new RegisterServicesBehavior())
            .AddFpsClientBehaviors()
            .AddComposer(new RegisterConsoleServicesBehavior());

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

        var configuration = container.Get<IConfigurationService>();
        var client = container.Get<KittyEngine.Application.Client.IClientThread>();

        server ??= configuration.GetDefaultServer();

        var thread = new Thread(() => client.Run(player, server, cancellationToken));
        thread.Name = "GameClient";
        thread.Start();

        return thread;
    }
}
