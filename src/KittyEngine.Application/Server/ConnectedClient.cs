namespace KittyEngine.Application.Server
{
    public class ConnectedClient
    {
        public ConnectedClient(int peerId)
        {
            PeerId = peerId;
        }

        public int PeerId { get; set; }
    }
}
