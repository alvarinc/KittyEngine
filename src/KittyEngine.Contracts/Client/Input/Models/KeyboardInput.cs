namespace KittyEngine.Contracts.Client.Input.Models;

public class KeyboardInput
{
    public KeyboardInputType Type { get; set; }
    public GameKey[] PressedKeys { get; set; } = [];
    public GameKey KeyUp { get; set; }
    public GameKey KeyDown { get; set; }
    public bool IsNewKeyDown { get; set; }
}
