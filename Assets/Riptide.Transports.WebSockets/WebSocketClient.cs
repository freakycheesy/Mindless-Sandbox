using JamesFrowen.SimpleWeb;
using Riptide.Utils;
using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace Riptide.Transports.WebSockets
{
    public class WebSocketClient : WebSocketPeer, IClient
    {
        private readonly TcpConfig Config;
        private readonly SimpleWebClient wsClient;
        private WebSocketConnection wsConnection;
        public event EventHandler Connected;
        public event EventHandler ConnectionFailed;
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<DisconnectedEventArgs> Disconnected;
        public WebSocketClient(TcpConfig config, bool secure)
        {
            Config = config;
            wsClient = SimpleWebClient.Create(ushort.MaxValue, 5000, Config);
            wsClient.onConnect += OnConnect;
            wsClient.onDisconnect += OnDisconnect;
            wsClient.onData += OnData;
            wsClient.onError += OnError;
            Secure = secure;
        }

        private void OnError(Exception exception)
        {
            RiptideLogger.Log(LogType.Error, $"WSSClient Error: {exception}");
        }

        private void OnData(ArraySegment<byte> segment)
        {
            DataReceived?.Invoke(this, new(segment.Array, segment.Count, wsConnection));
        }

        private void OnDisconnect()
        {
            Disconnected?.Invoke(this, new(wsConnection, DisconnectReason.Disconnected));
        }

        private void OnConnectionFailed()
        {
            ConnectionFailed?.Invoke(this, EventArgs.Empty);
        }

        private void OnConnect()
        {
            Connected?.Invoke(this, EventArgs.Empty);
        }

        public bool Connect(string hostAddress, out Connection connection, out string connectError)
        {
            connectError = $"Invalid host address '{hostAddress}'! IP and port should be separated by a colon, for example: '127.0.0.1:7777'.";

            var builder = new UriBuilder
            {
                Scheme = GetScheme(),
                Host = hostAddress.Replace(hostAddress.Substring(hostAddress.IndexOf(':')), string.Empty)
            };
            RiptideLogger.Log(LogType.Info, $"Connecting to {builder.Uri.ToString()}");
            try
            {
                wsClient.Connect(builder.Uri);
            }
            catch (SocketException exception)
            {
                connection = null;
                OnConnectionFailed();
                RiptideLogger.Log(LogType.Error, exception.Message);
                return false;
            }
            connection = wsConnection = new WebSocketConnection(null, this);
            return true;
        }

        public void Disconnect()
        {
            wsClient.Disconnect();
        }

        public void Poll()
        {
            wsClient.ProcessMessageQueue();
        }

        protected internal override void Send(byte[] dataBuffer, int amount, Connection connection)
        {
            if (connection == wsConnection)
            {
                wsClient.Send(new(dataBuffer, 0, amount));
            }
            else
            {
                RiptideLogger.Log(LogType.Error, "WSSClient.Send: Connection does not match");
            }
        }
    }
}