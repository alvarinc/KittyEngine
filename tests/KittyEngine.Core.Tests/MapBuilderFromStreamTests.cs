using KittyEngine.Application.Graphics.Assets.Maps;
using KittyEngine.Domain.Math;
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

    [Fact]
    public void Constructor_DeserializesHexColors()
    {
        const string json = """
{
  "Name": "HexColorMap",
  "PlayerPosition": "0,0,0",
  "PlayerLookDirection": "0,0,-1",
  "Lights": [
    {
      "Index": 1,
      "Color": "#00FFFFFF",
      "Position": "0,0,0",
      "Metadata": { "Direction": "-3,-4,-5" }
    }
  ],
  "Skyboxes": [],
  "Volumes": [
    {
      "Index": 2,
      "Color": "#FF112233",
      "Position": "0,0,0",
      "Metadata": { "XSize": 1, "YSize": 1, "ZSize": 1, "UseBackMaterial": true }
    }
  ]
}
""";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var builder = new MapBuilderFromStream(stream);

        var map = builder.CreateMap();
        Assert.Equal(new GameColor4(0, 255, 255, 255), map.Lights[0].Color);
        Assert.Equal(new GameColor4(255, 17, 34, 51), map.Volumes[0].Color);
    }
}
