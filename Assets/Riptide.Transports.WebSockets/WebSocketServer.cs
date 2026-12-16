using JamesFrowen.SimpleWeb;
using System;
using System.Collections.Generic;
using System.Security.Authentication;

namespace Riptide.Transports.WebSockets
{
    public class WebSocketServer : WebSocketPeer, IServer
    {
        private readonly TcpConfig Config;
        private readonly SimpleWebServer wsServer;
        private readonly Dictionary<IConnection, WebSocketConnection> connections = new();
        public ushort Port => port;
        private ushort port;

        public event EventHandler<ConnectedEventArgs> Connected;
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<DisconnectedEventArgs> Disconnected;


        public WebSocketServer(TcpConfig config, SslConfig sslConfig)
        {
            Config = config;
            Secure = sslConfig.enabled;
            //SslConfig sslConfig = SslConfigLoader.Load(Secure, sslCertJson, sslProtocols);
            wsServer = new SimpleWebServer(ushort.MaxValue, Config, ushort.MaxValue, 5000, sslConfig, ushort.MaxValue);
            wsServer.onConnect += OnConnect;
            wsServer.onDisconnect += OnDisconnect;
        }

        private void OnDisconnect(IConnection connection)
        {
            var disconnectedConnection = connections[connection];
            Disconnected?.Invoke(this, new(disconnectedConnection, DisconnectReason.Disconnected));
            connections.Remove(connection);
        }

        private void OnConnect(IConnection connection)
        {
            var newConnection = new WebSocketConnection(connection, this);
            Connected?.Invoke(this, new(newConnection));
            connections.Add(connection, newConnection);
        }

        public void Close(Connection connection)
        {
            var wsConnection = connection as WebSocketConnection;
            wsServer.KickClient(wsConnection.Connection);
        }

        public void Poll()
        {
            wsServer.ProcessMessageQueue();
        }

        public void Shutdown()
        {
            connections.Clear();
            wsServer.Stop();
        }

        public void Start(ushort port)
        {
            connections.Clear();
            wsServer.Start(port);
            this.port = port;
        }

        protected internal override void Send(byte[] dataBuffer, int amount, Connection connection)
        {
            DataReceived?.Invoke(this, new(dataBuffer, amount, connection));
        }
    }
}
