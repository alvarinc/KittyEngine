using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Graphics.Assets.Maps
{
    public class MapBuilderFromDefinition : IMapBuilder
    {
        public string MapName => _mapDefinition.Name;

        public GamePoint3 PlayerPosition => _mapDefinition.PlayerPosition;

        public GameVector3 PlayerLookDirection => _mapDefinition.PlayerLookDirection;

        private MapDefinition _mapDefinition;

        public MapBuilderFromDefinition(MapDefinition mapDefinition)
        {
            _mapDefinition = mapDefinition;
        }

        public MapDefinition CreateMap()
        {
            return _mapDefinition;
        }
    }
}
