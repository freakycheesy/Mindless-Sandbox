using JamesFrowen.SimpleWeb;
using Riptide;
using Riptide.Transports.WebSockets;
using UnityEngine;

namespace Mindless.Sandbox
{
    public class GameClient : MonoBehaviour
    {
        public Client client { get; private set; }
        private TcpConfig tcpConfig = new TcpConfig(true, 5000, 20000);
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            WebClient webClient = new(tcpConfig, false);
            client = new Client(webClient);
        }
        private void Update()
        {
            client.Update();
        }

        public void Disconnect()
        {
            client.Disconnect();
        }
    }
}