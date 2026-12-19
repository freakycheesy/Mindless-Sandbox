using UnityEngine;
using UnityEngine.UIElements;

namespace Mindless.Sandbox.UI
{
    public class StartMenuUI : MonoBehaviour
    {
        private MainUI mainUI;
        private VisualElement startMenu;
        private bool startEnabled;
        void Start()
        {
            mainUI = MainUI.instance;
            startMenu = mainUI.document.rootVisualElement.Q("startMenu");
            mainUI.start.clicked += EnableStartMenu;

            var returnBtn = startMenu.Q("return") as Button;
            returnBtn.clicked += DisableStartMenu;
            startEnabled = false;
            startMenu.SetEnabled(startEnabled);
            startMenu.visible = startEnabled;
        }
        private void EnableStartMenu()
        {
            if (startEnabled) return;
            startEnabled = true;
            UpdateStartMenu();
        }
        private void DisableStartMenu()
        {
            if (!startEnabled) return;
            startEnabled = false;
            UpdateStartMenu();
        }
        private void UpdateStartMenu()
        {
            startMenu.SetEnabled(startEnabled);
            startMenu.visible = startEnabled;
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
