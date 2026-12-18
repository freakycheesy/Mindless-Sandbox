using Riptide;
using UnityEngine;
namespace Mindless.Sandbox
{
    public static class GameApplication
    {
        public static GameClient gameClient { get; private set; }
        public static bool inGame { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void OnStartApp()
        {
            gameClient = new GameObject("Game Client").AddComponent<GameClient>();
        }

        public static void Disconnect()
        {
            inGame = false;
            gameClient.Disconnect();
        }
        public static void Quit()
        {

#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#endif
            Application.Quit();
        }
    }
}