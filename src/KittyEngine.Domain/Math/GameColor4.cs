namespace KittyEngine.Domain.Math;

public readonly record struct GameColor4(byte A, byte R, byte G, byte B)
{
    public static GameColor4 FromArgb(byte a, byte r, byte g, byte b) => new(a, r, g, b);

    public static GameColor4 FromRgb(byte r, byte g, byte b) => new(255, r, g, b);
}
