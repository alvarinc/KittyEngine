using System.Windows.Media;

namespace KittyEngine.Core.Graphics.Models.Definitions
{
    public class ModelMetadata
    {
        public ModelKind Type;
        public Color Color { get; set; }
        public bool UseBackMaterial { get; set; }
    }
}
