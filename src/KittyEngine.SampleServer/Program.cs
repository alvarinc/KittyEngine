
using KittyEngine.Application.Server.Behaviors.Compositions;
using KittyEngine.SampleMaps;
using KittyEngine.Contracts.Composition;
using KittyEngine.Infrastructure.Server;

namespace KittyEngine.SampleServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting server...");

            ServerEngine.RunServer(onloadBehaviors: behaviors =>
            {
                behaviors
                    .AddComposer(new RegisterSampleAssetsBehavior())
                    .AddComposer(new RegisterSampleMapsBehavior())
                    .AddServerBehavior<StartupBehavior>();
            });
        }
    }
}
