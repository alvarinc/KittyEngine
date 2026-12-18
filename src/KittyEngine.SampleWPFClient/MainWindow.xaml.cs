using KittyEngine.Rendering.Wpf;
using KittyEngine.SampleMaps;
using KittyEngine.Contracts.Composition;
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
            if (WpfEngine.ShowLoginDialog(out var loginResult) == true)
            {
                WpfEngine.StartClient(
                    player: loginResult.PlayerInput, 
                    server: loginResult.ServerInput, 
                    placeholder: gameView, 
                    onloadBehaviors: behaviors => behaviors.AddComposer(new RegisterSampleAssetsBehavior()),
                    onTerminate: () => Close());
            }
            else
            {
                Close();
            }
        }
    }
}