namespace KittyEngine.Domain.Math;

public readonly record struct GameBounds3(
    double X,
    double Y,
    double Z,
    double Width,
    double Height,
    double Depth)
{
    public double MinX => X;
    public double MinY => Y;
    public double MinZ => Z;
    public double MaxX => X + Width;
    public double MaxY => Y + Height;
    public double MaxZ => Z + Depth;

    public GamePoint3 Center => new(X + Width / 2, Y + Height / 2, Z + Depth / 2);

    public bool IntersectsWith(GameBounds3 other) =>
        MinX <= other.MaxX && MaxX >= other.MinX &&
        MinY <= other.MaxY && MaxY >= other.MinY &&
        MinZ <= other.MaxZ && MaxZ >= other.MinZ;

    public bool Contains(GamePoint3 point) =>
        point.X >= MinX && point.X <= MaxX &&
        point.Y >= MinY && point.Y <= MaxY &&
        point.Z >= MinZ && point.Z <= MaxZ;

    public IEnumerable<GamePoint3> GetCorners()
    {
        yield return new GamePoint3(MinX, MinY, MinZ);
        yield return new GamePoint3(MaxX, MinY, MinZ);
        yield return new GamePoint3(MaxX, MinY, MaxZ);
        yield return new GamePoint3(MinX, MinY, MaxZ);
        yield return new GamePoint3(MinX, MaxY, MinZ);
        yield return new GamePoint3(MaxX, MaxY, MinZ);
        yield return new GamePoint3(MaxX, MaxY, MaxZ);
        yield return new GamePoint3(MinX, MaxY, MaxZ);
    }
}
