namespace KittyEngine.Core.State
{
    public class GraphicState
    {
        public List<object> Map { get; set; } = new();

        public Dictionary<int, object> Players { get; set; } = new();
    }
}
