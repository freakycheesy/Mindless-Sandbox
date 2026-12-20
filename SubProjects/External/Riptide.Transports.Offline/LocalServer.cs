using System;
using System.Collections.Generic;

namespace Riptide.Transports.Offline
{
    public class LocalServer : LocalPeer, IServer
    {
        public ushort Port => port;
        public event EventHandler<ConnectedEventArgs> Connected;
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<DisconnectedEventArgs> Disconnected;

        private LocalClient localClient;
        private ushort port;
        private LocalConnection clientConnection;
        private bool isRunning;
        
        public void Close(Connection connection)
        {
            if (!isRunning) return;
            if (clientConnection == connection)
            {
                localClient.Disconnect();
            }
        }

        public void Poll()
        {
        }

        public void Shutdown()
        {
            isRunning = false;
            port = 0;
        }

        public void Start(ushort port)
        {
            isRunning = true;
            this.port = port;
        }

        protected internal override void Send(byte[] dataBuffer, int amount)
        {
            if (!isRunning) return;
            localClient.OnDataReceived(dataBuffer, amount);
        }

        internal void OnConnect(LocalClient client)
        {
            if (!isRunning) return;
            localClient = client;

            clientConnection = new LocalConnection(this);
            Connected?.Invoke(this, new ConnectedEventArgs(clientConnection));
        }

        protected internal override void OnDataReceived(byte[] dataBuffer, int amount)
        {
            if (!isRunning) return;
            DataReceived?.Invoke(this, new DataReceivedEventArgs(dataBuffer, amount, clientConnection));
        }

        internal void OnDisconnect(LocalClient localClient)
        {
            if (!isRunning) return;
            if (this.localClient != localClient) return;
            Disconnected?.Invoke(this, new DisconnectedEventArgs(clientConnection, DisconnectReason.Disconnected));
            this.localClient = null;
            clientConnection = null;
        }
    }
}
