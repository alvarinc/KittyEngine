using KittyEngine.Contracts.Client.Model;

namespace KittyEngine.Contracts.Services.Configuration
{
    public interface IConfigurationService
    {
        ServerInput GetDefaultServer();

        MouseSettings GetMouseSettings();
    }
}
