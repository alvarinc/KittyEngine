using KittyEngine.Domain.Math;

namespace KittyEngine.Domain.Graphics
{
    public class Rect3DHelper
    {
        public static GamePoint3 GetCenter(GameBounds3 bounds)
        {
            return bounds.Center;
        }

        public static GameBounds3 CreateBoundingBox(IEnumerable<GameBounds3> boundObjects)
        {
            var bounds = boundObjects.ToList();
            var minX = bounds.Min(x => x.MinX);
            var minY = bounds.Min(x => x.MinY);
            var minZ = bounds.Min(x => x.MinZ);
            var maxX = bounds.Max(x => x.MaxX);
            var maxY = bounds.Max(x => x.MaxY);
            var maxZ = bounds.Max(x => x.MaxZ);

            return new GameBounds3(
                minX,
                minY,
                minZ,
                maxX - minX,
                maxY - minY,
                maxZ - minZ);
        }
    }
}
