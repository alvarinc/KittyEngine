namespace KittyEngine.Core.Client.Outputs
{
    public interface IOutputFactory
    {
        object CreateRenderSurface();

        object CreateOutput(OutputTypes type);
    }
}
