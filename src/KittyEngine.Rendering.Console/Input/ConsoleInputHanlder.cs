using KittyEngine.Core.Client.Behaviors;
using KittyEngine.Application.Server;
using KittyEngine.Rendering.Console.Input.ConsoleKeyboard;
using KittyEngine.Rendering.Console.Input.ConsoleMouse;
using KittyEngine.Contracts.Client.Input.Models;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Application.Client.Input;
namespace KittyEngine.Rendering.Console.Input;

internal class ConsoleInputHanlder : IInputHandler
{
    private readonly IClientBehaviorContainer _behaviorContainer;
    private readonly ConsoleKeyboardListener _keyboardListener;
    private readonly ConsoleMouseListener _mouseListener;
    private readonly ConsoleKeyToGameKeyConverter _converter;

    public ConsoleInputHanlder(IClientBehaviorContainer behaviorContainer)
    {
        _behaviorContainer = behaviorContainer;
        _keyboardListener = new ConsoleKeyboardListener();
        _mouseListener = new ConsoleMouseListener();
        _converter = new ConsoleKeyToGameKeyConverter();

        _mouseListener.Reset();
    }

    public bool IsEnabled => _keyboardListener.IsEnabled && _mouseListener.IsEnabled;

    public void Disable()
    {
        _keyboardListener.Disable();
        _mouseListener.Disable();
    }

    public void Enable()
    {
        _keyboardListener.Enable();
        _mouseListener.Enable();
    }

    public void Reset()
    {
        _keyboardListener.Reset();
        _mouseListener.Reset();
    }

    public void RegisterEvents(object gameHost)
    {
    }

    public List<GameCommandInput> HandleEvents(KittyEngine.Domain.State.GameState gameState, string playerId)
    {
        var results = new List<GameCommandInput>();
        var clientBehaviors = _behaviorContainer.GetBehaviors();

        _mouseListener.PollInputs();

        _keyboardListener.HandleEvents(input =>
        {
            var keyboardInput = Convert(input);
            var commands = clientBehaviors
                .Select(behavior => behavior.OnKeyboardEvent(gameState, playerId, keyboardInput))
                .Where(command => command != null);

            results.AddRange(commands);
        });

        _mouseListener.HandleEvents(input =>
        {
            var commands = clientBehaviors
                .Select(behavior => behavior.OnMouseEvent(gameState, playerId, input))
                .Where(command => command != null);

            results.AddRange(commands);
        });

        return results;
    }

    private KeyboardInput Convert(ConsoleKeyboardInput consoleInput)
    {
        var type = consoleInput.Type switch
        {
            ConsoleKeyboardInputType.KeyUp => KeyboardInputType.KeyUp,
            ConsoleKeyboardInputType.KeyDown => KeyboardInputType.KeyDown,
            ConsoleKeyboardInputType.KeyPressedMap => KeyboardInputType.KeyPressedMap,
            _ => throw new NotImplementedException($"keyboard event not managed: {consoleInput.Type}")
        };

        return new KeyboardInput
        {
            Type = type,
            IsNewKeyDown = consoleInput.IsNewKeyDown,
            KeyDown = _converter.Convert(consoleInput.KeyDown) ?? GameKey.None,
            KeyUp = _converter.Convert(consoleInput.KeyUp) ?? GameKey.None,
            PressedKeys = _converter.Convert(consoleInput.PressedKeys).ToArray()
        };
    }
}
