using JamesFrowen.SimpleWeb;
using Riptide.Utils;
using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace Riptide.Transports.WebSockets
{
    public class WebSocketClient : WebSocketPeer,IClient
    {
        private readonly TcpConfig Config;
        private readonly SimpleWebClient wsClient;
        private WebSocketConnection wsConnection;
        public event EventHandler Connected;
        public event EventHandler ConnectionFailed;
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<DisconnectedEventArgs> Disconnected;
        public WebSocketClient(TcpConfig config)
        {
            Config = config;
            wsClient = SimpleWebClient.Create(ushort.MaxValue, 5000, Config);
            wsClient.onConnect += OnConnect;
            wsClient.onDisconnect += OnDisconnect;
            wsClient.onData += OnData;
            wsClient.onError += OnError;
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
            if (!ParseHostAddress(hostAddress, out IPAddress ip, out ushort port))
            {
                connection = null;
                return false;
            }

            var builder = new UriBuilder("ws",ip.ToString(), port);
            RiptideLogger.Log(LogType.Info, $"Connecting to {builder.ToString()}");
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
            if(connection == wsConnection)
            {
                wsClient.Send(new(dataBuffer, 0, amount));
            }
            else
            {
                RiptideLogger.Log(LogType.Error, "WSSClient.Send: Connection does not match");
            }
        }


        /// <summary>Parses <paramref name="hostAddress"/> into <paramref name="ip"/> and <paramref name="port"/>, if possible.</summary>
        /// <param name="hostAddress">The host address to parse.</param>
        /// <param name="ip">The retrieved IP.</param>
        /// <param name="port">The retrieved port.</param>
        /// <returns>Whether or not <paramref name="hostAddress"/> was in a valid format.</returns>
        private bool ParseHostAddress(string hostAddress, out IPAddress ip, out ushort port)
        {
            string[] ipAndPort = hostAddress.Split(':');
            string ipString = "";
            string portString = "";
            if (ipAndPort.Length > 2)
            {
                // There was more than one ':' in the host address, might be IPv6
                ipString = string.Join(":", ipAndPort.Take(ipAndPort.Length - 1));
                portString = ipAndPort[ipAndPort.Length - 1];
            }
            else if (ipAndPort.Length == 2)
            {
                // IPv4
                ipString = ipAndPort[0];
                portString = ipAndPort[1];
            }

            port = 0; // Need to make sure a value is assigned in case IP parsing fails
            return IPAddress.TryParse(ipString, out ip) && ushort.TryParse(portString, out port);
        }
    }
}
