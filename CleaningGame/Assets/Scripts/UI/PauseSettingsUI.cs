using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CleanMarket.UI
{
    public class PauseSettingsUI : MonoBehaviour
    {
        public static PauseSettingsUI Instance { get; private set; }

        [Header("UI Panels")]
        [SerializeField] private GameObject menuRootPanel;
        [SerializeField] private Transform animatedContainer;

        [Header("Settings UI Components (TextMeshPro)")]
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private TextMeshProUGUI sensitivityValueText;

        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private TextMeshProUGUI masterVolumeValueText;

        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private TextMeshProUGUI sfxVolumeValueText;

        [SerializeField] private Slider bgmVolumeSlider;
        [SerializeField] private TextMeshProUGUI bgmVolumeValueText;

        [SerializeField] private Slider playerVolumeSlider;
        [SerializeField] private TextMeshProUGUI playerVolumeValueText;

        [SerializeField] private TMP_Dropdown qualityDropdown;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Toggle shelfGuideToggle;
        [SerializeField] private TMP_Dropdown languageDropdown;

        [SerializeField] private Button resumeButton;
        [SerializeField] private Button quitButton;

        [Header("Localized Text References")]
        [SerializeField] private TextMeshProUGUI windowTitleText;
        [SerializeField] private TextMeshProUGUI sensitivityLabelText;
        [SerializeField] private TextMeshProUGUI masterVolLabelText;
        [SerializeField] private TextMeshProUGUI sfxVolLabelText;
        [SerializeField] private TextMeshProUGUI bgmVolLabelText;
        [SerializeField] private TextMeshProUGUI playerVolLabelText;
        [SerializeField] private TextMeshProUGUI qualityLabelText;
        [SerializeField] private TextMeshProUGUI fullscreenLabelText;
        [SerializeField] private TextMeshProUGUI shelfGuideLabelText;
        [SerializeField] private TextMeshProUGUI languageLabelText;
        [SerializeField] private TextMeshProUGUI resumeBtnText;
        [SerializeField] private TextMeshProUGUI quitBtnText;

        private bool isOpen = false;
        private Coroutine animationCoroutine;
        private static Sprite roundedSquareSprite;

        public bool IsOpen => isOpen;

        public static void EnsureInstanceExists()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("PauseSettingsUI");
                Instance = go.AddComponent<PauseSettingsUI>();
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LocalizationManager.EnsureInstanceExists();

            if (menuRootPanel == null || animatedContainer == null)
            {
                AutoAssembleUI();
            }

            // Initially hide the panel
            if (menuRootPanel != null)
            {
                menuRootPanel.SetActive(false);
            }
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
            SetupListeners();
            LoadCurrentSettingsToUI();
        }

        private void SetupListeners()
        {
            if (sensitivitySlider != null)
            {
                sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            }
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }
            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
            }
            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.onValueChanged.AddListener(OnBgmVolumeChanged);
            }
            if (playerVolumeSlider != null)
            {
                playerVolumeSlider.onValueChanged.AddListener(OnPlayerVolumeChanged);
            }
            if (qualityDropdown != null)
            {
                qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            }
            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            }
            if (shelfGuideToggle != null)
            {
                shelfGuideToggle.onValueChanged.AddListener(OnShelfGuideToggleChanged);
            }
            if (languageDropdown != null)
            {
                languageDropdown.onValueChanged.AddListener(OnLanguageDropdownChanged);
            }
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(CloseUI);
            }
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClicked);
            }
        }

        private void LoadCurrentSettingsToUI()
        {
            if (Player.PlayerController.Instance != null && sensitivitySlider != null)
            {
                sensitivitySlider.value = Player.PlayerController.Instance.MouseSensitivity;
                UpdateValueText(sensitivityValueText, sensitivitySlider.value.ToString("F1"));
            }

            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
                UpdateValueText(masterVolumeValueText, Mathf.RoundToInt(masterVolumeSlider.value * 100) + "%");
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1.0f);
                UpdateValueText(sfxVolumeValueText, Mathf.RoundToInt(sfxVolumeSlider.value * 100) + "%");
            }

            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1.0f);
                UpdateValueText(bgmVolumeValueText, Mathf.RoundToInt(bgmVolumeSlider.value * 100) + "%");
            }

            if (playerVolumeSlider != null)
            {
                playerVolumeSlider.value = PlayerPrefs.GetFloat("PlayerVolume", 1.0f);
                UpdateValueText(playerVolumeValueText, Mathf.RoundToInt(playerVolumeSlider.value * 100) + "%");
            }

            if (qualityDropdown != null)
            {
                qualityDropdown.value = QualitySettings.GetQualityLevel();
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.isOn = Screen.fullScreen;
            }

            if (shelfGuideToggle != null)
            {
                shelfGuideToggle.isOn = PlayerPrefs.GetInt("EnableShelfGuide", 1) == 1;
            }

            if (languageDropdown != null && LocalizationManager.Instance != null)
            {
                languageDropdown.value = (int)LocalizationManager.Instance.CurrentLanguage;
            }

            RefreshLocalizedTexts();
        }

        public void ToggleUI()
        {
            if (isOpen)
            {
                CloseUI();
            }
            else
            {
                OpenUI();
            }
        }

        public void OpenUI()
        {
            isOpen = true;
            if (menuRootPanel != null)
            {
                menuRootPanel.SetActive(true);
            }

            if (Player.PlayerController.Instance != null)
            {
                Player.PlayerController.Instance.SetInputLock(true);
            }

            LoadCurrentSettingsToUI();

            if (animatedContainer != null)
            {
                if (animationCoroutine != null) StopCoroutine(animationCoroutine);
                animationCoroutine = StartCoroutine(AnimatePopIn());
            }
        }

        public void CloseUI()
        {
            isOpen = false;

            if (Player.PlayerController.Instance != null)
            {
                Player.PlayerController.Instance.SetInputLock(false);
            }

            CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
            CleanMarket.Save.GameSaveManager.Instance?.SaveGame();

            if (animatedContainer != null && gameObject.activeInHierarchy)
            {
                if (animationCoroutine != null) StopCoroutine(animationCoroutine);
                animationCoroutine = StartCoroutine(AnimatePopOut());
            }
            else if (menuRootPanel != null)
            {
                menuRootPanel.SetActive(false);
            }
        }

        private IEnumerator AnimatePopIn()
        {
            animatedContainer.localScale = Vector3.zero;
            float duration = 0.25f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                // Overshoot bounce curve for squishy effect
                float scale = SquishyEaseOutBack(t);
                animatedContainer.localScale = Vector3.one * scale;
                yield return null;
            }

            animatedContainer.localScale = Vector3.one;
        }

        private IEnumerator AnimatePopOut()
        {
            float duration = 0.18f;
            float elapsed = 0f;
            Vector3 startScale = animatedContainer.localScale;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                float scale = Mathf.Lerp(startScale.x, 0f, t * t);
                animatedContainer.localScale = Vector3.one * scale;
                yield return null;
            }

            animatedContainer.localScale = Vector3.zero;
            if (menuRootPanel != null)
            {
                menuRootPanel.SetActive(false);
            }
        }

        private float SquishyEaseOutBack(float x)
        {
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        private void OnSensitivityChanged(float val)
        {
            if (Player.PlayerController.Instance != null)
            {
                Player.PlayerController.Instance.MouseSensitivity = val;
            }
            UpdateValueText(sensitivityValueText, val.ToString("F1"));
        }

        private void OnMasterVolumeChanged(float val)
        {
            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.SetMasterVolume(val);
            UpdateValueText(masterVolumeValueText, Mathf.RoundToInt(val * 100) + "%");
        }

        private void OnSfxVolumeChanged(float val)
        {
            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.SetSFXVolume(val);
            UpdateValueText(sfxVolumeValueText, Mathf.RoundToInt(val * 100) + "%");
        }

        private void OnBgmVolumeChanged(float val)
        {
            PlayerPrefs.SetFloat("BGMVolume", val);
            UpdateValueText(bgmVolumeValueText, Mathf.RoundToInt(val * 100) + "%");
        }

        private void OnPlayerVolumeChanged(float val)
        {
            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.SetPlayerVolume(val);
            UpdateValueText(playerVolumeValueText, Mathf.RoundToInt(val * 100) + "%");
        }

        private void OnQualityChanged(int index)
        {
            QualitySettings.SetQualityLevel(index, true);
        }

        private void OnFullscreenChanged(bool isFull)
        {
            Screen.fullScreen = isFull;
        }

        private void OnShelfGuideToggleChanged(bool isOn)
        {
            PlayerPrefs.SetInt("EnableShelfGuide", isOn ? 1 : 0);
            PlayerPrefs.Save();

            if (!isOn)
            {
                CleanMarket.Items.StorageShelfTier.SetGlobalXRayHighlight(null, false);
            }
            else if (Player.PlayerInteractor.Instance != null && Player.PlayerInteractor.Instance.CurrentHeldItem != null)
            {
                CleanMarket.Items.StorageShelfTier.SetGlobalXRayHighlight(Player.PlayerInteractor.Instance.CurrentHeldItem.ItemKey, true);
            }
        }

        private void OnLanguageDropdownChanged(int index)
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.SetLanguage((Language)index);
            }
        }

        private void RefreshLocalizedTexts()
        {
            if (windowTitleText != null) windowTitleText.text = LocalizationManager.GetText("settings_title");
            if (sensitivityLabelText != null) sensitivityLabelText.text = LocalizationManager.GetText("lbl_sensitivity");
            if (masterVolLabelText != null) masterVolLabelText.text = LocalizationManager.GetText("lbl_master_vol");
            if (sfxVolLabelText != null) sfxVolLabelText.text = LocalizationManager.GetText("lbl_sfx_vol");
            if (bgmVolLabelText != null) bgmVolLabelText.text = LocalizationManager.GetText("lbl_bgm_vol");
            if (playerVolLabelText != null) playerVolLabelText.text = LocalizationManager.GetText("lbl_player_vol");
            if (qualityLabelText != null) qualityLabelText.text = LocalizationManager.GetText("lbl_graphics");
            if (fullscreenLabelText != null) fullscreenLabelText.text = LocalizationManager.GetText("lbl_fullscreen");
            if (shelfGuideLabelText != null) shelfGuideLabelText.text = LocalizationManager.GetText("lbl_shelf_guide");
            if (languageLabelText != null) languageLabelText.text = LocalizationManager.GetText("lbl_language");
            if (resumeBtnText != null) resumeBtnText.text = LocalizationManager.GetText("btn_resume");
            if (quitBtnText != null) quitBtnText.text = LocalizationManager.GetText("btn_quit");
        }

        private void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void UpdateValueText(TextMeshProUGUI textComp, string valStr)
        {
            if (textComp != null)
            {
                textComp.text = valStr;
            }
        }

        #region Runtime Auto UI Generator
        private void AutoAssembleUI()
        {
            UIFontHelper.EnsureEventSystemExists();

            // Create Canvas parented under this DontDestroyOnLoad object
            GameObject canvasObj = new GameObject("PauseSettingsCanvas");
            canvasObj.transform.SetParent(this.transform, false);

            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            // Root Dim Overlay Panel
            menuRootPanel = new GameObject("MenuRootPanel");
            menuRootPanel.transform.SetParent(canvasObj.transform, false);
            RectTransform rootRect = menuRootPanel.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.sizeDelta = Vector2.zero;

            Image dimImg = menuRootPanel.AddComponent<Image>();
            dimImg.color = new Color(0.08f, 0.07f, 0.12f, 0.65f); // Dark translucent backdrop

            // Animated Popup Window Frame Container
            GameObject containerObj = new GameObject("SettingsWindowFrame");
            containerObj.transform.SetParent(menuRootPanel.transform, false);
            animatedContainer = containerObj.transform;

            RectTransform frameRect = containerObj.AddComponent<RectTransform>();
            frameRect.anchorMin = new Vector2(0.5f, 0.5f);
            frameRect.anchorMax = new Vector2(0.5f, 0.5f);
            frameRect.pivot = new Vector2(0.5f, 0.5f);
            frameRect.sizeDelta = new Vector2(640f, 720f);

            Image frameImg = containerObj.AddComponent<Image>();
            frameImg.sprite = GetOrCreateRoundedSquareSprite();
            frameImg.type = Image.Type.Sliced;
            frameImg.color = new Color(0.97f, 0.95f, 0.98f, 0.98f); // Soft pastel off-white card

            // Add Shadow
            Shadow shadow = containerObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.1f, 0.1f, 0.18f, 0.35f);
            shadow.effectDistance = new Vector2(0, -10);

            // Title Header Pill
            GameObject titleObj = new GameObject("TitleHeader");
            titleObj.transform.SetParent(containerObj.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.08f, 0.88f);
            titleRect.anchorMax = new Vector2(0.92f, 0.96f);
            titleRect.sizeDelta = Vector2.zero;

            Image titleImg = titleObj.AddComponent<Image>();
            titleImg.sprite = GetOrCreateRoundedSquareSprite();
            titleImg.type = Image.Type.Sliced;
            titleImg.color = new Color(0.66f, 0.9f, 0.81f, 1.0f); // Mint Green

            windowTitleText = CreateText(titleObj.transform, "TitleText", LocalizationManager.GetText("settings_title"), 26, TextAlignmentOptions.Center, new Color(0.18f, 0.28f, 0.24f));
            windowTitleText.fontStyle = FontStyles.Normal;

            // Content Area Vertical Box
            GameObject contentObj = new GameObject("ContentArea");
            contentObj.transform.SetParent(containerObj.transform, false);
            RectTransform contentRect = contentObj.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.08f, 0.12f);
            contentRect.anchorMax = new Vector2(0.92f, 0.88f);
            contentRect.sizeDelta = Vector2.zero;

            float yOffset = 0f;
            float rowHeight = 44f;

            // 1. Sensitivity
            sensitivitySlider = CreateLabeledSlider(contentObj.transform, "SensitivityRow", LocalizationManager.GetText("lbl_sensitivity"), 0.5f, 5.0f, out sensitivityLabelText, out sensitivityValueText, ref yOffset, rowHeight);
            
            // 2. Master Volume
            masterVolumeSlider = CreateLabeledSlider(contentObj.transform, "MasterVolRow", LocalizationManager.GetText("lbl_master_vol"), 0.0f, 1.0f, out masterVolLabelText, out masterVolumeValueText, ref yOffset, rowHeight);

            // 3. SFX Volume
            sfxVolumeSlider = CreateLabeledSlider(contentObj.transform, "SfxVolRow", LocalizationManager.GetText("lbl_sfx_vol"), 0.0f, 1.0f, out sfxVolLabelText, out sfxVolumeValueText, ref yOffset, rowHeight);

            // 4. BGM Volume
            bgmVolumeSlider = CreateLabeledSlider(contentObj.transform, "BgmVolRow", LocalizationManager.GetText("lbl_bgm_vol"), 0.0f, 1.0f, out bgmVolLabelText, out bgmVolumeValueText, ref yOffset, rowHeight);

            // 5. Player Volume
            playerVolumeSlider = CreateLabeledSlider(contentObj.transform, "PlayerVolRow", LocalizationManager.GetText("lbl_player_vol"), 0.0f, 1.0f, out playerVolLabelText, out playerVolumeValueText, ref yOffset, rowHeight);

            // 6. Graphics Quality Dropdown
            qualityDropdown = CreateLabeledDropdown(contentObj.transform, "QualityRow", LocalizationManager.GetText("lbl_graphics"), new string[] { "Low", "Medium", "High", "Ultra" }, out qualityLabelText, ref yOffset, rowHeight);

            // 7. Fullscreen Toggle
            fullscreenToggle = CreateLabeledToggle(contentObj.transform, "FullscreenRow", LocalizationManager.GetText("lbl_fullscreen"), out fullscreenLabelText, ref yOffset, rowHeight);

            // 8. Shelf Guide Toggle (비콘/선반 알려주기)
            shelfGuideToggle = CreateLabeledToggle(contentObj.transform, "ShelfGuideRow", LocalizationManager.GetText("lbl_shelf_guide"), out shelfGuideLabelText, ref yOffset, rowHeight);

            // 9. Language Dropdown
            languageDropdown = CreateLabeledDropdown(contentObj.transform, "LanguageRow", LocalizationManager.GetText("lbl_language"), new string[] { "한국어", "English", "日本語", "简体中文", "繁體中文" }, out languageLabelText, ref yOffset, rowHeight);

            // Buttons Container at Bottom
            GameObject buttonRow = new GameObject("ButtonRow");
            buttonRow.transform.SetParent(containerObj.transform, false);
            RectTransform btnRowRect = buttonRow.AddComponent<RectTransform>();
            btnRowRect.anchorMin = new Vector2(0.08f, 0.03f);
            btnRowRect.anchorMax = new Vector2(0.92f, 0.13f);
            btnRowRect.sizeDelta = Vector2.zero;

            // Resume Button (Bubblegum Pink #FFB7B2)
            resumeButton = CreateStyledButton(buttonRow.transform, "ResumeBtn", LocalizationManager.GetText("btn_resume"), new Color(0.98f, 0.65f, 0.65f), new Vector2(0f, 0f), new Vector2(0.48f, 1f), out resumeBtnText);
            
            // Quit Button (Soft Violet #D8B4F8)
            quitButton = CreateStyledButton(buttonRow.transform, "QuitBtn", LocalizationManager.GetText("btn_quit"), new Color(0.82f, 0.72f, 0.96f), new Vector2(0.52f, 0f), new Vector2(1f, 1f), out quitBtnText);
        }

        private Slider CreateLabeledSlider(Transform parent, string name, string labelText, float min, float max, out TextMeshProUGUI labelComp, out TextMeshProUGUI valueTextComp, ref float yOffset, float rowHeight)
        {
            GameObject row = new GameObject(name);
            row.transform.SetParent(parent, false);
            RectTransform rowRect = row.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0, 1);
            rowRect.anchorMax = new Vector2(1, 1);
            rowRect.pivot = new Vector2(0.5f, 1);
            rowRect.sizeDelta = new Vector2(0, rowHeight - 8);
            rowRect.anchoredPosition = new Vector2(0, -yOffset);
            yOffset += rowHeight;

            // Label
            labelComp = CreateText(row.transform, "Label", labelText, 16, TextAlignmentOptions.Left, new Color(0.25f, 0.22f, 0.32f), new Vector2(0, 0), new Vector2(0.52f, 1));

            // Value Text
            valueTextComp = CreateText(row.transform, "ValueText", "1.0", 16, TextAlignmentOptions.Right, new Color(0.4f, 0.35f, 0.5f), new Vector2(0.52f, 0), new Vector2(0.66f, 1));

            // Slider Component
            GameObject sliderObj = new GameObject("Slider");
            sliderObj.transform.SetParent(row.transform, false);
            RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.68f, 0.25f);
            sliderRect.anchorMax = new Vector2(1.0f, 0.75f);
            sliderRect.sizeDelta = Vector2.zero;

            Slider slider = sliderObj.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;

            // Background
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(sliderObj.transform, false);
            RectTransform bgRect = bgObj.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.sprite = GetOrCreateRoundedSquareSprite();
            bgImg.type = Image.Type.Sliced;
            bgImg.color = new Color(0.88f, 0.85f, 0.92f);

            // Fill Area
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = Vector2.zero;

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(fillArea.transform, false);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.sizeDelta = Vector2.zero;
            Image fillImg = fillObj.AddComponent<Image>();
            fillImg.sprite = GetOrCreateRoundedSquareSprite();
            fillImg.type = Image.Type.Sliced;
            fillImg.color = new Color(0.98f, 0.65f, 0.65f); // Coral pink fill

            slider.fillRect = fillRect;

            // Handle Area
            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderObj.transform, false);
            RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();
            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;
            handleAreaRect.sizeDelta = Vector2.zero;

            GameObject handleObj = new GameObject("Handle");
            handleObj.transform.SetParent(handleArea.transform, false);
            RectTransform handleRect = handleObj.AddComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(20, 20);
            Image handleImg = handleObj.AddComponent<Image>();
            handleImg.sprite = GetOrCreateRoundedSquareSprite();
            handleImg.color = new Color(1.0f, 0.82f, 0.82f);

            slider.handleRect = handleRect;
            slider.targetGraphic = handleImg;

            return slider;
        }

        private TMP_Dropdown CreateLabeledDropdown(Transform parent, string name, string labelText, string[] options, out TextMeshProUGUI labelComp, ref float yOffset, float rowHeight)
        {
            GameObject row = new GameObject(name);
            row.transform.SetParent(parent, false);
            RectTransform rowRect = row.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0, 1);
            rowRect.anchorMax = new Vector2(1, 1);
            rowRect.pivot = new Vector2(0.5f, 1);
            rowRect.sizeDelta = new Vector2(0, rowHeight - 8);
            rowRect.anchoredPosition = new Vector2(0, -yOffset);
            yOffset += rowHeight;

            labelComp = CreateText(row.transform, "Label", labelText, 16, TextAlignmentOptions.Left, new Color(0.25f, 0.22f, 0.32f), new Vector2(0, 0), new Vector2(0.55f, 1));

            GameObject dropdownObj = new GameObject("Dropdown");
            dropdownObj.transform.SetParent(row.transform, false);
            RectTransform ddRect = dropdownObj.AddComponent<RectTransform>();
            ddRect.anchorMin = new Vector2(0.58f, 0.05f);
            ddRect.anchorMax = new Vector2(1.0f, 0.95f);
            ddRect.sizeDelta = Vector2.zero;

            Image ddImg = dropdownObj.AddComponent<Image>();
            ddImg.sprite = GetOrCreateRoundedSquareSprite();
            ddImg.type = Image.Type.Sliced;
            ddImg.color = new Color(0.92f, 0.94f, 0.98f);

            TMP_Dropdown dropdown = dropdownObj.AddComponent<TMP_Dropdown>();

            // Caption Text (Selected Value Display)
            TextMeshProUGUI captionText = CreateText(dropdownObj.transform, "CaptionText", "", 15, TextAlignmentOptions.Center, new Color(0.12f, 0.12f, 0.22f));
            captionText.ApplyNotoSansFont();
            captionText.fontStyle = FontStyles.Bold;
            dropdown.captionText = captionText;

            // Template Panel (Dropdown Popup Window)
            GameObject templateObj = new GameObject("Template");
            templateObj.transform.SetParent(dropdownObj.transform, false);
            RectTransform tRect = templateObj.AddComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0, 0);
            tRect.anchorMax = new Vector2(1, 0);
            tRect.pivot = new Vector2(0.5f, 1);
            tRect.sizeDelta = new Vector2(0, 180);

            Image tImg = templateObj.AddComponent<Image>();
            tImg.sprite = GetOrCreateRoundedSquareSprite();
            tImg.type = Image.Type.Sliced;
            tImg.color = new Color(0.98f, 0.98f, 1.0f);

            // Pop-up Canvas & Raycaster to guarantee top-most rendering and clickability
            Canvas popCanvas = templateObj.AddComponent<Canvas>();
            popCanvas.overrideSorting = true;
            popCanvas.sortingOrder = 300;
            templateObj.AddComponent<GraphicRaycaster>();

            ScrollRect scrollRect = templateObj.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;

            GameObject viewportObj = new GameObject("Viewport");
            viewportObj.transform.SetParent(templateObj.transform, false);
            RectTransform vpRect = viewportObj.AddComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.sizeDelta = Vector2.zero;
            viewportObj.AddComponent<Mask>();
            Image vpImg = viewportObj.AddComponent<Image>();
            vpImg.sprite = GetOrCreateRoundedSquareSprite();
            vpImg.color = Color.white;

            GameObject contentObj = new GameObject("Content");
            contentObj.transform.SetParent(viewportObj.transform, false);
            RectTransform cRect = contentObj.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0, 1);
            cRect.anchorMax = new Vector2(1, 1);
            cRect.pivot = new Vector2(0.5f, 1);
            cRect.sizeDelta = new Vector2(0, 40);

            scrollRect.content = cRect;
            scrollRect.viewport = vpRect;

            // Item Template
            GameObject itemObj = new GameObject("Item");
            itemObj.transform.SetParent(contentObj.transform, false);
            RectTransform itemRect = itemObj.AddComponent<RectTransform>();
            itemRect.anchorMin = new Vector2(0, 0.5f);
            itemRect.anchorMax = new Vector2(1, 0.5f);
            itemRect.sizeDelta = new Vector2(0, 40);

            Toggle itemToggle = itemObj.AddComponent<Toggle>();

            GameObject itemBgObj = new GameObject("Item Background");
            itemBgObj.transform.SetParent(itemObj.transform, false);
            RectTransform itemBgRect = itemBgObj.AddComponent<RectTransform>();
            itemBgRect.anchorMin = Vector2.zero;
            itemBgRect.anchorMax = Vector2.one;
            itemBgRect.sizeDelta = Vector2.zero;
            Image itemBgImg = itemBgObj.AddComponent<Image>();
            itemBgImg.sprite = GetOrCreateRoundedSquareSprite();
            itemBgImg.type = Image.Type.Sliced;
            itemBgImg.color = new Color(0.9f, 0.94f, 0.98f);
            itemToggle.targetGraphic = itemBgImg;

            // Item Label (Dark solid text with NotoSans font)
            GameObject itemTextObj = new GameObject("Item Label");
            itemTextObj.transform.SetParent(itemObj.transform, false);
            RectTransform itemTextRect = itemTextObj.AddComponent<RectTransform>();
            itemTextRect.anchorMin = Vector2.zero;
            itemTextRect.anchorMax = Vector2.one;
            itemTextRect.sizeDelta = Vector2.zero;

            TextMeshProUGUI itemText = itemTextObj.AddComponent<TextMeshProUGUI>();
            itemText.ApplyNotoSansFont();
            itemText.text = "Option";
            itemText.fontSize = 15;
            itemText.alignment = TextAlignmentOptions.Center;
            itemText.color = new Color(0.12f, 0.12f, 0.22f, 1.0f);
            itemText.enableWordWrapping = false;

            dropdown.template = tRect;
            dropdown.itemText = itemText;

            templateObj.SetActive(false);

            dropdown.options.Clear();
            foreach (string opt in options)
            {
                dropdown.options.Add(new TMP_Dropdown.OptionData(opt));
            }
            dropdown.RefreshShownValue();

            return dropdown;
        }

        private Toggle CreateLabeledToggle(Transform parent, string name, string labelText, out TextMeshProUGUI labelComp, ref float yOffset, float rowHeight)
        {
            GameObject row = new GameObject(name);
            row.transform.SetParent(parent, false);
            RectTransform rowRect = row.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0, 1);
            rowRect.anchorMax = new Vector2(1, 1);
            rowRect.pivot = new Vector2(0.5f, 1);
            rowRect.sizeDelta = new Vector2(0, rowHeight - 8);
            rowRect.anchoredPosition = new Vector2(0, -yOffset);
            yOffset += rowHeight;

            labelComp = CreateText(row.transform, "Label", labelText, 16, TextAlignmentOptions.Left, new Color(0.25f, 0.22f, 0.32f), new Vector2(0, 0), new Vector2(0.80f, 1));

            GameObject toggleObj = new GameObject("Toggle");
            toggleObj.transform.SetParent(row.transform, false);
            RectTransform tRect = toggleObj.AddComponent<RectTransform>();
            tRect.anchorMin = new Vector2(1.0f, 0.5f);
            tRect.anchorMax = new Vector2(1.0f, 0.5f);
            tRect.pivot = new Vector2(1.0f, 0.5f);
            tRect.sizeDelta = new Vector2(26f, 26f);
            tRect.anchoredPosition = new Vector2(-4f, 0f);

            Toggle toggle = toggleObj.AddComponent<Toggle>();

            Image tBg = toggleObj.AddComponent<Image>();
            tBg.sprite = GetOrCreateRoundedSquareSprite();
            tBg.type = Image.Type.Sliced;
            tBg.color = new Color(0.88f, 0.85f, 0.92f);

            GameObject checkmarkObj = new GameObject("Checkmark");
            checkmarkObj.transform.SetParent(toggleObj.transform, false);
            RectTransform cRect = checkmarkObj.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0.5f, 0.5f);
            cRect.anchorMax = new Vector2(0.5f, 0.5f);
            cRect.pivot = new Vector2(0.5f, 0.5f);
            cRect.sizeDelta = new Vector2(16f, 16f);
            cRect.anchoredPosition = Vector2.zero;

            Image checkImg = checkmarkObj.AddComponent<Image>();
            checkImg.sprite = GetOrCreateRoundedSquareSprite();
            checkImg.type = Image.Type.Sliced;
            checkImg.color = new Color(0.98f, 0.65f, 0.65f);

            toggle.targetGraphic = tBg;
            toggle.graphic = checkImg;

            return toggle;
        }

        private Button CreateStyledButton(Transform parent, string name, string btnText, Color bgColor, Vector2 anchorMin, Vector2 anchorMax, out TextMeshProUGUI btnTextComp)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = Vector2.zero;

            Image img = btnObj.AddComponent<Image>();
            img.sprite = GetOrCreateRoundedSquareSprite();
            img.type = Image.Type.Sliced;
            img.color = bgColor;

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;

            // Add Squishy bouncy effect to button
            btnObj.AddComponent<SquishyButton>();

            btnTextComp = CreateText(btnObj.transform, "BtnText", btnText, 18, TextAlignmentOptions.Center, new Color(0.2f, 0.15f, 0.28f));
            btnTextComp.fontStyle = FontStyles.Normal;

            return btn;
        }

        private TextMeshProUGUI CreateText(Transform parent, string name, string content, float fontSize, TextAlignmentOptions alignment, Color color, Vector2? minAnchor = null, Vector2? maxAnchor = null)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchorMin = minAnchor ?? Vector2.zero;
            rect.anchorMax = maxAnchor ?? Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.localScale = Vector3.one;

            TextMeshProUGUI txt = textObj.AddComponent<TextMeshProUGUI>();
            txt.ApplyNotoSansFont();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = alignment;
            txt.color = color;
            txt.raycastTarget = false;

            return txt;
        }

        private Sprite GetOrCreateRoundedSquareSprite()
        {
            if (roundedSquareSprite != null) return roundedSquareSprite;

            int size = 64;
            int radius = 8;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float cornerDistance = 0f;
                    if (x < radius && y < radius)
                        cornerDistance = Vector2.Distance(new Vector2(x, y), new Vector2(radius, radius));
                    else if (x >= size - radius && y < radius)
                        cornerDistance = Vector2.Distance(new Vector2(x, y), new Vector2(size - radius - 1, radius));
                    else if (x < radius && y >= size - radius)
                        cornerDistance = Vector2.Distance(new Vector2(x, y), new Vector2(radius, size - radius - 1));
                    else if (x >= size - radius && y >= size - radius)
                        cornerDistance = Vector2.Distance(new Vector2(x, y), new Vector2(size - radius - 1, size - radius - 1));

                    if (cornerDistance > radius)
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                    else if (cornerDistance > radius - 1.5f)
                    {
                        float alpha = 1f - (cornerDistance - (radius - 1.5f)) / 1.5f;
                        pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
                    }
                    else
                    {
                        pixels[y * size + x] = Color.white;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            roundedSquareSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(8, 8, 8, 8));
            return roundedSquareSprite;
        }
        #endregion
    }
}
