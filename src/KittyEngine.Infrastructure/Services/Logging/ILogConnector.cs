
using KittyEngine.Contracts.Services.Logging;

namespace KittyEngine.Infrastructure.Services.Logging
{
    public interface ILogConnector
    {
        void Log(LogLevel level, string message);
    }
}
