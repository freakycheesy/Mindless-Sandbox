using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Mindless.Sandbox.UI
{
    public class StartMenuUI : MonoBehaviour
    {
        private MainUI mainUI;
        private VisualElement startMenu;
        private ScrollView filters;
        private ScrollView levels;
        private ScrollView server;
        private bool startEnabled;
        public VisualTreeAsset levelWidgetTemplate;
        public string selectedLevel;
        public StartGameParams startGameParams = StartGameParams.CreateDefault();
        void Start()
        {
            mainUI = MainUI.instance;
            startMenu = mainUI.document.rootVisualElement.Q("startMenu");
            var background = startMenu.Q("background");
            filters = background.Q<ScrollView>("filters");
            levels = background.Q<ScrollView>("levels");
            server = background.Q<ScrollView>("server");
            mainUI.start.clicked += EnableStartMenu;
            server.Q<Button>("start").clicked += StartGame;
            var returnBtn = startMenu.Q("return") as Button;
            returnBtn.clicked += DisableStartMenu;

            DisableStartMenu();
        }

        private void StartGame()
        {
            startGameParams.serverSettings.levelId = selectedLevel;
            GameApplication.StartNewGame(startGameParams);
        }

        private void EnableStartMenu()
        {
            if (startEnabled) return;
            startEnabled = true;
            startMenu.RemoveFromClassList("popout");
            startMenu.AddToClassList("popin");
            UpdateStartMenu();
        }
        private void DisableStartMenu()
        {
            if (!startEnabled) return;
            startEnabled = false;
            startMenu.RemoveFromClassList("popin");
            startMenu.AddToClassList("popout");
            UpdateStartMenu();
        }
        private void UpdateStartMenu()
        {
            startMenu.SetEnabled(startEnabled);
            levels.Clear();
            selectedLevel = string.Empty;
            foreach(var level in GameApplication.Levels)
            {
                var levelWidget = levelWidgetTemplate.Instantiate().Q<Button>();
                levelWidget.clicked += () => selectedLevel = level.Key;
                levelWidget.text = level.Value.levelName;
                levelWidget.Q<Image>().sprite = level.Value.levelIcon;
                levels.contentContainer.Add(levelWidget);
            }
        }
        /*
        private void ToggleStartMenu()
        {
            startEnabled = !startEnabled;
            UpdateStartMenu();
        }
        */
    }
}
