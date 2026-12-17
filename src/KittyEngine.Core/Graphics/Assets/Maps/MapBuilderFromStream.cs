using Newtonsoft.Json;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Math;
using System.IO;

namespace KittyEngine.Core.Graphics.Assets.Maps
{
    public class MapBuilderFromStream : IMapBuilder
    {
        private static readonly JsonSerializerSettings MapSerializationSettings = new()
        {
            Converters = new List<JsonConverter>
            {
                new GameColor4JsonConverter(),
                new GamePoint3JsonConverter(),
                new GameVector3JsonConverter()
            }
        };

        public string MapName => _mapBuilder.MapName;

        public GamePoint3 PlayerPosition => _mapBuilder.PlayerPosition;

        public GameVector3 PlayerLookDirection => _mapBuilder.PlayerLookDirection;

        private MapBuilderFromDefinition _mapBuilder;

        public MapBuilderFromStream(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                var json = reader.ReadToEnd();
                var mapDefinition = JsonConvert.DeserializeObject<MapDefinition>(json, MapSerializationSettings);
                _mapBuilder = new MapBuilderFromDefinition(mapDefinition);
            }
        }

        public MapDefinition CreateMap()
        {
            return _mapBuilder.CreateMap();
        }
    }
}
