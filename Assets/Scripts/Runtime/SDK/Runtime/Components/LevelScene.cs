using Mindless.Sandbox.Core.Messages;
using System.Collections.Generic;
using UnityEngine;

namespace Mindless.Sandbox.SDK
{
    public class LevelScene : MonoBehaviour
    {
        public Camera levelPreview;
        public GameProp[] sceneProps;
        public readonly Dictionary<int, GameProp> SpawnedProps = new();

        private void Awake()
        {
            GameApplication.Level.Scene = this;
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

        public void RegisterProp(GameProp prop)
        {
            SpawnedProps.Add(prop.PropId, prop);
        }
    }
}
