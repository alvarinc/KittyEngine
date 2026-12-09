using KittyEngine.Contracts.Client.Outputs;

namespace KittyEngine.Core.Graphics
{
    public interface IRenderer
    {
        void RegisterOutput(IGameHost host);

        void RenderFrame(RenderSnapshot snapshot);
    }
}
