using JamesFrowen.SimpleWeb;
using Mindless.Sandbox.Core.Messages;
using Mindless.Sandbox.SDK;
using Riptide;
using Riptide.Transports.Offline;
using Riptide.Transports.WebSockets;
using Riptide.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;
using LogType = Riptide.Utils.LogType;
using Message = Riptide.Message;

namespace Mindless.Sandbox.Core.Server
{
    public class GameServer : MonoBehaviour
    {
        public static GameServer Instance { get; set; }
        public Riptide.Server server { get; set; }
        public Dictionary<ushort, ServerClient> clients = new Dictionary<ushort, ServerClient>();
        public int nextPropId = 0;
        public ServerSettings ServerSettings { get; set; }
        public TcpConfig TcpConfig = new TcpConfig(true, 5000, 20000);
        public SslConfig SslConfig { get; set; }
        public GameServer(TcpConfig tcpConfig, SslConfig sslConfig)
        {
            TcpConfig = tcpConfig;
            SslConfig = sslConfig;

        }

        private void Awake()
        {
            server = new Riptide.Server("Mindless Sandbox Server");
            server.ClientConnected += OnConnected;
            server.ClientDisconnected += OnDisconnected;
            server.MessageReceived += OnMessage;
        }

        public WebServer WebMode()
        {
            WebServer webServer = new WebServer(TcpConfig, SslConfig);
            server.ChangeTransport(webServer);
            return webServer;
        }

        public LocalServer LocalMode()
        {
            LocalServer localServer = new LocalServer();
            server.ChangeTransport(localServer);
            return localServer;
        }

        private void OnConnected(object sender, ServerConnectedEventArgs e)
        {
            clients.Add(e.Client.Id, new ServerClient(e.Client));
            var message = Message.Create(MessageSendMode.Reliable, ClientRpcIds.ServerData).Add(ServerSettings);
            server.Send(message, e.Client);
            foreach(var client in clients)
            {
               foreach(var player in client.Value.players)
                {
                    SpawnPlayerOnClient(client.Key, new SpawnPlayerMessage(player.Value.Pad));
                }
            }
            foreach(var prop in GameApplication.Level.Scene.SpawnedProps.Values)
            {
                SpawnPropOnClient(prop);
            }
        }
        private void OnDisconnected(object sender, ServerDisconnectedEventArgs e)
        {
            clients.Remove(e.Client.Id);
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
                        HandlePropInput(eventArgs.FromConnection.Id, eventArgs.Message.GetSerializable<PropInputMessage>());
                        break;
                    case (ushort)CommandIds.TryPropRpc:
                        HandlePropRpc(eventArgs.Message.GetSerializable<PropInputMessage>());
                        break;
                }
            }
            catch (Exception e)
            {
                RiptideLogger.Log(LogType.Error, $"OnMessage Error {e.Message}");
            }
        }

        private void HandlePropRpc(PropInputMessage propInputMessage)
        {
            Message message = Message.Create(MessageSendMode.Reliable, ClientRpcIds.PropRpc);
            message.Add(propInputMessage);
            server.SendToAll(message);
        }

        private void SpawnPlayer(ushort playerId, SpawnPlayerMessage spawnMessage)
        {
            if (!clients.TryGetValue(playerId, out var serverClient))
            {
                RiptideLogger.Log(LogType.Warning, $"No player exists {playerId} playerId, {spawnMessage.pad} pad!");
                return;
            }
            serverClient.CreateNewPlayer(spawnMessage.pad);
            SpawnPlayerOnClient(playerId, spawnMessage);
        }

        private void SpawnPlayerOnClient(ushort playerId, SpawnPlayerMessage spawnMessage)
        {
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
            DespawnPlayerOnClient(playerId, despawnMessage);
        }

        private void DespawnPlayerOnClient(ushort playerId, DespawnPlayerMessage despawnMessage)
        {
            Message message = Message.Create(MessageSendMode.Reliable, ClientRpcIds.DespawnPlayer);
            message.Add(playerId);
            message.Add(despawnMessage);
            server.SendToAll(message);
        }

        private void HandlePropInput(ushort playerId, PropInputMessage propInputMessage)
        {
            if (!clients.TryGetValue(playerId, out var client))
            {
                RiptideLogger.Log(LogType.Warning, $"Player {playerId} does not exist");
                return;
            }
            if (!props.TryGetValue(propInputMessage.propId, out var prop))
            {
                RiptideLogger.Log(LogType.Warning, $"Prop {propInputMessage.propId} does not exist");
                return;
            }
            prop.Data = propInputMessage.data;
            prop.Position = propInputMessage.position;
            prop.Rotation = propInputMessage.rotation;
            prop.LocalScale = propInputMessage.localScale;
            HandlePropInputOnClient(propInputMessage);
        }

        private void HandlePropInputOnClient(PropInputMessage propInputMessage)
        {
            Message message = Message.Create(MessageSendMode.Unreliable, ClientRpcIds.PropInput);
            message.Add(propInputMessage);
            server.SendToAll(message);
        }

        private void HandlePlayerInput(ushort playerId, PlayerInputMessage playerInputMessage)
        {
            if (!clients.TryGetValue(playerId, out var serverClient))
            {
                RiptideLogger.Log(LogType.Warning, $"No player exists {playerId} playerId, {playerInputMessage.pad} pad!");
                return;
            }
            serverClient.HandleInput(playerInputMessage.pad, playerInputMessage);
            HandlePlayerInputOnClient(playerId, playerInputMessage);
        }

        private void HandlePlayerInputOnClient(ushort playerId, PlayerInputMessage playerInputMessage)
        {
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
            if (props.Count >= ServerSettings.maxProps)
            {
                RiptideLogger.Log(LogType.Error, "Max Props reached");
                return;
            }
            var serverProp = new GameProp(nextPropId, spawnPropMessage.addonPropId, spawnPropMessage.position, spawnPropMessage.rotation, Vector3.one)
            {
                Owner = clients[playerId]
            };
            props.Add(nextPropId, serverProp);
            nextPropId++;
            SpawnPropOnClient(serverProp);
        }

        private void SpawnPropOnClient(GameProp serverProp)
        {
            Message message = Message.Create(MessageSendMode.Reliable, ClientRpcIds.SpawnProp);
            message.Add(serverProp.CreateMessage());
            server.SendToAll(message);
        }

        public void Start(ServerSettings settings)
        {
            Stop();
            server.Start(settings.port, settings.maxPlayers, 0, false);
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
