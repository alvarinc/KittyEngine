using KittyEngine.Contracts.Client.Input.Models;
using KittyEngine.Application.Server;
using KittyEngine.Domain.Physics;
using KittyEngine.Infrastructure.Services.Configuration;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;

namespace KittyEngine.Core.Client.Behaviors.Inputs
{
    internal class RotateBehavior : ClientBehavior
    {
        private IConfigurationService _configurationService;
        private IPrimitiveMoveService _primitiveMoveService;

        public RotateBehavior(IConfigurationService configurationService, IPrimitiveMoveService primitiveMoveService)
        {
            _configurationService = configurationService;
            _primitiveMoveService = primitiveMoveService;

        }

        public override GameCommandInput OnMouseEvent(GameState gameState, string playerId, MouseInput input)
        {
            if (input.Type != MouseInputType.Move)
            {
                return null;
            }

            var player = gameState.GetPlayer(playerId);
            if (player == null)
            {
                return null;
            }

            var body = new KittyEngine.Domain.State.RigidBody(player);

            var moveSettings = _configurationService.GetMouseSettings();

            if (input.DX != 0)
            {
                body.LookDirection = _primitiveMoveService.GetHorizontalRotation(
                    body,
                    -input.DX * moveSettings.MouseRotationSpeed * (moveSettings.MouseXInverted ? -1 : 1));
            }

            if (input.DY != 0)
            {
                body.LookDirection = _primitiveMoveService.GetVerticalRotation(
                    body,
                    input.DY * moveSettings.MouseRotationSpeed * (moveSettings.MouseYInverted ? -1 : 1));
            }

            if (body.LookDirection != player.LookDirection)
            {
                player.LookDirection = body.LookDirection;

                return new GameCommandInput("rotate3d")
                    .WithArgument("direction", body.LookDirection.ToString());
            }

            return null;
        }

        public override void ApplyPrediction(GameState gameState, string playerId, GameCommandInput input)
        {
            if (input.Command != GameCommandInput.Rotate3D ||
                !input.TryGetArgument("direction", out var directionValue) ||
                !GameVector3.TryParse(directionValue, out var direction) ||
                direction == GameVector3.Zero)
            {
                return;
            }

            var player = gameState.GetPlayer(playerId);
            if (player != null)
            {
                player.LookDirection = direction.Normalize();
            }
        }
    }
}
