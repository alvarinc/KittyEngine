using KittyEngine.Application.Client;
using KittyEngine.Application.Server;
using KittyEngine.Domain.State;

namespace KittyEngine.Core.Client.Behaviors.Commands
{
    internal class JoinedBehavior : ClientBehavior
    {
        public override void OnCommandReceived(IClientCommandContext context, GameCommandInput input)
        {
            if (context is not GameCommandContext coreContext)
            {
                return;
            }

            if (input.Command != "joined")
            {
                return;
            }

            var guid = input.Args["guid"];
            var name = input.Args["name"];

            var player = new Player(coreContext.PeerId);
            player.Guid = guid;
            player.Name = name;

            coreContext.State.Mode = ClientMode.InGame;
            coreContext.State.ConnectedUser = player;
            coreContext.StateUpdated = true;
        }
    }
}