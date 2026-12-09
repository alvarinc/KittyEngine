using KittyEngine.Core.Graphics.Models.Definitions;
using KittyEngine.Game.Math;
using System.Windows.Media;

namespace KittyEngine.Core.Graphics.Assets.Maps.Predefined
{
    public class NewMapBuilder : IMapBuilder
    {
        public string MapName => PredefinedMapNames.New;

        public GamePoint3 PlayerPosition => new GamePoint3(10, 1, 70);

        public GameVector3 PlayerLookDirection => new GameVector3(0, 0, -1);

        public MapDefinition CreateMap()
        {
            var level = new MapDefinition();
            level.Name = MapName;
            level.PlayerPosition = PlayerPosition;
            level.PlayerLookDirection = PlayerLookDirection;

            // Lights
            level.Lights = new List<LightDefinition>();
            level.Lights.Add(new LightDefinition
            {
                Color = Colors.Transparent,
                Metadata = new LightMetadata
                {
                    Direction = new GameVector3(-3, -4, -5)
                }
            });

            level.Lights.Add(new LightDefinition
            {
                Color = Colors.Transparent,
                Metadata = new LightMetadata
                {
                    Direction = new GameVector3(3, 4, 5)
                }
            });

            // Sky box
            level.Skyboxes = new List<SkyboxDefinition>();
            level.Skyboxes.Add(new SkyboxDefinition
            {
                Color = Colors.Black,
                Position = new GamePoint3(-5000, -5000, -5000),
                Metadata = new SkyboxMetadata { Normal = new GameVector3(-3, -4, -5), Size = 10000 }
            });

            // Origin
            level.Volumes = new List<VolumeDefinition>();
            level.Volumes.Add(CreateVolume(Colors.White, 0, 0, 0, 0.5));
            level.Volumes.Add(CreateVolume(Colors.LightGreen, 0, 0.5, 0, 0.5, 15, 0.5));
            level.Volumes.Add(CreateVolume(Colors.Red, 0.5, 0, 0, 15, 0.5, 0.5));
            level.Volumes.Add(CreateVolume(Colors.Blue, 0, 0, 0.5, 0.5, 0.5, 15));

            // Floor : central
            var midFloorSize = 100;

            // floor
            level.Volumes.Add(CreateVolume(Colors.LightGray, -midFloorSize, -1, -midFloorSize, midFloorSize * 2, 1, midFloorSize * 2));

            // top
            level.Volumes.Add(CreateVolume(Colors.LightGray, -midFloorSize, midFloorSize * 2, -midFloorSize, midFloorSize * 2, 1, midFloorSize * 2));

            // front
            level.Volumes.Add(CreateVolume(Colors.LightGray, -midFloorSize, 0, -midFloorSize, midFloorSize * 2, midFloorSize * 2, 1));

            // back
            level.Volumes.Add(CreateVolume(Colors.LightGray, -midFloorSize, 0, midFloorSize, midFloorSize * 2, midFloorSize * 2, 1));

            // left
            level.Volumes.Add(CreateVolume(Colors.LightGray, -midFloorSize, 0, -midFloorSize, 1, midFloorSize * 2, midFloorSize * 2));

            // right
            level.Volumes.Add(CreateVolume(Colors.LightGray, midFloorSize, 0, -midFloorSize, 1, midFloorSize * 2, midFloorSize * 2));

            return level;
        }

        private VolumeDefinition CreateVolume(Color color, double x, double y, double z, double size)
        {
            return CreateVolume(color, x, y, z, size, size, size);
        }

        private VolumeDefinition CreateVolume(Color color, double x, double y, double z, double xSize, double ySize, double zSize)
        {
            return new VolumeDefinition
            {
                Color = color,
                Position = new GamePoint3(x, y, z),
                Metadata = new VolumeMetadata
                {
                    UseBackMaterial = true,
                    XSize = xSize,
                    YSize = ySize,
                    ZSize = zSize,
                }
            };
        }
    }
}
