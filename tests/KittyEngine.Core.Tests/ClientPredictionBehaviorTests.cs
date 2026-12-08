using KittyEngine.Core.Client.Behaviors.Inputs;
using KittyEngine.Core.Client.Model;
using KittyEngine.Core.Physics;
using KittyEngine.Core.Physics.Collisions;
using KittyEngine.Core.Server;
using KittyEngine.Core.Services.Configuration;
using KittyEngine.Core.State;
using KittyEngine.Game.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class ClientPredictionBehaviorTests
{
    [Fact]
    public void MovePrediction_AppliesPendingCommandToPlayer()
    {
        var state = new GameState();
        var player = new PlayerState(1)
        {
            Guid = "player",
            IsGrounded = true
        };
        state.Players.Add(player.PeerId, player);
        state.MapBvhTree = new();
        var behavior = new MoveBehavior(new TestPrimitiveMoveService(), new MovementSimulationService(new ClearPathCollisionManager()));

        behavior.ApplyPrediction(state, player.Guid, new GameCommandInput(GameCommandInput.Move3D)
            .WithArgument("direction", new GameVector3(1, 0, 0).ToString()));

        Assert.Equal(1, player.Position.X);
        Assert.Equal(1, player.Velocity.X);
    }

    [Fact]
    public void JumpPrediction_AppliesVelocityAndUngroundsPlayer()
    {
        var state = new GameState();
        var player = new PlayerState(1)
        {
            Guid = "player",
            IsGrounded = true
        };
        state.Players.Add(player.PeerId, player);
        var behavior = new JumpBehavior(new TestPrimitiveMoveService());

        behavior.ApplyPrediction(state, player.Guid, new GameCommandInput(GameCommandInput.Jump)
            .WithArgument("direction", new GameVector3(1, 0, 0).ToString()));

        Assert.False(player.IsGrounded);
        Assert.Equal(60, player.VerticalVelocity);
        Assert.Equal(1, player.Velocity.X);
    }

    [Fact]
    public void RotatePrediction_NormalizesDirection()
    {
        var state = new GameState();
        var player = new PlayerState(1)
        {
            Guid = "player",
            LookDirection = new GameVector3(0, 0, 1)
        };
        state.Players.Add(player.PeerId, player);
        var behavior = new RotateBehavior(new TestConfigurationService(), new TestPrimitiveMoveService());

        behavior.ApplyPrediction(state, player.Guid, new GameCommandInput(GameCommandInput.Rotate3D)
            .WithArgument("direction", new GameVector3(5, 0, 0).ToString()));

        Assert.Equal(1, player.LookDirection.X);
        Assert.Equal(0, player.LookDirection.Y);
        Assert.Equal(0, player.LookDirection.Z);
    }

    private sealed class TestPrimitiveMoveService : KittyEngine.Core.Physics.IPrimitiveMoveService
    {
        public GameVector3 GetMoveLongitudinal(KittyEngine.Core.Physics.IRigidBody body, double moveStep) => new(0, 0, moveStep);
        public GameVector3 GetMoveLateral(KittyEngine.Core.Physics.IRigidBody body, double moveStep) => new(moveStep, 0, 0);
        public GameVector3 GetHorizontalRotation(KittyEngine.Core.Physics.IRigidBody body, double angleInDegree) => body.LookDirection;
        public GameVector3 GetVerticalRotation(KittyEngine.Core.Physics.IRigidBody body, double angleInDegree) => body.LookDirection;
    }

    private sealed class ClearPathCollisionManager : ICollisionManager
    {
        public CollisionResult DetectCollisions(CollisionDetectionParameters parameters) => new();
        public StairClimbingResult ComputeStairClimbing(CollisionDetectionParameters parameters, CollisionResult collisionResult) => new();
        public WallSlidingResult ComputeWallSliding(CollisionDetectionParameters parameters, CollisionResult collisionResult) => new();
        public List<GamePoint3> GetCollidedPoints(CollisionDetectionParameters parameters, CollisionResult collisionResult) => new();
    }

    private sealed class TestConfigurationService : IConfigurationService
    {
        public ServerInput GetDefaultServer() => new("localhost", 0);

        public MouseSettings GetMouseSettings() => new();
    }
}
