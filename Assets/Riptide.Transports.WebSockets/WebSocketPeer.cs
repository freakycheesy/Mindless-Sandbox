using UnityEngine;

namespace Riptide.Transports.WebSockets
{
    public abstract class WebSocketPeer
    {
        public bool Secure { get; protected set; }

        protected abstract internal void Send(byte[] dataBuffer, int amount, Connection connection);

        public string GetScheme() => Secure ? "wss://" : "ws://";
    }
}
