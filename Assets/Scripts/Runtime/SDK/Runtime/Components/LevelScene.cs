using Mindless.Sandbox.Core.Messages;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mindless.Sandbox.SDK
{
    public class LevelScene : MonoBehaviour
    {
        public ClientProp[] sceneProps;
        public readonly Dictionary<int, ClientProp> SpawnedProps = new();

        private void Awake()
        {
            GameApplication.LevelScene = this;
        }

        internal void HandleRpc(PropRpcMessage rpcMessage)
        {
            if(!SpawnedProps.TryGetValue(rpcMessage.propId, out var prop))
            {
                Debug.LogWarning($"Prop {rpcMessage.propId} does not exist", this);
                return;
            }
            prop.HandleRpc(rpcMessage);
        }

        public void RegisterProp(ClientProp prop)
        {
            SpawnedProps.Add(prop.PropId, prop);
        }
    }
}
