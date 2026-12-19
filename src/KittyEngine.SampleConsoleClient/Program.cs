using KittyEngine.Contracts.Client.Model;
using KittyEngine.Infrastructure.Client;
using KittyEngine.Rendering.Console;

namespace KittyEngine.SampleConsoleClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = ClientApplication.CreateBuilder();

            // Client configuration
            var playerId = Guid.NewGuid().ToString();
            builder.Options.Player = new PlayerInput(playerId, $"Player-{playerId}");

            // Configure default behaviors
            builder.AddKittyClientEngine();
            builder.AddFpsClientBehaviors();

            builder.UseConsole();

            // Build app
            var app = builder.Build();

            // Run app
            app.Run();
        }
    }
}
