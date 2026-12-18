using KittyEngine.Contracts.Client.Model;

namespace KittyEngine.Infrastructure.Client
{
    public class ClientApplicationOptions
    {
        public PlayerInput Player { get; set; }
        public ServerInput Server { get; set; }
    }
}
