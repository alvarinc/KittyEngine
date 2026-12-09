using System.Windows.Media;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.Graphics.Models.Definitions
{
    public abstract class ModelBaseDefinition
    {
        public int Index { get; set; }
        public Color Color { get; set; }
        public GamePoint3 Position { get; set; }
        public double RotationAxisX { get; set; }
        public double RotationAxisY { get; set; }
        public double RotationAxisZ { get; set; }
    }
}
