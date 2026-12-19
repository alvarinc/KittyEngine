using KittyEngine.Rendering.Wpf.Graphics.Models.Builders;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Application.Graphics.Renderer;

namespace KittyEngine.Rendering.Wpf.Graphics.Renderer
{
    public class GameWorldBuilder : IGameWorldBuilder
    {
        private ILayeredModel3DFactory _layeredModel3DFactory;

        public GameWorldBuilder(ILayeredModel3DFactory layeredModel3DFactory)
        {
            _layeredModel3DFactory = layeredModel3DFactory;
        }

        public List<object> Create(MapDefinition mapDefinition)
        {
            var level = new List<object>();

            var definitions = new List<ModelBaseDefinition>();
            definitions.AddRange(mapDefinition.Lights);
            definitions.AddRange(mapDefinition.Skyboxes);
            definitions.AddRange(mapDefinition.Volumes);

            definitions = definitions.OrderBy(x => x.Index).ToList();

            foreach (var definition in definitions)
            {
                level.Add(_layeredModel3DFactory.Build(definition));
            }

            return level;
        }
    }
}
