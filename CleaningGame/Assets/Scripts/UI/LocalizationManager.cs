using System;
using System.Collections.Generic;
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
        [SerializeField] private Language currentLanguage = Language.Korean;

        public Language CurrentLanguage => currentLanguage;

        private static readonly Dictionary<string, Dictionary<Language, string>> localizedTable = new Dictionary<string, Dictionary<Language, string>>()
        {
            {
                "title_main", new Dictionary<Language, string>()
                {
                    { Language.Korean, "🧹 슈퍼마켓 청소부" },
                    { Language.English, "🧹 Supermarket Cleaner" },
                    { Language.Japanese, "🧹 スーパー掃除員" },
                    { Language.ChineseSimplified, "🧹 超市清洁员" },
                    { Language.ChineseTraditional, "🧹 超市清潔員" }
                }
            },
            {
                "title_sub", new Dictionary<Language, string>()
                {
                    { Language.Korean, "CleanMarket Simulator v1.0" },
                    { Language.English, "CleanMarket Simulator v1.0" },
                    { Language.Japanese, "CleanMarket Simulator v1.0" },
                    { Language.ChineseSimplified, "CleanMarket Simulator v1.0" },
                    { Language.ChineseTraditional, "CleanMarket Simulator v1.0" }
                }
            },
            {
                "btn_start", new Dictionary<Language, string>()
                {
                    { Language.Korean, "🧹 청소시작!" },
                    { Language.English, "🧹 Start Cleaning!" },
                    { Language.Japanese, "🧹 掃除開始！" },
                    { Language.ChineseSimplified, "🧹 开始清洁！" },
                    { Language.ChineseTraditional, "🧹 開始清潔！" }
                }
            },
            {
                "btn_settings", new Dictionary<Language, string>()
                {
                    { Language.Korean, "⚙️ 환경설정" },
                    { Language.English, "⚙️ Settings" },
                    { Language.Japanese, "⚙️ 設定" },
                    { Language.ChineseSimplified, "⚙️ 设置" },
                    { Language.ChineseTraditional, "⚙️ 設定" }
                }
            },
            {
                "btn_quit", new Dictionary<Language, string>()
                {
                    { Language.Korean, "🚪 게임 종료" },
                    { Language.English, "🚪 Quit Game" },
                    { Language.Japanese, "🚪 ゲーム終了" },
                    { Language.ChineseSimplified, "🚪 退出游戏" },
                    { Language.ChineseTraditional, "🚪 退出遊戲" }
                }
            },
            {
                "settings_title", new Dictionary<Language, string>()
                {
                    { Language.Korean, "🧹 슈퍼마켓 청소 - 설정" },
                    { Language.English, "🧹 Supermarket Cleaning - Settings" },
                    { Language.Japanese, "🧹 スーパー掃除 - 設定" },
                    { Language.ChineseSimplified, "🧹 超市清洁 - 设置" },
                    { Language.ChineseTraditional, "🧹 超市清潔 - 設定" }
                }
            },
            {
                "lbl_sensitivity", new Dictionary<Language, string>()
                {
                    { Language.Korean, "마우스 감도 (Sensitivity)" },
                    { Language.English, "Mouse Sensitivity" },
                    { Language.Japanese, "マウス感度 (Sensitivity)" },
                    { Language.ChineseSimplified, "鼠标感度 (Sensitivity)" },
                    { Language.ChineseTraditional, "滑鼠感度 (Sensitivity)" }
                }
            },
            {
                "lbl_master_vol", new Dictionary<Language, string>()
                {
                    { Language.Korean, "마스터 음량 (Master Vol)" },
                    { Language.English, "Master Volume" },
                    { Language.Japanese, "主音量 (Master Vol)" },
                    { Language.ChineseSimplified, "主音量 (Master Vol)" },
                    { Language.ChineseTraditional, "主音量 (Master Vol)" }
                }
            },
            {
                "lbl_sfx_vol", new Dictionary<Language, string>()
                {
                    { Language.Korean, "효과음 (SFX Vol)" },
                    { Language.English, "SFX Volume" },
                    { Language.Japanese, "効果音 (SFX Vol)" },
                    { Language.ChineseSimplified, "音效 (SFX Vol)" },
                    { Language.ChineseTraditional, "音效 (SFX Vol)" }
                }
            },
            {
                "lbl_bgm_vol", new Dictionary<Language, string>()
                {
                    { Language.Korean, "배경음 (BGM Vol)" },
                    { Language.English, "BGM Volume" },
                    { Language.Japanese, "BGM音量 (BGM Vol)" },
                    { Language.ChineseSimplified, "背景音乐 (BGM Vol)" },
                    { Language.ChineseTraditional, "背景音樂 (BGM Vol)" }
                }
            },
            {
                "lbl_graphics", new Dictionary<Language, string>()
                {
                    { Language.Korean, "그래픽 품질 (Graphics)" },
                    { Language.English, "Graphics Quality" },
                    { Language.Japanese, "グラフィックス (Graphics)" },
                    { Language.ChineseSimplified, "画面质量 (Graphics)" },
                    { Language.ChineseTraditional, "畫質設定 (Graphics)" }
                }
            },
            {
                "lbl_fullscreen", new Dictionary<Language, string>()
                {
                    { Language.Korean, "전체 화면 (Fullscreen)" },
                    { Language.English, "Fullscreen Mode" },
                    { Language.Japanese, "全画面表示 (Fullscreen)" },
                    { Language.ChineseSimplified, "全屏模式 (Fullscreen)" },
                    { Language.ChineseTraditional, "全螢幕模式 (Fullscreen)" }
                }
            },
            {
                "lbl_language", new Dictionary<Language, string>()
                {
                    { Language.Korean, "언어 (Language)" },
                    { Language.English, "Language" },
                    { Language.Japanese, "言語 (Language)" },
                    { Language.ChineseSimplified, "语言 (Language)" },
                    { Language.ChineseTraditional, "語言 (Language)" }
                }
            },
            {
                "btn_resume", new Dictionary<Language, string>()
                {
                    { Language.Korean, "▶ 게임 계속하기" },
                    { Language.English, "▶ Resume Game" },
                    { Language.Japanese, "▶ ゲームを続ける" },
                    { Language.ChineseSimplified, "▶ 继续游戏" },
                    { Language.ChineseTraditional, "▶ 繼續遊戲" }
                }
            },
            {
                "hud_organized", new Dictionary<Language, string>()
                {
                    { Language.Korean, "📦 정리한 물건: <color=#FFE082>{0}</color>개  <size=15><color=#80CBC4>({1}/20개)</color></size>" },
                    { Language.English, "📦 Organized: <color=#FFE082>{0}</color>  <size=15><color=#80CBC4>({1}/20)</color></size>" },
                    { Language.Japanese, "📦 整理した品物: <color=#FFE082>{0}</color>個  <size=15><color=#80CBC4>({1}/20個)</color></size>" },
                    { Language.ChineseSimplified, "📦 已整理物品: <color=#FFE082>{0}</color>件  <size=15><color=#80CBC4>({1}/20件)</color></size>" },
                    { Language.ChineseTraditional, "📦 已整理物品: <color=#FFE082>{0}</color>件  <size=15><color=#80CBC4>({1}/20件)</color></size>" }
                }
            },
            {
                "hud_points", new Dictionary<Language, string>()
                {
                    { Language.Korean, "⭐ 보유 포인트: <color=#FFD54F>{0}</color> PT" },
                    { Language.English, "⭐ Points: <color=#FFD54F>{0}</color> PT" },
                    { Language.Japanese, "⭐ 保有ポイント: <color=#FFD54F>{0}</color> PT" },
                    { Language.ChineseSimplified, "⭐ 当前积分: <color=#FFD54F>{0}</color> PT" },
                    { Language.ChineseTraditional, "⭐ 當前積分: <color=#FFD54F>{0}</color> PT" }
                }
            },
            {
                "hud_banner", new Dictionary<Language, string>()
                {
                    { Language.Korean, "🎉 20개 정리 완료! (+{0} PT)" },
                    { Language.English, "🎉 20 Items Organized! (+{0} PT)" },
                    { Language.Japanese, "🎉 20個整理完了！ (+{0} PT)" },
                    { Language.ChineseSimplified, "🎉 完成20件整理！ (+{0} PT)" },
                    { Language.ChineseTraditional, "🎉 完成20件整理！ (+{0} PT)" }
                }
            }
        };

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

        public void SetLanguage(Language lang)
        {
            if (currentLanguage == lang) return;

            currentLanguage = lang;
            PlayerPrefs.SetInt(PREF_KEY, (int)lang);
            PlayerPrefs.Save();

            Debug.Log($"Localization language changed to: {lang}");
            OnLanguageChanged?.Invoke();
        }

        public static string GetText(string key, params object[] args)
        {
            Language lang = Instance != null ? Instance.currentLanguage : Language.Korean;

            if (localizedTable.TryGetValue(key, out var langDict))
            {
                if (langDict.TryGetValue(lang, out var val))
                {
                    if (args != null && args.Length > 0)
                    {
                        return string.Format(val, args);
                    }
                    return val;
                }
            }

            return key;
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
