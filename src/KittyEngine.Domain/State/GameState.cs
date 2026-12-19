using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Physics;
using System.Text.Json.Serialization;

namespace KittyEngine.Domain.State;

public class GameState
{
    public GameState()
    {
        Id = Guid.NewGuid().ToString();
        Map = new MapDefinition();
        Status = GameStatus.Creating;
    }

    public string Id { get; set; }

    public GameStatus Status { get; set; }

    public Dictionary<int, PlayerState> Players { get; set; } = new();

    public MapDefinition Map { get; set; }

    [JsonIgnore]
    public BVHTreeNode<CollisionGeometry> MapBvhTree { get; set; }

    public PlayerState GetPlayer(string guid)
    {
        return Players.Values.FirstOrDefault(x => x.Guid == guid);
    }
}
