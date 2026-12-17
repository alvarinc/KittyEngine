using KittyEngine.Domain.Math;

namespace KittyEngine.Core.Graphics.Models.Definitions
{
    public class SkyboxMetadata
    {
        public string Name { get; set; }
        public int Size { get; set; }
        public GameVector3 Normal { get; set; }
        public bool UseBackMaterial { get; set; }
    }
}
