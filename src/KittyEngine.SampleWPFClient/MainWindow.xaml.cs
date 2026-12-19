using KittyEngine.Contracts.Composition;
using KittyEngine.Infrastructure.Client;
using KittyEngine.Rendering.Wpf;
using KittyEngine.SampleMaps;
using System.Windows;

namespace KittyEngine.SampleWPFClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ContentRendered += (sender, e) => StartGame();
        }

        private void StartGame()
        {
            if (WpfUiBridge.ShowLoginDialog(out var loginResult))
            {
                var builder = ClientApplication.CreateBuilder();

                // Client configuration
                builder.Options.Player = loginResult!.PlayerInput;
                builder.Options.Server = loginResult.ServerInput;

                // Configure default behaviors
                builder.AddKittyClientEngine();
                builder.AddFpsClientBehaviors();

                builder.UseWpf(placeholder: gameView, onTerminate: Close);

                // Configure custom behaviors
                builder.ConfigureBehaviors(behaviors =>
                {
                    behaviors.AddComposer(new RegisterSampleAssetsBehavior());
                });

                // Build app
                var app = builder.Build();

                // Run app
                app.Run();
            }
            else
            {
                Close();
            }
        }
    }
}