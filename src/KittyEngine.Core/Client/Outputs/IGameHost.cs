namespace KittyEngine.Core.Client.Outputs
{
    public interface IGameHost : ISynchronizableOutput
    {
        object RenderSurface { get; }

        object HostControl { get; }

        void InvokeOnUiThread(Action callback);

        void SetRenderCallback(Action callback);
    }
}
