using KittyEngine.Application.Services.Configuration;
using KittyEngine.Contracts.Client.Model;

namespace KittyEngine.Infrastructure.Services.Configuration
{
    public class ConfigurationService : IConfigurationService
    {
        public ServerInput GetDefaultServer()
        {
            return new ServerInput("localhost", 9050);
        }

        public MouseSettings GetMouseSettings()
        {
            return new MouseSettings
            {
                MoveSpeed = .75,
                MouseRotationSpeed = .5,
                MouseXInverted = false,
                MouseYInverted = false
            };
        }
    }
}
