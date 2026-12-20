namespace Riptide.Transports.Offline
{
    public abstract class LocalPeer
    {
        protected internal abstract void OnDataReceived(byte[] dataBuffer, int amount);

        protected internal abstract void Send(byte[] dataBuffer, int amount);
    }
}
