using KittyEngine.Infrastructure.Synchronization;
using DomainGameState = KittyEngine.Domain.State.GameState;
using DomainPlayerState = KittyEngine.Domain.State.PlayerState;
using Microsoft.AspNetCore.JsonPatch;
using Xunit;

namespace KittyEngine.Core.Tests;

public class StateSynchronizationTests
{
    [Fact]
    public void JsonPatch_CanUpdateNestedPlayerPosition()
    {
        var state = new DomainGameState();
        var player = new DomainPlayerState(0)
        {
            Guid = "player"
        };
        state.Players.Add(player.PeerId, player);

        var patch = new JsonPatchDocument();
        patch.Replace("/Players/0/Position/X", 42.5);
        patch.Replace("/Players/0/Position/Z", -7.25);

        patch.ApplyTo(state);

        Assert.Equal(42.5, state.Players[0].Position.X);
        Assert.Equal(-7.25, state.Players[0].Position.Z);
    }
}
