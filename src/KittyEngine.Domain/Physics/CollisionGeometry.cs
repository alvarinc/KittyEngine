using KittyEngine.Domain.Geometry;
using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Physics;

public sealed class CollisionGeometry
{
    public required object Source { get; init; }
    public required GameBounds3 Bounds { get; init; }
    public required IReadOnlyList<GameTriangle3> Triangles { get; init; }
}
