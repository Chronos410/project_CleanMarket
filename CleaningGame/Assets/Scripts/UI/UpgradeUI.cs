using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CleanMarket.Player;

namespace CleanMarket.UI
{
    public class UpgradeUI : MonoBehaviour
    {
        public static UpgradeUI Instance { get; private set; }

        [Header("UI Root Panels")]
        [SerializeField] private GameObject menuRootPanel;
        [SerializeField] private Transform animatedContainer;

        [Header("Points & Header UI")]
        [SerializeField] private TextMeshProUGUI windowTitleText;
        [SerializeField] private TextMeshProUGUI pointBalanceText;

        [Header("Upgrade Row 1: Carry Capacity")]
        [SerializeField] private TextMeshProUGUI carryTitleText;
        [SerializeField] private TextMeshProUGUI carryStatusText;
        [SerializeField] private Button carryUpgradeBtn;
        [SerializeField] private TextMeshProUGUI carryBtnText;

        [Header("Upgrade Row 2: Shelf Magnet")]
        [SerializeField] private TextMeshProUGUI magnetTitleText;
        [SerializeField] private TextMeshProUGUI magnetStatusText;
        [SerializeField] private Button magnetUpgradeBtn;
        [SerializeField] private TextMeshProUGUI magnetBtnText;

        [Header("Upgrade Row 3: Throw Power")]
        [SerializeField] private TextMeshProUGUI throwTitleText;
        [SerializeField] private TextMeshProUGUI throwStatusText;
        [SerializeField] private Button throwUpgradeBtn;
        [SerializeField] private TextMeshProUGUI throwBtnText;

        [Header("Bottom Action Buttons")]
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI closeBtnText;

        private bool isOpen = false;
        private Coroutine animationCoroutine;
        private static Sprite roundedSquareSprite;

        public bool IsOpen => isOpen;

        public static void EnsureInstanceExists()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("UpgradeUI");
                Instance = go.AddComponent<UpgradeUI>();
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

            PlayerUpgradeManager.EnsureInstanceExists();

            if (menuRootPanel == null || animatedContainer == null)
            {
                AutoAssembleUI();
            }

            if (menuRootPanel != null)
            {
                menuRootPanel.SetActive(false);
            }
        }

        private void OnEnable()
        {
            PlayerUpgradeManager.OnUpgradesChanged += RefreshUI;
            LocalizationManager.OnLanguageChanged += RefreshUI;
            if (PlayerProgressManager.Instance != null)
            {
                PlayerProgressManager.Instance.OnProgressUpdated += HandleProgressUpdated;
            }
        }

        private void OnDisable()
        {
            PlayerUpgradeManager.OnUpgradesChanged -= RefreshUI;
            LocalizationManager.OnLanguageChanged -= RefreshUI;
            if (PlayerProgressManager.Instance != null)
            {
                PlayerProgressManager.Instance.OnProgressUpdated -= HandleProgressUpdated;
            }
        }

        private void Start()
        {
            SetupListeners();
            RefreshUI();
        }



        private void SetupListeners()
        {
            if (carryUpgradeBtn != null)
            {
                carryUpgradeBtn.onClick.AddListener(OnCarryUpgradeClicked);
            }
            if (magnetUpgradeBtn != null)
            {
                magnetUpgradeBtn.onClick.AddListener(OnMagnetUpgradeClicked);
            }
            if (throwUpgradeBtn != null)
            {
                throwUpgradeBtn.onClick.AddListener(OnThrowUpgradeClicked);
            }
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseUI);
            }
        }

        private void HandleProgressUpdated(int totalOrganized, int points)
        {
            RefreshUI();
        }

        public void OpenUI()
        {
            if (isOpen) return;
            isOpen = true;

            if (menuRootPanel != null) menuRootPanel.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.SetInputLock(true);
            }

            RefreshUI();

            if (animationCoroutine != null) StopCoroutine(animationCoroutine);
            animationCoroutine = StartCoroutine(AnimateOpen());
        }

        public void CloseUI()
        {
            if (!isOpen) return;
            isOpen = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.SetInputLock(false);
            }

            if (animationCoroutine != null) StopCoroutine(animationCoroutine);
            animationCoroutine = StartCoroutine(AnimateClose());
        }

        public void ToggleUI()
        {
            if (isOpen) CloseUI();
            else OpenUI();
        }

        private void OnCarryUpgradeClicked()
        {
            if (PlayerUpgradeManager.Instance != null && PlayerUpgradeManager.Instance.TryUpgradeCarryCapacity())
            {
                RefreshUI();
            }
        }

        private void OnMagnetUpgradeClicked()
        {
            if (PlayerUpgradeManager.Instance != null && PlayerUpgradeManager.Instance.TryUpgradeMagnetRadius())
            {
                RefreshUI();
            }
        }

        private void OnThrowUpgradeClicked()
        {
            if (PlayerUpgradeManager.Instance != null && PlayerUpgradeManager.Instance.TryUpgradeThrowPower())
            {
                RefreshUI();
            }
        }

        public void RefreshUI()
        {
            int currentPoints = PlayerProgressManager.Instance != null ? PlayerProgressManager.Instance.CurrentPoints : 0;
            if (pointBalanceText != null)
            {
                pointBalanceText.text = LocalizationManager.GetText("hud_points", currentPoints);
            }

            if (windowTitleText != null) windowTitleText.text = LocalizationManager.GetText("upgrade_window_title");
            if (closeBtnText != null) closeBtnText.text = LocalizationManager.GetText("btn_close");

            var upgradeMgr = PlayerUpgradeManager.Instance;
            if (upgradeMgr == null) return;

            // 1. Carry Capacity
            int carryLv = upgradeMgr.CarryCapacityLevel;
            if (carryTitleText != null) carryTitleText.text = LocalizationManager.GetText("upgrade_carry_title");
            if (carryStatusText != null)
            {
                if (carryLv >= PlayerUpgradeManager.MAX_CARRY_LEVEL)
                {
                    carryStatusText.text = LocalizationManager.GetText("upgrade_carry_max", carryLv);
                }
                else
                {
                    carryStatusText.text = LocalizationManager.GetText("upgrade_carry_status", carryLv, carryLv + 1);
                }
            }
            if (carryUpgradeBtn != null && carryBtnText != null)
            {
                if (carryLv >= PlayerUpgradeManager.MAX_CARRY_LEVEL)
                {
                    carryBtnText.text = "MAX";
                    carryUpgradeBtn.interactable = false;
                }
                else
                {
                    int cost = PlayerUpgradeManager.CarryCapacityCosts[carryLv - 1];
                    carryBtnText.text = $"{cost} PT";
                    carryUpgradeBtn.interactable = (currentPoints >= cost);
                }
            }

            // 2. Shelf Magnet
            int magnetLv = upgradeMgr.MagnetRadiusLevel;
            float currentRad = upgradeMgr.MagnetRadius;
            if (magnetTitleText != null) magnetTitleText.text = LocalizationManager.GetText("upgrade_magnet_title");
            if (magnetStatusText != null)
            {
                if (magnetLv >= PlayerUpgradeManager.MAX_MAGNET_LEVEL)
                {
                    magnetStatusText.text = LocalizationManager.GetText("upgrade_magnet_max", currentRad.ToString("F1"));
                }
                else
                {
                    float nextRad = (magnetLv + 1) * 0.3f;
                    magnetStatusText.text = LocalizationManager.GetText("upgrade_magnet_status", currentRad > 0 ? $"{currentRad:F1}m" : "OFF", $"{nextRad:F1}m");
                }
            }
            if (magnetUpgradeBtn != null && magnetBtnText != null)
            {
                if (magnetLv >= PlayerUpgradeManager.MAX_MAGNET_LEVEL)
                {
                    magnetBtnText.text = "MAX";
                    magnetUpgradeBtn.interactable = false;
                }
                else
                {
                    int cost = PlayerUpgradeManager.MagnetRadiusCosts[magnetLv];
                    magnetBtnText.text = $"{cost} PT";
                    magnetUpgradeBtn.interactable = (currentPoints >= cost);
                }
            }

            // 3. Throw Power
            int throwLv = upgradeMgr.ThrowPowerLevel;
            float currentPow = upgradeMgr.ThrowPower;
            if (throwTitleText != null) throwTitleText.text = LocalizationManager.GetText("upgrade_throw_title");
            if (throwStatusText != null)
            {
                if (throwLv >= PlayerUpgradeManager.MAX_THROW_LEVEL)
                {
                    throwStatusText.text = LocalizationManager.GetText("upgrade_throw_max", currentPow.ToString("F0"));
                }
                else
                {
                    float nextPow = (throwLv + 1 == 2 ? 8.0f : (throwLv + 1 == 3 ? 12.0f : (throwLv + 1 == 4 ? 16.0f : 20.0f)));
                    throwStatusText.text = LocalizationManager.GetText("upgrade_throw_status", currentPow.ToString("F0"), nextPow.ToString("F0"));
                }
            }
            if (throwUpgradeBtn != null && throwBtnText != null)
            {
                if (throwLv >= PlayerUpgradeManager.MAX_THROW_LEVEL)
                {
                    throwBtnText.text = "MAX";
                    throwUpgradeBtn.interactable = false;
                }
                else
                {
                    int cost = PlayerUpgradeManager.ThrowPowerCosts[throwLv - 1];
                    throwBtnText.text = $"{cost} PT";
                    throwUpgradeBtn.interactable = (currentPoints >= cost);
                }
            }
        }

        private IEnumerator AnimateOpen()
        {
            if (animatedContainer == null) yield break;

            float duration = 0.25f;
            float elapsed = 0f;
            animatedContainer.localScale = Vector3.zero;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scale = Mathf.Sin(t * Mathf.PI * 0.5f) * 1.05f;
                if (t >= 0.85f) scale = Mathf.Lerp(1.05f, 1.0f, (t - 0.85f) / 0.15f);
                animatedContainer.localScale = Vector3.one * scale;
                yield return null;
            }
            animatedContainer.localScale = Vector3.one;
        }

        private IEnumerator AnimateClose()
        {
            if (animatedContainer == null)
            {
                if (menuRootPanel != null) menuRootPanel.SetActive(false);
                yield break;
            }

            float duration = 0.15f;
            float elapsed = 0f;
            Vector3 startScale = animatedContainer.localScale;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scale = Mathf.Lerp(1.0f, 0.0f, t * t);
                animatedContainer.localScale = Vector3.one * scale;
                yield return null;
            }

            animatedContainer.localScale = Vector3.zero;
            if (menuRootPanel != null) menuRootPanel.SetActive(false);
        }

        private void AutoAssembleUI()
        {
            if (menuRootPanel != null) return;

            UIFontHelper.EnsureEventSystemExists();

            // 1. Create Overlay Canvas parented under this DontDestroyOnLoad object
            menuRootPanel = new GameObject("UpgradeUICanvas");
            menuRootPanel.transform.SetParent(this.transform, false);

            Canvas canvas = menuRootPanel.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 95;

            CanvasScaler scaler = menuRootPanel.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            scaler.dynamicPixelsPerUnit = 4.0f;

            menuRootPanel.AddComponent<GraphicRaycaster>();

            // Dark Dim Backdrop
            GameObject dimObj = new GameObject("DimBackdrop");
            dimObj.transform.SetParent(menuRootPanel.transform, false);
            RectTransform dimRect = dimObj.AddComponent<RectTransform>();
            dimRect.anchorMin = Vector2.zero;
            dimRect.anchorMax = Vector2.one;
            dimRect.sizeDelta = Vector2.zero;
            Image dimImg = dimObj.AddComponent<Image>();
            dimImg.color = new Color(0.08f, 0.07f, 0.12f, 0.65f);

            // Window Frame
            GameObject containerObj = new GameObject("UpgradeWindowFrame");
            containerObj.transform.SetParent(menuRootPanel.transform, false);
            animatedContainer = containerObj.transform;

            RectTransform frameRect = containerObj.AddComponent<RectTransform>();
            frameRect.anchorMin = new Vector2(0.5f, 0.5f);
            frameRect.anchorMax = new Vector2(0.5f, 0.5f);
            frameRect.pivot = new Vector2(0.5f, 0.5f);
            frameRect.sizeDelta = new Vector2(680f, 620f);

            Image frameImg = containerObj.AddComponent<Image>();
            frameImg.sprite = GetOrCreateRoundedSquareSprite();
            frameImg.type = Image.Type.Sliced;
            frameImg.color = new Color(0.97f, 0.95f, 0.98f, 0.98f);

            Shadow shadow = containerObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.1f, 0.1f, 0.18f, 0.35f);
            shadow.effectDistance = new Vector2(0, -10);

            // Header Title Pill
            GameObject titleObj = new GameObject("HeaderTitle");
            titleObj.transform.SetParent(containerObj.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.06f, 0.86f);
            titleRect.anchorMax = new Vector2(0.94f, 0.95f);
            titleRect.sizeDelta = Vector2.zero;

            Image titleImg = titleObj.AddComponent<Image>();
            titleImg.sprite = GetOrCreateRoundedSquareSprite();
            titleImg.type = Image.Type.Sliced;
            titleImg.color = new Color(0.45f, 0.85f, 0.72f); // Vibrant Pastel Mint Green

            windowTitleText = CreateText(titleObj.transform, "TitleText", "🛒 슈퍼마켓 장비 & 능력 업그레이드", 24, TextAlignmentOptions.Center, Color.white);
            windowTitleText.fontStyle = FontStyles.Normal;

            // Point Balance Badge
            GameObject ptsBadgeObj = new GameObject("PointsBadge");
            ptsBadgeObj.transform.SetParent(containerObj.transform, false);
            RectTransform ptsRect = ptsBadgeObj.AddComponent<RectTransform>();
            ptsRect.anchorMin = new Vector2(0.06f, 0.77f);
            ptsRect.anchorMax = new Vector2(0.94f, 0.84f);
            ptsRect.sizeDelta = Vector2.zero;

            Image ptsBg = ptsBadgeObj.AddComponent<Image>();
            ptsBg.sprite = GetOrCreateRoundedSquareSprite();
            ptsBg.type = Image.Type.Sliced;
            ptsBg.color = new Color(0.24f, 0.20f, 0.10f, 0.92f);

            pointBalanceText = CreateText(ptsBadgeObj.transform, "PointBalanceText", "⭐ 보유 포인트: 0 PT", 18, TextAlignmentOptions.Center, new Color(1.0f, 0.88f, 0.2f));

            // Content Area Vertical Box
            GameObject contentObj = new GameObject("ContentArea");
            contentObj.transform.SetParent(containerObj.transform, false);
            RectTransform contentRect = contentObj.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.06f, 0.15f);
            contentRect.anchorMax = new Vector2(0.94f, 0.75f);
            contentRect.sizeDelta = Vector2.zero;

            float yOffset = 0f;
            float rowHeight = 110f;

            // Row 1: Carry Capacity
            CreateUpgradeRow(contentObj.transform, "CarryRow", "🎒 물건 소지 수량", out carryTitleText, out carryStatusText, out carryUpgradeBtn, out carryBtnText, ref yOffset, rowHeight);

            // Row 2: Shelf Magnet
            CreateUpgradeRow(contentObj.transform, "MagnetRow", "🧲 선반 자석 효과", out magnetTitleText, out magnetStatusText, out magnetUpgradeBtn, out magnetBtnText, ref yOffset, rowHeight);

            // Row 3: Throw Power
            CreateUpgradeRow(contentObj.transform, "ThrowRow", "💪 던지기 힘 강화", out throwTitleText, out throwStatusText, out throwUpgradeBtn, out throwBtnText, ref yOffset, rowHeight);

            // Close Button
            GameObject closeBtnObj = new GameObject("CloseBtn");
            closeBtnObj.transform.SetParent(containerObj.transform, false);
            RectTransform closeRect = closeBtnObj.AddComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.35f, 0.03f);
            closeRect.anchorMax = new Vector2(0.65f, 0.12f);
            closeRect.sizeDelta = Vector2.zero;

            Image closeImg = closeBtnObj.AddComponent<Image>();
            closeImg.sprite = GetOrCreateRoundedSquareSprite();
            closeImg.type = Image.Type.Sliced;
            closeImg.color = new Color(0.98f, 0.65f, 0.65f); // Coral pink

            closeButton = closeBtnObj.AddComponent<Button>();
            closeButton.targetGraphic = closeImg;
            closeBtnObj.AddComponent<SquishyButton>();

            closeBtnText = CreateText(closeBtnObj.transform, "CloseText", "✖️ 닫기", 18, TextAlignmentOptions.Center, new Color(0.2f, 0.15f, 0.28f));
            closeBtnText.fontStyle = FontStyles.Normal;
        }

        private void CreateUpgradeRow(Transform parent, string name, string defaultTitle, out TextMeshProUGUI titleComp, out TextMeshProUGUI statusComp, out Button btnComp, out TextMeshProUGUI btnTextComp, ref float yOffset, float rowHeight)
        {
            GameObject rowObj = new GameObject(name);
            rowObj.transform.SetParent(parent, false);
            RectTransform rowRect = rowObj.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0, 1);
            rowRect.anchorMax = new Vector2(1, 1);
            rowRect.pivot = new Vector2(0.5f, 1);
            rowRect.sizeDelta = new Vector2(0, rowHeight - 12f);
            rowRect.anchoredPosition = new Vector2(0, -yOffset);
            yOffset += rowHeight;

            Image rowBg = rowObj.AddComponent<Image>();
            rowBg.sprite = GetOrCreateRoundedSquareSprite();
            rowBg.type = Image.Type.Sliced;
            rowBg.color = new Color(0.91f, 0.93f, 0.96f);

            // Title
            titleComp = CreateText(rowObj.transform, "Title", defaultTitle, 16, TextAlignmentOptions.Left, new Color(0.2f, 0.22f, 0.32f), new Vector2(0.04f, 0.55f), new Vector2(0.68f, 0.92f));

            // Status Description
            statusComp = CreateText(rowObj.transform, "Status", "현재 1개 -> 다음 2개", 14, TextAlignmentOptions.Left, new Color(0.45f, 0.45f, 0.55f), new Vector2(0.04f, 0.08f), new Vector2(0.68f, 0.52f));

            // Upgrade Action Button
            GameObject btnObj = new GameObject("UpgradeBtn");
            btnObj.transform.SetParent(rowObj.transform, false);
            RectTransform btnRect = btnObj.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.70f, 0.15f);
            btnRect.anchorMax = new Vector2(0.96f, 0.85f);
            btnRect.sizeDelta = Vector2.zero;

            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.sprite = GetOrCreateRoundedSquareSprite();
            btnImg.type = Image.Type.Sliced;
            btnImg.color = new Color(0.45f, 0.85f, 0.72f);

            btnComp = btnObj.AddComponent<Button>();
            btnComp.targetGraphic = btnImg;
            btnObj.AddComponent<SquishyButton>();

            btnTextComp = CreateText(btnObj.transform, "BtnText", "10 PT", 16, TextAlignmentOptions.Center, Color.white);
            btnTextComp.fontStyle = FontStyles.Normal;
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

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.ApplyNotoSansFont();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = color;
            tmp.fontStyle = FontStyles.Normal;

            return tmp;
        }

        private Sprite GetOrCreateRoundedSquareSprite()
        {
            if (roundedSquareSprite != null) return roundedSquareSprite;

            int size = 32;
            int radius = 8;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] colors = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int dx = Mathf.Max(0, Mathf.Abs(x - size / 2) - (size / 2 - radius));
                    int dy = Mathf.Max(0, Mathf.Abs(y - size / 2) - (size / 2 - radius));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist <= radius)
                    {
                        float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                        colors[y * size + x] = new Color(1f, 1f, 1f, alpha);
                    }
                    else
                    {
                        colors[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(colors);
            tex.Apply();

            roundedSquareSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            return roundedSquareSprite;
        }
    }
}
