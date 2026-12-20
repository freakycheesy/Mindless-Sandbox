namespace Riptide.Transports.Offline
{
    public abstract class OfflinePeer
    {
        protected internal abstract void Send(byte[] dataBuffer, int amount);
    }
}
