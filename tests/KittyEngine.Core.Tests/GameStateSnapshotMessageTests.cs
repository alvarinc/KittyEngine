using KittyEngine.Contracts;
using KittyEngine.Infrastructure.Services.Network;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class GameStateSnapshotMessageTests
{
    [Fact]
    public void Serializer_PreservesSnapshotMetadataAndType()
    {
        var serializer = new JsonMessageSerializer();
        var snapshot = new GameStateSnapshotMessage
        {
            SnapshotSequence = 8,
            ServerTick = 120,
            LastProcessedCommandSequence = 7,
            IsFull = true,
            StateJson = "{\"Status\":0}"
        };

        var data = serializer.Serialize(snapshot, "game-state-snapshot", snapshot.SnapshotSequence, snapshot.ServerTick);

        Assert.Equal("game-state-snapshot", serializer.GetMessageType(data));
        var result = serializer.Deserialize<GameStateSnapshotMessage>(data, "game-state-snapshot");
        Assert.Equal(8, result.SnapshotSequence);
        Assert.Equal(120, result.ServerTick);
        Assert.Equal(7, result.LastProcessedCommandSequence);
        Assert.True(result.IsFull);
        Assert.Equal(snapshot.StateJson, result.StateJson);
    }

    [Fact]
    public void Deserialize_RejectsSnapshotAsGameCommand()
    {
        var serializer = new JsonMessageSerializer();
        var data = serializer.Serialize(new GameStateSnapshotMessage
        {
            SnapshotSequence = 1,
            ServerTick = 1,
            StateJson = "{}"
        }, "game-state-snapshot");

        Assert.Throws<Newtonsoft.Json.JsonSerializationException>(() =>
            serializer.Deserialize<GameCommandMessage>(data, "game-command"));
    }
}
