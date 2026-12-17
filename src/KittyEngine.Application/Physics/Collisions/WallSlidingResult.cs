using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Physics.Collisions
{
    public class WallSlidingResult
    {
        public bool CanWallSlide { get; set; }
        public GameVector3 Direction { get; set; }
    }
}
