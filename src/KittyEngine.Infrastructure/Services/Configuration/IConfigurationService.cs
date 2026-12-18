using KittyEngine.Contracts.Client.Model;

namespace KittyEngine.Infrastructure.Services.Configuration
{
    public interface IConfigurationService
    {
        ServerInput GetDefaultServer();

        MouseSettings GetMouseSettings();
    }
}
