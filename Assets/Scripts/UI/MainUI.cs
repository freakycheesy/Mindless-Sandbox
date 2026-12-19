using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Mindless.Sandbox.UI
{
    public class MainUI : MonoBehaviour
    {
        public static MainUI instance;
        public UIDocument document;
        public Button start { get; set; }
        public Button findgames { get; set; }
        public Button options { get; set; }
        public Button disconnect { get; set; }
        public Button quit { get; set; }
        private void Awake()
        {
            if (instance) return;
            DontDestroyOnLoad(gameObject);
            instance = this;
            document = GetComponent<UIDocument>();
            InitializeMainMenu();

            GameApplication.gameClient.client.Connected += Client_Connected;
            GameApplication.gameClient.client.Disconnected += Client_Disconnected;
        }

        private void InitializeMainMenu()
        {
            start = document.rootVisualElement.Q("start") as Button;
            findgames = document.rootVisualElement.Q("findgames") as Button;
            options = document.rootVisualElement.Q("options") as Button;
            disconnect = document.rootVisualElement.Q("disconnect") as Button;
            quit = document.rootVisualElement.Q("quit") as Button;
            disconnect.visible = false;
            start.clicked += OnStart;
            findgames.clicked += OnFindGames;
            options.clicked += OnOptions;
            disconnect.clicked += OnDisconnect;
            quit.clicked += OnQuit;
        }
        private void OnStart()
        {
        }
        private void OnFindGames()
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