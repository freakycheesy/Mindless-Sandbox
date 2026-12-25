using Riptide;
using UnityEngine;

namespace Mindless.Sandbox.Core.Messages
{
    public struct SpawnPropMessage : IMessageSerializable
    {
        public int propId;
        public string addonPropId;
        public ushort owner;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;

        public void Deserialize(Message message)
        {
            propId = message.GetInt();
            addonPropId = message.GetString();
            owner = message.GetUShort();
            position = message.GetVector3();
            rotation = message.GetQuaternion();
            scale = message.GetVector3();
        }

        public void Serialize(Message message)
        {
            message.Add(propId);
            message.Add(addonPropId);
            message.Add(owner);
            message.Add(position);
            message.Add(rotation);
            message.Add(scale);
        }
    }
}
