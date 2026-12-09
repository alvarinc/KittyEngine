using KittyEngine.Contracts.Client.Model;
using ConsoleRendering = KittyEngine.Rendering.Console;

namespace KittyEngine.SampleConsoleClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var guid = Guid.NewGuid().ToString();
            var player = new PlayerInput(guid, $"Player-{guid}");

            Console.WriteLine("Starting client...");

            ConsoleRendering.ClientEngine.RunConsoleClient(player);
        }
    }
}
