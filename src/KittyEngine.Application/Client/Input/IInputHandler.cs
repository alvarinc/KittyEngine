using KittyEngine.Application.Server;
namespace KittyEngine.Application.Client.Input
{
    public interface IInputHandler
    {
        bool IsEnabled { get; }
        void Disable();
        void Enable();
        void Reset();

        void RegisterEvents(object gameHost);

        List<GameCommandInput> HandleEvents(KittyEngine.Domain.State.GameState gameState, string playerId);
    }
}
