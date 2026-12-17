using KittyEngine.Domain.Math;

namespace KittyEngine.Core.Graphics.Models.Definitions
{
    public class MapDefinition
    {
        public string Name { get; set; }
        public GamePoint3 PlayerPosition { get; set; }
        public GameVector3 PlayerLookDirection { get; set; }

        public List<LightDefinition> Lights { get; set; }
        public List<SkyboxDefinition> Skyboxes { get; set; }
        public List<VolumeDefinition> Volumes { get; set; }
    }
}
