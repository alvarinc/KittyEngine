using KittyEngine.Core.Client;
using KittyEngine.Core.Client.Behaviors;
using KittyEngine.Core.Client.Behaviors.Commands;
using KittyEngine.Core.Physics.Collisions.BVH;
using KittyEngine.Core.Server;
using KittyEngine.Core.Server.Model;
using KittyEngine.Core.Services.Logging;
using KittyEngine.Core.State;
using LiteNetLib;
using Microsoft.AspNetCore.JsonPatch;
using Newtonsoft.Json;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class SynchronizeBehaviorTests
{
    [Fact]
    public void FullSync_UpdatesAuthoritativeStateOnly()
    {
        var state = CreateClientState();
        var behavior = new SynchronizeBehavior(new NullLogger(), new NoOpMapCollisionBuilder());

        var fullState = new GameState();
        fullState.Players[1] = new PlayerState(1)
        {
            Guid = "player",
            Position = new KittyEngine.Game.Math.GamePoint3(12, 0, 0)
        };

        var input = new GameCommandInput(GameCommandInput.Synchronize)
            .WithArgument("entity", "gamestate")
            .WithArgument("mode", "full")
            .WithArgument("value", JsonConvert.SerializeObject(fullState));

        var context = CreateContext(state);
        behavior.OnCommandReceived(context, input);

        Assert.True(context.StateUpdated);
        Assert.Equal(12, state.AuthoritativeGameState.Players[1].Position.X);
        Assert.Equal(1, state.GameState.Players[1].Position.X);
    }

    [Fact]
    public void PatchSync_UpdatesAuthoritativeStateOnly()
    {
        var state = CreateClientState();
        var behavior = new SynchronizeBehavior(new NullLogger(), new NoOpMapCollisionBuilder());

        var patch = new JsonPatchDocument();
        patch.Replace("/Players/1/Position/X", 42d);

        var input = new GameCommandInput(GameCommandInput.Synchronize)
            .WithArgument("entity", "gamestate")
            .WithArgument("mode", "patch")
            .WithArgument("value", JsonConvert.SerializeObject(patch));

        var context = CreateContext(state);
        behavior.OnCommandReceived(context, input);

        Assert.True(context.StateUpdated);
        Assert.Equal(42, state.AuthoritativeGameState.Players[1].Position.X);
        Assert.Equal(1, state.GameState.Players[1].Position.X);
    }

    private static ClientState CreateClientState()
    {
        var state = new ClientState
        {
            ConnectedUser = new Player(1)
            {
                Guid = "player",
                Name = "Player"
            }
        };

        state.GameState.Players[1] = new PlayerState(1)
        {
            Guid = "player",
            Position = new KittyEngine.Game.Math.GamePoint3(1, 0, 0)
        };

        state.AuthoritativeGameState = new GameState();
        state.AuthoritativeGameState.Players[1] = new PlayerState(1)
        {
            Guid = "player",
            Position = new KittyEngine.Game.Math.GamePoint3(5, 0, 0)
        };

        return state;
    }

    private static GameCommandContext CreateContext(ClientState state)
    {
        var adapter = new KittyEngine.Core.Client.NetworkAdapter(new NetManager(new EventBasedNetListener()));
        return new GameCommandContext(adapter)
        {
            State = state
        };
    }

    private sealed class NoOpMapCollisionBuilder : IMapCollisionBuilder
    {
        public bool TryBuild(GameState gameState) => true;
    }
}
