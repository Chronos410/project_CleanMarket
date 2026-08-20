using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace CleanMarket.UI
{
    public enum Language
    {
        Korean = 0,
        English = 1,
        Japanese = 2,
        ChineseSimplified = 3,
        ChineseTraditional = 4
    }

    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }

        public static event Action OnLanguageChanged;

        private const string PREF_KEY = "SelectedLanguage";
        private const string CSV_RESOURCE_PATH = "Localization"; // Assets/Resources/Localization.csv

        [SerializeField] private Language currentLanguage = Language.Korean;

        public Language CurrentLanguage => currentLanguage;

        // Central Localization Data Table
        private static readonly Dictionary<string, Dictionary<Language, string>> localizedTable = new Dictionary<string, Dictionary<Language, string>>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSavedLanguage();
            LoadCSVTable();
        }

        private void LoadSavedLanguage()
        {
            if (PlayerPrefs.HasKey(PREF_KEY))
            {
                currentLanguage = (Language)PlayerPrefs.GetInt(PREF_KEY, (int)Language.Korean);
            }
            else
            {
                currentLanguage = Language.Korean;
            }
        }

        public static void LoadCSVTable()
        {
            TextAsset csvAsset = Resources.Load<TextAsset>(CSV_RESOURCE_PATH);
            if (csvAsset == null)
            {
                Debug.LogWarning($"[LocalizationManager] CSV file not found at Resources/{CSV_RESOURCE_PATH}.csv! Using existing table.");
                return;
            }

            ParseCSVData(csvAsset.text);
        }

        public static void ParseCSVData(string csvContent)
        {
            if (string.IsNullOrEmpty(csvContent)) return;

            localizedTable.Clear();

            using (StringReader reader = new StringReader(csvContent))
            {
                string headerLine = reader.ReadLine();
                if (string.IsNullOrEmpty(headerLine)) return;

                List<string> headers = ParseCSVLine(headerLine);
                // Header format: Key, Korean, English, Japanese, ChineseSimplified, ChineseTraditional
                Dictionary<int, Language> colIndexToLang = new Dictionary<int, Language>();

                for (int i = 1; i < headers.Count; i++)
                {
                    string h = headers[i].Trim();
                    if (Enum.TryParse<Language>(h, true, out Language parsedLang))
                    {
                        colIndexToLang[i] = parsedLang;
                    }
                }

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    List<string> columns = ParseCSVLine(line);
                    if (columns.Count == 0) continue;

                    string key = columns[0].Trim();
                    if (string.IsNullOrEmpty(key) || key.StartsWith("#")) continue; // Skip comments

                    if (!localizedTable.ContainsKey(key))
                    {
                        localizedTable[key] = new Dictionary<Language, string>();
                    }

                    for (int i = 1; i < columns.Count; i++)
                    {
                        if (colIndexToLang.TryGetValue(i, out Language lang))
                        {
                            string val = columns[i].Trim();
                            // Restore escaped newline characters \n
                            val = val.Replace("\\n", "\n");
                            localizedTable[key][lang] = val;
                        }
                    }
                }
            }

            Debug.Log($"[LocalizationManager] Loaded {localizedTable.Count} localization keys from CSV.");
        }

        private static List<string> ParseCSVLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            StringBuilder currentVal = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentVal.Append('"');
                        i++; // Skip escaped double quote
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(currentVal.ToString());
                    currentVal.Clear();
                }
                else
                {
                    currentVal.Append(c);
                }
            }

            result.Add(currentVal.ToString());
            return result;
        }

        public void SetLanguage(Language lang)
        {
            if (currentLanguage == lang) return;

            currentLanguage = lang;
            PlayerPrefs.SetInt(PREF_KEY, (int)lang);
            PlayerPrefs.Save();

            Debug.Log($"[LocalizationManager] Language changed to: {lang}");
            OnLanguageChanged?.Invoke();
        }

        public static string GetText(string key, params object[] args)
        {
            if (localizedTable.Count == 0)
            {
                LoadCSVTable();
            }

            Language lang = Instance != null ? Instance.currentLanguage : Language.Korean;

            if (localizedTable.TryGetValue(key, out var langDict))
            {
                if (langDict.TryGetValue(lang, out var val))
                {
                    if (args != null && args.Length > 0)
                    {
                        try
                        {
                            return string.Format(val, args);
                        }
                        catch
                        {
                            return val;
                        }
                    }
                    return val;
                }
            }

            return key;
        }

        public static string GetLocalizedItemName(string itemKey, string defaultName = "")
        {
            if (string.IsNullOrEmpty(itemKey)) return defaultName;

            string keyWithPrefix = "item_" + itemKey;
            string locText = GetText(keyWithPrefix);
            if (locText != keyWithPrefix) return locText;

            locText = GetText(itemKey);
            if (locText != itemKey) return locText;

            return string.IsNullOrEmpty(defaultName) ? itemKey : defaultName;
        }

        public static string GetLocalizedCategory(string categoryKey, string defaultCategory = "")
        {
            if (string.IsNullOrEmpty(categoryKey)) return defaultCategory;

            string keyWithPrefix = "cat_" + categoryKey;
            string locText = GetText(keyWithPrefix);
            if (locText != keyWithPrefix) return locText;

            locText = GetText(categoryKey);
            if (locText != categoryKey) return locText;

            return string.IsNullOrEmpty(defaultCategory) ? categoryKey : defaultCategory;
        }

        public static void EnsureInstanceExists()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("LocalizationManager");
                Instance = go.AddComponent<LocalizationManager>();
            }
        }
    }
}
