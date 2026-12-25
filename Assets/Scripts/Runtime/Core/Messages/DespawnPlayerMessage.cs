using Riptide;

namespace Mindless.Sandbox.Core.Messages
{
    public struct DespawnPlayerMessage : IMessageSerializable
    {
        public PlayerPad pad;
        public DespawnPlayerMessage(PlayerPad _pad)
        {
            pad = _pad;
        }
        public void Deserialize(Message message)
        {
            pad = (PlayerPad)message.GetByte();
        }

        public void Serialize(Message message)
        {
            message.Add((byte)pad);
        }
    }
}
