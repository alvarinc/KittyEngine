using KittyEngine.Game.Geometry;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics.Collisions;

public sealed class CollisionGeometry
{
    public required object Source { get; init; }
    public required GameBounds3 Bounds { get; init; }
    public required IReadOnlyList<GameTriangle3> Triangles { get; init; }
}
