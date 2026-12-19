namespace KittyEngine.Rendering.Console.Client.Input.ConsoleKeyboard;

public class ConsoleKeyboardListener
{
    private readonly ConsoleKeyboardControllerInterop _keyboardController = new();
    private bool _isEnabled = true;

    public bool IsEnabled => _isEnabled;

    public void Disable() => _isEnabled = false;

    public void Enable()
    {
        _isEnabled = true;
        Reset();
    }

    public void Reset()
    {
        _keyboardController.Reset();
    }

    public void HandleEvents(Action<ConsoleKeyboardInput>? handler)
    {
        if (!IsEnabled)
        {
            return;
        }

        _keyboardController.HandleInputs();

        var pressedKeys = _keyboardController.GetPressedKeys();
        var inputs = new List<ConsoleKeyboardInput>();

        foreach (var key in pressedKeys)
        {
            if (_keyboardController.IsKeyDown(key))
            {
                inputs.Add(new ConsoleKeyboardInput
                {
                    Type = ConsoleKeyboardInputType.KeyDown,
                    KeyDown = key,
                    IsNewKeyDown = true,
                    KeyUp = ConsoleKey.None,
                    PressedKeys = pressedKeys.ToArray()
                });
            }
            else if (_keyboardController.IsKeyUp(key))
            {
                inputs.Add(new ConsoleKeyboardInput
                {
                    Type = ConsoleKeyboardInputType.KeyUp,
                    KeyDown = ConsoleKey.None,
                    IsNewKeyDown = false,
                    KeyUp = key,
                    PressedKeys = pressedKeys.ToArray()
                });
            }
        }

        if (inputs.Count == 0 && pressedKeys.Count > 0)
        {
            inputs.Add(new ConsoleKeyboardInput
            {
                Type = ConsoleKeyboardInputType.KeyPressedMap,
                PressedKeys = pressedKeys.ToArray()
            });
        }

        if (handler == null)
        {
            return;
        }

        foreach (var keyboardInput in inputs)
        {
            handler(keyboardInput);
        }
    }
}
