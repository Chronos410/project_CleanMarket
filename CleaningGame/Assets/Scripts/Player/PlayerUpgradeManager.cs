using System;
using UnityEngine;

namespace CleanMarket.Player
{
    public class PlayerUpgradeManager : MonoBehaviour
    {
        public static PlayerUpgradeManager Instance { get; private set; }

        public static event Action OnUpgradesChanged;

        private const string PREF_CARRY_CAPACITY = "Upgrade_CarryCapacity";
        private const string PREF_MAGNET_RADIUS = "Upgrade_MagnetRadius";
        private const string PREF_THROW_POWER = "Upgrade_ThrowPower";

        // Level Definitions
        [SerializeField] private int carryCapacityLevel = 1; // 1 to 20 (Max items: 1 ~ 20)
        [SerializeField] private int magnetRadiusLevel = 0;  // 0 to 10 (Radius: 0m ~ 3.0m)
        [SerializeField] private int throwPowerLevel = 1;   // 1 to 5 (Force: 5.0 ~ 20.0)

        // Max Levels
        public const int MAX_CARRY_LEVEL = 20;
        public const int MAX_MAGNET_LEVEL = 10;
        public const int MAX_THROW_LEVEL = 5;

        // Gradual Upgrade Cost Arrays (1 1 2 2 3 3 4 4 5 5...)
        public static readonly int[] CarryCapacityCosts = GenerateGradualCosts(19); // Costs for Lv 2 ~ 20
        public static readonly int[] MagnetRadiusCosts = GenerateGradualCosts(10);  // Costs for Lv 1 ~ 10
        public static readonly int[] ThrowPowerCosts = GenerateGradualCosts(4);    // Costs for Lv 2 ~ 5

        private static int[] GenerateGradualCosts(int count)
        {
            int[] costs = new int[count];
            for (int i = 0; i < count; i++)
            {
                costs[i] = (i / 2) + 1;
            }
            return costs;
        }

        // Stat Values
        public int CarryCapacityLevel => carryCapacityLevel;
        public int MagnetRadiusLevel => magnetRadiusLevel;
        public int ThrowPowerLevel => throwPowerLevel;

        public int MaxCarryCapacity => carryCapacityLevel; // Level = max items count
        public float MagnetRadius => magnetRadiusLevel * 0.3f;
        public float ThrowPower => throwPowerLevel == 1 ? 5.0f : (throwPowerLevel == 2 ? 8.0f : (throwPowerLevel == 3 ? 12.0f : (throwPowerLevel == 4 ? 16.0f : 20.0f)));

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadUpgrades();
        }

        private void LoadUpgrades()
        {
            carryCapacityLevel = Mathf.Clamp(PlayerPrefs.GetInt(PREF_CARRY_CAPACITY, 1), 1, MAX_CARRY_LEVEL);
            magnetRadiusLevel = Mathf.Clamp(PlayerPrefs.GetInt(PREF_MAGNET_RADIUS, 0), 0, MAX_MAGNET_LEVEL);
            throwPowerLevel = Mathf.Clamp(PlayerPrefs.GetInt(PREF_THROW_POWER, 1), 1, MAX_THROW_LEVEL);
        }

        public void LoadUpgradesData(int carryLv, int magnetLv, int throwLv)
        {
            carryCapacityLevel = Mathf.Clamp(carryLv, 1, MAX_CARRY_LEVEL);
            magnetRadiusLevel = Mathf.Clamp(magnetLv, 0, MAX_MAGNET_LEVEL);
            throwPowerLevel = Mathf.Clamp(throwLv, 1, MAX_THROW_LEVEL);

            PlayerPrefs.SetInt(PREF_CARRY_CAPACITY, carryCapacityLevel);
            PlayerPrefs.SetInt(PREF_MAGNET_RADIUS, magnetRadiusLevel);
            PlayerPrefs.SetInt(PREF_THROW_POWER, throwPowerLevel);
            PlayerPrefs.Save();

            OnUpgradesChanged?.Invoke();
        }

        public bool TryUpgradeCarryCapacity()
        {
            if (carryCapacityLevel >= MAX_CARRY_LEVEL) return false;
            int cost = CarryCapacityCosts[carryCapacityLevel - 1];

            if (PlayerProgressManager.Instance != null && PlayerProgressManager.Instance.TrySpendPoints(cost))
            {
                carryCapacityLevel++;
                PlayerPrefs.SetInt(PREF_CARRY_CAPACITY, carryCapacityLevel);
                PlayerPrefs.Save();
                CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
                CleanMarket.Save.GameSaveManager.Instance?.SaveGame();
                OnUpgradesChanged?.Invoke();
                return true;
            }
            return false;
        }

        public bool TryUpgradeMagnetRadius()
        {
            if (magnetRadiusLevel >= MAX_MAGNET_LEVEL) return false;
            int cost = MagnetRadiusCosts[magnetRadiusLevel];

            if (PlayerProgressManager.Instance != null && PlayerProgressManager.Instance.TrySpendPoints(cost))
            {
                magnetRadiusLevel++;
                PlayerPrefs.SetInt(PREF_MAGNET_RADIUS, magnetRadiusLevel);
                PlayerPrefs.Save();
                CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
                CleanMarket.Save.GameSaveManager.Instance?.SaveGame();
                OnUpgradesChanged?.Invoke();
                return true;
            }
            return false;
        }

        public bool TryUpgradeThrowPower()
        {
            if (throwPowerLevel >= MAX_THROW_LEVEL) return false;
            int cost = ThrowPowerCosts[throwPowerLevel - 1];

            if (PlayerProgressManager.Instance != null && PlayerProgressManager.Instance.TrySpendPoints(cost))
            {
                throwPowerLevel++;
                PlayerPrefs.SetInt(PREF_THROW_POWER, throwPowerLevel);
                PlayerPrefs.Save();
                CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
                CleanMarket.Save.GameSaveManager.Instance?.SaveGame();
                OnUpgradesChanged?.Invoke();
                return true;
            }
            return false;
        }

        public static void ResetAllUpgradeData()
        {
            PlayerPrefs.DeleteKey(PREF_CARRY_CAPACITY);
            PlayerPrefs.DeleteKey(PREF_MAGNET_RADIUS);
            PlayerPrefs.DeleteKey(PREF_THROW_POWER);
            PlayerPrefs.Save();

            if (Instance != null)
            {
                Instance.carryCapacityLevel = 1;
                Instance.magnetRadiusLevel = 0;
                Instance.throwPowerLevel = 1;
                OnUpgradesChanged?.Invoke();
            }
        }

        public void ResetUpgrades()
        {
            ResetAllUpgradeData();
        }

        public static void EnsureInstanceExists()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("PlayerUpgradeManager");
                Instance = go.AddComponent<PlayerUpgradeManager>();
            }
        }
    }
}
