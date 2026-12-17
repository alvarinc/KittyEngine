using KittyEngine.Core.GameEngine.Graphics.Assets;
using KittyEngine.Domain.Graphics.Models.Definitions;
using KittyEngine.Domain.Math;
using System.Runtime.InteropServices;
using DrawingBitmap = System.Drawing.Bitmap;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace KittyEngine.Rendering.Wpf.Graphics.Models.Builders
{
    public class ModelBuilder
    {
        protected Point[] TextureCoordinates1 = new[] { new Point(0, 1), new Point(1, 1), new Point(1, 0) };
        protected Point[] TextureCoordinates2 = new[] { new Point(0, 1), new Point(1, 0), new Point(0, 0) };

        public Color Color { get; set; }
        public bool UseBackMaterial { get; set; }
        public Transform3D CalibrationTransform { get; set; }

        protected IImageAssetProvider _imageAssetProvider;

        public ModelBuilder(IImageAssetProvider imageAssetProvider, Color color)
        {
            _imageAssetProvider = imageAssetProvider;
            Color = color;
        }

        public Model3DGroup CreateTriangle(TriangleDefinition definition)
        {
            if (CalibrationTransform != null)
            {
                CalibrationTransform.Transform(definition.Points);
            }

            MeshGeometry3D mesh = new MeshGeometry3D();
            mesh.Positions.Add(definition.Points[0]);
            mesh.Positions.Add(definition.Points[1]);
            mesh.Positions.Add(definition.Points[2]);
            
            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(2);

            if (definition.Points.Length == 4)
            {
                // Not a triangle, but a quad
                mesh.Positions.Add(definition.Points[3]);
                mesh.TriangleIndices.Add(0);
                mesh.TriangleIndices.Add(2);
                mesh.TriangleIndices.Add(3);
            }

            // Add material
            var material = definition.Material;
            if (material == null)
            {
                var materialGroup = new MaterialGroup();
                materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color)));
                material = materialGroup;
            }

            // Set texture
            if (definition.TextureCoordinates.Count() > 0)
            {
                foreach (var point in definition.TextureCoordinates)
                {
                    mesh.TextureCoordinates.Add(point);
                }
            }

            // Set normals
            if (definition.Normals?.Count() > 0)
            {
                foreach (var normal in definition.Normals)
                {
                    mesh.Normals.Add(normal);
                }
            }

            GeometryModel3D model = new GeometryModel3D(mesh, material);

            if (UseBackMaterial)
            {
                model.BackMaterial = material;
            }

            Model3DGroup group = new Model3DGroup();
            group.Children.Add(model);
            return group;
        }

        public Model3DGroup CreateTriangle(Point3D p0, Point3D p1, Point3D p2, Material material, System.Windows.Point[] textureCoordinates, Vector3D[] normals = null)
        {
            return CreateTriangle(new TriangleDefinition
            {
                Points = new[] { p0, p1, p2 },
                Material = material,
                TextureCoordinates = textureCoordinates,
                Normals = normals,
            });
        }

        public Model3DGroup CreateTriangle(Point3D p0, Point3D p1, Point3D p2, Material material)
        {
            return CreateTriangle(new TriangleDefinition
            {
                Points = new[] { p0, p1, p2 },
                Material = material,
            });
        }

        public Model3DGroup CreateTriangle(Point3D p0, Point3D p1, Point3D p2)
        {
            return CreateTriangle(new TriangleDefinition
            {
                Points = new[] { p0, p1, p2 }
            });
        }

        protected MaterialGroup CreateMaterial(string filename, TextureTileMode tileMode = TextureTileMode.Tile, TextureStretchMode stretch = TextureStretchMode.Uniform, double ratioX = 1, double ratioY = 1)
        {
            MaterialGroup material;
            if (!string.IsNullOrEmpty(filename))
            {
                material = new MaterialGroup();
                var bitmap = _imageAssetProvider.GetBitmap(AssetType.Texture, filename);
                if (bitmap == null)
                {
                    material.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color)));
                    return material;
                }

                var brush = new ImageBrush(ToBitmapSource(bitmap))
                {
                    TileMode = ToWpfTileMode(tileMode),
                    Stretch = ToWpfStretchMode(stretch),
                    Viewport = new Rect(new System.Windows.Point(0, 0), new System.Windows.Point(ratioX, ratioY)),
                    ViewboxUnits = BrushMappingMode.RelativeToBoundingBox
                };

                material.Children.Add(new DiffuseMaterial(brush));
            }
            else
            {
              material = new MaterialGroup();
              material.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color)));
            }

            return material;
        }

        protected static BitmapSource ToBitmapSource(DrawingBitmap bitmap)
        {
            var hBitmap = bitmap.GetHbitmap();
            try
            {
                var bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(
                    hBitmap,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());

                bitmapSource.Freeze();
                return bitmapSource;
            }
            finally
            {
                DeleteObject(hBitmap);
            }
        }

        private static TileMode ToWpfTileMode(TextureTileMode mode)
        {
            return mode switch
            {
                TextureTileMode.None => TileMode.None,
                TextureTileMode.Tile => TileMode.Tile,
                TextureTileMode.FlipX => TileMode.FlipX,
                TextureTileMode.FlipY => TileMode.FlipY,
                TextureTileMode.FlipXY => TileMode.FlipXY,
                _ => TileMode.Tile,
            };
        }

        private static Stretch ToWpfStretchMode(TextureStretchMode mode)
        {
            return mode switch
            {
                TextureStretchMode.None => Stretch.None,
                TextureStretchMode.Fill => Stretch.Fill,
                TextureStretchMode.Uniform => Stretch.Uniform,
                TextureStretchMode.UniformToFill => Stretch.UniformToFill,
                _ => Stretch.UniformToFill,
            };
        }

        [DllImport("gdi32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeleteObject(IntPtr hObject);

        protected static GameColor4 ToGameColor(Color color)
        {
            return new GameColor4(color.A, color.R, color.G, color.B);
        }

        protected void SetGenericMetadata(LayeredModel3D layeredModel)
        {
            layeredModel.Metadata.Add("Generic", new ModelMetadata { Color = ToGameColor(Color), UseBackMaterial = UseBackMaterial });
        }

        protected void SetSpecificMetadata(LayeredModel3D layeredModel, object metadata)
        {
            layeredModel.Metadata.Add(layeredModel.Type.ToString(), metadata);
        }

        protected void ApplyTextureToVolume(LayeredModel3D layeredModel, string face, MaterialGroup material, Point[] textureCoordinates)
        {
            var model3DGroup = (Model3DGroup)layeredModel.Metadata[face];
            var geometry = (GeometryModel3D)model3DGroup.Children[0];
            geometry.Material = material;

            if (UseBackMaterial)
            {
                geometry.BackMaterial = material;
            }

            var mesh = (MeshGeometry3D)geometry.Geometry;

            foreach (var point in textureCoordinates)
            {
                mesh.TextureCoordinates.Add(point);
            }
        }
    }
}
