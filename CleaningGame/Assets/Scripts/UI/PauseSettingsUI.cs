using System.Collections;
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

        [Header("Settings UI Components (Legacy UI)")]
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;

        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Text masterVolumeValueText;

        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Text sfxVolumeValueText;

        [SerializeField] private Slider bgmVolumeSlider;
        [SerializeField] private Text bgmVolumeValueText;

        [SerializeField] private Dropdown qualityDropdown;
        [SerializeField] private Toggle fullscreenToggle;

        [SerializeField] private Button resumeButton;
        [SerializeField] private Button quitButton;

        private bool isOpen = false;
        private Coroutine animationCoroutine;
        private static Sprite roundedSquareSprite;

        public bool IsOpen => isOpen;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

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
            if (qualityDropdown != null)
            {
                qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            }
            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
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
                masterVolumeSlider.value = AudioListener.volume;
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

            if (qualityDropdown != null)
            {
                qualityDropdown.value = QualitySettings.GetQualityLevel();
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.isOn = Screen.fullScreen;
            }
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
            AudioListener.volume = val;
            UpdateValueText(masterVolumeValueText, Mathf.RoundToInt(val * 100) + "%");
        }

        private void OnSfxVolumeChanged(float val)
        {
            PlayerPrefs.SetFloat("SFXVolume", val);
            UpdateValueText(sfxVolumeValueText, Mathf.RoundToInt(val * 100) + "%");
        }

        private void OnBgmVolumeChanged(float val)
        {
            PlayerPrefs.SetFloat("BGMVolume", val);
            UpdateValueText(bgmVolumeValueText, Mathf.RoundToInt(val * 100) + "%");
        }

        private void OnQualityChanged(int index)
        {
            QualitySettings.SetQualityLevel(index, true);
        }

        private void OnFullscreenChanged(bool isFull)
        {
            Screen.fullScreen = isFull;
        }

        private void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void UpdateValueText(Text textComp, string valStr)
        {
            if (textComp != null)
            {
                textComp.text = valStr;
            }
        }

        #region Runtime Auto UI Generator
        private void AutoAssembleUI()
        {
            // Ensure EventSystem exists
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<EventSystem>();
                esObj.AddComponent<StandaloneInputModule>();
            }

            // Create Canvas
            GameObject canvasObj = new GameObject("PauseSettingsCanvas");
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
            dimImg.color = new Color(0.12f, 0.1f, 0.18f, 0.55f); // Soft dark violet backdrop

            // Animated Squishy Container
            GameObject containerObj = new GameObject("AnimatedContainer");
            containerObj.transform.SetParent(menuRootPanel.transform, false);
            animatedContainer = containerObj.transform;
            RectTransform containerRect = containerObj.AddComponent<RectTransform>();
            containerRect.sizeDelta = new Vector2(650, 720);
            containerRect.anchoredPosition = Vector2.zero;

            // Card Panel Image (Pastel Soft Cream #FFF8EE)
            Image cardImg = containerObj.AddComponent<Image>();
            cardImg.sprite = GetOrCreateRoundedSquareSprite();
            cardImg.type = Image.Type.Sliced;
            cardImg.color = new Color(0.99f, 0.96f, 0.92f, 0.97f);

            // Title Banner Panel (Mint Soft Green #A8E6CF)
            GameObject titleObj = new GameObject("TitlePanel");
            titleObj.transform.SetParent(containerObj.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.05f, 0.86f);
            titleRect.anchorMax = new Vector2(0.95f, 0.96f);
            titleRect.sizeDelta = Vector2.zero;

            Image titleImg = titleObj.AddComponent<Image>();
            titleImg.sprite = GetOrCreateRoundedSquareSprite();
            titleImg.type = Image.Type.Sliced;
            titleImg.color = new Color(0.66f, 0.9f, 0.81f, 1.0f); // Mint Green

            Text titleText = CreateText(titleObj.transform, "TitleText", "🧹 슈퍼마켓 청소 - 설정", 28, TextAnchor.MiddleCenter, new Color(0.18f, 0.28f, 0.24f));
            titleText.fontStyle = FontStyle.Bold;

            // Content Area Vertical Box
            GameObject contentObj = new GameObject("ContentArea");
            contentObj.transform.SetParent(containerObj.transform, false);
            RectTransform contentRect = contentObj.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.08f, 0.18f);
            contentRect.anchorMax = new Vector2(0.92f, 0.83f);
            contentRect.sizeDelta = Vector2.zero;

            float yOffset = 0f;
            float rowHeight = 65f;

            // 1. Sensitivity
            sensitivitySlider = CreateLabeledSlider(contentObj.transform, "SensitivityRow", "마우스 감도 (Mouse Sensitivity)", 0.5f, 5.0f, out sensitivityValueText, ref yOffset, rowHeight);
            
            // 2. Master Volume
            masterVolumeSlider = CreateLabeledSlider(contentObj.transform, "MasterVolRow", "마스터 음량 (Master Volume)", 0.0f, 1.0f, out masterVolumeValueText, ref yOffset, rowHeight);

            // 3. SFX Volume
            sfxVolumeSlider = CreateLabeledSlider(contentObj.transform, "SfxVolRow", "효과음 (SFX Volume)", 0.0f, 1.0f, out sfxVolumeValueText, ref yOffset, rowHeight);

            // 4. BGM Volume
            bgmVolumeSlider = CreateLabeledSlider(contentObj.transform, "BgmVolRow", "배경음 (BGM Volume)", 0.0f, 1.0f, out bgmVolumeValueText, ref yOffset, rowHeight);

            // 5. Graphics Quality Dropdown
            qualityDropdown = CreateLabeledDropdown(contentObj.transform, "QualityRow", "그래픽 품질 (Graphics)", new string[] { "Low (낮음)", "Medium (보통)", "High (높음)", "Ultra (최고)" }, ref yOffset, rowHeight);

            // 6. Fullscreen Toggle
            fullscreenToggle = CreateLabeledToggle(contentObj.transform, "FullscreenRow", "전체 화면 (Fullscreen)", ref yOffset, rowHeight);

            // Buttons Container at Bottom
            GameObject buttonRow = new GameObject("ButtonRow");
            buttonRow.transform.SetParent(containerObj.transform, false);
            RectTransform btnRowRect = buttonRow.AddComponent<RectTransform>();
            btnRowRect.anchorMin = new Vector2(0.08f, 0.04f);
            btnRowRect.anchorMax = new Vector2(0.92f, 0.15f);
            btnRowRect.sizeDelta = Vector2.zero;

            // Resume Button (Bubblegum Pink #FFB7B2)
            resumeButton = CreateStyledButton(buttonRow.transform, "ResumeBtn", "▶ 게임 계속하기", new Color(0.98f, 0.65f, 0.65f), new Vector2(0f, 0f), new Vector2(0.48f, 1f));
            
            // Quit Button (Soft Violet #D8B4F8)
            quitButton = CreateStyledButton(buttonRow.transform, "QuitBtn", "🚪 게임 종료", new Color(0.82f, 0.72f, 0.96f), new Vector2(0.52f, 0f), new Vector2(1f, 1f));
        }

        private Slider CreateLabeledSlider(Transform parent, string name, string labelText, float min, float max, out Text valueTextComp, ref float yOffset, float rowHeight)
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
            CreateText(row.transform, "Label", labelText, 16, TextAnchor.MiddleLeft, new Color(0.25f, 0.22f, 0.32f), new Vector2(0, 0), new Vector2(0.65f, 1));

            // Value Text
            valueTextComp = CreateText(row.transform, "ValueText", "1.0", 16, TextAnchor.MiddleRight, new Color(0.4f, 0.35f, 0.5f), new Vector2(0.65f, 0), new Vector2(0.75f, 1));

            // Slider Component
            GameObject sliderObj = new GameObject("Slider");
            sliderObj.transform.SetParent(row.transform, false);
            RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.77f, 0.2f);
            sliderRect.anchorMax = new Vector2(1.0f, 0.8f);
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
            handleRect.sizeDelta = new Vector2(24, 24);
            Image handleImg = handleObj.AddComponent<Image>();
            handleImg.sprite = GetOrCreateRoundedSquareSprite();
            handleImg.color = new Color(1.0f, 0.82f, 0.82f);

            slider.handleRect = handleRect;
            slider.targetGraphic = handleImg;

            return slider;
        }

        private Dropdown CreateLabeledDropdown(Transform parent, string name, string labelText, string[] options, ref float yOffset, float rowHeight)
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

            CreateText(row.transform, "Label", labelText, 16, TextAnchor.MiddleLeft, new Color(0.25f, 0.22f, 0.32f), new Vector2(0, 0), new Vector2(0.55f, 1));

            GameObject dropdownObj = new GameObject("Dropdown");
            dropdownObj.transform.SetParent(row.transform, false);
            RectTransform ddRect = dropdownObj.AddComponent<RectTransform>();
            ddRect.anchorMin = new Vector2(0.58f, 0.1f);
            ddRect.anchorMax = new Vector2(1.0f, 0.9f);
            ddRect.sizeDelta = Vector2.zero;

            Image ddImg = dropdownObj.AddComponent<Image>();
            ddImg.sprite = GetOrCreateRoundedSquareSprite();
            ddImg.type = Image.Type.Sliced;
            ddImg.color = new Color(0.9f, 0.94f, 0.98f);

            Dropdown dropdown = dropdownObj.AddComponent<Dropdown>();

            // Caption Text
            Text captionText = CreateText(dropdownObj.transform, "CaptionText", "", 15, TextAnchor.MiddleCenter, new Color(0.2f, 0.2f, 0.3f));
            dropdown.captionText = captionText;

            // Template Panel
            GameObject templateObj = new GameObject("Template");
            templateObj.transform.SetParent(dropdownObj.transform, false);
            RectTransform tRect = templateObj.AddComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0, 0);
            tRect.anchorMax = new Vector2(1, 0);
            tRect.pivot = new Vector2(0.5f, 1);
            tRect.sizeDelta = new Vector2(0, 160);
            Image tImg = templateObj.AddComponent<Image>();
            tImg.sprite = GetOrCreateRoundedSquareSprite();
            tImg.type = Image.Type.Sliced;
            tImg.color = new Color(0.96f, 0.96f, 0.98f);

            ScrollRect scrollRect = templateObj.AddComponent<ScrollRect>();

            GameObject viewportObj = new GameObject("Viewport");
            viewportObj.transform.SetParent(templateObj.transform, false);
            RectTransform vpRect = viewportObj.AddComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.sizeDelta = Vector2.zero;
            viewportObj.AddComponent<Mask>();
            Image vpImg = viewportObj.AddComponent<Image>();
            vpImg.sprite = GetOrCreateRoundedSquareSprite();

            GameObject contentObj = new GameObject("Content");
            contentObj.transform.SetParent(viewportObj.transform, false);
            RectTransform cRect = contentObj.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0, 1);
            cRect.anchorMax = new Vector2(1, 1);
            cRect.pivot = new Vector2(0.5f, 1);
            cRect.sizeDelta = new Vector2(0, 35);

            // Item Template
            GameObject itemObj = new GameObject("Item");
            itemObj.transform.SetParent(contentObj.transform, false);
            RectTransform itemRect = itemObj.AddComponent<RectTransform>();
            itemRect.anchorMin = new Vector2(0, 0.5f);
            itemRect.anchorMax = new Vector2(1, 0.5f);
            itemRect.sizeDelta = new Vector2(0, 35);

            Toggle itemToggle = itemObj.AddComponent<Toggle>();
            GameObject itemBgObj = new GameObject("Item Background");
            itemBgObj.transform.SetParent(itemObj.transform, false);
            RectTransform itemBgRect = itemBgObj.AddComponent<RectTransform>();
            itemBgRect.anchorMin = Vector2.zero;
            itemBgRect.anchorMax = Vector2.one;
            Image itemBgImg = itemBgObj.AddComponent<Image>();
            itemBgImg.color = new Color(0.85f, 0.9f, 0.96f);
            itemToggle.targetGraphic = itemBgImg;

            Text itemText = CreateText(itemObj.transform, "Item Label", "Option", 14, TextAnchor.MiddleCenter, new Color(0.2f, 0.2f, 0.3f));

            dropdown.template = tRect;
            dropdown.itemText = itemText;

            templateObj.SetActive(false);

            dropdown.options.Clear();
            foreach (string opt in options)
            {
                dropdown.options.Add(new Dropdown.OptionData(opt));
            }
            dropdown.RefreshShownValue();

            return dropdown;
        }

        private Toggle CreateLabeledToggle(Transform parent, string name, string labelText, ref float yOffset, float rowHeight)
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

            CreateText(row.transform, "Label", labelText, 16, TextAnchor.MiddleLeft, new Color(0.25f, 0.22f, 0.32f), new Vector2(0, 0), new Vector2(0.75f, 1));

            GameObject toggleObj = new GameObject("Toggle");
            toggleObj.transform.SetParent(row.transform, false);
            RectTransform tRect = toggleObj.AddComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0.85f, 0.15f);
            tRect.anchorMax = new Vector2(0.98f, 0.85f);
            tRect.sizeDelta = Vector2.zero;

            Toggle toggle = toggleObj.AddComponent<Toggle>();

            Image tBg = toggleObj.AddComponent<Image>();
            tBg.sprite = GetOrCreateRoundedSquareSprite();
            tBg.type = Image.Type.Sliced;
            tBg.color = new Color(0.88f, 0.85f, 0.92f);

            GameObject checkmarkObj = new GameObject("Checkmark");
            checkmarkObj.transform.SetParent(toggleObj.transform, false);
            RectTransform cRect = checkmarkObj.AddComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0.2f, 0.2f);
            cRect.anchorMax = new Vector2(0.8f, 0.8f);
            cRect.sizeDelta = Vector2.zero;

            Image checkImg = checkmarkObj.AddComponent<Image>();
            checkImg.sprite = GetOrCreateRoundedSquareSprite();
            checkImg.color = new Color(0.98f, 0.65f, 0.65f);

            toggle.targetGraphic = tBg;
            toggle.graphic = checkImg;

            return toggle;
        }

        private Button CreateStyledButton(Transform parent, string name, string btnText, Color bgColor, Vector2 anchorMin, Vector2 anchorMax)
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

            Text txt = CreateText(btnObj.transform, "BtnText", btnText, 18, TextAnchor.MiddleCenter, new Color(0.2f, 0.15f, 0.28f));
            txt.fontStyle = FontStyle.Bold;

            return btn;
        }

        private Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor alignment, Color color, Vector2? minAnchor = null, Vector2? maxAnchor = null)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchorMin = minAnchor ?? Vector2.zero;
            rect.anchorMax = maxAnchor ?? Vector2.one;
            rect.sizeDelta = Vector2.zero;

            Text txt = textObj.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (txt.font == null) txt.font = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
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
            int radius = 16;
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

            roundedSquareSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            return roundedSquareSprite;
        }
        #endregion
    }
}
