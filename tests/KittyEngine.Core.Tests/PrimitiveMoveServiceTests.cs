using KittyEngine.Application.Physics;
using KittyEngine.Domain.Physics;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class PrimitiveMoveServiceTests
{
    [Fact]
    public void GetMoveLateral_ReturnsPerpendicularNormalizedDirectionScaled()
    {
        var service = new PrimitiveMoveService();
        var body = new TestRigidBody
        {
            LookDirection = new GameVector3(0, 0, 1),
            UpDirection = new GameVector3(0, 1, 0)
        };

        var move = service.GetMoveLateral(body, 2);

        Assert.Equal(2, move.Length, 10);
        Assert.Equal(0, move.Dot(body.LookDirection), 10);
        Assert.Equal(0, move.Dot(body.UpDirection), 10);
    }

    [Fact]
    public void GetHorizontalRotation_RotatesAroundUpAxis()
    {
        var service = new PrimitiveMoveService();
        var body = new TestRigidBody
        {
            LookDirection = new GameVector3(0, 0, 1),
            UpDirection = new GameVector3(0, 1, 0)
        };

        var rotated = service.GetHorizontalRotation(body, 90);

        Assert.Equal(1, rotated.Length, 10);
        Assert.Equal(0, rotated.Y, 10);
    }

    private sealed class TestRigidBody : IRigidBody
    {
        public string Guid { get; set; } = "test";
        public int PeerId { get; set; }
        public string Name { get; set; } = "test";
        public double SizeX { get; set; } = 1;
        public double SizeY { get; set; } = 1;
        public double SizeZ { get; set; } = 1;
        public GamePoint3 Position { get; set; } = new();
        public GameVector3 UpDirection { get; set; } = new(0, 1, 0);
        public GameVector3 LookDirection { get; set; } = new(0, 0, 1);
        public GameVector3 Velocity { get; set; } = GameVector3.Zero;
        public bool IsGrounded { get; set; }
        public double VerticalVelocity { get; set; }

        public GameBounds3 GetBounds() => new(Position.X, Position.Y, Position.Z, SizeX, SizeY, SizeZ);

        public GameBounds3 GetBounds(GamePoint3 position) => new(position.X, position.Y, position.Z, SizeX, SizeY, SizeZ);
    }
}
