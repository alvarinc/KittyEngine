using System.Runtime.InteropServices;

namespace KittyEngine.Rendering.Console.Client.Input.ConsoleKeyboard;

public class ConsoleKeyboardControllerInterop
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private readonly Dictionary<int, bool> _currentKeyBoardState;
    private readonly Dictionary<int, bool> _previousKeyBoardState;

    public ConsoleKeyboardControllerInterop()
    {
        _currentKeyBoardState = new Dictionary<int, bool>();
        _previousKeyBoardState = new Dictionary<int, bool>();

        Reset();
    }

    public void Reset()
    {
        var allConsoleKeys = (ConsoleKey[])Enum.GetValues(typeof(ConsoleKey));

        foreach (var key in allConsoleKeys)
        {
            _currentKeyBoardState[(int)key] = false;
            _previousKeyBoardState[(int)key] = false;
        }
    }

    public void HandleInputs()
    {
        foreach (var key in _currentKeyBoardState.Keys)
        {
            _previousKeyBoardState[key] = _currentKeyBoardState[key];
            _currentKeyBoardState[key] = (GetAsyncKeyState(key) & 0x8000) != 0;
        }
    }

    public bool IsKeyDown(ConsoleKey key) => _currentKeyBoardState[(int)key] && !_previousKeyBoardState[(int)key];

    public bool IsKeyUp(ConsoleKey key) => _previousKeyBoardState[(int)key] && !_currentKeyBoardState[(int)key];

    public List<ConsoleKey> GetPressedKeys() => _currentKeyBoardState.Where(x => x.Value).Select(x => (ConsoleKey)x.Key).ToList();
}
