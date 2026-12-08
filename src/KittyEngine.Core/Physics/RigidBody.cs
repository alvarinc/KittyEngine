using KittyEngine.Game.Math;

namespace KittyEngine.Core.Physics
{
    public class RigidBody : IRigidBody
    {
        public GamePoint3 Position { get; set; } = GamePoint3.Origin;
        public GameVector3 LookDirection { get; set; } = new(0, 0, -1);
        public GameVector3 UpDirection { get; set; } = new(0, 1, 0);

        public double SizeX { get; set; }
        public double SizeY { get; set; }
        public double SizeZ { get; set; }

        public GameVector3 Velocity { get; set; } = GameVector3.Zero;
        public double VerticalVelocity { get; set; }
        public bool IsGrounded { get; set; }

        public RigidBody() { }

        public RigidBody(IRigidBody body)
        {
            Position = body.Position;
            LookDirection = body.LookDirection;
            UpDirection = body.UpDirection;

            SizeX = body.SizeX;
            SizeY = body.SizeY;
            SizeZ = body.SizeZ;
            Velocity = body.Velocity;
            IsGrounded = body.IsGrounded;
        }

        public GameBounds3 GetBounds(GamePoint3 position)
        {
            var originX = position.X - SizeX / 2d;
            var originY = position.Y;
            var originZ = position.Z - SizeZ / 2d;

            return new GameBounds3(originX, originY, originZ, SizeX, SizeY, SizeZ);
        }
    }
}
