using Mindless.Sandbox.Core.Messages;
using Riptide;
using Riptide.Utils;
using System;
using System.Collections.Generic;

namespace Mindless.Sandbox.Core.Server
{
    public class ServerClient
    {
        public readonly Connection Connection;
        public Dictionary<PlayerPad, ServerPlayer> players = new Dictionary<PlayerPad, ServerPlayer>(4);
        public bool IsFull => players.Count > 3;
        public ServerClient(Connection connection)
        {
            Connection = connection;
        }

        public void CreateNewPlayer(PlayerPad pad)
        {
            if (Connection.IsNotConnected)
            {
                RiptideLogger.Log(LogType.Error, $"Player {Connection.Id} disconnected!");
                return;
            }
            if (players.ContainsKey(pad))
            {
                RiptideLogger.Log(LogType.Warning, $"Player {pad} already exists for {Connection.Id} id!");
                return;
            }
            if(!players.TryAdd(pad, new ServerPlayer(this, pad))) {
                RiptideLogger.Log(LogType.Error, $"Could not spawn player {pad} in server player {Connection.Id}");
            }
        }

        internal void DeletePlayer(PlayerPad pad)
        {
            if (!players.ContainsKey(pad)) { RiptideLogger.Log(LogType.Warning, $"Player {pad} {Connection.Id} does not exist"); return; }
            players.Remove(pad);
        }

        internal void HandleInput(PlayerPad pad, PlayerInputMessage playerInputMessage)
        {
            if (!players.TryGetValue(pad, out var player)) { RiptideLogger.Log(LogType.Warning, $"Player {pad} {Connection.Id} does not exist"); return; }
            player.position = playerInputMessage.position;
            player.rotation = playerInputMessage.rotation;
        }
    }
}
