using KittyEngine.Contracts.Client.Outputs;
using KittyEngine.Domain.Graphics;
using KittyEngine.Application.Graphics;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Math;
using System.Text;

namespace KittyEngine.Rendering.Console.Graphics.Renderer;

internal class TerminalRenderer : IRenderer
{
    private IGameHost? _host;

    private const int ViewWidth = 100;
    private const int ViewHeight = 32;
    private const double FovRadians = Math.PI / 3.2; // ~56°
    private const double MaxDistance = 60;
    private const double RayStep = 0.2;

    public void RegisterOutput(IGameHost host)
    {
        _host = host;
    }

    public void RenderFrame(RenderSnapshot snapshot)
    {
        var player = snapshot.Players.FirstOrDefault(x => x.Guid == snapshot.LocalPlayerId);
        if (player == null)
        {
            global::System.Console.SetCursorPosition(0, 0);
            global::System.Console.WriteLine(">  Not on map yet.                      ");
            return;
        }

        var buffer = new char[ViewHeight, ViewWidth];
        InitializeBuffer(buffer);

        var look = new GameVector3(player.LookDirection.X, 0, player.LookDirection.Z);
        if (look == GameVector3.Zero)
        {
            look = new GameVector3(0, 0, -1);
        }

        var lookNorm = look.Normalize();
        var baseAngle = Math.Atan2(lookNorm.Z, lookNorm.X);

        var eyeY = player.Position.Y + Math.Max(0.5, player.SizeY * 0.6);

        for (var col = 0; col < ViewWidth; col++)
        {
            var cameraX = (2d * col / (ViewWidth - 1)) - 1d;
            var rayAngle = baseAngle + cameraX * (FovRadians / 2d);

            var rayDirX = Math.Cos(rayAngle);
            var rayDirZ = Math.Sin(rayAngle);

            var distance = CastRay(snapshot.Map.Volumes, player.Position.X, player.Position.Z, eyeY, rayDirX, rayDirZ);
            var correctedDistance = distance * Math.Cos(cameraX * (FovRadians / 2d));
            correctedDistance = Math.Max(0.1, correctedDistance);

            var wallHeight = (int)(ViewHeight / correctedDistance);
            wallHeight = Math.Clamp(wallHeight, 1, ViewHeight);

            var wallTop = (ViewHeight - wallHeight) / 2;
            var wallBottom = wallTop + wallHeight;
            var shade = GetDistanceShade(distance);

            for (var row = 0; row < ViewHeight; row++)
            {
                if (row >= wallTop && row < wallBottom)
                {
                    buffer[row, col] = shade;
                }
                else if (row >= wallBottom)
                {
                    buffer[row, col] = '·';
                }
                else
                {
                    buffer[row, col] = ' ';
                }
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Player: {player.Name} ({player.PeerId})");
        sb.AppendLine($"Pos: X={player.Position.X:0.0} Y={player.Position.Y:0.0} Z={player.Position.Z:0.0}");
        sb.AppendLine($"Look: X={player.LookDirection.X:0.00} Z={player.LookDirection.Z:0.00}");
        sb.AppendLine("FPS terminal view (raycast) - move + rotate");
        sb.Append('+').Append(new string('-', ViewWidth)).AppendLine("+");

        for (var r = 0; r < ViewHeight; r++)
        {
            sb.Append('|');
            for (var c = 0; c < ViewWidth; c++)
            {
                sb.Append(buffer[r, c]);
            }
            sb.AppendLine("|");
        }

        sb.Append('+').Append(new string('-', ViewWidth)).AppendLine("+");

        global::System.Console.SetCursorPosition(0, 0);
        global::System.Console.Write(sb.ToString());
    }

    private static void InitializeBuffer(char[,] buffer)
    {
        for (var r = 0; r < ViewHeight; r++)
        {
            for (var c = 0; c < ViewWidth; c++)
            {
                buffer[r, c] = ' ';
            }
        }
    }

    private static double CastRay(IReadOnlyList<VolumeDefinition> volumes, double originX, double originZ, double eyeY, double dirX, double dirZ)
    {
        for (var distance = 0.2; distance <= MaxDistance; distance += RayStep)
        {
            var x = originX + dirX * distance;
            var z = originZ + dirZ * distance;

            foreach (var volume in volumes)
            {
                var meta = volume.Metadata;
                if (meta == null)
                {
                    continue;
                }

                var minY = volume.Position.Y;
                var maxY = volume.Position.Y + meta.YSize;
                if (eyeY < minY || eyeY > maxY)
                {
                    continue;
                }

                if (x >= volume.Position.X &&
                    x <= volume.Position.X + meta.XSize &&
                    z >= volume.Position.Z &&
                    z <= volume.Position.Z + meta.ZSize)
                {
                    return distance;
                }
            }
        }

        return MaxDistance;
    }

    private static char GetDistanceShade(double distance)
    {
        if (distance < 3) return '█';
        if (distance < 7) return '▓';
        if (distance < 12) return '▒';
        if (distance < 20) return '░';
        if (distance < 30) return '·';
        return ' ';
    }
}
