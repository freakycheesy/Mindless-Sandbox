using Riptide;
using UnityEngine;

namespace Mindless.Sandbox.Core.Messages
{
    public struct PlayerInputMessage : IMessageSerializable
    {
        public PlayerPad pad;
        public Vector3 position;
        public Quaternion rotation;

        public PlayerInputMessage(PlayerPad _pad, Vector3 _position, Quaternion _rotation)
        {
            pad = _pad;
            position = _position;
            rotation = _rotation;
        }

        public void Deserialize(Message message)
        {
            position = message.GetVector3();
            rotation = message.GetQuaternion();
        }

        public void Serialize(Message message)
        {
            message.Add(position);
            message.Add(rotation);
        }
    }
}
