using KittyEngine.Domain.Math;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DrawingColor = System.Drawing.Color;

namespace KittyEngine.Application.Graphics.Assets.Maps;

internal sealed class GameColor4JsonConverter : JsonConverter<GameColor4>
{
    public override void WriteJson(JsonWriter writer, GameColor4 value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName(nameof(GameColor4.A));
        writer.WriteValue(value.A);
        writer.WritePropertyName(nameof(GameColor4.R));
        writer.WriteValue(value.R);
        writer.WritePropertyName(nameof(GameColor4.G));
        writer.WriteValue(value.G);
        writer.WritePropertyName(nameof(GameColor4.B));
        writer.WriteValue(value.B);
        writer.WriteEndObject();
    }

    public override GameColor4 ReadJson(JsonReader reader, Type objectType, GameColor4 existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.String)
        {
            var raw = (string?)reader.Value;
            if (!string.IsNullOrWhiteSpace(raw))
            {
                if (TryParseHex(raw, out var hexColor))
                {
                    return hexColor;
                }

                var drawingColor = DrawingColor.FromName(raw);
                if (drawingColor.IsKnownColor || drawingColor.IsNamedColor)
                {
                    return new GameColor4(drawingColor.A, drawingColor.R, drawingColor.G, drawingColor.B);
                }
            }

            throw new JsonSerializationException($"Invalid GameColor4 value: '{raw}'.");
        }

        if (reader.TokenType == JsonToken.StartObject)
        {
            var token = JToken.Load(reader);
            var a = token.Value<byte?>(nameof(GameColor4.A));
            var r = token.Value<byte?>(nameof(GameColor4.R));
            var g = token.Value<byte?>(nameof(GameColor4.G));
            var b = token.Value<byte?>(nameof(GameColor4.B));

            if (r.HasValue && g.HasValue && b.HasValue)
            {
                return new GameColor4(a ?? 255, r.Value, g.Value, b.Value);
            }
        }

        throw new JsonSerializationException($"Unsupported token {reader.TokenType} for GameColor4.");
    }

    private static bool TryParseHex(string raw, out GameColor4 color)
    {
        color = default;
        if (!raw.StartsWith('#'))
        {
            return false;
        }

        var hex = raw[1..];
        if (hex.Length == 8)
        {
            if (TryParseByte(hex[0..2], out var a)
                && TryParseByte(hex[2..4], out var r)
                && TryParseByte(hex[4..6], out var g)
                && TryParseByte(hex[6..8], out var b))
            {
                color = new GameColor4(a, r, g, b);
                return true;
            }
        }
        else if (hex.Length == 6)
        {
            if (TryParseByte(hex[0..2], out var r)
                && TryParseByte(hex[2..4], out var g)
                && TryParseByte(hex[4..6], out var b))
            {
                color = new GameColor4(255, r, g, b);
                return true;
            }
        }

        return false;
    }

    private static bool TryParseByte(string hex, out byte value)
    {
        return byte.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out value);
    }
}
