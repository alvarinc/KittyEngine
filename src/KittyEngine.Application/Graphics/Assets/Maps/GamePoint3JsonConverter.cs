using KittyEngine.Domain.Math;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KittyEngine.Application.Graphics.Assets.Maps;

internal sealed class GamePoint3JsonConverter : JsonConverter<GamePoint3>
{
    public override void WriteJson(JsonWriter writer, GamePoint3? value, JsonSerializer serializer)
    {
        if (value is null)
        {
            writer.WriteNull();
            return;
        }

        writer.WriteValue($"{value.X},{value.Y},{value.Z}");
    }

    public override GamePoint3 ReadJson(JsonReader reader, Type objectType, GamePoint3? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.String)
        {
            var raw = (string?)reader.Value;
            if (GameVector3.TryParse(raw, out var vector))
            {
                return new GamePoint3(vector.X, vector.Y, vector.Z);
            }

            throw new JsonSerializationException($"Invalid GamePoint3 value: '{raw}'.");
        }

        if (reader.TokenType == JsonToken.StartObject)
        {
            var token = JToken.Load(reader);
            var x = token.Value<double?>(nameof(GamePoint3.X));
            var y = token.Value<double?>(nameof(GamePoint3.Y));
            var z = token.Value<double?>(nameof(GamePoint3.Z));

            if (x.HasValue && y.HasValue && z.HasValue)
            {
                return new GamePoint3(x.Value, y.Value, z.Value);
            }
        }

        throw new JsonSerializationException($"Unsupported token {reader.TokenType} for GamePoint3.");
    }
}
