using KittyEngine.Application.Server;

namespace KittyEngine.Application.Client;

public interface IClientCommandContext
{
    int PeerId { get; }
    bool StateUpdated { get; set; }
    void SendMessage(GameCommandInput input);
}
