using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Contracts.Composition;

namespace KittyEngine.Application.Client.Behaviors.Compositions
{
    public class ClientBehaviorComposer<TClientBehavior> : CompositionBehavior where TClientBehavior : ClientBehavior
    {
        public override void OnStartup(IServiceContainer container)
        {
            container.Register<TClientBehavior>(ServiceBehavior.Scoped);
        }

        public override void OnConfigureServices(IServiceContainer container)
        {
            var behavoirContainer = container.Get<IClientBehaviorContainer>();
            behavoirContainer.AddBehavior<TClientBehavior>();
        }
    }
}
