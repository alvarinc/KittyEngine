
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
            Console.WriteLine("Configure server...");

            var builder = ServerApplication.CreateBuilder();

            // Configure default behaviors
            builder.AddKittyServerEngine();
            builder.AddFpsServerBehaviors();

            // Configure custom behaviors
            builder.ConfigureBehaviors(behaviors =>
            {
                behaviors
                    .AddComposer(new RegisterSampleAssetsBehavior())
                    .AddComposer(new RegisterSampleMapsBehavior())
                    .AddServerBehavior<StartupBehavior>();
            });

            // Build app
            var app = builder.Build();

            // Run app
            Console.WriteLine("Start server...");
            app.Run();
        }
    }
}
