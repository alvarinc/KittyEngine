using KittyEngine.Domain.Graphics.Models.Definitions;
namespace KittyEngine.Application.Graphics.Renderer
{
    public interface IGameWorldBuilder
    {
        List<object> Create(MapDefinition mapDefinition);
    }
}
