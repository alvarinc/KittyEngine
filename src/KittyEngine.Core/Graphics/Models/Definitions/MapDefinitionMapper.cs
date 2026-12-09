using CoreDefs = KittyEngine.Core.Graphics.Models.Definitions;
using DomainDefs = KittyEngine.Domain.Graphics.Models.Definitions;

namespace KittyEngine.Core.Graphics.Models.Definitions;

internal static class MapDefinitionMapper
{
    internal static DomainDefs.MapDefinition ToDomainMapDefinition(CoreDefs.MapDefinition source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var target = new DomainDefs.MapDefinition
        {
            Name = source.Name,
            PlayerPosition = source.PlayerPosition,
            PlayerLookDirection = source.PlayerLookDirection,
            Lights = source.Lights?.Select(ToDomainLight).ToList() ?? [],
            Skyboxes = source.Skyboxes?.Select(ToDomainSkybox).ToList() ?? [],
            Volumes = source.Volumes?.Select(ToDomainVolume).ToList() ?? []
        };

        return target;
    }

    internal static CoreDefs.MapDefinition ToCoreMapDefinition(DomainDefs.MapDefinition source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var target = new CoreDefs.MapDefinition
        {
            Name = source.Name,
            PlayerPosition = source.PlayerPosition,
            PlayerLookDirection = source.PlayerLookDirection,
            Lights = source.Lights?.Select(ToCoreLight).ToList() ?? [],
            Skyboxes = source.Skyboxes?.Select(ToCoreSkybox).ToList() ?? [],
            Volumes = source.Volumes?.Select(ToCoreVolume).ToList() ?? []
        };

        return target;
    }

    private static DomainDefs.LightDefinition ToDomainLight(CoreDefs.LightDefinition source) =>
        new()
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata == null
                ? null
                : new DomainDefs.LightMetadata
                {
                    Direction = source.Metadata.Direction
                }
        };

    private static CoreDefs.LightDefinition ToCoreLight(DomainDefs.LightDefinition source) =>
        new()
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata == null
                ? null
                : new CoreDefs.LightMetadata
                {
                    Direction = source.Metadata.Direction
                }
        };

    private static DomainDefs.SkyboxDefinition ToDomainSkybox(CoreDefs.SkyboxDefinition source) =>
        new()
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata == null
                ? null
                : new DomainDefs.SkyboxMetadata
                {
                    Name = source.Metadata.Name,
                    Size = source.Metadata.Size,
                    Normal = source.Metadata.Normal,
                    UseBackMaterial = source.Metadata.UseBackMaterial
                }
        };

    private static CoreDefs.SkyboxDefinition ToCoreSkybox(DomainDefs.SkyboxDefinition source) =>
        new()
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata == null
                ? null
                : new CoreDefs.SkyboxMetadata
                {
                    Name = source.Metadata.Name,
                    Size = source.Metadata.Size,
                    Normal = source.Metadata.Normal,
                    UseBackMaterial = source.Metadata.UseBackMaterial
                }
        };

    private static DomainDefs.VolumeDefinition ToDomainVolume(CoreDefs.VolumeDefinition source) =>
        new()
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata == null ? null : ToDomainVolumeMetadata(source.Metadata)
        };

    private static CoreDefs.VolumeDefinition ToCoreVolume(DomainDefs.VolumeDefinition source) =>
        new()
        {
            Index = source.Index,
            Color = source.Color,
            Position = source.Position,
            RotationAxisX = source.RotationAxisX,
            RotationAxisY = source.RotationAxisY,
            RotationAxisZ = source.RotationAxisZ,
            Metadata = source.Metadata == null ? null : ToCoreVolumeMetadata(source.Metadata)
        };

    private static DomainDefs.VolumeMetadata ToDomainVolumeMetadata(CoreDefs.VolumeMetadata source) =>
        new()
        {
            XSize = source.XSize,
            YSize = source.YSize,
            ZSize = source.ZSize,
            TextureFront = ToDomainTexture(source.TextureFront),
            TextureBack = ToDomainTexture(source.TextureBack),
            TextureLeft = ToDomainTexture(source.TextureLeft),
            TextureRight = ToDomainTexture(source.TextureRight),
            TextureTop = ToDomainTexture(source.TextureTop),
            TextureBottom = ToDomainTexture(source.TextureBottom),
            UseBackMaterial = source.UseBackMaterial,
            Opacity = source.Opacity
        };

    private static CoreDefs.VolumeMetadata ToCoreVolumeMetadata(DomainDefs.VolumeMetadata source) =>
        new()
        {
            XSize = source.XSize,
            YSize = source.YSize,
            ZSize = source.ZSize,
            TextureFront = ToCoreTexture(source.TextureFront),
            TextureBack = ToCoreTexture(source.TextureBack),
            TextureLeft = ToCoreTexture(source.TextureLeft),
            TextureRight = ToCoreTexture(source.TextureRight),
            TextureTop = ToCoreTexture(source.TextureTop),
            TextureBottom = ToCoreTexture(source.TextureBottom),
            UseBackMaterial = source.UseBackMaterial,
            Opacity = source.Opacity
        };

    private static DomainDefs.TextureMetadata ToDomainTexture(CoreDefs.TextureMetadata source) =>
        source == null
            ? null
            : new DomainDefs.TextureMetadata
            {
                Name = source.Name,
                TileMode = (DomainDefs.TextureTileMode)source.TileMode,
                Stretch = (DomainDefs.TextureStretchMode)source.Stretch,
                RatioX = source.RatioX,
                RatioY = source.RatioY
            };

    private static CoreDefs.TextureMetadata ToCoreTexture(DomainDefs.TextureMetadata source) =>
        source == null
            ? null
            : new CoreDefs.TextureMetadata
            {
                Name = source.Name,
                TileMode = (CoreDefs.TextureTileMode)source.TileMode,
                Stretch = (CoreDefs.TextureStretchMode)source.Stretch,
                RatioX = source.RatioX,
                RatioY = source.RatioY
            };
}
