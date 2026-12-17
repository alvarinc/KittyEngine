using KittyEngine.Domain.Math;

namespace KittyEngine.Core.Physics.Collisions
{
    public class StairClimbingResult
    {
        public bool CanClimbStairs { get; set; }
        public GameVector3 Direction { get; set; }
    }
}
