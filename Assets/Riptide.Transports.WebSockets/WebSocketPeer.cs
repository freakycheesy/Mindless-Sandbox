using UnityEngine;

namespace Riptide.Transports.WebSockets
{
    public abstract class WebSocketPeer
    {
        protected abstract internal void Send(byte[] dataBuffer, int amount, Connection connection);
    }
}
