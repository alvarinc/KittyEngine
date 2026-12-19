using System.Runtime.InteropServices;

namespace KittyEngine.Rendering.Console.Client.Input.ConsoleMouse;

public sealed class ConsoleMouseControllerInterop
{
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private const int VkLButton = 0x01;
    private const int VkRButton = 0x02;

    public bool TryGetCursorPos(out int x, out int y)
    {
        if (GetCursorPos(out var point))
        {
            x = point.X;
            y = point.Y;
            return true;
        }

        x = 0;
        y = 0;
        return false;
    }

    public void SetCursorPosition(int x, int y)
    {
        SetCursorPos(x, y);
    }

    public bool IsLeftButtonPressed() => (GetAsyncKeyState(VkLButton) & 0x8000) != 0;

    public bool IsRightButtonPressed() => (GetAsyncKeyState(VkRButton) & 0x8000) != 0;
}
