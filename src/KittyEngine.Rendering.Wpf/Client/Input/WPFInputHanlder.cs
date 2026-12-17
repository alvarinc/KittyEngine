using KittyEngine.Core.Client.Behaviors;
using KittyEngine.Application.Server;
using KittyEngine.Rendering.Wpf.Client.Input;
using KittyEngine.Contracts.Client.Input.Models;
using KittyEngine.Application.Client.Input;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Rendering.Wpf.Client.Input.WPFKeyboard;
using KittyEngine.Rendering.Wpf.Client.Input.WPFMouse;
using KittyEngine.Rendering.Wpf.Client.Outputs;
using System.Windows.Controls;

namespace KittyEngine.Rendering.Wpf.Client.Input
{
    internal class WPFInputHanlder : IInputHandler
    {
        private IClientBehaviorContainer _behaviorContainer;

        private WPFKeyboardListener _keyboardListener;
        private WPFMouseListener _mouseListener;

        public WPFInputHanlder(IClientBehaviorContainer behaviorContainer)
        {
            _behaviorContainer = behaviorContainer;

            _keyboardListener = new WPFKeyboardListener();
            _mouseListener = new WPFMouseListener();
        }

        public bool IsEnabled => _keyboardListener.IsEnabled;

        public void Disable()
        {
            _keyboardListener.Disable();
            _mouseListener.Disable();
        }

        public void Enable()
        {
            _keyboardListener.Enable();
            _mouseListener.Enable();
        }

        public void Reset()
        {
            _keyboardListener.Reset();
            _mouseListener.Reset();
        }

        public void RegisterEvents(object gameHost)
        {
            var gameHostInterface = gameHost as IGameHost;
            if (gameHostInterface == null)
            {
                throw new ArgumentException("gameHost must be of type IGameHost");
            }

            _keyboardListener.RegisterKeyboardEvents(() => (UserControl)gameHostInterface.HostControl);
            _mouseListener.RegisterMouseEvents(() => (UserControl)gameHostInterface.HostControl, () => (Viewport3D)gameHostInterface.RenderSurface);
        }

        public List<GameCommandInput> HandleEvents(KittyEngine.Domain.State.GameState gameState, string playerId)
        {
            var results = new List<GameCommandInput>();
            var clientBehaviors = _behaviorContainer.GetBehaviors();

            _keyboardListener.HandleEvents(input => 
            {
                var commands = clientBehaviors
                    .Select(behavior => behavior.OnKeyboardEvent(gameState, playerId, input))
                    .Where(command => command != null);

                results.AddRange(commands);
            });

            _mouseListener.HandleEvents(input =>
            {
                var commands = clientBehaviors
                    .Select(behavior => behavior.OnMouseEvent(gameState, playerId, input))
                    .Where(command => command != null);

                results.AddRange(commands);
            });

            return results;
        }
    }
}
