using KittyEngine.Contracts.Client.Model;

namespace KittyEngine.Application.Client
{
    public interface IClientThread
    {
        void Run(PlayerInput player, ServerInput server);
        void Run(PlayerInput player, ServerInput server, CancellationToken token);
    }
}
