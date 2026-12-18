using KittyEngine.Core;
using KittyEngine.Application.Client.Input;
using KittyEngine.Application.Graphics;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Rendering.Console.Input;
using KittyEngine.Rendering.Console.Outputs;
using KittyEngine.Rendering.Console.Renderer;
using KittyEngine.Contracts.Composition;

namespace KittyEngine.Rendering.Console;

public sealed class RegisterConsoleServicesBehavior : CompositionBehavior
{
    public override void OnStartup(IServiceContainer container)
    {
        container.Register<IInputHandler, ConsoleInputHanlder>(ServiceBehavior.Scoped);
        container.Register<IRenderer, TerminalRenderer>(ServiceBehavior.Scoped);
        container.Register<IGameHost, ConsoleGameHost>(ServiceBehavior.Scoped);
    }
}
