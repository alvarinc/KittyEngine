namespace KittyEngine.Application.Client;

public class GraphicState
{
    public List<object> Map { get; set; } = new();

    public Dictionary<int, object> Players { get; set; } = new();
}
