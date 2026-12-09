using KittyEngine.Game.Geometry;
using KittyEngine.Game.Math;

namespace KittyEngine.Domain.Physics;

public sealed class CollisionGeometry
{
    public required object Source { get; init; }
    public required GameBounds3 Bounds { get; init; }
    public required IReadOnlyList<GameTriangle3> Triangles { get; init; }
}
