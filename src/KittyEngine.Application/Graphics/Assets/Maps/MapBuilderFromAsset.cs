
namespace KittyEngine.Application.Graphics.Assets.Maps
{
    public class MapBuilderFromAsset : MapBuilderFromStream
    {
        public MapBuilderFromAsset(IContentService contentService, string path)
            :base(contentService.GetStream(AssetType.Map, path))
        {
        }
    }
}
