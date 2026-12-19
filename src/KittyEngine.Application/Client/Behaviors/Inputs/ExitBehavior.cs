using KittyEngine.Application.State;
using KittyEngine.Application.Server;
using KittyEngine.Contracts.Client.Input.Models;

namespace KittyEngine.Application.Client.Behaviors.Inputs
{
    public class ExitBehavior : ClientBehavior
    {
        private readonly ClientState _applicationClientState;

        public ExitBehavior(ClientState applicationClientState)
        {
            _applicationClientState = applicationClientState;
        }

        public override GameCommandInput OnKeyboardEvent(KittyEngine.Domain.State.GameState gameState, string playerId, KeyboardInput input)
        {
            if (input.PressedKeys.Contains(GameKey.Escape))
            {
                _applicationClientState.Mode = ClientMode.InGameMenu;
                //return new GameCommandInput("exit");
            }

            return null;
        }
    }
}
