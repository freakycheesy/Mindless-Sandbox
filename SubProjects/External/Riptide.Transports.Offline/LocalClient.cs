using System;

namespace Riptide.Transports.Offline
{
    public class LocalClient : LocalPeer, IClient
    {
        public event EventHandler Connected;
        public event EventHandler ConnectionFailed;
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<DisconnectedEventArgs> Disconnected;

        private LocalServer localServer;
        public LocalConnection localConnection;
        private bool isConnected;

        public LocalClient(LocalServer localServer)
        {
            this.localServer = localServer;
        }
        public bool Connect(string hostAddress, out Connection connection, out string connectError)
        {
            connectError = string.Empty;
            connection = localConnection = new LocalConnection(this);
            localServer.OnConnect(this); 
            isConnected = connection != null;
            if (!isConnected) ConnectionFailed?.Invoke(this, EventArgs.Empty);
            else Connected?.Invoke(this, EventArgs.Empty);
            return isConnected;
        }

        public void Disconnect()
        {
            Disconnected?.Invoke(this, new DisconnectedEventArgs(localConnection, DisconnectReason.Disconnected));
            isConnected = false;
            localConnection = null;
            localServer.OnDisconnect(this);
        }

        public void Poll()
        {
        }

        protected internal override void Send(byte[] dataBuffer, int amount)
        {
            if (!isConnected) return;
            localServer.OnDataReceived(dataBuffer, amount);
        }

        protected internal override void OnDataReceived(byte[] dataBuffer, int amount)
        {
            if (!isConnected) return;
            DataReceived?.Invoke(this, new DataReceivedEventArgs(dataBuffer, amount, localConnection));
        }
    }
}
