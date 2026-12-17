using KittyEngine.Domain.Graphics.Models.Definitions;
using System.Drawing;

namespace KittyEngine.Application.Graphics.Assets
{
    public interface IImageAssetProvider
    {
        Bitmap GetBitmap(AssetType contentType, string resourceName);
        Bitmap GetSkyboxPart(string resourceName, SkyboxFace face);
    }
}