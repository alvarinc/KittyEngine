using System.Text;
using KittyEngine.Contracts;
using Newtonsoft.Json;

namespace KittyEngine.Infrastructure.Services.Network;

public sealed class JsonMessageSerializer : IMessageSerializer
{
    private static readonly JsonSerializerSettings Settings = new()
    {
        MissingMemberHandling = MissingMemberHandling.Error
    };

    public byte[] Serialize<T>(T message, string messageType, long sequence = 0, long serverTick = 0)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentException.ThrowIfNullOrWhiteSpace(messageType);

        var envelope = new NetworkMessage
        {
            MessageType = messageType,
            Sequence = sequence,
            ServerTick = serverTick,
            Payload = JsonConvert.SerializeObject(message, Settings)
        };

        return Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(envelope, Settings));
    }

    public T Deserialize<T>(ReadOnlySpan<byte> data, string expectedMessageType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedMessageType);

        try
        {
            var json = Encoding.UTF8.GetString(data);
            var envelope = JsonConvert.DeserializeObject<NetworkMessage>(json, Settings)
                ?? throw new JsonSerializationException("The network message is empty.");

            if (envelope.ProtocolVersion != NetworkMessage.CurrentProtocolVersion)
            {
                throw new JsonSerializationException($"Unsupported protocol version: {envelope.ProtocolVersion}.");
            }

            if (!string.Equals(envelope.MessageType, expectedMessageType, StringComparison.Ordinal))
            {
                throw new JsonSerializationException($"Unexpected message type: {envelope.MessageType}.");
            }

            return JsonConvert.DeserializeObject<T>(envelope.Payload, Settings)
                ?? throw new JsonSerializationException("The network payload is empty.");
        }
        catch (JsonSerializationException)
        {
            throw;
        }
        catch (JsonException ex)
        {
            throw new JsonSerializationException("The network message is invalid.", ex);
        }
    }

    public string GetMessageType(ReadOnlySpan<byte> data)
    {
        try
        {
            var json = Encoding.UTF8.GetString(data);
            var envelope = JsonConvert.DeserializeObject<NetworkMessage>(json, Settings)
                ?? throw new JsonSerializationException("The network message is empty.");

            if (envelope.ProtocolVersion != NetworkMessage.CurrentProtocolVersion)
            {
                throw new JsonSerializationException($"Unsupported protocol version: {envelope.ProtocolVersion}.");
            }

            return envelope.MessageType;
        }
        catch (JsonSerializationException)
        {
            throw;
        }
        catch (JsonException ex)
        {
            throw new JsonSerializationException("The network message is invalid.", ex);
        }
    }
}
