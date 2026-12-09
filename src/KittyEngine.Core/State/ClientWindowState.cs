namespace KittyEngine.Core.State
{
    public enum WindowStyleState
    {
        None,
        SingleBorderWindow,
        ThreeDBorderWindow,
        ToolWindow
    }

    public enum WindowDisplayState
    {
        Normal,
        Minimized,
        Maximized
    }

    public class ClientWindowState
    {
        public bool IsInFullScreenMode { get; set; }

        public WindowStyleState NormalWindowsStyle { get; set; }
        public WindowDisplayState NormalWindowsState { get; set; }
        public bool NormalTopmost { get; set; }
    }
}
