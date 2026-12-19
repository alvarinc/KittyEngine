namespace KittyEngine.Infrastructure.Services.Network;

public interface IMessageSerializer
{
    byte[] Serialize<T>(T message, string messageType, long sequence = 0, long serverTick = 0);

    string GetMessageType(ReadOnlySpan<byte> data);

    T Deserialize<T>(ReadOnlySpan<byte> data, string expectedMessageType);
}
