using KittyEngine.Application.Server;
using KittyEngine.Contracts.Client.Input.Models;
using KittyEngine.Domain.Physics;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;

namespace KittyEngine.Application.Client.Behaviors.Inputs
{
    public class MoveBehavior : ClientBehavior
    {
        private IPrimitiveMoveService _primitiveMoveService;
        private IMovementSimulationService _movementSimulationService;

        public MoveBehavior(IPrimitiveMoveService primitiveMoveService, IMovementSimulationService movementSimulationService)
        {
            _primitiveMoveService = primitiveMoveService;
            _movementSimulationService = movementSimulationService;

        }

        public override GameCommandInput OnKeyboardEvent(GameState gameState, string playerId, KeyboardInput input)
        {
            var player = gameState.GetPlayer(playerId);
            if (player == null)
            {
                return null;
            }

            var pressedKeys = input.PressedKeys.AsEnumerable();
            var moveForward = pressedKeys.Contains(GameKey.Z);
            var moveBackward = pressedKeys.Contains(GameKey.S);
            var moveLeft = pressedKeys.Contains(GameKey.Q);
            var moveRight = pressedKeys.Contains(GameKey.D);

            //var moveAscend = pressedKeys.Contains(Key.Space);
            //var moveDescend = pressedKeys.Contains(Key.LeftShift);

            if (moveForward || moveBackward || moveLeft || moveRight)// || moveAscend || moveDescend)
            {
                var zeroVector = GameVector3.Zero;

                var moveForwardVector = moveForward ? _primitiveMoveService.GetMoveLongitudinal(player, 1) : zeroVector;
                var moveBackwardVector = moveBackward ? _primitiveMoveService.GetMoveLongitudinal(player, -1) : zeroVector;
                var moveLeftVector = moveLeft ? _primitiveMoveService.GetMoveLateral(player, 1) : zeroVector;
                var moveRightVector = moveRight ? _primitiveMoveService.GetMoveLateral(player, -1) : zeroVector;

                //var moveAscendVector = moveAscend ? player.UpDirection : identity;
                //var moveDescendVector = moveDescend ? -player.UpDirection : identity;

                var direction = moveForwardVector + moveBackwardVector + moveLeftVector + moveRightVector;// + moveAscendVector + moveDescendVector;

                if (direction != zeroVector)
                {
                    direction = direction.Normalize();

                    return new GameCommandInput("move3d")
                        .WithArgument("direction", direction.ToString());
                }
            }

            return null;
        }

        public override void ApplyPrediction(GameState gameState, string playerId, GameCommandInput input)
        {
            if (input.Command != GameCommandInput.Move && input.Command != GameCommandInput.Move3D ||
                !input.TryGetArgument("direction", out var directionValue) ||
                !GameVector3.TryParse(directionValue, out var direction) ||
                direction == GameVector3.Zero)
            {
                return;
            }

            var player = gameState.GetPlayer(playerId);
            if (player == null || !player.IsGrounded)
            {
                return;
            }

            _movementSimulationService.ApplyMovement(
                player,
                direction,
                new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(gameState.MapBvhTree));
        }
    }
}
