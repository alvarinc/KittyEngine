using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics.Collisions
{
    public class WallSlidingResult
    {
        public bool CanWallSlide { get; set; }
        public GameVector3 Direction { get; set; }
    }
}
