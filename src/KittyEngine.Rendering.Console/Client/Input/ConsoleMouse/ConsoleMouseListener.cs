using KittyEngine.Contracts.Client.Input.Models;

namespace KittyEngine.Rendering.Console.Client.Input.ConsoleMouse;

public sealed class ConsoleMouseListener
{
    private readonly object _padlock = new();
    private readonly List<MouseInput> _inputs = [];
    private readonly ConsoleMouseInputFactory _mouseInputFactory = new();

    private bool _isEnabled = true;

    public bool IsEnabled => _isEnabled;

    public void Disable()
    {
        _isEnabled = false;
    }

    public void Enable()
    {
        _isEnabled = true;
        Reset();
    }

    public void Reset()
    {
        _mouseInputFactory.Reset();
    }

    public void PollInputs()
    {
        if (!IsEnabled)
        {
            return;
        }

        var input = _mouseInputFactory.CreateMouseMoveInput();
        if (input != null)
        {
            lock (_padlock)
            {
                _inputs.Add(input);
            }
        }
    }

    public void HandleEvents(Action<MouseInput>? handler)
    {
        if (!IsEnabled)
        {
            return;
        }

        var inputs = new List<MouseInput>();
        lock (_padlock)
        {
            inputs.AddRange(_inputs);
            _inputs.Clear();
        }

        if (handler == null)
        {
            return;
        }

        foreach (var input in inputs)
        {
            handler(input);
        }
    }
}
