using KittyEngine.Application.Server;

namespace KittyEngine.Application.Client
{
    public interface INetworkAdapter
    {
        int? PeerId { get; }
        void HandleServerEvents();
        void SendMessage(GameCommandInput input);
    }
}
