using KittyEngine.Application.Client.Input;
using KittyEngine.Application.Graphics;
using KittyEngine.Application.Graphics.Assets;
using KittyEngine.Application.Graphics.Renderer;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Contracts.Composition;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Rendering.Wpf.Client.Input;
using KittyEngine.Rendering.Wpf.Client.Outputs;
using KittyEngine.Rendering.Wpf.Graphics.Models.Builders;
using KittyEngine.Rendering.Wpf.Graphics.Renderer;

namespace KittyEngine.Rendering.Wpf.Client.Behaviors.Compositions;

public sealed class RegisterWpfServicesBehavior : CompositionBehavior
{
    public override void OnStartup(IServiceContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);

        container.Register<IInputHandler, WPFInputHanlder>(ServiceBehavior.Scoped);

        container.Register<IImageAssetProvider, ImageAssetProvider>(ServiceBehavior.Scoped);
        container.Register<ILayeredModel3DFactory, LayeredModel3DFactory>(ServiceBehavior.Scoped);
        container.Register<ICollisionGeometryFactory, CoreCollisionGeometryFactory>(ServiceBehavior.Scoped);
        container.Register<IGameWorldBuilder, GameWorldBuilder>(ServiceBehavior.Scoped);
        container.Register<IGameWorldRenderer, GameWorldRenderer>(ServiceBehavior.Scoped);

        container.Register<IOutputFactory, OutputFactory>(ServiceBehavior.Scoped);
        container.Register<IRenderer, WPFRenderer>(ServiceBehavior.Scoped);
        container.Register<IGameHost, GameHost>(ServiceBehavior.Scoped);
    }
}
