namespace KittyEngine.Application.Server;

public interface IServerCommandContext
{
    void SendMessage(int peerId, GameCommandInput cmd);
}
