using Riptide;
using UnityEngine;

namespace Mindless.Sandbox.Core.Messages
{
    public struct PropInputMessage : IMessageSerializable
    {
        public int propId;
        public byte[] data;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 localScale;

        public PropInputMessage(int _propId, byte[] _data, Vector3 _position, Quaternion _rotation, Vector3 _scale)
        {
            propId = _propId;
            data = _data;
            position = _position;
            rotation = _rotation;
            localScale = _scale;
        }

        public void Deserialize(Message message)
        {
            propId = message.GetInt();
            data = message.GetBytes();
            position = message.GetVector3();
            rotation = message.GetQuaternion();
        }

        public void Serialize(Message message)
        {
            message.Add(propId);
            message.Add(data);
            message.Add(position);
            message.Add(rotation);
        }
    }
}
