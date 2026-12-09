using KittyEngine.Application.State;
using KittyEngine.Contracts.Client.Outputs;
using System.Windows.Controls;
using System.Windows.Input;

namespace KittyEngine.Rendering.Wpf.Client.Outputs
{
    public class OutputFactory : IOutputFactory
    {
        private Dictionary<OutputTypes, Func<UserControl>> _outputBuilders;

        private ClientState _clientState;

        public OutputFactory(ClientState clientState)
        {
            _clientState = clientState;
            _outputBuilders = new Dictionary<OutputTypes, Func<UserControl>>
            {
                { OutputTypes.StartupScreen, () => new StartupScreen(_clientState) },
                //{ OutputTypes.OutGameMenu, () => new Menus.OutGameMenu.MainMenu() },
                //{ OutputTypes.LoadScreen, () => new LoadScreen() },
                { OutputTypes.InGameMenu, () => new Menus.InGameMenu.MainMenu(_clientState) },
                //{ OutputTypes.HeadUpDisplay, () => new HeadUpDisplay() },
                { OutputTypes.ExitScreen, () => new ExitScreen(_clientState) },
            };
        }

        public object CreateRenderSurface()
        {
            return new Viewport3D
            {
                ClipToBounds = true,
                Focusable = true,
                Cursor = Cursors.None,
            };
        }

        public object CreateOutput(OutputTypes type)
        {
            if (_outputBuilders.ContainsKey(type))
            {
                return _outputBuilders[type]();
            }

            return null;
        }
    }
}
