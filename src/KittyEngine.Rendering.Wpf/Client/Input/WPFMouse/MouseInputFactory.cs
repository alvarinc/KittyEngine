using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CoreMouseButtonState = KittyEngine.Contracts.Client.Input.Models.MouseButtonState;
using CoreMouseInput = KittyEngine.Contracts.Client.Input.Models.MouseInput;
using CoreMouseInputType = KittyEngine.Contracts.Client.Input.Models.MouseInputType;

namespace KittyEngine.Rendering.Wpf.Client.Input.WPFMouse
{
    public class MouseInputFactory
    {
        private MouseControllerInterop _mouseControllerInterop = new MouseControllerInterop();

        private Point? _mousePosition;

        public CoreMouseInput CreateMouseButtonInput(Viewport3D viewport, MouseButtonEventArgs e)
        {
            if (viewport == null)
            {
                return null;
            }

            var mousePosition = System.Windows.Input.Mouse.GetPosition(viewport);

            return CreateMouseClick(mousePosition, e.LeftButton, e.RightButton, e.ClickCount);
        }

        public CoreMouseInput CreateMouseMoveInput(Viewport3D viewport, MouseEventArgs e)
        {
            if (viewport == null)
            {
                return null;
            }

            var firstPosition = !_mousePosition.HasValue;
            var previousMousePosition = _mousePosition;

            _mousePosition = System.Windows.Input.Mouse.GetPosition(viewport);

            if (firstPosition)
            {
                return null;
            }

            var dx = _mousePosition.Value.X - previousMousePosition.Value.X;
            var dy = _mousePosition.Value.Y - previousMousePosition.Value.Y;

            var mouseEvent = CreateMouseMove(_mousePosition.Value, e.LeftButton, e.RightButton, dx, dy);

            _mousePosition = _mouseControllerInterop.CenterCursorPosition(viewport);

            return mouseEvent;
        }

        public CoreMouseInput CreateMouseWheelInput(Viewport3D viewport, MouseWheelEventArgs e)
        {
            if (viewport == null)
            {
                return null;
            }

            _mousePosition = System.Windows.Input.Mouse.GetPosition(viewport);

            return CreateMouseWheel(_mousePosition.Value, e.LeftButton, e.RightButton, e.Delta);
        }

        public void Reset()
        {
            _mousePosition = null;
        }

        private CoreMouseInput CreateMouseClick(Point position, MouseButtonState leftButton, MouseButtonState rightButton, int clickCount)
        {
            return new CoreMouseInput
            {
                Type = CoreMouseInputType.Click,
                X = position.X,
                Y = position.Y,
                LeftButton = ToCoreButtonState(leftButton),
                RightButton = ToCoreButtonState(rightButton),
                ClickCount = clickCount
            };
        }

        private CoreMouseInput CreateMouseMove(Point position, MouseButtonState leftButton, MouseButtonState rightButton, double dx, double dy)
        {
            return new CoreMouseInput
            {
                Type = CoreMouseInputType.Move,
                X = position.X,
                Y = position.Y,
                LeftButton = ToCoreButtonState(leftButton),
                RightButton = ToCoreButtonState(rightButton),
                DX = dx,
                DY = dy
            };
        }

        private CoreMouseInput CreateMouseWheel(Point position, MouseButtonState leftButton, MouseButtonState rightButton, double delta)
        {
            return new CoreMouseInput
            {
                Type = CoreMouseInputType.Wheel,
                X = position.X,
                Y = position.Y,
                LeftButton = ToCoreButtonState(leftButton),
                RightButton = ToCoreButtonState(rightButton),
                Delta = delta
            };
        }

        private static CoreMouseButtonState ToCoreButtonState(MouseButtonState state)
        {
            return state == MouseButtonState.Pressed ? CoreMouseButtonState.Pressed : CoreMouseButtonState.Released;
        }
    }
}
