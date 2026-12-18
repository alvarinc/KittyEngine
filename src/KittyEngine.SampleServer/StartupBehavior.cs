using KittyEngine.Application.Server;
using KittyEngine.Core.Server.Behaviors;

namespace KittyEngine.SampleServer
{
    public class StartupBehavior : ServerBehavior
    {
        private Core.Server.IServerThread _server;

        public StartupBehavior(Core.Server.IServerThread server)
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
