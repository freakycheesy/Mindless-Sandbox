using JamesFrowen.SimpleWeb;
using Mindless.Sandbox.Core.Messages;
using Riptide;
using Riptide.Transports.Offline;
using Riptide.Transports.WebSockets;
using Riptide.Utils;
using System;
using System.Collections.Generic;
using Message = Riptide.Message;

namespace Mindless.Sandbox.Core.Server
{
    public class GameServer
    {
        public Riptide.Server server { get; set; }
        public Dictionary<ushort, ServerClient> clients = new Dictionary<ushort, ServerClient>();
        public int nextPropId = 0;
        public Dictionary<int, ServerProp> props = new Dictionary<int, ServerProp>();
        public ServerSettings ServerSettings { get; set; }
        public readonly TcpConfig TcpConfig;
        public readonly SslConfig SslConfig;
        public GameServer(TcpConfig tcpConfig, SslConfig sslConfig)
        {
            TcpConfig = tcpConfig;
            SslConfig = sslConfig;
            server = new Riptide.Server("Mindless Sandbox Server");
            server.ClientConnected += OnConnected;
            server.ClientDisconnected += OnDisconnected;
            server.MessageReceived += OnMessage;
        }

        public void SwitchToWebServer()
        {
            WebServer webServer = new WebServer(TcpConfig, SslConfig);
            server.ChangeTransport(webServer);
        }

        public void SwitchToOfflineServer()
        {
            OfflineServer offlineServer = new OfflineServer();
            server.ChangeTransport(offlineServer);
        }

        private void OnConnected(object sender, ServerConnectedEventArgs e)
        {
            clients.Add(e.Client.Id, new ServerClient(e.Client));
        }
        private void OnDisconnected(object sender, ServerDisconnectedEventArgs e)
        {
            clients.Remove(e.Client.Id);
        }

        private void SpawnPlayer(ushort playerId, SpawnPlayerMessage spawnMessage)
        {
            if (!clients.TryGetValue(playerId, out var serverClient))
            {
                RiptideLogger.Log(LogType.Warning, $"No player exists {playerId} playerId, {spawnMessage.pad} pad!");
                return;
            }
            serverClient.CreateNewPlayer(spawnMessage.pad);
            Message message = Message.Create(MessageSendMode.Reliable, ClientRpcIds.SpawnPlayer);
            message.Add(playerId);
            message.Add(spawnMessage);
            server.SendToAll(message);
        }
        private void DespawnPlayer(ushort playerId, DespawnPlayerMessage despawnMessage)
        {
            if (!clients.TryGetValue(playerId, out var serverClient))
            {
                RiptideLogger.Log(LogType.Warning, $"No player exists {playerId} playerId, {despawnMessage.pad} pad!");
                return;
            }
            serverClient.DeletePlayer(despawnMessage.pad);
            Message message = Message.Create(MessageSendMode.Reliable, ClientRpcIds.DespawnPlayer);
            message.Add(playerId);
            message.Add(despawnMessage);
            server.SendToAll(message);
        }

        private void OnMessage(object sender, MessageReceivedEventArgs eventArgs)
        {
            try
            {
                switch (eventArgs.MessageId)
                {
                    case (ushort)CommandIds.TrySpawnPlayer:
                        SpawnPlayer(eventArgs.FromConnection.Id, eventArgs.Message.GetSerializable<SpawnPlayerMessage>());
                        break;
                    case (ushort)CommandIds.TryDespawnPlayer:
                        DespawnPlayer(eventArgs.FromConnection.Id, eventArgs.Message.GetSerializable<DespawnPlayerMessage>());
                        break;
                    case (ushort)CommandIds.TrySpawnProp:
                        SpawnProp(eventArgs.FromConnection.Id, eventArgs.Message.GetSerializable<SpawnPropMessage>());
                        break;
                    case (ushort)CommandIds.TryRequestProp:
                        RequestProp(eventArgs.FromConnection.Id, eventArgs.Message.GetInt());
                        break;
                    case (ushort)CommandIds.TryPlayerInput:
                        HandlePlayerInput(eventArgs.FromConnection.Id, eventArgs.Message.GetSerializable<PlayerInputMessage>());
                        break;
                    case (ushort)CommandIds.TryPropInput:
                        HandlePlayerInput(eventArgs.FromConnection.Id, eventArgs.Message.GetSerializable<PlayerInputMessage>());
                        break;
                }
            }
            catch (Exception e)
            {
                RiptideLogger.Log(LogType.Error, $"OnMessage Error {e.Message}");
            }
        }

        private void HandlePlayerInput(ushort playerId, PlayerInputMessage playerInputMessage)
        {
            if (!clients.TryGetValue(playerId, out var serverClient))
            {
                RiptideLogger.Log(LogType.Warning, $"No player exists {playerId} playerId, {playerInputMessage.pad} pad!");
                return;
            }
            serverClient.HandleInput(playerInputMessage.pad, playerInputMessage);
            Message message = Message.Create(MessageSendMode.Unreliable, ClientRpcIds.PlayerInput);
            message.Add(playerId);
            message.Add(playerInputMessage);
            server.SendToAll(message, playerId);
        }

        private void RequestProp(ushort playerId, int propId)
        {
            if(!clients.TryGetValue(playerId, out var client))
            {
                RiptideLogger.Log(LogType.Warning, $"Player {playerId} does not exist");
                return;
            }
            if (!props.TryGetValue(propId, out var prop))
            {
                RiptideLogger.Log(LogType.Warning, $"Prop {propId} does not exist");
                return;
            }
            prop.Owner = client;
        }

        private void SpawnProp(ushort playerId, SpawnPropMessage spawnPropMessage)
        {
            if(props.Count >= ServerSettings.maxProps)
            {
                RiptideLogger.Log(LogType.Error, "Max Props reached");
                return;
            }
            var serverProp = new ServerProp(nextPropId, spawnPropMessage.addonPropId, spawnPropMessage.position, spawnPropMessage.rotation, spawnPropMessage.scale)
            {
                Owner = clients[playerId]
            };
            props.Add(nextPropId, serverProp);
            nextPropId++;
            Message message = Message.Create(MessageSendMode.Reliable, ClientRpcIds.SpawnProp);
            message.Add(serverProp.CreateMessage());
            server.SendToAll(message);
        }

        public void Start(ServerSettings settings)
        {
            Stop();
            server.Start((ushort)settings.port, (ushort)settings.maxPlayers);
            ServerSettings = settings;
        }
        public void Stop()
        {
            nextPropId = 0;
            clients.Clear();
            props.Clear();
            ServerSettings = default;
            if (server.IsRunning) server.Stop();
        }

        public void Tick()
        {
            if (server.IsRunning) server.Update();
        }
    }
}
