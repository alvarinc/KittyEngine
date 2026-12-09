using KittyEngine.Core.Graphics.Assets.Maps;
using KittyEngine.Core.Graphics.Models.Definitions;
using KittyEngine.Game.Math;
using System.Windows.Media;

namespace KittyEngine.SampleMaps.Maze
{
    public class MazeMapBuilder : IMapBuilder
    {
        public string MapName => $"Random Maze {SizeX} x {SizeZ}";

        public GamePoint3 PlayerPosition => new GamePoint3(20, 2, 20);

        public GameVector3 PlayerLookDirection => new GameVector3(1, 0, 1);

        public int SizeX { get; set; }
        public int SizeZ { get; set; }

        private MazeNode[,] _nodes;

        public MazeMapBuilder()
        {
            SizeX = 8;
            SizeZ = 12;
        }

        public MazeMapBuilder(int sizeX, int sizeZ, MazeNode[,] nodes)
        {
            SizeX = sizeX;
            SizeZ = sizeZ;
            _nodes = nodes;
        }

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
                Color = Colors.AntiqueWhite,
                Position = new GamePoint3(-5000, -5000, -5000),
                Metadata = new SkyboxMetadata { Normal = new GameVector3(-3, -4, -5), Size = 10000 }
            });

            // Maze
            var mazeBuilder = new MazeBuilder();

            if (_nodes == null)
            {
                _nodes = mazeBuilder.MakeNodes(SizeX, SizeZ);
                mazeBuilder.FindSpanningTree(_nodes[0, 0]);
            }

            level.Volumes = new List<VolumeDefinition>();
            level.Volumes.AddRange(mazeBuilder.CreateMazeVolumes(_nodes));

            return level;
        }
    }
}
