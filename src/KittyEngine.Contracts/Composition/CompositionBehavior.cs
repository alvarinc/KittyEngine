namespace KittyEngine.Contracts.Composition;

public abstract class CompositionBehavior
{
    public virtual void OnStartup(IServiceProvider services)
    {
    }

    public virtual void OnConfigureServices(IServiceProvider services)
    {
    }

    public virtual void OnShutdown(IServiceProvider services)
    {
    }
}
