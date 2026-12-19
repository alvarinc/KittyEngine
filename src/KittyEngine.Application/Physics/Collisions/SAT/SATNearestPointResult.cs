using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics.Collisions.SAT
{
    public class SATNearestPointResult
    {
        public double NearestDistance { get; set; } = double.PositiveInfinity;
        public GameVector3 NearestMove { get; set; } = GameVector3.Zero;
    }
}
