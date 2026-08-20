using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using CleanMarket.Player;
using CleanMarket.Items;

namespace CleanMarket.Save
{
    [Serializable]
    public class Vector3SaveData
    {
        public float x, y, z;
        public Vector3SaveData() { }
        public Vector3SaveData(Vector3 v) { x = v.x; y = v.y; z = v.z; }
        public Vector3 ToVector3() => new Vector3(x, y, z);
    }

    [Serializable]
    public class QuaternionSaveData
    {
        public float x, y, z, w;
        public QuaternionSaveData() { }
        public QuaternionSaveData(Quaternion q) { x = q.x; y = q.y; z = q.z; w = q.w; }
        public Quaternion ToQuaternion() => new Quaternion(x, y, z, w);
    }

    [Serializable]
    public class ItemSaveData
    {
        public string itemKey;
        public Vector3SaveData position;
        public QuaternionSaveData rotation;
        public bool isPlacedOnShelf;
        public string shelfPath;
        public int slotIndex = -1;
    }

    [Serializable]
    public class GameSaveData
    {
        // Map Info
        public string mapName = "SampleScene";

        // Settings
        public float mouseSensitivity = 2.0f;
        public float masterVolume = 1.0f;
        public float sfxVolume = 1.0f;
        public float bgmVolume = 1.0f;
        public float playerVolume = 1.0f;
        public int qualityLevel = 2;
        public bool isFullscreen = true;
        public int languageInt = 0;

        // Player Progress
        public int totalItemsOrganized = 0;
        public int currentPoints = 0;
        public float playTimeSeconds = 0f;

        // Upgrades
        public int carryCapacityLevel = 1;
        public int magnetRadiusLevel = 0;
        public int throwPowerLevel = 1;

        // World Items
        public List<ItemSaveData> items = new List<ItemSaveData>();
    }

    public class GameSaveManager : MonoBehaviour
    {
        public static GameSaveManager Instance { get; private set; }

        private static bool shouldAutoLoadOnSceneLoad = false;
        public static bool ShouldAutoLoadOnSceneLoad
        {
            get => shouldAutoLoadOnSceneLoad;
            set => shouldAutoLoadOnSceneLoad = value;
        }

        public static string CurrentMapName
        {
            get
            {
                string activeSceneName = SceneManager.GetActiveScene().name;
                if (string.IsNullOrEmpty(activeSceneName) || string.Equals(activeSceneName, "TitleScene", StringComparison.OrdinalIgnoreCase))
                {
                    return "SampleScene";
                }
                return activeSceneName;
            }
        }

        public static string GetSaveFilePath(string mapName = null)
        {
            string targetMap = string.IsNullOrEmpty(mapName) ? CurrentMapName : mapName;
            string mapSpecificPath = Path.Combine(Application.persistentDataPath, $"game_save_{targetMap}.json");

            // Backward compatibility: If map-specific save file doesn't exist yet, check legacy game_save.json
            if (!File.Exists(mapSpecificPath))
            {
                string legacyPath = Path.Combine(Application.persistentDataPath, "game_save.json");
                if (File.Exists(legacyPath))
                {
                    return legacyPath;
                }
            }
            return mapSpecificPath;
        }

        public static bool HasSaveFile => File.Exists(GetSaveFilePath(CurrentMapName));
        public static bool HasSaveFileForMap(string mapName) => File.Exists(GetSaveFilePath(mapName));

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        public static void EnsureInstanceExists()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("GameSaveManager");
                Instance = go.AddComponent<GameSaveManager>();
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Note: Auto-load on scene load is executed by ItemScatterSpawner.Start() after all items are instantiated in scene!
        }

        private void OnApplicationQuit()
        {
            string activeScene = SceneManager.GetActiveScene().name;
            if (!string.IsNullOrEmpty(activeScene) && !string.Equals(activeScene, "TitleScene", StringComparison.OrdinalIgnoreCase))
            {
                SaveGame(activeScene);
            }
        }

        public void SaveGame(string targetMap = null)
        {
            string mapName = string.IsNullOrEmpty(targetMap) ? CurrentMapName : targetMap;

            try
            {
                GameSaveData saveData = new GameSaveData();
                saveData.mapName = mapName;

                // 1. Settings
                saveData.mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2.0f);
                saveData.masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
                saveData.sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1.0f);
                saveData.bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 1.0f);
                saveData.playerVolume = PlayerPrefs.GetFloat("PlayerVolume", 1.0f);
                saveData.qualityLevel = PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel());
                saveData.isFullscreen = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
                saveData.languageInt = PlayerPrefs.GetInt("Language", 0);

                // 2. Progress
                if (PlayerProgressManager.Instance != null)
                {
                    saveData.totalItemsOrganized = PlayerProgressManager.Instance.TotalItemsOrganized;
                    saveData.currentPoints = PlayerProgressManager.Instance.CurrentPoints;
                    saveData.playTimeSeconds = PlayerProgressManager.Instance.PlayTimeSeconds;
                }

                // 3. Upgrades
                if (PlayerUpgradeManager.Instance != null)
                {
                    saveData.carryCapacityLevel = PlayerUpgradeManager.Instance.CarryCapacityLevel;
                    saveData.magnetRadiusLevel = PlayerUpgradeManager.Instance.MagnetRadiusLevel;
                    saveData.throwPowerLevel = PlayerUpgradeManager.Instance.ThrowPowerLevel;
                }

                // 4. World Items and Shelves
                StorageShelfTier[] allTiers = FindObjectsByType<StorageShelfTier>(FindObjectsSortMode.None);
                Dictionary<CleanableItem, (StorageShelfTier tier, int slotIdx)> itemShelfMap = new Dictionary<CleanableItem, (StorageShelfTier, int)>();

                foreach (var tier in allTiers)
                {
                    if (tier == null) continue;
                    CleanableItem[] sceneItems = FindObjectsByType<CleanableItem>(FindObjectsSortMode.None);
                    foreach (var item in sceneItems)
                    {
                        if (item == null || !item.IsPlacedOnShelf) continue;
                        int slotIdx = tier.GetOccupiedSlotIndex(item);
                        if (slotIdx != -1)
                        {
                            itemShelfMap[item] = (tier, slotIdx);
                        }
                    }
                }

                CleanableItem[] allItems = FindObjectsByType<CleanableItem>(FindObjectsSortMode.None);
                foreach (var item in allItems)
                {
                    if (item == null) continue;

                    ItemSaveData itemData = new ItemSaveData();
                    itemData.itemKey = item.ItemKey;
                    itemData.position = new Vector3SaveData(item.transform.position);
                    itemData.rotation = new QuaternionSaveData(item.transform.rotation);
                    itemData.isPlacedOnShelf = item.IsPlacedOnShelf;

                    if (item.IsPlacedOnShelf && itemShelfMap.TryGetValue(item, out var shelfInfo))
                    {
                        itemData.shelfPath = GetHierarchyPath(shelfInfo.tier.gameObject);
                        itemData.slotIndex = shelfInfo.slotIdx;
                    }

                    saveData.items.Add(itemData);
                }

                string savePath = Path.Combine(Application.persistentDataPath, $"game_save_{mapName}.json");
                string json = JsonUtility.ToJson(saveData, true);
                File.WriteAllText(savePath, json);
                PlayerPrefs.Save();
                Debug.Log($"💾 [{mapName}] Map game state saved successfully! ({saveData.items.Count} items saved)");
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ Error saving game data for map '{mapName}': {ex.Message}");
            }
        }

        public void LoadGame(string targetMap = null)
        {
            string mapName = string.IsNullOrEmpty(targetMap) ? CurrentMapName : targetMap;
            string saveFilePath = GetSaveFilePath(mapName);

            if (!File.Exists(saveFilePath))
            {
                Debug.LogWarning($"⚠️ No save file found for map '{mapName}' to load!");
                return;
            }

            try
            {
                string json = File.ReadAllText(saveFilePath);
                GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(json);
                if (saveData == null) return;

                // 1. Settings
                PlayerPrefs.SetFloat("MouseSensitivity", saveData.mouseSensitivity);
                PlayerPrefs.SetFloat("MasterVolume", saveData.masterVolume);
                PlayerPrefs.SetFloat("SFXVolume", saveData.sfxVolume);
                PlayerPrefs.SetFloat("BGMVolume", saveData.bgmVolume);
                PlayerPrefs.SetFloat("PlayerVolume", saveData.playerVolume);
                PlayerPrefs.SetInt("QualityLevel", saveData.qualityLevel);
                PlayerPrefs.SetInt("Fullscreen", saveData.isFullscreen ? 1 : 0);
                PlayerPrefs.SetInt("Language", saveData.languageInt);
                PlayerPrefs.Save();

                CleanMarket.Audio.AudioManager.EnsureInstanceExists();
                CleanMarket.Audio.AudioManager.Instance?.SetPlayerVolume(saveData.playerVolume);

                if (PlayerController.Instance != null)
                {
                    PlayerController.Instance.MouseSensitivity = saveData.mouseSensitivity;
                }

                // 2. Progress
                if (PlayerProgressManager.Instance != null)
                {
                    PlayerProgressManager.Instance.LoadProgressData(saveData.totalItemsOrganized, saveData.currentPoints, saveData.playTimeSeconds);
                }

                // 3. Upgrades
                if (PlayerUpgradeManager.Instance != null)
                {
                    PlayerUpgradeManager.Instance.LoadUpgradesData(saveData.carryCapacityLevel, saveData.magnetRadiusLevel, saveData.throwPowerLevel);
                }

                // 4. World Items
                RestoreWorldItems(saveData);

                Debug.Log($"📂 [{mapName}] Map game loaded successfully! (Items: {saveData.items.Count}, Organized: {saveData.totalItemsOrganized}, Points: {saveData.currentPoints})");
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ Error loading game data for map '{mapName}': {ex.Message}");
            }
        }

        private void RestoreWorldItems(GameSaveData saveData)
        {
            if (saveData == null || saveData.items == null || saveData.items.Count == 0) return;

            CleanableItem[] sceneItems = FindObjectsByType<CleanableItem>(FindObjectsSortMode.None);

            // Map shelf tiers by hierarchy path
            StorageShelfTier[] allTiers = FindObjectsByType<StorageShelfTier>(FindObjectsSortMode.None);
            Dictionary<string, StorageShelfTier> tierPathMap = new Dictionary<string, StorageShelfTier>();
            foreach (var tier in allTiers)
            {
                if (tier == null) continue;
                string path = GetHierarchyPath(tier.gameObject);
                tierPathMap[path] = tier;
            }

            // Group existing scene items by itemKey
            Dictionary<string, Queue<CleanableItem>> itemMap = new Dictionary<string, Queue<CleanableItem>>(StringComparer.OrdinalIgnoreCase);
            if (sceneItems != null)
            {
                foreach (var item in sceneItems)
                {
                    if (item == null) continue;
                    if (!itemMap.ContainsKey(item.ItemKey))
                    {
                        itemMap[item.ItemKey] = new Queue<CleanableItem>();
                    }
                    itemMap[item.ItemKey].Enqueue(item);
                }
            }

            // Restore items
            int restoredCount = 0;
            foreach (var itemData in saveData.items)
            {
                if (itemData == null || string.IsNullOrEmpty(itemData.itemKey)) continue;

                CleanableItem targetItem = null;
                if (itemMap.TryGetValue(itemData.itemKey, out var queue) && queue.Count > 0)
                {
                    targetItem = queue.Dequeue();
                }
                else
                {
                    // Instantiate item directly from prefab lookup map
                    GameObject prefab = CleanMarket.Items.ItemScatterSpawner.Instance?.GetItemPrefab(itemData.itemKey);
                    if (prefab != null)
                    {
                        GameObject instantiatedObj = Instantiate(prefab);
                        targetItem = instantiatedObj.GetComponent<CleanableItem>();
                    }
                }

                if (targetItem != null)
                {
                    restoredCount++;
                    if (itemData.isPlacedOnShelf && !string.IsNullOrEmpty(itemData.shelfPath) && tierPathMap.TryGetValue(itemData.shelfPath, out var shelfTier))
                    {
                        bool placed = shelfTier.LoadPlacedItem(targetItem, itemData.slotIndex);
                        if (!placed)
                        {
                            targetItem.transform.position = itemData.position.ToVector3();
                            targetItem.transform.rotation = itemData.rotation.ToQuaternion();
                            if (targetItem.TryGetComponent<Rigidbody>(out var rb))
                            {
                                rb.isKinematic = false;
                                rb.useGravity = true;
                                rb.linearVelocity = Vector3.zero;
                                rb.angularVelocity = Vector3.zero;
                            }
                        }
                    }
                    else
                    {
                        targetItem.transform.position = itemData.position.ToVector3();
                        targetItem.transform.rotation = itemData.rotation.ToQuaternion();

                        if (targetItem.TryGetComponent<Rigidbody>(out var rb))
                        {
                            rb.isKinematic = false;
                            rb.useGravity = true;
                            rb.linearVelocity = Vector3.zero;
                            rb.angularVelocity = Vector3.zero;
                        }
                    }
                }
            }

            // Clean up any remaining unused scene items that were not in save data
            foreach (var pair in itemMap)
            {
                while (pair.Value.Count > 0)
                {
                    var leftover = pair.Value.Dequeue();
                    if (leftover != null) Destroy(leftover.gameObject);
                }
            }

            Debug.Log($"📦 Restored {restoredCount} world items from save file!");
        }

        public void DeleteSaveData(string targetMap = null)
        {
            string mapName = string.IsNullOrEmpty(targetMap) ? CurrentMapName : targetMap;
            string mapPath = Path.Combine(Application.persistentDataPath, $"game_save_{mapName}.json");

            if (File.Exists(mapPath))
            {
                File.Delete(mapPath);
                Debug.Log($"🗑️ Save file for map '{mapName}' deleted!");
            }

            string legacyPath = Path.Combine(Application.persistentDataPath, "game_save.json");
            if (string.Equals(mapName, "SampleScene", StringComparison.OrdinalIgnoreCase) && File.Exists(legacyPath))
            {
                File.Delete(legacyPath);
                Debug.Log("🗑️ Legacy save file deleted!");
            }

            PlayerUpgradeManager.ResetAllUpgradeData();
            PlayerProgressManager.ResetAllProgressData();
        }

        public static string GetHierarchyPath(GameObject obj)
        {
            if (obj == null) return "";
            string path = obj.name;
            Transform parent = obj.transform.parent;
            while (parent != null)
            {
                path = parent.name + "/" + path;
                parent = parent.parent;
            }
            return path;
        }
    }
}
