using KittyEngine.Application.Physics;
using KittyEngine.Application.Physics.Collisions;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class MovementSimulationServiceTests
{
    [Fact]
    public void ApplyMovement_UsesDirectDirectionWhenPathIsClear()
    {
        var player = CreatePlayer();
        var state = CreateState(player);
        var service = new MovementSimulationService(new StubCollisionManager());

        var result = service.ApplyMovement(
            player,
            new GameVector3(1, 0, 0),
            new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(state.MapBvhTree));

        Assert.Equal(new GameVector3(1, 0, 0), result);
        Assert.Equal(1, player.Position.X);
    }

    [Fact]
    public void ApplyMovement_UsesStairDirectionWhenDirectPathIsBlocked()
    {
        var player = CreatePlayer();
        var state = CreateState(player);
        var service = new MovementSimulationService(new StubCollisionManager
        {
            Collision = new CollisionResult { Collisions = { new CollisionDetail() } },
            Stair = new StairClimbingResult { CanClimbStairs = true, Direction = new GameVector3(1, 1, 0) }
        });

        var result = service.ApplyMovement(
            player,
            new GameVector3(1, 0, 0),
            new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(state.MapBvhTree));

        Assert.Equal(new GameVector3(1, 1, 0), result);
        Assert.Equal(1, player.Position.X);
        Assert.Equal(1, player.Position.Y);
    }

    private static PlayerState CreatePlayer() => new(1)
    {
        Guid = "player",
        IsGrounded = true
    };

    private static GameState CreateState(PlayerState player)
    {
        var state = new GameState();
        state.Players.Add(player.PeerId, player);
        state.MapBvhTree = new();
        return state;
    }

    private sealed class StubCollisionManager : ICollisionManager
    {
        public CollisionResult Collision { get; init; } = new();
        public StairClimbingResult Stair { get; init; } = new();
        public WallSlidingResult Wall { get; init; } = new();

        public CollisionResult DetectCollisions(CollisionDetectionParameters parameters) => Collision;
        public StairClimbingResult ComputeStairClimbing(CollisionDetectionParameters parameters, CollisionResult collisionResult) => Stair;
        public WallSlidingResult ComputeWallSliding(CollisionDetectionParameters parameters, CollisionResult collisionResult) => Wall;
        public List<GamePoint3> GetCollidedPoints(CollisionDetectionParameters parameters, CollisionResult collisionResult) => new();
    }
}
