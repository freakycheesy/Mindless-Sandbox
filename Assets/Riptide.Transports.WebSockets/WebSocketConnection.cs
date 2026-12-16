using JamesFrowen.SimpleWeb;

namespace Riptide.Transports.WebSockets
{
    public class WebSocketConnection : Connection
    {
        public readonly WebSocketPeer Peer;
        public readonly IConnection Connection;

        internal WebSocketConnection(IConnection connection, WebSocketPeer peer)
        {
            Connection = connection;
            Peer = peer;
        }

        protected override void Send(byte[] dataBuffer, int amount)
        {
            Peer.Send(dataBuffer, amount, this);
        }
    }
}
