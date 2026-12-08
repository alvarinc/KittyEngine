using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics
{
    public interface IRigidBody
    {
        GamePoint3 Position { get; set; }
        GameVector3 LookDirection { get; set; }
        GameVector3 UpDirection { get; set; }

        double SizeX { get; set; }
        double SizeY { get; set; }
        double SizeZ { get; set; }

        GameVector3 Velocity { get; set; }
        bool IsGrounded { get; set; }

        GameBounds3 GetBounds(GamePoint3 position);
    }
}
