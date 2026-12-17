using KittyEngine.Domain.Math;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KittyEngine.Application.Graphics.Assets.Maps;

internal sealed class GameVector3JsonConverter : JsonConverter<GameVector3>
{
    public override void WriteJson(JsonWriter writer, GameVector3? value, JsonSerializer serializer)
    {
        if (value is null)
        {
            writer.WriteNull();
            return;
        }

        writer.WriteValue(value.ToString());
    }

    public override GameVector3 ReadJson(JsonReader reader, Type objectType, GameVector3? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.String)
        {
            var raw = (string?)reader.Value;
            if (GameVector3.TryParse(raw, out var vector))
            {
                return vector;
            }

            throw new JsonSerializationException($"Invalid GameVector3 value: '{raw}'.");
        }

        if (reader.TokenType == JsonToken.StartObject)
        {
            var token = JToken.Load(reader);
            var x = token.Value<double?>(nameof(GameVector3.X));
            var y = token.Value<double?>(nameof(GameVector3.Y));
            var z = token.Value<double?>(nameof(GameVector3.Z));

            if (x.HasValue && y.HasValue && z.HasValue)
            {
                return new GameVector3(x.Value, y.Value, z.Value);
            }
        }

        throw new JsonSerializationException($"Unsupported token {reader.TokenType} for GameVector3.");
    }
}
