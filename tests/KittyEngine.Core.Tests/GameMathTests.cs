using KittyEngine.Domain.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public class GameMathTests
{
    [Fact]
    public void VectorOperations_AreIndependentOfWpf()
    {
        var first = new GameVector3(1, 2, 3);
        var second = new GameVector3(4, 5, 6);

        Assert.Equal(new GameVector3(5, 7, 9), first + second);
        Assert.Equal(new GameVector3(-3, -3, -3), first - second);
        Assert.Equal(32, first.Dot(second));
        Assert.Equal(new GameVector3(-3, 6, -3), first.Cross(second));
    }

    [Fact]
    public void PointAndVectorOperations_PreserveCoordinates()
    {
        var point = new GamePoint3(10, 20, 30);
        var offset = new GameVector3(1, -2, 3);

        Assert.Equal(new GamePoint3(11, 18, 33), point + offset);
        Assert.Equal(offset, point + offset - point);
    }

    [Fact]
    public void Bounds_ExposeMinimumAndMaximumCoordinates()
    {
        var bounds = new GameBounds3(1, 2, 3, 4, 5, 6);

        Assert.Equal(1, bounds.MinX);
        Assert.Equal(2, bounds.MinY);
        Assert.Equal(3, bounds.MinZ);
        Assert.Equal(5, bounds.MaxX);
        Assert.Equal(7, bounds.MaxY);
        Assert.Equal(9, bounds.MaxZ);
    }
}
