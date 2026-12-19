using KittyEngine.Application.Server;
using KittyEngine.Infrastructure.Services.Network;
using Newtonsoft.Json;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class NetworkMessageSerializerTests
{
    private readonly IMessageSerializer _serializer = new JsonMessageSerializer();

    [Fact]
    public void SerializeAndDeserialize_RoundTripsGameCommand()
    {
        var command = new GameCommandInput(GameCommandInput.Move)
            .WithArgument("direction", "forward");

        var data = _serializer.Serialize(command, "game-command", sequence: 12, serverTick: 60);
        var result = _serializer.Deserialize<GameCommandInput>(data, "game-command");

        Assert.Equal(GameCommandInput.Move, result.Command);
        Assert.Equal("forward", result.Args["direction"]);
    }

    [Fact]
    public void Deserialize_RejectsUnexpectedMessageType()
    {
        var data = _serializer.Serialize(new GameCommandInput(GameCommandInput.Join), "game-command");

        Assert.Throws<JsonSerializationException>(() =>
            _serializer.Deserialize<GameCommandInput>(data, "state-snapshot"));
    }

    [Fact]
    public void Deserialize_RejectsMalformedPayload()
    {
        var invalidData = System.Text.Encoding.UTF8.GetBytes("not-json");

        Assert.Throws<JsonSerializationException>(() =>
            _serializer.Deserialize<GameCommandInput>(invalidData, "game-command"));
    }
}
