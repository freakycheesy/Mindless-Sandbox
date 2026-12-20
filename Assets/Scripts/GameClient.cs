using JamesFrowen.SimpleWeb;
using Mindless.Sandbox.Core.Server;
using Riptide;
using Riptide.Transports;
using Riptide.Transports.Offline;
using Riptide.Transports.WebSockets;
using System;
using UnityEngine;

namespace Mindless.Sandbox
{
    public class GameClient : MonoBehaviour
    {
        public Client client { get; private set; }
        public GameServer GameServer { get; private set; }
        private TcpConfig tcpConfig = new TcpConfig(true, 5000, 20000);
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);

            GameServer = new(tcpConfig, SslConfigLoader.Load(false, "", System.Security.Authentication.SslProtocols.None));
            client = new Client("Mindless Sandbox Client");
            OfflineMode();
        }
        public (OfflineServer, OfflineClient) OfflineMode()
        {
            var offlineServer = GameServer.OfflineMode();
            OfflineClient offlineClient = new OfflineClient(offlineServer);
            client.ChangeTransport(offlineClient);
            return (offlineServer, offlineClient);
        }
        public (WebServer, WebClient) WebMode()
        {
            var webServer = GameServer.WebMode();
            WebClient webClient = new(tcpConfig, false);
            client.ChangeTransport(webClient);
            return (webServer, webClient);
        }
        private void Update()
        {
            client.Update();
            GameServer.Tick();
        }

        public void Disconnect()
        {
            client.Disconnect();
        }

        public void Listen(ServerSettings serverSettings)
        {
            GameServer.Start(serverSettings);
            client.Connect($"127.0.0.1:{serverSettings.port}");
        }
    }
}