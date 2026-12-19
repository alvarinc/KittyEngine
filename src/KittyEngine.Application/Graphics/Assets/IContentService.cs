using System.Drawing;

namespace KittyEngine.Application.Graphics.Assets
{
    public interface IContentService
    {
        void RegisterSource(IContentSource source);
        ContentSourceDescription[] GetSources();
        void RemoveSource(ContentSourceDescription sourceDescription);

        string[] GetResources(AssetType contentType);
        Stream GetStream(AssetType contentType, string resourceName);
        Bitmap GetBitmap(AssetType contentType, string resourceName);
    }
}
