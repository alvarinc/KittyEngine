namespace KittyEngine.Domain.Math;

public static class GameColors
{
    public static GameColor4 Transparent { get; } = GameColor4.FromArgb(0, 255, 255, 255);
    public static GameColor4 White { get; } = GameColor4.FromRgb(255, 255, 255);
    public static GameColor4 Black { get; } = GameColor4.FromRgb(0, 0, 0);
    public static GameColor4 Red { get; } = GameColor4.FromRgb(255, 0, 0);
    public static GameColor4 Blue { get; } = GameColor4.FromRgb(0, 0, 255);
    public static GameColor4 LightGreen { get; } = GameColor4.FromRgb(144, 238, 144);
    public static GameColor4 LightGray { get; } = GameColor4.FromRgb(211, 211, 211);
    public static GameColor4 AntiqueWhite { get; } = GameColor4.FromRgb(250, 235, 215);
}
