using KittyEngine.Application.Client.Input;
using KittyEngine.Application.Graphics;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Contracts.Composition;
using KittyEngine.Rendering.Console.Graphics.Renderer;
using KittyEngine.Rendering.Console.Client.Input;
using KittyEngine.Rendering.Console.Client.Outputs;

namespace KittyEngine.Rendering.Console.Client.Behaviors.Compositions;

public sealed class RegisterConsoleServicesBehavior : CompositionBehavior
{
    public override void OnStartup(IServiceContainer container)
    {
        container.Register<IInputHandler, ConsoleInputHanlder>(ServiceBehavior.Scoped);
        container.Register<IRenderer, TerminalRenderer>(ServiceBehavior.Scoped);
        container.Register<IGameHost, ConsoleGameHost>(ServiceBehavior.Scoped);
    }
}
