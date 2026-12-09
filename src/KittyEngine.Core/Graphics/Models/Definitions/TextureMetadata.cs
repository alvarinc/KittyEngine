namespace KittyEngine.Core.Graphics.Models.Definitions
{
    public class TextureMetadata
    {
        public string Name { get; set; }
        public TextureTileMode TileMode { get; set; }
        public TextureStretchMode Stretch { get; set; }
        public double RatioX { get; set; }
        public double RatioY { get; set; }
    }
}
