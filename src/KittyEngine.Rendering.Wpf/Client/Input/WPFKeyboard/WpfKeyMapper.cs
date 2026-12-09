using KittyEngine.Contracts.Client.Input.Models;
using System.Windows.Input;

namespace KittyEngine.Rendering.Wpf.Client.Input.WPFKeyboard;

public static class WpfKeyMapper
{
    public static GameKey ToGameKey(Key key) => key switch
    {
        Key.A => GameKey.A,
        Key.B => GameKey.B,
        Key.C => GameKey.C,
        Key.D => GameKey.D,
        Key.E => GameKey.E,
        Key.F => GameKey.F,
        Key.G => GameKey.G,
        Key.H => GameKey.H,
        Key.I => GameKey.I,
        Key.J => GameKey.J,
        Key.K => GameKey.K,
        Key.L => GameKey.L,
        Key.M => GameKey.M,
        Key.N => GameKey.N,
        Key.O => GameKey.O,
        Key.P => GameKey.P,
        Key.Q => GameKey.Q,
        Key.R => GameKey.R,
        Key.S => GameKey.S,
        Key.T => GameKey.T,
        Key.U => GameKey.U,
        Key.V => GameKey.V,
        Key.W => GameKey.W,
        Key.X => GameKey.X,
        Key.Y => GameKey.Y,
        Key.Z => GameKey.Z,
        Key.D0 => GameKey.D0,
        Key.D1 => GameKey.D1,
        Key.D2 => GameKey.D2,
        Key.D3 => GameKey.D3,
        Key.D4 => GameKey.D4,
        Key.D5 => GameKey.D5,
        Key.D6 => GameKey.D6,
        Key.D7 => GameKey.D7,
        Key.D8 => GameKey.D8,
        Key.D9 => GameKey.D9,
        Key.Space => GameKey.Space,
        Key.Escape => GameKey.Escape,
        Key.Enter => GameKey.Enter,
        Key.LeftShift => GameKey.LeftShift,
        Key.RightShift => GameKey.RightShift,
        Key.Left => GameKey.Left,
        Key.Right => GameKey.Right,
        Key.Up => GameKey.Up,
        Key.Down => GameKey.Down,
        _ => GameKey.None,
    };
}
