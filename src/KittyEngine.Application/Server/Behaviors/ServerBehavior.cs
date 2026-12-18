using KittyEngine.Application.Server;

namespace KittyEngine.Application.Server.Behaviors
{
    public class ServerBehavior
    {
        public virtual void OnStartGame()
        {
        }

        public virtual GameCommandResult OnCommandReceived(IServerCommandContext context, GameCommandInput input)
        {
            return new GameCommandResult();
        }

        public virtual void OnStopGame()
        {
        }
    }
}
