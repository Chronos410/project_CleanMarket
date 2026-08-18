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
        [SerializeField] private int carryCapacityLevel = 1; // 1 to 5 (Max items: 1, 2, 3, 4, 5)
        [SerializeField] private int magnetRadiusLevel = 0;  // 0 to 4 (Radius: 0m, 2.0m, 3.5m, 5.0m, 7.0m)
        [SerializeField] private int throwPowerLevel = 1;   // 1 to 5 (Force: 5.0, 8.0, 12.0, 16.0, 20.0)

        // Max Levels
        public const int MAX_CARRY_LEVEL = 5;
        public const int MAX_MAGNET_LEVEL = 4;
        public const int MAX_THROW_LEVEL = 5;

        // Upgrade Cost Arrays
        public static readonly int[] CarryCapacityCosts = new int[] { 10, 25, 50, 100 }; // Costs to reach Lv 2, 3, 4, 5
        public static readonly int[] MagnetRadiusCosts = new int[] { 15, 35, 70, 120 };  // Costs to reach Lv 1, 2, 3, 4
        public static readonly int[] ThrowPowerCosts = new int[] { 10, 25, 50, 90 };    // Costs to reach Lv 2, 3, 4, 5

        // Stat Values
        public int CarryCapacityLevel => carryCapacityLevel;
        public int MagnetRadiusLevel => magnetRadiusLevel;
        public int ThrowPowerLevel => throwPowerLevel;

        public int MaxCarryCapacity => carryCapacityLevel; // Level = max items count
        public float MagnetRadius => magnetRadiusLevel == 0 ? 0.0f : (magnetRadiusLevel == 1 ? 2.0f : (magnetRadiusLevel == 2 ? 3.5f : (magnetRadiusLevel == 3 ? 5.0f : 7.0f)));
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

        public bool TryUpgradeCarryCapacity()
        {
            if (carryCapacityLevel >= MAX_CARRY_LEVEL) return false;
            int cost = CarryCapacityCosts[carryCapacityLevel - 1];

            if (PlayerProgressManager.Instance != null && PlayerProgressManager.Instance.TrySpendPoints(cost))
            {
                carryCapacityLevel++;
                PlayerPrefs.SetInt(PREF_CARRY_CAPACITY, carryCapacityLevel);
                PlayerPrefs.Save();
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
                OnUpgradesChanged?.Invoke();
                return true;
            }
            return false;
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
