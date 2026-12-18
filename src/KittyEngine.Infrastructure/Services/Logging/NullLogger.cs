using KittyEngine.Application.Services.Logging;

namespace KittyEngine.Infrastructure.Services.Logging;

public sealed class NullLogger : ILogger
{
    public void Log(LogLevel level, string message)
    {
    }
}
