using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Domain.Graphics;

namespace KittyEngine.Application.Graphics
{
    public interface IRenderer
    {
        void RegisterOutput(IGameHost host);

        void RenderFrame(RenderSnapshot snapshot);
    }
}
