using KittyEngine.Domain.Math;
using KittyEngine.Domain.Physics;
using KittyEngine.Domain.State;
namespace KittyEngine.Application.Physics
{
    public class PrimitiveMoveService : IPrimitiveMoveService
    {
        public GameVector3 GetMoveLongitudinal(IRigidBody body, double moveStep)
        {
            var direction = new GameVector3(body.LookDirection.X, 0, body.LookDirection.Z).Normalize();
            return direction * moveStep;
        }

        public GameVector3 GetMoveLateral(IRigidBody body, double moveStep)
        {
            var direction = body.UpDirection.Cross(body.LookDirection).Normalize();
            return direction * moveStep;
        }

        public GameVector3 GetHorizontalRotation(IRigidBody body, double angleInDegree)
        {
            // Rotate about the camera's up direction to look left/right
            return RotateAroundAxis(body.LookDirection, body.UpDirection, angleInDegree);
        }

        public GameVector3 GetVerticalRotation(IRigidBody body, double angleInDegree)
        {
            // Cross Product gets a vector that is perpendicular to the passed in vectors (order does matter, reverse the order and the vector will point in the reverse direction)
            var upDirection = body.UpDirection;
            var lookDirection = body.LookDirection;
            var cp = upDirection.Cross(lookDirection).Normalize();
            var rotatedLookDirection = RotateAroundAxis(lookDirection, cp, angleInDegree);

            // Avoid glitch at render (scene disapear) : don't rotate if new LookDirection is too close to UpDirection
            var glitch1 =
                Math.Abs(Math.Round(rotatedLookDirection.X, 10)) == Math.Abs(Math.Round(upDirection.X, 10)) &&
                Math.Abs(Math.Round(rotatedLookDirection.Y, 10)) == Math.Abs(Math.Round(upDirection.Y, 10)) &&
                Math.Abs(Math.Round(rotatedLookDirection.Z, 10)) == Math.Abs(Math.Round(upDirection.Z, 10));

            // Avoid glitch at render (scene disapear) : don't rotate if new LookDirection is too close to UpDirection
            var glitch2 =
                Math.Abs(Math.Round(rotatedLookDirection.X, 10)) == Math.Abs(Math.Round(upDirection.X, 10)) &&
                Math.Abs(Math.Round(rotatedLookDirection.Z, 10)) == Math.Abs(Math.Round(upDirection.Z, 10));

            // Avoid glitch at render : scene disapear or position invertion
            var glitch3 =
                double.IsNaN(rotatedLookDirection.X)
                || double.IsNaN(rotatedLookDirection.Z)
                || Math.Sign(rotatedLookDirection.X) != Math.Sign(lookDirection.X)
                || Math.Sign(rotatedLookDirection.Z) != Math.Sign(lookDirection.Z);

            if (glitch1 || glitch2 || glitch3)
            {
                return body.LookDirection;
            }

            return rotatedLookDirection;
        }

        private static GameVector3 RotateAroundAxis(GameVector3 vector, GameVector3 axis, double angleInDegree)
        {
            var normalizedAxis = axis.Normalize();
            var radians = angleInDegree * Math.PI / 180d;
            var cos = Math.Cos(radians);
            var sin = Math.Sin(radians);

            // Rodrigues' rotation formula
            return vector * cos
                + normalizedAxis.Cross(vector) * sin
                + normalizedAxis * (normalizedAxis.Dot(vector) * (1 - cos));
        }
    }
}
