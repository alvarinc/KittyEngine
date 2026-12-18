using KittyEngine.Application.Client.Input;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Rendering.Wpf.Client.Outputs;
using KittyEngine.Rendering.Wpf.Client.Input;
using KittyEngine.Application.Graphics.Assets;
using KittyEngine.Application.Graphics;
using KittyEngine.Rendering.Wpf.Graphics.Models.Builders;
using KittyEngine.Application.Graphics.Renderer;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Infrastructure.Services.IoC;
using KittyEngine.Rendering.Wpf.Graphics.Renderer;
using KittyEngine.Rendering.Wpf.Collision;


namespace KittyEngine.Rendering.Wpf;

public static class WpfRenderingRegistrar
{
    public static void Register(IServiceContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);

        container.Register<IInputHandler, WPFInputHanlder>(ServiceBehavior.Scoped);

        container.Register<IImageAssetProvider, ImageAssetProvider>(ServiceBehavior.Scoped);
        container.Register<ILayeredModel3DFactory, LayeredModel3DFactory>(ServiceBehavior.Scoped);
        container.Register<ICollisionGeometryFactory, WpfCollisionGeometryFactory>(ServiceBehavior.Scoped);
        container.Register<IGameWorldBuilder, GameWorldBuilder>(ServiceBehavior.Scoped);
        container.Register<IGameWorldRenderer, GameWorldRenderer>(ServiceBehavior.Scoped);

        container.Register<IOutputFactory, OutputFactory>(ServiceBehavior.Scoped);
        container.Register<IRenderer, WPFRenderer>(ServiceBehavior.Scoped);
        container.Register<IGameHost, GameHost>(ServiceBehavior.Scoped);
    }
}
