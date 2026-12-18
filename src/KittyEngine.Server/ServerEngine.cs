using KittyEngine.Core;
using KittyEngine.Application.Graphics.Assets.Maps;
using KittyEngine.Core.Server.Behaviors.Compositions;
using KittyEngine.Contracts.Composition;

namespace KittyEngine.Server;

public static class ServerEngine
{
    public static void RunServer(int port = 0, Action<List<CompositionBehavior>>? onloadBehaviors = null)
    {
        StartServer(port, onloadBehaviors).Join();
    }

    public static Thread StartServer(int port = 0, Action<List<CompositionBehavior>>? onloadBehaviors = null, CancellationToken cancellationToken = default)
    {
        var container = Engine.CreateContainer();
        var compositionBehaviors = new List<CompositionBehavior>()
            .AddComposer<RegisterServicesBehavior>()
            .AddFpsServerBehaviors();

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

        container.Get<IMapBuilderFactory>().RegisterMapsFromAssets();

        var server = container.Get<KittyEngine.Core.Server.Server>();

        var thread = new Thread(() => server.Run(port, cancellationToken));
        thread.Name = "GameServer";
        thread.Start();

        return thread;
    }
}
