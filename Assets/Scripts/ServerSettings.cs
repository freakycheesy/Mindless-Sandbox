using System;
using UnityEngine;

namespace Mindless.Sandbox
{
    [Serializable]
    public struct ServerSettings
    {
        public int maxPlayers;

        public string mapId;

        public int maxAmmo;
        public bool pvp;
        public bool godMode;
        public bool weaponsOnSpawn;
    }
}