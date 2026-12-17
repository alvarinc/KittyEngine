using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Physics;

public interface IPrimitiveMoveService
{
    GameVector3 GetMoveLongitudinal(IRigidBody body, double moveStep);
    GameVector3 GetMoveLateral(IRigidBody body, double moveStep);
    GameVector3 GetHorizontalRotation(IRigidBody body, double angleInDegree);
    GameVector3 GetVerticalRotation(IRigidBody body, double angleInDegree);
}
