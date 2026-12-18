using KittyEngine.Application.Server;
using KittyEngine.Contracts;
using KittyEngine.Infrastructure.Services.Network;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class GameCommandMessageMapperTests
{
    [Fact]
    public void Mapping_PreservesCommandAndArguments()
    {
        var input = new GameCommandInput(GameCommandInput.Move)
            .WithArgument("direction", "forward");

        var contract = GameCommandMessageMapper.ToContract(input);
        var result = GameCommandMessageMapper.ToDomain(contract);

        Assert.Equal(GameCommandInput.Move, result.Command);
        Assert.Equal("forward", result.Args["direction"]);
    }

    [Fact]
    public void Mapping_PreservesSequenceAndClientTick()
    {
        var input = new GameCommandInput(GameCommandInput.Move3D)
            .WithArgument("direction", "1,0,0")
            .WithArgument("speed", "1");
        input.CommandSequence = 42;
        input.ClientTick = 21;

        var contract = GameCommandMessageMapper.ToContract(input);
        var result = GameCommandMessageMapper.ToDomain(contract);

        Assert.Equal(42, contract.CommandSequence);
        Assert.Equal(21, contract.ClientTick);
        Assert.Equal(42, result.CommandSequence);
        Assert.Equal(21, result.ClientTick);
    }

    [Fact]
    public void Serializer_RoundTripsContractWithoutCoreTypeMetadata()
    {
        var serializer = new JsonMessageSerializer();
        var data = serializer.Serialize(new GameCommandMessage
        {
            Command = GameCommandInput.Join,
            Args = new Dictionary<string, string> { ["name"] = "Player" }
        }, "game-command");

        var result = serializer.Deserialize<GameCommandMessage>(data, "game-command");

        Assert.Equal(GameCommandInput.Join, result.Command);
        Assert.Equal("Player", result.Args["name"]);
    }

    [Fact]
    public void Mapping_RejectsNullInput()
    {
        Assert.Throws<ArgumentNullException>(() => GameCommandMessageMapper.ToContract(null!));
    }
}
