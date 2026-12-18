using KittyEngine.Application.Server;

namespace KittyEngine.Core.Client
{
    public interface INetworkAdapter
    {
        int? PeerId { get; }
        void HandleServerEvents();
        void SendMessage(GameCommandInput input);
    }
}
