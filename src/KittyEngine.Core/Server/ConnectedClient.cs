using System;
using System.Collections.Generic;
using System.Text;

namespace KittyEngine.Core.Server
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
