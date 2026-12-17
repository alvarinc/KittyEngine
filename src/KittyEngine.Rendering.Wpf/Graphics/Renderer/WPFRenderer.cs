using KittyEngine.Rendering.Wpf.Client.Outputs;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Domain.Graphics;
using KittyEngine.Application.Graphics;
using KittyEngine.Application.Graphics.Renderer;

namespace KittyEngine.Rendering.Wpf.Graphics.Renderer
{
    public class WPFRenderer : IRenderer
    {
        private IGameHost _host;
        private bool _initialized = false;

        private IGameWorldRenderer _gameWorldRenderer;
        private string _mapFingerprint = string.Empty;

        public WPFRenderer(IGameWorldRenderer gameWorldRenderer)
        {
            _gameWorldRenderer = gameWorldRenderer;
        }

        public void RegisterOutput(IGameHost host)
        {
            _host = host;
            _gameWorldRenderer.RegisterOutput(_host);
        }

        public void RenderFrame(RenderSnapshot snapshot)
        {
            var player = snapshot.Players.FirstOrDefault(x => x.Guid == snapshot.LocalPlayerId);
            if (player == null)
            {
                return;
            }

            if (!_initialized || _mapFingerprint != snapshot.MapFingerprint)
            {
                _host.InvokeOnUiThread(() =>
                {
                    _gameWorldRenderer.LoadGameWorld(snapshot.Map);
                });

                _initialized = true;
                _mapFingerprint = snapshot.MapFingerprint;
            }

            _host.InvokeOnUiThread(() =>
            {
                _gameWorldRenderer.UpdateCamera(player);
                _gameWorldRenderer.UpdatePlayers(snapshot.Players, player.PeerId);
            });
        }
    }
}
