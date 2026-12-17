using KittyEngine.Core.Graphics.Models.Definitions;
using KittyEngine.Domain.State;
using KittyEngine.Domain.Math;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace KittyEngine.Core.Graphics;

public sealed record RenderPlayerSnapshot(
    int PeerId,
    string Guid,
    string Name,
    GamePoint3 Position,
    GameVector3 LookDirection,
    double SizeX,
    double SizeY,
    double SizeZ);

public sealed record RenderSnapshot(
    MapDefinition Map,
    IReadOnlyList<RenderPlayerSnapshot> Players,
    string LocalPlayerId)
{
    public string MapFingerprint { get; init; } = string.Empty;

    public static RenderSnapshot FromGameState(GameState gameState, string localPlayerId)
    {
        ArgumentNullException.ThrowIfNull(gameState);

        var players = gameState.Players.Values
            .Select(player => new RenderPlayerSnapshot(
                player.PeerId,
                player.Guid,
                player.Name,
                new GamePoint3(player.Position.X, player.Position.Y, player.Position.Z),
                new GameVector3(player.LookDirection.X, player.LookDirection.Y, player.LookDirection.Z),
                player.SizeX,
                player.SizeY,
                player.SizeZ))
            .ToArray();

        var map = CloneMap(MapDefinitionMapper.ToCoreMapDefinition(gameState.Map));
        return new RenderSnapshot(map, players, localPlayerId)
        {
            MapFingerprint = ComputeMapFingerprint(map)
        };
    }

    private static string ComputeMapFingerprint(MapDefinition map)
    {
        var mapJson = JsonConvert.SerializeObject(map);
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(mapJson));
        return Convert.ToHexString(hashBytes);
    }

    private static MapDefinition CloneMap(MapDefinition source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new MapDefinition
        {
            Name = source.Name,
            PlayerPosition = source.PlayerPosition,
            PlayerLookDirection = source.PlayerLookDirection,
            Lights = source.Lights?.Select(CloneLight).ToList() ?? new List<LightDefinition>(),
            Skyboxes = source.Skyboxes?.Select(CloneSkybox).ToList() ?? new List<SkyboxDefinition>(),
            Volumes = source.Volumes?.Select(CloneVolume).ToList() ?? new List<VolumeDefinition>()
        };
    }

    private static LightDefinition CloneLight(LightDefinition source)
    {
        return new LightDefinition
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata is null
                ? null
                : new LightMetadata { Direction = source.Metadata.Direction }
        };
    }

    private static SkyboxDefinition CloneSkybox(SkyboxDefinition source)
    {
        return new SkyboxDefinition
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata is null
                ? null
                : new SkyboxMetadata
                {
                    Name = source.Metadata.Name,
                    Size = source.Metadata.Size,
                    Normal = source.Metadata.Normal,
                    UseBackMaterial = source.Metadata.UseBackMaterial
                }
        };
    }

    private static VolumeDefinition CloneVolume(VolumeDefinition source)
    {
        return new VolumeDefinition
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata is null
                ? null
                : new VolumeMetadata
                {
                    XSize = source.Metadata.XSize,
                    YSize = source.Metadata.YSize,
                    ZSize = source.Metadata.ZSize,
                    TextureFront = CloneTexture(source.Metadata.TextureFront),
                    TextureBack = CloneTexture(source.Metadata.TextureBack),
                    TextureLeft = CloneTexture(source.Metadata.TextureLeft),
                    TextureRight = CloneTexture(source.Metadata.TextureRight),
                    TextureTop = CloneTexture(source.Metadata.TextureTop),
                    TextureBottom = CloneTexture(source.Metadata.TextureBottom),
                    UseBackMaterial = source.Metadata.UseBackMaterial,
                    Opacity = source.Metadata.Opacity
                }
        };
    }

    private static TextureMetadata? CloneTexture(TextureMetadata? source)
    {
        return source is null
            ? null
            : new TextureMetadata
            {
                Name = source.Name,
                TileMode = source.TileMode,
                Stretch = source.Stretch,
                RatioX = source.RatioX,
                RatioY = source.RatioY
            };
    }
}
