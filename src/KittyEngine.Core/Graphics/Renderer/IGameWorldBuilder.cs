using KittyEngine.Core.Graphics.Models.Definitions;

namespace KittyEngine.Core.Graphics.Renderer
{
    public interface IGameWorldBuilder
    {
        List<object> Create(MapDefinition mapDefinition);
    }
}
