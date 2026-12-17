using KittyEngine.Domain.Math;

namespace KittyEngine.Core.Graphics.Models.Definitions
{
    public class ModelMetadata
    {
        public ModelKind Type;
        public GameColor4 Color { get; set; }
        public bool UseBackMaterial { get; set; }
    }
}
