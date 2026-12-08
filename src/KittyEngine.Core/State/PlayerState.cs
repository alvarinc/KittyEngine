using KittyEngine.Core.Physics;
using KittyEngine.Game.Math;

namespace KittyEngine.Core.State
{
    public class PlayerState : RigidBody
    {
        public int PeerId { get; }
        public string Guid { get; set; }
        public string Name { get; set; }

        public PlayerState(int peerId)
        {
            PeerId = peerId;
            Position = GamePoint3.Origin;
            LookDirection = new GameVector3(0, 0, -1);
            UpDirection = new GameVector3(0, 1, 0);

            SizeX = 6;
            SizeY = 12;
            SizeZ = 6;
        }
    }
}
