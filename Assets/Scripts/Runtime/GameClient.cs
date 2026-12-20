using JamesFrowen.SimpleWeb;
using Mindless.Sandbox.Core;
using Mindless.Sandbox.Core.Messages;
using Mindless.Sandbox.Core.Server;
using Riptide;
using Riptide.Transports.Offline;
using Riptide.Transports.WebSockets;
using System;
using UnityEngine;
using Message = Riptide.Message;

namespace Mindless.Sandbox
{
    public class GameClient : MonoBehaviour
    {
        public Client client { get; private set; }
        public GameServer GameServer { get; private set; }
        private TcpConfig tcpConfig = new TcpConfig(true, 5000, 20000);
        public void Initialize()
        {
            DontDestroyOnLoad(gameObject);

            GameServer = new GameServer(tcpConfig, SslConfigLoader.Load(false, "", System.Security.Authentication.SslProtocols.None));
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

        public void SendPropRpc(int propId, byte rpc, bool reliable, object[] objects)
        {
            Message message = Message.Create(reliable ? MessageSendMode.Reliable : MessageSendMode.Unreliable, CommandIds.TryPropRpc);
            message.Add(new PropRpcMessage() { propId = propId, rpc = rpc, rpcData = JsonUtility.ToJson(objects) });
            client.Send(message);
        }

        [MessageHandler((ushort)ClientRpcIds.PropRpc)]
        protected static void HandlePropRpc(Message message)
        {
            var rpcMessage = message.GetSerializable<PropRpcMessage>();
            if(GameApplication.LevelScene) GameApplication.LevelScene.HandleRpc(rpcMessage);
        }
        [MessageHandler((ushort)ClientRpcIds.SpawnProp)]
        protected static void HandleSpawnProp(Message message)
        {
            var spawnMessage = message.GetSerializable<SpawnPropMessage>();
            GameApplication.SpawnProp(spawnMessage.propId, spawnMessage.addonPropId, spawnMessage.position, spawnMessage.rotation);
        }
        public void RequestSpawnProp(string propId, Vector3 position, Quaternion rotation)
        {
            Message message = Message.Create(MessageSendMode.Reliable, CommandIds.TrySpawnProp);
            SpawnPropMessage spawnPropMessage = new() { addonPropId = propId, position = position, rotation = rotation, owner = client.Id };
            message.Add(spawnPropMessage);
            client.Send(message);
        }
    }
}