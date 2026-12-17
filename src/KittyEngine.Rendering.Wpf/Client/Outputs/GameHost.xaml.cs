using KittyEngine.Rendering.Wpf.Client.Input;
using KittyEngine.Application.Client.Input;
using KittyEngine.Application.Client;
using KittyEngine.Application.State;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Application.Graphics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace KittyEngine.Rendering.Wpf.Client.Outputs
{
    /// <summary>
    /// Interaction logic for GameHost.xaml
    /// </summary>
    public partial class GameHost : UserControl, IGameHost
    {
        private ClientState _clientState;

        private IOutputFactory _outputFactory;

        private ClientMode? _previousClientMode;

        private IInputHandler _inputHandler;

        private IRenderer _renderer;

        private ISynchronizableOutput _hud;
        private DispatcherTimer _renderTimer;
        private Action _renderCallback;

        public object RenderSurface 
        { 
            get 
            { 
                if (gameViewportHost.Children.Count > 0)
                {
                    return gameViewportHost.Children[0];
                }

                return null;
            } 
        }

        public object HostControl => this;

        public GameHost(IOutputFactory outputFactory, IInputHandler inputHandler, IRenderer renderer, ClientState clientState)
        {
            InitializeComponent();

            _outputFactory = outputFactory;
            gameViewportHost.Children.Clear();
            gameViewportHost.Children.Add((UIElement)_outputFactory.CreateRenderSurface());

            _inputHandler = inputHandler;
            _inputHandler.RegisterEvents(this);

            _renderer = renderer;
            _renderer.RegisterOutput(this);

            _clientState = clientState;

            Focusable = true;

            if (string.IsNullOrEmpty(Thread.CurrentThread.Name))
            {
                Thread.CurrentThread.Name = "UIThread";
            }

            Loaded += (s, e) =>
            {
                Focus();
                StartRenderLoop();
            };

            Unloaded += (s, e) => _renderTimer?.Stop();
        }

        public void SetRenderCallback(Action callback)
        {
            _renderCallback = callback ?? throw new ArgumentNullException(nameof(callback));
        }

        public void InvokeOnUiThread(Action callback)
        {
            Dispatcher.Invoke(callback);
        }

        private void StartRenderLoop()
        {
            _renderTimer = new DispatcherTimer(DispatcherPriority.Render, Dispatcher)
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            _renderTimer.Tick += (s, e) => _renderCallback?.Invoke();
            _renderTimer.Start();
        }

        public void Synchronize()
        {
            if (_previousClientMode.HasValue && _previousClientMode == _clientState.Mode)
            {
                if (_clientState.Mode == ClientMode.ServerLoading || _clientState.Mode == ClientMode.ServerLoaded)
                {
                    var synchronizable = menuHost.Children[0] as ISynchronizableOutput;
                    if (synchronizable != null)
                    {
                        synchronizable.Synchronize();
                    }
                }

                return;
            }

            ImageSource inGameScreenshot = null;
            if (_clientState.Mode == ClientMode.InGameMenu)
            {
                inGameScreenshot = TakeScreenshot();
            }

            menuHost.Visibility = Visibility.Collapsed;
            gameViewportHost.Visibility = Visibility.Collapsed;
            gameHeadUpDisplayHost.Visibility = Visibility.Collapsed;

            switch (_clientState.Mode)
            {
                case ClientMode.Startup:
                    _hud = null;
                    menuHost.Children.Clear();
                    menuHost.Children.Add((UIElement)_outputFactory.CreateOutput(OutputTypes.StartupScreen));
                    menuHost.Visibility = Visibility.Visible;
                    break;
                //    case GameMode.OutGameMenu:
                //        _hud = null;
                //        menuHost.Children.Clear();
                //        menuHost.Children.Add(OutputFactory.CreateOutput(OutputTypes.OutGameMenu));
                //        menuHost.Visibility = Visibility.Visible;
                //        break;
                //    case GameMode.ServerLoading:
                //    case GameMode.ServerLoaded:
                //        if (_previousGameMode == GameMode.ServerLoading || _previousGameMode == GameMode.ServerLoaded)
                //        {
                //            menuHost.Visibility = Visibility.Visible;
                //            var synchronizable = menuHost.Children[0] as ISynchronizableOutput;
                //            if (synchronizable != null)
                //            {
                //                synchronizable.Synchronize();
                //            }

                //            break;
                //        }

                //        _hud = null;
                //        menuHost.Children.Clear();
                //        menuHost.Children.Add(OutputFactory.CreateOutput(OutputTypes.LoadScreen));
                //        menuHost.Visibility = Visibility.Visible;
                //        break;
                case ClientMode.InGame:
                    menuHost.Children.Clear();
                    gameViewportHost.Visibility = Visibility.Visible;

                    gameHeadUpDisplayHost.Children.Clear();
                    _hud = null;

                    //if (State.HUD.IsEnabled)
                    //{
                    //    var hudControl = OutputFactory.CreateOutput(OutputTypes.HeadUpDisplay);
                    //    _hud = hudControl as ISynchronizableOutput;
                    //    gameHeadUpDisplayHost.Children.Add(hudControl);
                    //    gameHeadUpDisplayHost.Visibility = Visibility.Visible;
                    //}
                    //Focus();
                    break;
                case ClientMode.InGameMenu:
                    menuHost.Children.Clear();
                    var inGameMenu = (UIElement)_outputFactory.CreateOutput(OutputTypes.InGameMenu);
                    var imageMenu = inGameMenu as Menus.InGameMenu.IImageMenu;
                    if (imageMenu != null)
                    {
                        imageMenu.InGameScreenShot = inGameScreenshot;
                    }

                    menuHost.Children.Add(inGameMenu);
                    menuHost.Visibility = Visibility.Visible;
                    break;
                case ClientMode.Exit:
                    _hud = null;
                    menuHost.Children.Clear();
                    menuHost.Children.Add((UIElement)_outputFactory.CreateOutput(OutputTypes.ExitScreen));
                    break;
            }

            if (_clientState.Mode == ClientMode.InGame)
            {
                _inputHandler.Enable();
                _inputHandler.Reset();
            }
            else
            {
                _inputHandler.Disable();
            }

            //State.HUD.Control = _hud;
            _previousClientMode = _clientState.Mode;
            Focus();
        }

        private ImageSource TakeScreenshot()
        {
            var screenshoot = new RenderTargetBitmap(
               (int)canvas.ActualWidth,
               (int)canvas.ActualHeight, 96, 96, PixelFormats.Pbgra32);

            screenshoot.Render(canvas);

            return screenshoot;
        }

        private void UserControl_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.F11)
            {
                var inputHandlerEnabled = _inputHandler.IsEnabled;
                if (inputHandlerEnabled)
                {
                    _inputHandler.Disable();
                }

                var parentWindow = Window.GetWindow(this);
                if (_clientState.ClientWindow.IsInFullScreenMode)
                {
                    parentWindow.WindowStyle = ToWpfWindowStyle(_clientState.ClientWindow.NormalWindowsStyle);
                    parentWindow.Topmost = _clientState.ClientWindow.NormalTopmost;
                    parentWindow.WindowState = ToWpfWindowState(_clientState.ClientWindow.NormalWindowsState);
                    _clientState.ClientWindow.IsInFullScreenMode = false;
                }
                else
                {
                    _clientState.ClientWindow.NormalWindowsStyle = ToCoreWindowStyle(parentWindow.WindowStyle);
                    _clientState.ClientWindow.NormalWindowsState = ToCoreWindowState(parentWindow.WindowState);
                    _clientState.ClientWindow.NormalTopmost = parentWindow.Topmost;
                    parentWindow.WindowStyle = WindowStyle.None;
                    parentWindow.Topmost = true;
                    parentWindow.WindowState = WindowState.Normal;
                    parentWindow.WindowState = WindowState.Maximized;
                    _clientState.ClientWindow.IsInFullScreenMode = true;
                }

                if (inputHandlerEnabled)
                {
                    _inputHandler.Enable();
                }
            }
            //else if (e.Key == System.Windows.Input.Key.F12)
            //{
            //    if (terminalHost.Children.Count > 0)
            //    {
            //        terminalHost.Children.Clear();
            //        Focus();
            //        KeyboardListener.IsEnabled = true;
            //    }
            //    else if (State.Shared.Terminal.IsEnabled)
            //    {
            //        KeyboardListener.IsEnabled = false;
            //        var control = new TerminalControl();
            //        control.Height = ActualHeight / 2 - 10;
            //        terminalHost.Children.Add(control);
            //    }
            //}
        }

        private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            //if (terminalHost.Children.Count > 0)
            //{
            //    var control = terminalHost.Children[0] as TerminalControl;
            //    control.Height = ActualHeight / 2 - 10;
            //}
        }

        private static WindowStyleState ToCoreWindowStyle(WindowStyle style) =>
            style switch
            {
                WindowStyle.None => WindowStyleState.None,
                WindowStyle.SingleBorderWindow => WindowStyleState.SingleBorderWindow,
                WindowStyle.ThreeDBorderWindow => WindowStyleState.ThreeDBorderWindow,
                WindowStyle.ToolWindow => WindowStyleState.ToolWindow,
                _ => WindowStyleState.SingleBorderWindow
            };

        private static WindowStyle ToWpfWindowStyle(WindowStyleState style) =>
            style switch
            {
                WindowStyleState.None => WindowStyle.None,
                WindowStyleState.SingleBorderWindow => WindowStyle.SingleBorderWindow,
                WindowStyleState.ThreeDBorderWindow => WindowStyle.ThreeDBorderWindow,
                WindowStyleState.ToolWindow => WindowStyle.ToolWindow,
                _ => WindowStyle.SingleBorderWindow
            };

        private static WindowDisplayState ToCoreWindowState(WindowState state) =>
            state switch
            {
                WindowState.Normal => WindowDisplayState.Normal,
                WindowState.Minimized => WindowDisplayState.Minimized,
                WindowState.Maximized => WindowDisplayState.Maximized,
                _ => WindowDisplayState.Normal
            };

        private static WindowState ToWpfWindowState(WindowDisplayState state) =>
            state switch
            {
                WindowDisplayState.Normal => WindowState.Normal,
                WindowDisplayState.Minimized => WindowState.Minimized,
                WindowDisplayState.Maximized => WindowState.Maximized,
                _ => WindowState.Normal
            };
    }
}
