using KittyEngine.Core;
using KittyEngine.Application.Client.Input;
using KittyEngine.Application.Graphics;
using KittyEngine.Infrastructure.Services.IoC;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Rendering.Console.Input;
using KittyEngine.Rendering.Console.Outputs;
using KittyEngine.Rendering.Console.Renderer;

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
