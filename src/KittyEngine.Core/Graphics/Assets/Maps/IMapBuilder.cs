using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Math;

namespace KittyEngine.Core.Graphics.Assets.Maps
{
    public interface IMapBuilder
    {
        string MapName { get; }

        MapDefinition CreateMap();

        GamePoint3 PlayerPosition { get; }

        GameVector3 PlayerLookDirection { get; }
    }
}
