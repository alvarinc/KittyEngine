using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Infrastructure.Client;

namespace KittyEngine.Rendering.Wpf
{
    public class WpfClientApplicationHost : IClientApplicationHost
    {
        private readonly object _placeholder;
        private readonly Action? _onTerminate;
        private readonly IServiceContainer _services;

        public WpfClientApplicationHost(IServiceContainer services, object placeholder, Action? onTerminate)
        {
            ArgumentNullException.ThrowIfNull(placeholder);
            ArgumentNullException.ThrowIfNull(services);

            _services = services;
            _placeholder = placeholder;
            _onTerminate = onTerminate;
        }

        public void Attach()
        {
            WpfUiBridge.AttachHost(_services, _placeholder);
        }

        public void OnTerminated()
        {
            if (_onTerminate != null)
            {
                WpfUiBridge.InvokeOnPlaceholder(_placeholder, _onTerminate);
            }
        }
    }
}
