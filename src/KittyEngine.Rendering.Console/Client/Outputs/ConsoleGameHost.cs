using KittyEngine.Contracts.Client.Outputs;

namespace KittyEngine.Rendering.Console.Client.Outputs;

internal sealed class ConsoleGameHost : IGameHost
{
    private Action? _renderCallback;
    private Thread? _renderThread;
    private volatile bool _running;

    public object RenderSurface => this;

    public object HostControl => this;

    public void InvokeOnUiThread(Action callback)
    {
        callback();
    }

    public void SetRenderCallback(Action callback)
    {
        _renderCallback = callback ?? throw new ArgumentNullException(nameof(callback));

        if (_running)
        {
            return;
        }

        _running = true;
        _renderThread = new Thread(RenderLoop)
        {
            IsBackground = true,
            Name = "ConsoleRenderLoop"
        };
        _renderThread.Start();
    }

    public void Synchronize()
    {
    }

    private void RenderLoop()
    {
        while (_running)
        {
            _renderCallback?.Invoke();
            Thread.Sleep(50);
        }
    }
}
