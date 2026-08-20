using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CleanMarket.UI
{
    public class TitleMenuUI : MonoBehaviour
    {
        public static TitleMenuUI Instance { get; private set; }

        [Header("Scene Transition Settings")]
        [SerializeField] private string gameSceneName = "SampleScene";

        [Header("UI References (Auto-created if null)")]
        [SerializeField] private Canvas titleCanvas;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Localized Text References")]
        [SerializeField] private TextMeshProUGUI titleTextComp;
        [SerializeField] private TextMeshProUGUI subTitleTextComp;
        [SerializeField] private TextMeshProUGUI newGameBtnTextComp;
        [SerializeField] private TextMeshProUGUI continueBtnTextComp;
        [SerializeField] private TextMeshProUGUI settingsBtnTextComp;
        [SerializeField] private TextMeshProUGUI quitBtnTextComp;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            LocalizationManager.EnsureInstanceExists();

            // Ensure cursor is free in Title Screen
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            EnsureCanvasAndUI();
        }

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += RefreshLocalizedTexts;
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= RefreshLocalizedTexts;
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            RefreshLocalizedTexts();
        }

        private void RefreshLocalizedTexts()
        {
            if (titleTextComp != null) titleTextComp.text = LocalizationManager.GetText("title_main");
            if (subTitleTextComp != null) subTitleTextComp.text = LocalizationManager.GetText("title_sub");
            if (newGameBtnTextComp != null) newGameBtnTextComp.text = LocalizationManager.GetText("btn_new_game");
            if (continueBtnTextComp != null) continueBtnTextComp.text = LocalizationManager.GetText("btn_continue");
            if (settingsBtnTextComp != null) settingsBtnTextComp.text = LocalizationManager.GetText("btn_settings");
            if (quitBtnTextComp != null) quitBtnTextComp.text = LocalizationManager.GetText("btn_quit");
        }

        public void StartNewGame()
        {
            Debug.Log("새 게임 시작! Resetting progress, upgrades, and save file...");
            CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
            CleanMarket.Save.GameSaveManager.Instance?.DeleteSaveData();

            CleanMarket.Player.PlayerProgressManager.ResetAllProgressData();
            CleanMarket.Player.PlayerUpgradeManager.ResetAllUpgradeData();

            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.PlayTitleGameStart();
            StartCoroutine(AnimateAndLoadScene());
        }

        public void ContinueGame()
        {
            Debug.Log("이어하기! Setting auto-load flag and loading scene...");
            CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
            CleanMarket.Save.GameSaveManager.ShouldAutoLoadOnSceneLoad = true;

            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.PlayTitleGameStart();
            StartCoroutine(AnimateAndLoadScene());
        }

        private IEnumerator AnimateAndLoadScene()
        {
            // Brief squishy click feedback before scene load
            yield return new WaitForSecondsRealtime(0.15f);
            LoadingScreenUI.LoadScene(gameSceneName);
        }

        public void OpenSettings()
        {
            if (PauseSettingsUI.Instance != null)
            {
                PauseSettingsUI.Instance.OpenUI();
            }
            else
            {
                Debug.LogWarning("PauseSettingsUI Instance not found in scene!");
            }
        }

        public void QuitGame()
        {
            Debug.Log("Quitting CleanMarket Game...");
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        private void EnsureCanvasAndUI()
        {
            if (titleCanvas == null)
            {
                GameObject canvasObj = new GameObject("TitleCanvas");
                titleCanvas = canvasObj.AddComponent<Canvas>();
                titleCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                titleCanvas.sortingOrder = 10;

                CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;

                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // Check event system
            UIFontHelper.EnsureEventSystemExists();

            // Create Soft Pastel Background Panel
            Transform root = titleCanvas.transform;
            if (root.Find("BackgroundPanel") == null)
            {
                GameObject bgObj = new GameObject("BackgroundPanel");
                bgObj.transform.SetParent(root, false);

                RectTransform bgRect = bgObj.AddComponent<RectTransform>();
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.sizeDelta = Vector2.zero;

                Image bgImg = bgObj.AddComponent<Image>();
                bgImg.color = new Color(0.96f, 0.94f, 0.98f, 1.0f); // Warm soft cream pastel
            }

            // Main Menu Container Panel
            GameObject container = root.Find("TitleContainer")?.gameObject;
            if (container == null)
            {
                container = new GameObject("TitleContainer");
                container.transform.SetParent(root, false);

                RectTransform contRect = container.AddComponent<RectTransform>();
                contRect.anchorMin = new Vector2(0.5f, 0.5f);
                contRect.anchorMax = new Vector2(0.5f, 0.5f);
                contRect.sizeDelta = new Vector2(650, 780);

                Image contImg = container.AddComponent<Image>();
                contImg.color = new Color(1.0f, 1.0f, 1.0f, 0.95f);

                // Add Shadow / Card Outline
                Shadow shadow = container.AddComponent<Shadow>();
                shadow.effectColor = new Color(0.6f, 0.55f, 0.65f, 0.25f);
                shadow.effectDistance = new Vector2(0, -12);

                // Title Text (TextMeshPro)
                GameObject titleTextObj = new GameObject("TitleText");
                titleTextObj.transform.SetParent(container.transform, false);
                RectTransform titleRect = titleTextObj.AddComponent<RectTransform>();
                titleRect.anchorMin = new Vector2(0.5f, 0.83f);
                titleRect.anchorMax = new Vector2(0.5f, 0.83f);
                titleRect.sizeDelta = new Vector2(600, 120);
                titleRect.localScale = Vector3.one;

                titleTextComp = titleTextObj.AddComponent<TextMeshProUGUI>();
                titleTextComp.ApplyNotoSansFont();
                titleTextComp.text = LocalizationManager.GetText("title_main");
                titleTextComp.fontSize = 46;
                titleTextComp.fontStyle = FontStyles.Normal;
                titleTextComp.alignment = TextAlignmentOptions.Center;
                titleTextComp.color = new Color(0.25f, 0.22f, 0.32f);

                // Subtitle Text
                GameObject subTextObj = new GameObject("SubTitleText");
                subTextObj.transform.SetParent(container.transform, false);
                RectTransform subRect = subTextObj.AddComponent<RectTransform>();
                subRect.anchorMin = new Vector2(0.5f, 0.73f);
                subRect.anchorMax = new Vector2(0.5f, 0.73f);
                subRect.sizeDelta = new Vector2(600, 50);
                subRect.localScale = Vector3.one;

                subTitleTextComp = subTextObj.AddComponent<TextMeshProUGUI>();
                subTitleTextComp.ApplyNotoSansFont();
                subTitleTextComp.text = LocalizationManager.GetText("title_sub");
                subTitleTextComp.fontSize = 22;
                subTitleTextComp.alignment = TextAlignmentOptions.Center;
                subTitleTextComp.color = new Color(0.6f, 0.55f, 0.68f);

                // Create Buttons
                newGameButton = CreateSquishyButton(container.transform, "NewGameButton", LocalizationManager.GetText("btn_new_game"), new Vector2(0, 115), new Color(0.45f, 0.85f, 0.72f), StartNewGame, out newGameBtnTextComp);
                continueButton = CreateSquishyButton(container.transform, "ContinueButton", LocalizationManager.GetText("btn_continue"), new Vector2(0, 20), new Color(0.55f, 0.80f, 0.95f), ContinueGame, out continueBtnTextComp);
                settingsButton = CreateSquishyButton(container.transform, "SettingsButton", LocalizationManager.GetText("btn_settings"), new Vector2(0, -75), new Color(0.78f, 0.72f, 0.95f), OpenSettings, out settingsBtnTextComp);
                quitButton = CreateSquishyButton(container.transform, "QuitButton", LocalizationManager.GetText("btn_quit"), new Vector2(0, -170), new Color(0.98f, 0.65f, 0.65f), QuitGame, out quitBtnTextComp);
            }
        }

        private Button CreateSquishyButton(Transform parent, string objName, string labelText, Vector2 anchoredPos, Color buttonBgColor, UnityEngine.Events.UnityAction onClickAction, out TextMeshProUGUI labelComp)
        {
            GameObject btnObj = new GameObject(objName);
            btnObj.transform.SetParent(parent, false);

            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.45f);
            rect.anchorMax = new Vector2(0.5f, 0.45f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(420, 85);

            Image img = btnObj.AddComponent<Image>();
            img.color = buttonBgColor;

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f);
            cb.pressedColor = new Color(0.92f, 0.92f, 0.92f);
            btn.colors = cb;

            btn.onClick.AddListener(onClickAction);
            btnObj.AddComponent<SquishyButton>();

            // Button Label Text (TextMeshPro)
            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);

            RectTransform txtRect = txtObj.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;
            txtRect.localScale = Vector3.one;

            labelComp = txtObj.AddComponent<TextMeshProUGUI>();
            labelComp.ApplyNotoSansFont();
            labelComp.text = labelText;
            labelComp.fontSize = 30;
            labelComp.fontStyle = FontStyles.Normal;
            labelComp.alignment = TextAlignmentOptions.Center;
            labelComp.color = Color.white;

            // Shadow on text
            Shadow shadow = txtObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.25f);
            shadow.effectDistance = new Vector2(2, -2);

            return btn;
        }
    }
}
