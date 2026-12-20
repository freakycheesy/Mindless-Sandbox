using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mindless.Sandbox.SDK
{
    public class ClientProp : MonoBehaviour
    {
        public int PropId { get; set; }
        public byte[] Data { get; set; }
        public string AddonPropId { get; set; }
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
                Debug.LogError($"Rpc {rpc} does not exist", this);
                return;
            }
            GameApplication.GameClient.SendPropRpc(PropId, rpc, reliable, objects);
        }


        private void Awake()
        {
            rpcs.Clear();
            if (!overrideTransform) overrideTransform = transform;
        }

        
    }
}
