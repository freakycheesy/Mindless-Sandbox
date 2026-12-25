using Mindless.Sandbox.Core.Server;
using Mindless.Sandbox.SDK;
using Riptide.Utils;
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
        public static GameServer GameServer { get; private set; }
        public static GameClient GameClient { get; private set; }
        public static bool InGame { get; private set; } = false;
        public static GameLevel Level { get; private set; } = new GameLevel();
        public readonly static Dictionary<string, Addon> GameAddons = new();
        public readonly static Dictionary<string, Addon> Addons = new();
        public readonly static Dictionary<string, AddonLevel> Levels = new();
        public readonly static Dictionary<string, AddonProp> Props = new();
        public readonly static string AddonsPath = Path.Combine(Application.persistentDataPath, "Addons");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void OnStartApp()
        {
            Directory.CreateDirectory(AddonsPath);
            RiptideLogger.Initialize(Debug.Log, Debug.Log, Debug.LogWarning, Debug.LogError, false);
            GameClient = new GameObject("Game Client").AddComponent<GameClient>();
            GameClient.Initialize();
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
            Level.Id = level.id;
            Addressables.LoadSceneAsync(level.AssetReference);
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
            if (startParams.online) GameClient.WebMode();
            else GameClient.LocalMode();

            GameClient.Listen(startParams.serverSettings);
            LoadLevel(startParams.serverSettings.levelId);
        }
        public static void RequestSpawnProp(AddonProp prop, Vector3 position, Quaternion rotation) => RequestSpawnProp(prop.id, position, rotation);
        public static void RequestSpawnProp(string propId, Vector3 position, Quaternion rotation)
        {
            GameClient.RequestSpawnProp(propId, position, rotation);
        }
        public static void SpawnProp(int propId, string addonPropId, Vector3 position, Quaternion rotation, Action<GameProp> onSpawned = null) => SpawnProp(propId, Props[addonPropId], position, rotation, onSpawned);

        public static async void SpawnProp(int propId, AddonProp addonProp, Vector3 position, Quaternion rotation, Action<GameProp> onSpawned = null)
        {
            var operation = Addressables.InstantiateAsync(addonProp.AssetReference, position, rotation);
            await operation.Task;
            if (!operation.IsDone)
            {
                Debug.LogError($"Could not spawn prop {addonProp.id} with id {propId}");
                return;
            }
            var prop = operation.Result.GetComponent<GameProp>();
            prop.PropId = propId;
            prop.AddonPropId = addonProp.id;
            if (Level.Scene) Level.Scene.RegisterProp(prop);
            onSpawned.Invoke(prop);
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