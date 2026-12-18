using KittyEngine.Domain.Geometry;
using KittyEngine.Domain.Math;
using System.Windows.Media.Media3D;

namespace KittyEngine.Rendering.Wpf.Physics.Collision;

internal static class WpfTriangleExtractor
{
    public static List<GameTriangle3> CreateTriangles(Model3DCollection modelCollection)
    {
        return GetMeshes(modelCollection)
            .Select(CreateTriangle)
            .ToList();
    }

    private static GameTriangle3 CreateTriangle(MeshGeometry3D mesh)
    {
        var a = mesh.Positions[mesh.TriangleIndices[0]];
        var b = mesh.Positions[mesh.TriangleIndices[1]];
        var c = mesh.Positions[mesh.TriangleIndices[2]];
        return new GameTriangle3(
            new GamePoint3(a.X, a.Y, a.Z),
            new GamePoint3(b.X, b.Y, b.Z),
            new GamePoint3(c.X, c.Y, c.Z));
    }

    private static List<MeshGeometry3D> GetMeshes(Model3DCollection modelCollection)
    {
        var meshes = new List<MeshGeometry3D>();
        foreach (var model in modelCollection)
        {
            meshes.AddRange(GetMeshes(model));
        }

        return meshes;
    }

    private static List<MeshGeometry3D> GetMeshes(Model3D model)
    {
        var meshes = new List<MeshGeometry3D>();
        if (model is Model3DGroup group)
        {
            foreach (var childModel in group.Children)
            {
                meshes.AddRange(GetMeshes(childModel));
            }
        }
        else if (model is GeometryModel3D geometryModel && geometryModel.Geometry is MeshGeometry3D mesh)
        {
            meshes.Add(mesh);
        }

        return meshes;
    }
}
