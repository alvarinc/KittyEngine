using System.Windows.Media.Media3D;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics
{
    public class PrimitiveMoveService : IPrimitiveMoveService
    {
        public GameVector3 GetMoveLongitudinal(IRigidBody body, double moveStep)
        {
            Vector3D direction = new Vector3D(body.LookDirection.X, 0, body.LookDirection.Z);
            direction.Normalize();

            return ToGameVector(direction * moveStep);
        }

        public GameVector3 GetMoveLateral(IRigidBody body, double moveStep)
        {
            var direction = Vector3D.CrossProduct(ToMediaVector(body.UpDirection), ToMediaVector(body.LookDirection));
            direction.Normalize();

            return ToGameVector(direction * moveStep);
        }

        public GameVector3 GetHorizontalRotation(IRigidBody body, double angleInDegree)
        {
            var m = new Matrix3D();
            var upDirection = ToMediaVector(body.UpDirection);
            var lookDirection = ToMediaVector(body.LookDirection);
            
            // Rotate about the camera's up direction to look left/right
            m.Rotate(new Quaternion(upDirection, angleInDegree)); 

            return ToGameVector(m.Transform(lookDirection));
        }

        public GameVector3 GetVerticalRotation(IRigidBody body, double angleInDegree)
        {
            // Cross Product gets a vector that is perpendicular to the passed in vectors (order does matter, reverse the order and the vector will point in the reverse direction)
            var upDirection = ToMediaVector(body.UpDirection);
            var lookDirection = ToMediaVector(body.LookDirection);
            var cp = Vector3D.CrossProduct(upDirection, lookDirection);
            cp.Normalize();

            var m = new Matrix3D();
            m.Rotate(new Quaternion(cp, angleInDegree)); // Rotate about the vector from the cross product
            var rotatedLookDirection = m.Transform(lookDirection);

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

            return ToGameVector(rotatedLookDirection);
        }

        private static Vector3D ToMediaVector(GameVector3 vector) => new(vector.X, vector.Y, vector.Z);

        private static GameVector3 ToGameVector(Vector3D vector) => new(vector.X, vector.Y, vector.Z);
    }
}
