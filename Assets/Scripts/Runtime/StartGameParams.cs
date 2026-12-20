using Mindless.Sandbox.Core.Server;
using System;

namespace Mindless.Sandbox
{
    [Serializable]
    public struct StartGameParams
    {
        public ServerSettings serverSettings;
        public bool online;

        public static StartGameParams CreateDefault()
        {
            return new StartGameParams()
            {
                online = false,
                serverSettings = ServerSettings.CreateDefault()
            };
        }
    }
}