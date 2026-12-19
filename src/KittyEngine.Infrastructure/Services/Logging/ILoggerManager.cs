
namespace KittyEngine.Infrastructure.Services.Logging
{
    public interface ILoggerManager
    {
        bool IsEnabled { get; }
        IEnumerable<ILogConnector> Connectors { get; }

        void Enable();
        void Disable();
        void AddConnector(ILogConnector listener);
    }
}
