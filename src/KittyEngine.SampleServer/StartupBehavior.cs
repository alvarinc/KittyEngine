using KittyEngine.Application.Server;
using KittyEngine.Application.Server.Behaviors;

namespace KittyEngine.SampleServer
{
    public class StartupBehavior : ServerBehavior
    {
        private Application.Server.IServerThread _server;

        public StartupBehavior(Application.Server.IServerThread server)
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
