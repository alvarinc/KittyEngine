
namespace KittyEngine.Application.Services.Logging
{
    public interface ILogger
    {
        void Log(LogLevel level, string message);
    }
}
