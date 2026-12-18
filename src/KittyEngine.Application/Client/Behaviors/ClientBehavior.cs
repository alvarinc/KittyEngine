using KittyEngine.Contracts.Client.Input.Models;
using KittyEngine.Application.Client;
using KittyEngine.Application.Server;
using KittyEngine.Domain.State;

namespace KittyEngine.Application.Client.Behaviors
{
    public abstract class ClientBehavior
    {
        public virtual void OnRenderOutput() { }

        public virtual void OnCommandReceived(IClientCommandContext context, GameCommandInput input)
        {
        }

        public virtual void ApplyPrediction(GameState gameState, string playerId, GameCommandInput input)
        {
        }

        public virtual GameCommandInput OnMouseEvent(GameState gameState, string playerId, MouseInput input)
        {
            return null;
        }

        public virtual GameCommandInput OnKeyboardEvent(GameState gameState, string playerId, KeyboardInput input)
        {
            return null;
        }
    }
}
