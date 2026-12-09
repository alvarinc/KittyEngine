
using KittyEngine.Core;
using KittyEngine.Core.Server.Behaviors.Compositions;
using KittyEngine.Server;
using KittyEngine.SampleMaps;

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
