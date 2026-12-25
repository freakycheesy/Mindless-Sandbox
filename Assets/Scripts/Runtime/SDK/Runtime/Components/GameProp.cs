using Mindless.Sandbox.Core.Messages;
using Mindless.Sandbox.Core.Server;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Mindless.Sandbox.SDK
{
    public class GameProp : MonoBehaviour
    {
        public int PropId { get; set; }
        public byte[] Data { get; set; }
        public string AddonPropId { get; set; }
        public ServerClient Owner { get; set; }
        public Transform Transform => overrideTransform;

        [SerializeField]
        private Transform overrideTransform;

        private byte nextRpc = 0;
        private readonly Dictionary<byte, Action> rpcs = new();

        public byte RegisterRpc(Action rpcCallback)
        {
            rpcs.Add(nextRpc, rpcCallback);
            return nextRpc++;
        }

        public void SendRpc(byte rpc, bool reliable, params object[] objects)
        {
            if (!rpcs.ContainsKey(rpc))
            {
                Debug.LogWarning($"Rpc {rpc} does not exist", this);
                return;
            }
            GameApplication.GameClient.SendPropRpc(PropId, rpc, reliable, objects);
        }


        private void Awake()
        {
            rpcs.Clear();
            if (!overrideTransform) overrideTransform = transform;
        }

        internal void HandleRpc(PropRpcMessage rpcMessage)
        {
            if (!rpcs.TryGetValue(rpcMessage.rpc, out var rpcCallback))
            {
                Debug.LogWarning($"Rpc {rpcMessage.rpc} does not exist", this);
                return;
            }
            rpcCallback.DynamicInvoke(JsonUtility.FromJson<object[]>(rpcMessage.rpcData));
        }

        public SpawnPropMessage CreateMessage()
        {
            return new SpawnPropMessage
            {
                propId = PropId,
                addonPropId = AddonPropId,
                position = Transform.position,
                rotation = Transform.rotation,
            };
        }
    }
}
