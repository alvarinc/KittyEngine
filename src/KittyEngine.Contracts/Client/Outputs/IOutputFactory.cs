namespace KittyEngine.Contracts.Client.Outputs;

public interface IOutputFactory
{
    object CreateRenderSurface();

    object CreateOutput(OutputTypes type);
}
