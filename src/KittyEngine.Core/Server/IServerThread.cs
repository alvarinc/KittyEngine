using KittyEngine.Application.Server;

namespace KittyEngine.Core.Server
{
    public interface IServerThread
    {
        void Run(int port = 0);
        void Run(int port, CancellationToken token);
        void SendMessage(GameCommandInput input);
    }
}
