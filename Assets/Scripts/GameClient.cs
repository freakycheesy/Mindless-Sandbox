using JamesFrowen.SimpleWeb;
using Mindless.Sandbox.Core.Server;
using Riptide;
using Riptide.Transports;
using Riptide.Transports.Offline;
using Riptide.Transports.WebSockets;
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
            SwitchToOfflineClient();
        }
        public void SwitchToOfflineClient()
        {
            OfflineServer offlineServer = new OfflineServer();
            GameServer.server.ChangeTransport((IServer)(object)offlineServer);

            OfflineClient offlineClient = new OfflineClient(offlineServer);
            client.ChangeTransport(offlineClient);
        }
        public void SwitchToWebClient()
        {
            GameServer.SwitchToWebServer();

            WebClient webClient = new(tcpConfig, false);
            client.ChangeTransport(webClient);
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
    }
}