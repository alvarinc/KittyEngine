using KittyEngine.Contracts.Services.IoC;

namespace KittyEngine.Contracts.Composition;

public abstract class CompositionBehavior
{
    public virtual void OnStartup(IServiceContainer services)
    {
    }

    public virtual void OnConfigureServices(IServiceContainer services)
    {
    }

    public virtual void OnShutdown(IServiceContainer services)
    {
    }
}
