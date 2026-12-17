using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.State;

public interface IRigidBody
{
    GamePoint3 Position { get; set; }
    GameVector3 LookDirection { get; set; }
    GameVector3 UpDirection { get; set; }

    double SizeX { get; set; }
    double SizeY { get; set; }
    double SizeZ { get; set; }

    GameVector3 Velocity { get; set; }
    double VerticalVelocity { get; set; }
    bool IsGrounded { get; set; }

    GameBounds3 GetBounds(GamePoint3 position);
}
