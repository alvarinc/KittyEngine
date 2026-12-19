using KittyEngine.Infrastructure.Client;

namespace KittyEngine.Rendering.Console
{
    public class ConsoleClientApplicationHost : IClientApplicationHost
    {
        private readonly Action? _onTerminate;

        public ConsoleClientApplicationHost(Action? onTerminate)
        {
            _onTerminate = onTerminate;
        }

        public void Attach()
        {
            // Do nothing
        }

        public void OnTerminated()
        {
            if (_onTerminate != null)
            {
                _onTerminate();
            }
        }
    }
}
