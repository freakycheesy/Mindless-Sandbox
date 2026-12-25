using UnityEngine;

namespace Mindless.Sandbox.Core.Server
{
    public class ServerPlayer
    {
        public readonly ServerClient Client;
        public readonly PlayerPad Pad;
        public Vector3 position;
        public Quaternion rotation;
        public ServerPlayer(ServerClient client, PlayerPad pad)
        {
            Client = client;
            Pad = pad;
        }
    }
}