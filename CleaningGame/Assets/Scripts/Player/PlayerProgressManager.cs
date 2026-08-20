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

        [Header("Play Time Tracking")]
        [SerializeField] private float playTimeSeconds = 0f;
        [SerializeField] private bool isTimerRunning = true;

        // Cheat Code: C -> Y -> S sequence gives 10 skill points
        private int cheatStep = 0;
        private float cheatTimer = 0f;

        public int TotalItemsOrganized => totalItemsOrganized;
        public int CurrentPoints => currentPoints;
        public int ItemsUntilNextPoint => ITEMS_PER_POINT - (totalItemsOrganized % ITEMS_PER_POINT);
        public float PointProgressNormalized => (float)(totalItemsOrganized % ITEMS_PER_POINT) / ITEMS_PER_POINT;

        public float PlayTimeSeconds => playTimeSeconds;
        public bool IsTimerRunning => isTimerRunning;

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

        private void Update()
        {
            if (isTimerRunning && Time.timeScale > 0f)
            {
                playTimeSeconds += Time.deltaTime;
            }

            CheckCheatCode();
        }

        private void CheckCheatCode()
        {
            if (cheatStep > 0)
            {
                cheatTimer += Time.unscaledDeltaTime;
                if (cheatTimer > 2.0f)
                {
                    cheatStep = 0;
                    cheatTimer = 0f;
                }
            }

            if (Input.GetKeyDown(KeyCode.C))
            {
                cheatStep = 1;
                cheatTimer = 0f;
            }
            else if (cheatStep == 1 && Input.GetKeyDown(KeyCode.Y))
            {
                cheatStep = 2;
                cheatTimer = 0f;
            }
            else if (cheatStep == 2 && Input.GetKeyDown(KeyCode.S))
            {
                cheatStep = 0;
                cheatTimer = 0f;
                AddPoints(10);
                Debug.Log("🎉 [Cheat Code] 'CYS' entered! Granted +10 Skill Points!");
            }
            else if (Input.anyKeyDown && !Input.GetKeyDown(KeyCode.C) && !Input.GetKeyDown(KeyCode.Y) && !Input.GetKeyDown(KeyCode.S))
            {
                cheatStep = 0;
                cheatTimer = 0f;
            }
        }

        public void AddPoints(int amount)
        {
            if (amount <= 0) return;
            currentPoints += amount;
            OnPointEarned?.Invoke(amount);
            OnProgressUpdated?.Invoke(totalItemsOrganized, currentPoints);

            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.PlaySkillPointCollected();
        }

        public void StartTimer() => isTimerRunning = true;
        public void PauseTimer() => isTimerRunning = false;
        public void ResumeTimer() => isTimerRunning = true;
        public void ResetTimer() => playTimeSeconds = 0f;

        public void SetPlayTime(float seconds)
        {
            playTimeSeconds = Mathf.Max(0f, seconds);
        }

        /// <summary>
        /// Returns formatted play time string.
        /// e.g. "05:23" or "01:12:45"
        /// </summary>
        public string GetFormattedPlayTime(bool showHoursAlways = false)
        {
            TimeSpan time = TimeSpan.FromSeconds(playTimeSeconds);
            if (time.TotalHours >= 1 || showHoursAlways)
            {
                return string.Format("{0:D2}:{1:D2}:{2:D2}", (int)time.TotalHours, time.Minutes, time.Seconds);
            }
            return string.Format("{0:D2}:{1:D2}", time.Minutes, time.Seconds);
        }

        /// <summary>
        /// Returns localized or descriptive Korean text for ending screen.
        /// e.g. "1시간 23분 45초" or "12분 30초"
        /// </summary>
        public string GetFormattedPlayTimeKorean()
        {
            TimeSpan time = TimeSpan.FromSeconds(playTimeSeconds);
            int hours = (int)time.TotalHours;
            int minutes = time.Minutes;
            int seconds = time.Seconds;

            if (hours > 0)
            {
                return $"{hours}시간 {minutes}분 {seconds}초";
            }
            if (minutes > 0)
            {
                return $"{minutes}분 {seconds}초";
            }
            return $"{seconds}초";
        }

        public void RecordItemOrganized()
        {
            totalItemsOrganized++;

            bool earnedPoint = (totalItemsOrganized % ITEMS_PER_POINT == 0);
            if (earnedPoint)
            {
                currentPoints++;
                OnPointEarned?.Invoke(1);

                CleanMarket.Audio.AudioManager.EnsureInstanceExists();
                CleanMarket.Audio.AudioManager.Instance?.PlaySkillPointCollected();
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

        public void LoadProgressData(int organized, int points, float seconds)
        {
            totalItemsOrganized = Mathf.Max(0, organized);
            currentPoints = Mathf.Max(0, points);
            playTimeSeconds = Mathf.Max(0f, seconds);
            isTimerRunning = true;
            OnProgressUpdated?.Invoke(totalItemsOrganized, currentPoints);
        }

        public static void ResetAllProgressData()
        {
            if (Instance != null)
            {
                Instance.ResetProgress();
            }
        }

        public void ResetProgress()
        {
            totalItemsOrganized = 0;
            currentPoints = 0;
            playTimeSeconds = 0f;
            isTimerRunning = true;
            OnProgressUpdated?.Invoke(totalItemsOrganized, currentPoints);
        }
    }
}
