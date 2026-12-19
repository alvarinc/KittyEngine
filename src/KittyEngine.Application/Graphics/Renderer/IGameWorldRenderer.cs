using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Graphics;

namespace KittyEngine.Application.Graphics.Renderer
{
    public interface IGameWorldRenderer
    {
        void RegisterOutput(IGameHost host);
        void LoadGameWorld(MapDefinition mapDefinition);
        void UpdateCamera(RenderPlayerSnapshot player);
        void UpdatePlayers(IReadOnlyList<RenderPlayerSnapshot> players, int localPeerId);
    }
}