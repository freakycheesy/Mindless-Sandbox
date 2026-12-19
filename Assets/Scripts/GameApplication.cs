using Mindless.Sandbox.SDK;
using Riptide;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
namespace Mindless.Sandbox
{
    public static class GameApplication
    {
        public static GameClient GameClient { get; private set; }
        public static bool InGame { get; private set; } = false;
        public static string Level { get; private set; } = string.Empty;
        public readonly static Dictionary<string, Addon> GameAddons = new();
        public readonly static Dictionary<string, Addon> Addons = new();
        public readonly static Dictionary<string, AddonLevel> Levels = new();
        public readonly static Dictionary<string, AddonProp> Props = new();
        public readonly static string AddonsPath = Path.Combine(Application.persistentDataPath, "Addons");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void OnStartApp()
        {
            Directory.CreateDirectory(AddonsPath);
            GameClient = new GameObject("Game Client").AddComponent<GameClient>();
            GameAddons.Clear();
            Addons.Clear();
            Levels.Clear();
            Props.Clear();
        }

        public static IEnumerator LoadAddonsAtPath(string path)
        {
            if (!Directory.Exists(path)) yield return null;

            string[] catalogFiles = Directory.GetFiles(path, "catalog_*.json", SearchOption.AllDirectories);

            foreach (string catalogPath in catalogFiles)
            {
                AsyncOperationHandle<IResourceLocator> handle = Addressables.LoadContentCatalogAsync(catalogPath, true);

                yield return handle;

                IResourceLocator locator = handle.Result;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    Debug.Log($"Loaded addon catalog: {locator.LocatorId}");
                    foreach (object key in locator.Keys)
                    {
                        Debug.Log($"Registered addon key: {key}");
                        yield return Addressables.LoadAssetsAsync<Addon>(key, OnLoadAddon);
                    }
                }
                else
                {
                    Debug.LogError($"Failed to load catalog at {catalogPath}");
                }
            }
        }
        public static void LoadLevel(string id) => LoadLevel(Levels[id]);
        public static void LoadLevel(AddonLevel level)
        {
            Addressables.LoadSceneAsync(level.sceneReference);
        }
        private static void OnLoadAddon(Addon addon)
        {
            LoadAddon(addon);
        }

        internal static void LoadGameAddon(Addon addon)
        {
            GameAddons.Add(addon.id, addon);
            LoadAddon(addon);
        }

        public static void LoadAddon(Addon addon)
        {
            if (Addons.ContainsKey(addon.id))
            {
                Addons.Remove(addon.id);
            }
            Addons.Add(addon.id, addon);
            foreach(var level in addon.levels)
            {
                if (Levels.ContainsKey(level.id)) Levels.Remove(level.id);
                Levels.Add(level.id, level);
            }
            foreach (var level in addon.props)
            {
                if (Props.ContainsKey(level.id)) Props.Remove(level.id);
                Props.Add(level.id, level);
            }
        }
        public static void StartNewGame(StartGameParams startParams)
        {
            if (startParams.online) GameClient.SwitchToWebClient();
            else GameClient.SwitchToOfflineClient();

            GameClient.GameServer.Start(startParams.serverSettings);
            LoadLevel(startParams.serverSettings.levelId);
        }
        public static void Disconnect()
        {
            InGame = false;
            GameClient.Disconnect();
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