using Riptide;

namespace Mindless.Sandbox.Core.Messages
{
    public struct PropRpcMessage : IMessageSerializable
    {
        public int propId;
        public byte rpc;
        public string rpcData;
        public void Deserialize(Message message)
        {
            propId = message.GetInt();
            rpc = message.GetByte();
            rpcData = message.GetString();
        }

        public void Serialize(Message message)
        {
            message.Add(propId);
            message.Add(rpc);
            message.Add(rpcData);
        }
    }
}
