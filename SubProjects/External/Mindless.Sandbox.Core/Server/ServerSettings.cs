using Riptide;
using System;

namespace Mindless.Sandbox.Core.Server
{
    [Serializable]
    public struct ServerSettings : IMessageSerializable
    {
        public int port;
        public int maxPlayers;

        public string levelId;
        public string[] addons;

        public int maxAmmo;
        public int maxProps;
        public bool pvp;
        public bool godMode;
        public bool weaponsOnSpawn;

        public void Deserialize(Message message)
        {
            //port = message.GetInt();
            maxPlayers = message.GetInt();
            addons = message.GetStrings();
            levelId = message.GetString();
            maxAmmo = message.GetInt();
            maxProps = message.GetInt();
            pvp = message.GetBool();
            godMode = message.GetBool();
            weaponsOnSpawn = message.GetBool();
        }

        public void Serialize(Message message)
        {
            //message.Add(port);
            message.Add(maxPlayers);
            message.Add(addons);
            message.Add(levelId);
            message.Add(maxAmmo);
            message.Add(maxProps);
            message.Add(pvp);
            message.Add(godMode);
            message.Add(weaponsOnSpawn);
        }
    }
}