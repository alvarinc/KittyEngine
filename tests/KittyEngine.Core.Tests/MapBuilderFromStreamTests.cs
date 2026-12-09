using KittyEngine.Core.Graphics.Assets.Maps;
using KittyEngine.Game.Math;
using System.IO;
using System.Text;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class MapBuilderFromStreamTests
{
    [Fact]
    public void Constructor_DeserializesLegacyStringVectors()
    {
        const string json = """
{
  "Name": "LegacyMap",
  "PlayerPosition": "10,2,90",
  "PlayerLookDirection": "0,0,-1",
  "Lights": [
    {
      "Index": 1,
      "Color": "Transparent",
      "Position": "0,0,0",
      "Metadata": { "Direction": "-3,-4,-5" }
    }
  ],
  "Skyboxes": [
    {
      "Index": 1,
      "Color": "Black",
      "Position": "-5000,-5000,-5000",
      "Metadata": { "Name": "sky", "Size": 10000, "Normal": "-3,-4,-5", "UseBackMaterial": true }
    }
  ],
  "Volumes": []
}
""";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var builder = new MapBuilderFromStream(stream);

        var map = builder.CreateMap();
        Assert.Equal("LegacyMap", map.Name);
        Assert.Equal(new GamePoint3(10, 2, 90), map.PlayerPosition);
        Assert.Equal(new GameVector3(0, 0, -1), map.PlayerLookDirection);
        Assert.Equal(new GamePoint3(0, 0, 0), map.Lights[0].Position);
        Assert.Equal(new GameVector3(-3, -4, -5), map.Lights[0].Metadata.Direction);
        Assert.Equal(new GamePoint3(-5000, -5000, -5000), map.Skyboxes[0].Position);
        Assert.Equal(new GameVector3(-3, -4, -5), map.Skyboxes[0].Metadata.Normal);
    }
}
