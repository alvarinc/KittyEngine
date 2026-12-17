using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Math;
using System.Collections.Generic;

namespace KittyEngine.Application.Graphics.Assets.Maps.Predefined
{
    public class EmptyMapBuilder : IMapBuilder
    {
        public string MapName => PredefinedMapNames.Empty;

        public GamePoint3 PlayerPosition => new GamePoint3(10, 11, 70);

        public GameVector3 PlayerLookDirection => new GameVector3(0, 0, -1);

        public MapDefinition CreateMap()
        {
            var level = new MapDefinition();
            level.Name = MapName;
            level.PlayerPosition = PlayerPosition;
            level.PlayerLookDirection = PlayerLookDirection;

            level.Skyboxes = new List<SkyboxDefinition>();
            level.Lights = new List<LightDefinition>();
            level.Volumes = new List<VolumeDefinition>();

            return level;
        }
    }
}
