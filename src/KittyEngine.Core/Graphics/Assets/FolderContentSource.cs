using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Drawing;

namespace KittyEngine.Core.GameEngine.Graphics.Assets
{
    public class FolderContentSource : IContentSource
    {
        private Dictionary<string, Bitmap> _bitmapCache = new Dictionary<string, Bitmap>();
        private string _baseDirectory;

        public FolderContentSource()
        {
            _baseDirectory = Environment.CurrentDirectory;
        }

        public FolderContentSource(string baseDirectory)
        {
            _baseDirectory = System.IO.Path.GetFullPath(baseDirectory);
        }

        public ContentSourceDescription Description
            => new ContentSourceDescription { Type = "Folder", Path = _baseDirectory };

        public string[] GetResources(AssetType contentType)
        {
            string folder = GetResourceDirectory(contentType);
            var targetDirectory = System.IO.Path.Combine(_baseDirectory, folder);
            if (Directory.Exists(targetDirectory))
            {
                return Directory.GetFiles(targetDirectory, "*.*", SearchOption.AllDirectories)
                    .Where(x => x.EndsWith(".png") || x.EndsWith(".jpg"))
                    .Select(x => x
                        .Substring(targetDirectory.Length)
                        .Trim('\\').Trim('/')
                        .Replace("\\", "/"))
                    .ToArray();
            }

            return new string[] { };
        }

        public Stream GetStream(AssetType contentType, string resourceName)
        {
            string folder = GetResourceDirectory(contentType);
            var fullResourceName = Path.Combine(_baseDirectory, folder, resourceName.Replace("/", "\\"));
            var directory = Environment.CurrentDirectory;
            var path = Path.Combine(directory, fullResourceName);
            if (File.Exists(path))
            {
                return File.OpenRead(path);
            }

            return null;
        }

        public Bitmap GetBitmap(AssetType contentType, string resourceName)
        {
            Bitmap bitmap = null;

            string folder = GetResourceDirectory(contentType);
            var fullResourceName = System.IO.Path.Combine(_baseDirectory, folder, resourceName.Replace("/", "\\"));
            if (!_bitmapCache.TryGetValue(fullResourceName, out bitmap))
            {
                if (File.Exists(fullResourceName))
                {
                    bitmap = new Bitmap(fullResourceName);

                    _bitmapCache.Add(fullResourceName, bitmap);
                }
            }

            return bitmap;
        }

        private string GetResourceDirectory(AssetType contentType)
        {
            switch(contentType)
            {
                case AssetType.Texture:
                    return "textures";
                case AssetType.Skybox:
                    return "skyboxes";
                case AssetType.Model:
                    return "models";
                case AssetType.Map:
                    return "maps";
                default:
                    return "misc";
            }
        }
    }
}
