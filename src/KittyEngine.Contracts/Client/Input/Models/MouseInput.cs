namespace KittyEngine.Contracts.Client.Input.Models;

public class MouseInput
{
    public MouseInputType Type { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public int ClickCount { get; set; }
    public double DX { get; set; }
    public double DY { get; set; }
    public double Delta { get; set; }
    public MouseButtonState LeftButton { get; set; }
    public MouseButtonState RightButton { get; set; }
}
