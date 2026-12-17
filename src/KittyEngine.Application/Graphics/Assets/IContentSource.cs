using System.Drawing;

namespace KittyEngine.Application.Graphics.Assets
{
    public interface IContentSource
    {
        ContentSourceDescription Description { get; }
        string[] GetResources(AssetType contentType);
        Stream GetStream(AssetType contentType, string resourceName);
        Bitmap GetBitmap(AssetType contentType, string resourceName);
    }
}
