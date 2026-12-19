using Mindless.Sandbox.SDK;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Mindless.Sandbox
{
    public class Bootstrap : MonoBehaviour
    {
        private UIDocument document;
        public Addon[] gameAddons;
        private Label taskText;
        private ProgressBar loadingBar;
        private int maxTasks = 2;
        private int currentTask = 0;
        private int currentProgress => (currentTask/maxTasks)*100;
        private void Awake()
        {
            document = GetComponent<UIDocument>();
            taskText = document.rootVisualElement.Q<Label>("currentTask");
            loadingBar = document.rootVisualElement.Q<ProgressBar>("currentBar");
            loadingBar.lowValue = 0;
            loadingBar.highValue = 100;

            StartCoroutine(StartLoadingSequence());
        }

        private void LateUpdate()
        {
            loadingBar.value = currentProgress;
        }

        IEnumerator StartLoadingSequence()
        {
            taskText.text = "Loading GameAddons";
            foreach (var gameAddon in gameAddons) {
                taskText.text = $"Loading {gameAddon.addonName} by {gameAddon.addonAuthor}";
                GameApplication.LoadGameAddon(gameAddon);
            }
            currentTask++;
            yield return StartCoroutine(GameApplication.LoadAddonsAtPath(GameApplication.AddonsPath));
            currentTask++;

            taskText.text = "Complete";
            yield return SceneManager.LoadSceneAsync(1);
        }
    }
}
