using System;

namespace Riptide.Transports.Offline
{
    public class OfflineServer : OfflinePeer, IServer
    {
        public ushort Port => port;
        private ushort port;
        public bool isRunning { get; private set; }
        public event EventHandler<ConnectedEventArgs> Connected;
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<DisconnectedEventArgs> Disconnected;
        internal OfflineClient Client { get; set; }
        public void Close(Connection connection)
        {
            if (!isRunning) return;
            if(connection == Client?.myConnection)
            {
                Client?.Disconnect();
            }
        }

        public void Poll()
        {

        }

        public void Shutdown()
        {
            isRunning = false;
            Client?.Disconnect();
        }

        public void Start(ushort port)
        {
            isRunning = true;
            this.port = port;
        }

        protected internal override void Send(byte[] dataBuffer, int amount)
        {
            if (!isRunning) return;
            Client?.OnData(dataBuffer, amount);
        }

        internal void OnData(byte[] dataBuffer, int amount, Connection fromConnection)
        {
            if (!isRunning) return;
            DataReceived?.Invoke(this, new DataReceivedEventArgs(dataBuffer, amount, fromConnection));
        }

        internal void OnDisconnect(OfflineConnection myConnection)
        {
            if (!isRunning) return;
            Disconnected?.Invoke(this, new DisconnectedEventArgs(myConnection, DisconnectReason.Disconnected));
        }

        internal void OnConnect(OfflineConnection myConnection)
        {
            if (!isRunning) return;
            Connected?.Invoke(this, new ConnectedEventArgs(myConnection));
        }
    }
}
