using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Mindless.Sandbox.UI
{
    public class MainUI : MonoBehaviour
    {
        public static MainUI mainUi;
        public UIDocument document;
        public Button start { get; set; }
        public Button find { get; set; }
        public Button options { get; set; }
        public Button disconnect { get; set; }
        public Button quit { get; set; }
        private void Awake()
        {
            if (mainUi) return;
            DontDestroyOnLoad(gameObject);
            mainUi = this;
            document = GetComponent<UIDocument>();
            InitializeMainMenu();

            GameApplication.gameClient.client.Connected += Client_Connected;
            GameApplication.gameClient.client.Disconnected += Client_Disconnected;
        }

        private void InitializeMainMenu()
        {
            start = document.rootVisualElement.Q("start") as Button;
            disconnect = document.rootVisualElement.Q("disconnect") as Button;
            quit = document.rootVisualElement.Q("quit") as Button;
            disconnect.visible = false;
            start.clicked += OnStart;
            find.clicked += OnFind;
            options.clicked += OnOptions;
            disconnect.clicked += OnDisconnect;
            quit.clicked += OnQuit;
        }
        private void OnStart()
        {
        }
        private void OnFind()
        {
        }

        private void OnOptions()
        {
        }

        private void Client_Disconnected(object sender, Riptide.DisconnectedEventArgs e)
        {
            disconnect.visible = false;
            disconnect.SetEnabled(false);
        }

        private void Client_Connected(object sender, EventArgs e)
        {
            disconnect.visible = true; 
            disconnect.SetEnabled(true);
        }

        private void OnDisconnect()
        {
            GameApplication.Disconnect();
        }

        private void OnQuit()
        {
            GameApplication.Quit();
        }


    }
}