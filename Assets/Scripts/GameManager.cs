using UnityEngine;

namespace Mindless.Sandbox
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager instance;

        public static GameManager Instance => instance;

        private void Start()
        {
            if (instance)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        public void StartNewGame(StartGameParams startParams)
        {
            if (startParams.online)
            {

            }
        }
    }
}