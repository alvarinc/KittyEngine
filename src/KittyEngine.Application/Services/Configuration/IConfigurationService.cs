using KittyEngine.Contracts.Client.Model;

namespace KittyEngine.Application.Services.Configuration
{
    public interface IConfigurationService
    {
        ServerInput GetDefaultServer();

        MouseSettings GetMouseSettings();
    }
}
