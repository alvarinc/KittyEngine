using KittyEngine.Core;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Contracts.Composition;

namespace KittyEngine.Rendering.Wpf;

public sealed class RegisterWpfServicesBehavior : CompositionBehavior
{
    public override void OnStartup(IServiceContainer container)
    {
        WpfRenderingRegistrar.Register(container);
    }
}
