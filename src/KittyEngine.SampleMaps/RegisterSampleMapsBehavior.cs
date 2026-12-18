using KittyEngine.Application.Graphics.Assets;
using KittyEngine.Application.Graphics.Assets.Maps;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.SampleMaps.Maze;
using System.Reflection;
using KittyEngine.Contracts.Composition;

namespace KittyEngine.SampleMaps
{
    public class RegisterSampleAssetsBehavior : CompositionBehavior
    {
        public override void OnConfigureServices(IServiceContainer container)
        {
            container.Get<IContentService>().RegisterSource(new EmbeddedContentSource(Assembly.GetExecutingAssembly()));
        }
    }

    public class RegisterSampleMapsBehavior : CompositionBehavior
    {
        public override void OnConfigureServices(IServiceContainer container)
        {
            container.Get<IMapBuilderFactory>().RegisterMap(new MazeMapBuilder());
        }
    }
}
