using KittyEngine.Rendering.Wpf.Client.Outputs;
using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Domain.Graphics;
using KittyEngine.Rendering.Wpf.Graphics.Models.Builders;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Application.Graphics.Renderer;
using KittyEngine.Domain.Math;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace KittyEngine.Rendering.Wpf.Graphics.Renderer
{
    public class GameWorldRenderer : IGameWorldRenderer
    {
        private IGameWorldBuilder _gameWorldBuilder;
        private ILayeredModel3DFactory _modelFactory;

        private Viewport3D _viewport3D;
        private PlayerCameraState _playerCameraState;
        private readonly List<LayeredModel3D> _mapModels = new();
        private readonly Dictionary<int, LayeredModel3D> _playerModels = new();

        public GameWorldRenderer(IGameWorldBuilder gameWorldBuilder, ILayeredModel3DFactory modelFactory)
        {
            _gameWorldBuilder = gameWorldBuilder;
            _modelFactory = modelFactory;
        }

        public void RegisterOutput(IGameHost host)
        {
            _viewport3D = (Viewport3D)host.RenderSurface;
        }

        public void LoadGameWorld(MapDefinition mapDefinition)
        {
            // Create map
            _mapModels.Clear();
            _mapModels.AddRange(_gameWorldBuilder.Create(mapDefinition).Cast<LayeredModel3D>());

            // Attach world
            _viewport3D.Children.Clear();

            _playerModels.Clear();
            foreach (var layeredModel in _mapModels)
            {
                _viewport3D.Children.Add(layeredModel.GetModel());
            }

            // Attach camera
            _playerCameraState = CreateCamera();
            _viewport3D.Camera = _playerCameraState.Camera;
        }

        public void UpdateCamera(RenderPlayerSnapshot player)
        {
            _playerCameraState.Camera.Position = new Point3D(player.Position.X, player.Position.Y + 10, player.Position.Z);
            _playerCameraState.Camera.LookDirection = new Vector3D(player.LookDirection.X, player.LookDirection.Y, player.LookDirection.Z);
        }

        public void UpdatePlayers(IReadOnlyList<RenderPlayerSnapshot> players, int localPeerId)
        {
            var activePeerIds = players
                .Where(player => player.PeerId != localPeerId)
                .Select(player => player.PeerId)
                .ToHashSet();

            foreach (var removedPeerId in _playerModels.Keys.Where(peerId => !activePeerIds.Contains(peerId)).ToArray())
            {
                _viewport3D.Children.Remove(_playerModels[removedPeerId].GetModel());
                _playerModels.Remove(removedPeerId);
            }

            foreach (var player in players)
            {
                if (player.PeerId == localPeerId)
                {
                    // Skip self
                    continue;
                }

                if (!_playerModels.ContainsKey(player.PeerId))
                {
                    var playerModel = CreatePlayerModel(player);
                    _playerModels.Add(player.PeerId, playerModel);
                    _viewport3D.Children.Add(playerModel.GetModel());
                }

                var layeredModel = _playerModels[player.PeerId];
                var rect3D = new GameBounds3(
                    player.Position.X - player.SizeX / 2d,
                    player.Position.Y,
                    player.Position.Z - player.SizeZ / 2d,
                    player.SizeX,
                    player.SizeY,
                    player.SizeZ);
                layeredModel.Translate(new Vector3D(rect3D.X, rect3D.Y, rect3D.Z));
            }
        }

        private LayeredModel3D CreatePlayerModel(RenderPlayerSnapshot playerState, double opacity = .5)
        {
            var definition = new VolumeDefinition
            {
                Color = GameColors.Red,
                Position = new GamePoint3(0, 0, 0),
                Metadata = new VolumeMetadata
                {
                    UseBackMaterial = true,
                    XSize = playerState.SizeX,
                    YSize = playerState.SizeY,
                    ZSize = playerState.SizeZ,
                    Opacity = opacity
                }
            };

            return _modelFactory.Build(definition);
        }

        private PlayerCameraState CreateCamera()
        {
            var cameraContext = new PlayerCameraState();
            cameraContext.Camera = new PerspectiveCamera
            {
                UpDirection = new Vector3D(0, 1, 0),
                LookDirection = new Vector3D(0, 0, -1),
                Position = new Point3D(10, 10, 10),
                FieldOfView = 90,
                FarPlaneDistance = 20000,
                NearPlaneDistance = .1
            };

            cameraContext.RotationYFromOrigin = CreateRotation(new Vector3D(0, 1, 0), 0);
            cameraContext.RotationXFromOrigin = CreateRotation(new Vector3D(1, 0, 0), 0);
            cameraContext.RotationZFromOrigin = CreateRotation(new Vector3D(0, 0, 1), 0);

            return cameraContext;
        }

        private AxisAngleRotation3D CreateRotation(Vector3D axis, double angle)
        {
            AxisAngleRotation3D myAxisAngleRotation3d = new AxisAngleRotation3D();
            myAxisAngleRotation3d.Axis = axis;
            myAxisAngleRotation3d.Angle = angle;
            return myAxisAngleRotation3d;
        }
    }
}
