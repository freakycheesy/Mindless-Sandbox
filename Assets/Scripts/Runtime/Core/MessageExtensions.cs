using Riptide;
using UnityEngine;

namespace Mindless.Sandbox.Core
{
    public static class MessageExtensions
    {
        public static Message Add(this Message message, Vector3 value) => message.Add(value.x).Add(value.y).Add(value.z);
        public static Message Add(this Message message, Quaternion value) => message.Add(value.x).Add(value.y).Add(value.z).Add(value.w);
        public static Vector3 GetVector3(this Message message) => new Vector3(message.GetFloat(), message.GetFloat(), message.GetFloat());
        public static Quaternion GetQuaternion(this Message message) => new Quaternion(message.GetFloat(), message.GetFloat(), message.GetFloat(), message.GetFloat());
    }
}
