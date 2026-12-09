namespace KittyEngine.Contracts.Client.Model;

public class LoginResult
{
    public static LoginResult GetDefault()
    {
        var guid = Guid.NewGuid().ToString();
        return new LoginResult
        {
            PlayerInput = new PlayerInput(guid, $"Player-{guid}"),
            ServerInput = new ServerInput("localhost", 9050)
        };
    }

    public ServerInput ServerInput { get; set; } = null!;

    public PlayerInput PlayerInput { get; set; } = null!;
}
