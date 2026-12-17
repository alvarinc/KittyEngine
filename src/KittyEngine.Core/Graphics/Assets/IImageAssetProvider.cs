using KittyEngine.Domain.Graphics.Models.Definitions;
using System.Drawing;

namespace KittyEngine.Core.GameEngine.Graphics.Assets
{
    public interface IImageAssetProvider
    {
        Bitmap GetBitmap(AssetType contentType, string resourceName);
        Bitmap GetSkyboxPart(string resourceName, SkyboxFace face);
    }
}