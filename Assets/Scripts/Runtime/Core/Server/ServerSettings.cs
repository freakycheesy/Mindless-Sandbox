using Riptide;
using System;

namespace Mindless.Sandbox.Core.Server
{
    [Serializable]
    public struct ServerSettings : IMessageSerializable
    {
        public ushort port;
        public ushort maxPlayers;

        public string levelId;
        public string[] addons;

        public ushort maxAmmo;
        public ushort maxProps;
        public bool pvp;
        public bool godMode;
        public bool weaponsOnSpawn;

        public static ServerSettings CreateDefault()
        {
            return new ServerSettings()
            {
                port = 25000,
                addons = Array.Empty<string>(),
                maxAmmo = 9999,
                maxPlayers = 32,
                maxProps = 100,
                godMode = false,
                pvp = true,
                levelId = "cheesy.MindlessSandbox.Levels.sb_playground",
                weaponsOnSpawn = true,
            };
        }

        public void Deserialize(Message message)
        {
            //port = message.GetInt();
            maxPlayers = message.GetUShort();
            addons = message.GetStrings();
            levelId = message.GetString();
            maxAmmo = message.GetUShort();
            maxProps = message.GetUShort();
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