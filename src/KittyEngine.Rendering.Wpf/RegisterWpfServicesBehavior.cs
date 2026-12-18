using KittyEngine.Core;
using KittyEngine.Application.Services.IoC;

namespace KittyEngine.Rendering.Wpf;

public sealed class RegisterWpfServicesBehavior : CompositionBehavior
{
    public override void OnStartup(IServiceContainer container)
    {
        WpfRenderingRegistrar.Register(container);
    }
}
