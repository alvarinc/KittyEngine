using KittyEngine.Core.Physics;
using KittyEngine.Core.Server;
using KittyEngine.Core.State;
using KittyEngine.Core.Client.Input.WPFKeyboard;
using KittyEngine.Game.Math;
using System.Windows.Input;

namespace KittyEngine.Core.Client.Behaviors.Inputs
{
    public class JumpBehavior : ClientBehavior
    {
        private IPrimitiveMoveService _primitiveMoveService;

        public JumpBehavior(IPrimitiveMoveService primitiveMoveService)
        {
            _primitiveMoveService = primitiveMoveService;

        }
        public override GameCommandInput OnKeyboardEvent(GameState gameState, string playerId, KeyboardInput input)
        {
            var player = gameState.GetPlayer(playerId);
            if (player == null)
            {
                return null;
            }

            var pressedKeys = input.PressedKeys.AsEnumerable();
            var moveForward = pressedKeys.Contains(Key.Z);
            var moveBackward = pressedKeys.Contains(Key.S);
            var moveLeft = pressedKeys.Contains(Key.Q);
            var moveRight = pressedKeys.Contains(Key.D);

            var jump = pressedKeys.Contains(Key.Space);

            if (jump && player.IsGrounded)
            {
                var zeroVector = GameVector3.Zero;

                var moveForwardVector = moveForward ? _primitiveMoveService.GetMoveLongitudinal(player, 1) : zeroVector;
                var moveBackwardVector = moveBackward ? _primitiveMoveService.GetMoveLongitudinal(player, -1) : zeroVector;
                var moveLeftVector = moveLeft ? _primitiveMoveService.GetMoveLateral(player, 1) : zeroVector;
                var moveRightVector = moveRight ? _primitiveMoveService.GetMoveLateral(player, -1) : zeroVector;

                var direction = moveForwardVector + moveBackwardVector + moveLeftVector + moveRightVector;// + moveAscendVector + moveDescendVector;

                if (direction != zeroVector)
                {
                    direction = direction.Normalize();
                }

                return new GameCommandInput("jump")
                        .WithArgument("direction", direction.ToString());
            }

            return null;
        }

        public override void ApplyPrediction(GameState gameState, string playerId, GameCommandInput input)
        {
            if (input.Command != GameCommandInput.Jump ||
                !input.TryGetArgument("direction", out var directionValue) ||
                !GameVector3.TryParse(directionValue, out var direction))
            {
                return;
            }

            var player = gameState.GetPlayer(playerId);
            if (player == null || !player.IsGrounded)
            {
                return;
            }

            player.Velocity = direction;
            player.VerticalVelocity = 60;
            player.IsGrounded = false;
        }
    }
}
