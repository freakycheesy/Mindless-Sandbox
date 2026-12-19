using Mindless.Sandbox.Core.Messages;
using System.Collections.Generic;
using UnityEngine;

namespace Mindless.Sandbox.Core.Server
{
    public class ServerProp
    {
        public readonly int PropId;
        public readonly string AddonPropId;
        public byte[] Data { get; set; }
        public ServerClient Owner { get; set; }
        public Vector3 Position { get; set; }
        public Quaternion Rotation { get; set; }
        public Vector3 LocalScale { get; set; }

        public ServerProp(int propId, string addonPropId, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            PropId = propId;
            AddonPropId = addonPropId;
            Position = position;
            Rotation = rotation;
            LocalScale = scale;
        }

        public SpawnPropMessage CreateMessage()
        {
            return new SpawnPropMessage
            {
                propId = PropId,
                addonPropId = AddonPropId,
                owner = Owner.Connection.Id,
                position = Position,
                rotation = Rotation,
                scale = LocalScale,
            };
        }
    }
}
