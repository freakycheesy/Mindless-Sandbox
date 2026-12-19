using System;

namespace Mindless.Sandbox.Core.Server
{
    [Serializable]
    public struct ServerSettings
    {
        public int port;
        public int maxPlayers;
        public string[] addons;
        public string levelId;

        public int maxAmmo;
        public int maxProps;
        public bool pvp;
        public bool godMode;
        public bool weaponsOnSpawn;
    }
}