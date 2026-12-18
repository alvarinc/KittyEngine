using KittyEngine.Infrastructure.Services.IoC;

namespace KittyEngine.Core
{
    public abstract class CompositionBehavior
    {
        public virtual void OnStartup(IServiceContainer container)
        {
        }

        public virtual void OnConfigureServices(IServiceContainer container)
        {
        }

        public virtual void OnShutdown(IServiceContainer container)
        {
        }
    }
}
