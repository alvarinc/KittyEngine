using KittyEngine.Application.Physics;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public class PhysicsEngineTests
{
    [Fact]
    public void JumpPhysics_UsesConfiguredJumpSpeed()
    {
        var player = new PlayerState(1)
        {
            IsGrounded = false,
            VerticalVelocity = PhysicsConstants.JumpSpeed
        };
        var state = new GameState();
        state.Players.Add(player.PeerId, player);

        var engine = new PhysicsEngine(new NoCollisionManager());

        engine.UpdatePhysics(
            state.Players.Values,
            new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(state.MapBvhTree),
            0);

        Assert.Equal(PhysicsConstants.JumpSpeed, player.VerticalVelocity);
        Assert.False(player.IsGrounded);
    }

    [Fact]
    public void UpdatePhysics_ClampsLargeDeltaTimeToTerminalVelocity()
    {
        var player = new PlayerState(1)
        {
            IsGrounded = false,
            VerticalVelocity = 0
        };
        var state = new GameState();
        state.Players.Add(player.PeerId, player);

        var engine = new PhysicsEngine(new NoCollisionManager());

        engine.UpdatePhysics(
            state.Players.Values,
            new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(state.MapBvhTree),
            10_000);

        Assert.Equal(PhysicsConstants.MaxFallSpeed, player.VerticalVelocity);
    }

    [Fact]
    public void UpdatePhysics_ConvertsMillisecondsToSeconds()
    {
        var player = new PlayerState(1)
        {
            IsGrounded = false,
            VerticalVelocity = 0
        };
        var state = new GameState();
        state.Players.Add(player.PeerId, player);

        var engine = new PhysicsEngine(new NoCollisionManager());

        engine.UpdatePhysics(
            state.Players.Values,
            new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(state.MapBvhTree),
            100);

        Assert.Equal(PhysicsConstants.Gravity * 0.1, player.VerticalVelocity, 6);
        Assert.Equal(PhysicsConstants.Gravity * 0.1 * 0.1, player.Position.Y, 6);
    }

    [Fact]
    public void UpdatePhysics_ClampsNegativeDeltaTime()
    {
        var player = new PlayerState(1)
        {
            IsGrounded = false,
            VerticalVelocity = 0
        };
        var state = new GameState();
        state.Players.Add(player.PeerId, player);

        var engine = new PhysicsEngine(new NoCollisionManager());

        engine.UpdatePhysics(
            state.Players.Values,
            new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(state.MapBvhTree),
            -100);

        Assert.Equal(0, player.VerticalVelocity);
        Assert.Equal(0, player.Position.Y);
    }

    private sealed class NoCollisionManager : ICollisionManager
    {
        public CollisionResult DetectCollisions(CollisionDetectionParameters parameters) => new();

        public StairClimbingResult ComputeStairClimbing(CollisionDetectionParameters parameters, CollisionResult collisionResult) => new();

        public WallSlidingResult ComputeWallSliding(CollisionDetectionParameters parameters, CollisionResult collisionResult) => new();

        public List<KittyEngine.Domain.Math.GamePoint3> GetCollidedPoints(CollisionDetectionParameters parameters, CollisionResult collisionResult) => new();
    }
}
