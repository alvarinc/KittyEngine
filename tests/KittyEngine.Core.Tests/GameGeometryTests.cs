using KittyEngine.Domain.Geometry;
using KittyEngine.Domain.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public class GameGeometryTests
{
    [Fact]
    public void Triangle_ComputesNormalAndEdges()
    {
        var triangle = new GameTriangle3(
            new GamePoint3(0, 0, 0),
            new GamePoint3(1, 0, 0),
            new GamePoint3(0, 0, 1));

        Assert.Equal(3, triangle.EdgesAxes.Length);
        Assert.Equal(1, triangle.FaceNormal.Length, 10);
        Assert.Equal(1, triangle.FaceNormal.Y, 10);
    }

    [Fact]
    public void Sat_DetectsSeparatedAndOverlappingTriangles()
    {
        var first = new GameTriangle3(
            new GamePoint3(0, 0, 0),
            new GamePoint3(1, 0, 0),
            new GamePoint3(0, 1, 0));
        var overlapping = new GameTriangle3(
            new GamePoint3(.1, .1, 0),
            new GamePoint3(1.1, .1, 0),
            new GamePoint3(.1, 1.1, 0));
        var separated = new GameTriangle3(
            new GamePoint3(10, 10, 0),
            new GamePoint3(11, 10, 0),
            new GamePoint3(10, 11, 0));

        Assert.True(GameSatCollision.Intersects([first], [overlapping]));
        Assert.False(GameSatCollision.Intersects([first], [separated]));
    }

    [Fact]
    public void Plane_ReportsSignedDistance()
    {
        var plane = new GamePlane3(
            new GamePoint3(0, 2, 0),
            new GameVector3(0, 1, 0));

        Assert.Equal(3, plane.Distance(new GamePoint3(0, 5, 0)));
        Assert.Equal(-1, plane.Distance(new GamePoint3(0, 1, 0)));
    }
}
