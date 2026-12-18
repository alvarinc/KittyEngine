using KittyEngine.Contracts.Client.Model;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Rendering.Wpf.Client.Outputs;
using KittyEngine.Infrastructure.Services.IoC;
using System.Windows;
using System.Windows.Controls;

namespace KittyEngine.Rendering.Wpf;

public static class WpfUiBridge
{
    public static bool ShowLoginDialog(out LoginResult? loginResult)
    {
        var dialog = new LoginDialog();
        if (dialog.ShowDialog() == true)
        {
            loginResult = dialog.LoginResult;
            return true;
        }

        loginResult = null;
        return false;
    }

    public static void AttachHost(IServiceContainer container, object placeholder)
    {
        ArgumentNullException.ThrowIfNull(container);
        var hostPlaceholder = placeholder as Grid ?? throw new ArgumentException("placeholder must be a WPF Grid", nameof(placeholder));

        hostPlaceholder.Children.Clear();
        hostPlaceholder.Children.Add((UIElement)container.Get<IGameHost>().HostControl);
    }

    public static void InvokeOnPlaceholder(object placeholder, Action callback)
    {
        var hostPlaceholder = placeholder as Grid ?? throw new ArgumentException("placeholder must be a WPF Grid", nameof(placeholder));
        ArgumentNullException.ThrowIfNull(callback);

        hostPlaceholder.Dispatcher.Invoke(() => callback());
    }
}
