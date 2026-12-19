using System;
using System.Collections.Generic;
using System.Text;

namespace Riptide.Transports.Offline
{
    public class OfflineConnection : Connection
    {
        public readonly OfflinePeer Peer;
        public OfflineConnection(OfflinePeer peer)
        {
            Peer = peer;
        }
        protected override void Send(byte[] dataBuffer, int amount)
        {
            Peer.Send(dataBuffer, amount);
        }
    }
}
