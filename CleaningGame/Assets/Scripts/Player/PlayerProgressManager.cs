using System;
using UnityEngine;

namespace CleanMarket.Player
{
    public class PlayerProgressManager : MonoBehaviour
    {
        public static PlayerProgressManager Instance { get; private set; }

        public const int ITEMS_PER_POINT = 20;

        [Header("Player Progress Data")]
        [SerializeField] private int totalItemsOrganized = 0;
        [SerializeField] private int currentPoints = 0;

        public int TotalItemsOrganized => totalItemsOrganized;
        public int CurrentPoints => currentPoints;
        public int ItemsUntilNextPoint => ITEMS_PER_POINT - (totalItemsOrganized % ITEMS_PER_POINT);
        public float PointProgressNormalized => (float)(totalItemsOrganized % ITEMS_PER_POINT) / ITEMS_PER_POINT;

        public event Action<int, int> OnProgressUpdated; // (totalOrganized, currentPoints)
        public event Action<int> OnPointEarned;           // (pointsEarned)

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

        public void RecordItemOrganized()
        {
            totalItemsOrganized++;

            bool earnedPoint = (totalItemsOrganized % ITEMS_PER_POINT == 0);
            if (earnedPoint)
            {
                currentPoints++;
                OnPointEarned?.Invoke(1);
            }

            OnProgressUpdated?.Invoke(totalItemsOrganized, currentPoints);
        }

        public bool TrySpendPoints(int amount)
        {
            if (amount <= 0) return true;
            if (currentPoints >= amount)
            {
                currentPoints -= amount;
                OnProgressUpdated?.Invoke(totalItemsOrganized, currentPoints);
                return true;
            }
            return false;
        }

        public void ResetProgress()
        {
            totalItemsOrganized = 0;
            currentPoints = 0;
            OnProgressUpdated?.Invoke(totalItemsOrganized, currentPoints);
        }
    }
}
