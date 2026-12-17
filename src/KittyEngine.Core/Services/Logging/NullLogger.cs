using KittyEngine.Application.Services.Logging;

namespace KittyEngine.Core.Services.Logging;

public sealed class NullLogger : ILogger
{
    public void Log(LogLevel level, string message)
    {
    }
}
