using KittyEngine.Application.Server;
using KittyEngine.Core.Server.Behaviors;

namespace KittyEngine.SampleServer
{
    public class StartupBehavior : ServerBehavior
    {
        private Core.Server.Server _server;

        public StartupBehavior(Core.Server.Server server)
        {
            _server = server;
        }

        public override void OnStartGame()
        {
            _server.SendMessage(
                new GameCommandInput("loadmap")
                .WithArgument("name", KittyEngine.SampleMaps.MapNames.DefaultTestMap));
        }
    }
}
