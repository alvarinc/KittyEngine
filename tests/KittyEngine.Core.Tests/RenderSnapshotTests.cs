using KittyEngine.Domain.Graphics;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class RenderSnapshotTests
{
    [Fact]
    public void FromGameState_CopiesPlayerValues()
    {
        var state = new GameState();
        var player = new PlayerState(1)
        {
            Guid = "player",
            Name = "Player",
            Position = new GamePoint3(1, 2, 3),
            LookDirection = new GameVector3(0, 0, -1),
            SizeX = 6,
            SizeY = 12,
            SizeZ = 6
        };
        state.Players.Add(player.PeerId, player);

        var snapshot = RenderSnapshot.FromGameState(state, player.Guid);
        player.Position = new GamePoint3(10, 20, 30);

        Assert.Equal(1, snapshot.Players.Single().Position.X);
        Assert.Equal("player", snapshot.LocalPlayerId);
    }

    [Fact]
    public void FromGameState_CopiesLookDirectionAndPlayerCollection()
    {
        var state = new GameState();
        var player = new PlayerState(1)
        {
            Guid = "player",
            LookDirection = new GameVector3(0, 0, -1)
        };
        state.Players.Add(player.PeerId, player);

        var snapshot = RenderSnapshot.FromGameState(state, player.Guid);
        player.LookDirection = new GameVector3(1, 0, 0);
        state.Players.Clear();

        Assert.Equal(-1, snapshot.Players.Single().LookDirection.Z);
        Assert.Single(snapshot.Players);
    }

    [Fact]
    public void FromGameState_CopiesMapAndNestedDefinitions()
    {
        var texture = new KittyEngine.Domain.Graphics.Models.Definitions.TextureMetadata { Name = "wall", RatioX = 1 };
        var volume = new KittyEngine.Domain.Graphics.Models.Definitions.VolumeDefinition
        {
            Color = GameColors.White,
            Position = new GamePoint3(1, 2, 3),
            Metadata = new KittyEngine.Domain.Graphics.Models.Definitions.VolumeMetadata
            {
                XSize = 4,
                TextureFront = texture
            }
        };
        var state = new GameState
        {
            Map = new KittyEngine.Domain.Graphics.Models.Definitions.MapDefinition
            {
                Name = "original",
                Volumes = new List<KittyEngine.Domain.Graphics.Models.Definitions.VolumeDefinition> { volume }
            }
        };

        var snapshot = RenderSnapshot.FromGameState(state, string.Empty);

        state.Map.Name = "changed";
        state.Map.Volumes[0].Metadata!.XSize = 99;
        texture.Name = "changed-texture";
        state.Map.Volumes.Clear();

        Assert.Equal("original", snapshot.Map.Name);
        Assert.Single(snapshot.Map.Volumes);
        Assert.Equal(4, snapshot.Map.Volumes[0].Metadata!.XSize);
        Assert.Equal("wall", snapshot.Map.Volumes[0].Metadata.TextureFront!.Name);
    }

    [Fact]
    public void FromGameState_MapFingerprint_IsStableForEquivalentMapData()
    {
        var state = new GameState
        {
            Map = new KittyEngine.Domain.Graphics.Models.Definitions.MapDefinition
            {
                Name = "stable-map",
                Volumes = new List<KittyEngine.Domain.Graphics.Models.Definitions.VolumeDefinition>
                {
                    new()
                    {
                        Index = 1,
                        Color = GameColors.White,
                        Position = new GamePoint3(1, 2, 3),
                        Metadata = new KittyEngine.Domain.Graphics.Models.Definitions.VolumeMetadata { XSize = 4, YSize = 5, ZSize = 6 }
                    }
                }
            }
        };

        var first = RenderSnapshot.FromGameState(state, string.Empty);
        var second = RenderSnapshot.FromGameState(state, string.Empty);

        Assert.False(string.IsNullOrWhiteSpace(first.MapFingerprint));
        Assert.Equal(first.MapFingerprint, second.MapFingerprint);
    }

    [Fact]
    public void FromGameState_MapFingerprint_ChangesWhenMapContentChangesWithSameName()
    {
        var state = new GameState
        {
            Map = new KittyEngine.Domain.Graphics.Models.Definitions.MapDefinition
            {
                Name = "same-name",
                Volumes = new List<KittyEngine.Domain.Graphics.Models.Definitions.VolumeDefinition>
                {
                    new()
                    {
                        Index = 1,
                        Color = GameColors.White,
                        Position = new GamePoint3(0, 0, 0),
                        Metadata = new KittyEngine.Domain.Graphics.Models.Definitions.VolumeMetadata { XSize = 4, YSize = 4, ZSize = 4 }
                    }
                }
            }
        };

        var before = RenderSnapshot.FromGameState(state, string.Empty);
        state.Map.Volumes[0].Metadata!.XSize = 99;
        var after = RenderSnapshot.FromGameState(state, string.Empty);

        Assert.NotEqual(before.MapFingerprint, after.MapFingerprint);
    }
}
