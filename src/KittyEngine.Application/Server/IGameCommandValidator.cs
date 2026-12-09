namespace KittyEngine.Application.Server;

public interface IGameCommandValidator
{
    bool TryValidate(int peerId, GameCommandInput? input, long currentServerTick, out string reason);

    void ResetPeer(int peerId);
}
