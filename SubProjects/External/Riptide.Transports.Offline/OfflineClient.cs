using System;

namespace Riptide.Transports.Offline
{
    public class OfflineClient : OfflinePeer, IClient
    {
        public bool isConnected { get; private set; }
        internal readonly OfflineServer Server;
        internal OfflineConnection myConnection { get; private set; }
        public OfflineClient(OfflineServer server)
        {
            server.Client = this;
            Server = server;
        }

        public event EventHandler Connected;
        public event EventHandler ConnectionFailed;
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<DisconnectedEventArgs> Disconnected;

        public bool Connect(string hostAddress, out Connection connection, out string connectError)
        {
            connectError = "There should not be any errors";
            connection = myConnection = new OfflineConnection(this);
            Server?.OnConnect(myConnection);
            Connected?.Invoke(this, EventArgs.Empty);
            isConnected = true;
            return true;
        }

        public void Disconnect()
        {
            Server?.OnDisconnect(myConnection);
            isConnected = false;
        }

        public void Poll()
        {
        }

        protected internal override void Send(byte[] dataBuffer, int amount)
        {
            if (!isConnected) return;
            Server?.OnData(dataBuffer, amount, myConnection);
        }

        internal void OnData(byte[] dataBuffer, int amount)
        {
            if (!isConnected) return;
            DataReceived?.Invoke(this, new DataReceivedEventArgs(dataBuffer, amount, myConnection));
        }
    }
}
