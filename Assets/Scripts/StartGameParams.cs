using System;

namespace Mindless.Sandbox
{
    [Serializable]
    public struct StartGameParams
    {
        public ServerSettings serverSettings;
        public bool online;
    }
}