using KittyEngine.Contracts.Client.Input.Models;

namespace KittyEngine.Rendering.Console.Client.Input.ConsoleMouse;

public sealed class ConsoleMouseInputFactory
{
    private readonly ConsoleMouseControllerInterop _interop = new();
    private (int X, int Y)? _mousePosition;
    private readonly int _centerX;
    private readonly int _centerY;
    private readonly int _deadZone;

    public ConsoleMouseInputFactory(int deadZone = 1)
    {
        _deadZone = deadZone;
        _centerX = Math.Max(0, System.Console.LargestWindowWidth / 2);
        _centerY = Math.Max(0, System.Console.LargestWindowHeight / 2);
    }

    public void Reset()
    {
        _mousePosition = null;
        _interop.SetCursorPosition(_centerX, _centerY);
    }

    public MouseInput? CreateMouseMoveInput()
    {
        if (!_interop.TryGetCursorPos(out var x, out var y))
        {
            return null;
        }

        var firstPosition = !_mousePosition.HasValue;
        var previous = _mousePosition;
        _mousePosition = (x, y);

        if (firstPosition || !previous.HasValue)
        {
            return null;
        }

        var dx = x - previous.Value.X;
        var dy = y - previous.Value.Y;

        if (Math.Abs(dx) <= _deadZone && Math.Abs(dy) <= _deadZone)
        {
            return null;
        }

        var input = new MouseInput
        {
            Type = MouseInputType.Move,
            X = x,
            Y = y,
            DX = dx,
            DY = dy,
            LeftButton = _interop.IsLeftButtonPressed() ? MouseButtonState.Pressed : MouseButtonState.Released,
            RightButton = _interop.IsRightButtonPressed() ? MouseButtonState.Pressed : MouseButtonState.Released,
        };

        _interop.SetCursorPosition(_centerX, _centerY);
        _mousePosition = (_centerX, _centerY);

        return input;
    }
}
