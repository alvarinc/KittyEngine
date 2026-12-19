
using KittyEngine.Application.Server;
using KittyEngine.Domain.State;

namespace KittyEngine.Application.Client.Behaviors
{
    public interface IClientBehaviorContainer
    {
        void AddBehavior(ClientBehavior behavior);
        void AddBehavior<TBehavior>() where TBehavior : ClientBehavior;

        List<ClientBehavior> GetBehaviors();

        void ApplyPrediction(GameState gameState, string playerId, GameCommandInput input);
    }
}
