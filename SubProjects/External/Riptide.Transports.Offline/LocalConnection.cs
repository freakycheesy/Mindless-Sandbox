namespace Riptide.Transports.Offline
{
    public class LocalConnection : Connection
    {
        public readonly LocalPeer peer;
        public LocalConnection(LocalPeer _peer)
        {
            peer = _peer;
        }
        protected override void Send(byte[] dataBuffer, int amount)
        {
            peer.Send(dataBuffer, amount);
        }
    }
}
