using KittyEngine.Contracts;
using KittyEngine.Core.Server;

namespace KittyEngine.Core.Services.Network;

public static class GameCommandMessageMapper
{
    public static GameCommandMessage ToContract(GameCommandInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return new GameCommandMessage
        {
            Command = input.Command,
            Args = new Dictionary<string, string>(input.Args),
            CommandSequence = input.CommandSequence,
            ClientTick = input.ClientTick
        };
    }

    public static GameCommandInput ToDomain(GameCommandMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        var input = new GameCommandInput(message.Command)
        {
            CommandSequence = message.CommandSequence,
            ClientTick = message.ClientTick
        };
        foreach (var argument in message.Args)
        {
            input.WithArgument(argument.Key, argument.Value);
        }

        return input;
    }
}
