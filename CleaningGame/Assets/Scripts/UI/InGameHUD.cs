using UnityEngine;
using UnityEngine.UI;

namespace CleanMarket.UI
{
    public class InGameHUD : MonoBehaviour
    {
        public static InGameHUD Instance { get; private set; }

        [Header("HUD UI References")]
        [SerializeField] private GameObject hudCanvasObj;
        [SerializeField] private Image crosshairImage;
        [SerializeField] private GameObject promptContainerPanel;
        [SerializeField] private Text promptText;
        [SerializeField] private Text promptShadowText;

        [Header("Progress & Point HUD UI")]
        [SerializeField] private GameObject progressPanelObj;
        [SerializeField] private RectTransform progressPanelRect;
        [SerializeField] private Text organizedCountText;
        [SerializeField] private Text pointCountText;
        [SerializeField] private RectTransform pointBadgeRect;
        [SerializeField] private GameObject pointBannerObj;
        [SerializeField] private Text pointBannerText;
        [SerializeField] private RectTransform bannerRect;
        [SerializeField] private CanvasGroup bannerCanvasGroup;

        [Header("0~20 Progress Bar UI")]
        [SerializeField] private RectTransform progressBarTrackRect;
        [SerializeField] private RectTransform progressBarFillRect;
        [SerializeField] private Image progressBarFillImage;
        [SerializeField] private Image progressBarFlashImage;

        private RectTransform crosshairRect;
        private Vector3 defaultCrosshairScale = Vector3.one;
        private Vector3 targetCrosshairScale = Vector3.one;
        private Color defaultCrosshairColor = new Color(1.0f, 1.0f, 1.0f, 0.85f);
        private Color activeCrosshairColor = new Color(0.66f, 0.9f, 0.81f, 1.0f); // Mint green

        private Vector3 pointBadgeTargetScale = Vector3.one;
        private Vector3 progressPanelTargetScale = Vector3.one;
        private float targetFillRatio = 0f;
        private float currentFillRatio = 0f;
        private float flashAlpha = 0f;
        private float bannerTimer = 0f;

        private static Sprite circleSprite;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            AutoAssembleHUD();
        }

        private void Start()
        {
            if (CleanMarket.Player.PlayerProgressManager.Instance != null)
            {
                CleanMarket.Player.PlayerProgressManager.Instance.OnProgressUpdated += HandleProgressUpdated;
                CleanMarket.Player.PlayerProgressManager.Instance.OnPointEarned += HandlePointEarned;
                HandleProgressUpdated(CleanMarket.Player.PlayerProgressManager.Instance.TotalItemsOrganized, CleanMarket.Player.PlayerProgressManager.Instance.CurrentPoints);
            }
        }

        private void OnDestroy()
        {
            if (CleanMarket.Player.PlayerProgressManager.Instance != null)
            {
                CleanMarket.Player.PlayerProgressManager.Instance.OnProgressUpdated -= HandleProgressUpdated;
                CleanMarket.Player.PlayerProgressManager.Instance.OnPointEarned -= HandlePointEarned;
            }
        }

        private void Update()
        {
            // Smoothly animate crosshair scale
            if (crosshairRect != null)
            {
                crosshairRect.localScale = Vector3.Lerp(crosshairRect.localScale, targetCrosshairScale, Time.deltaTime * 20f);
            }

            // Smoothly lerp point badge & progress panel scale punches
            if (pointBadgeRect != null)
            {
                pointBadgeRect.localScale = Vector3.Lerp(pointBadgeRect.localScale, pointBadgeTargetScale, Time.deltaTime * 12f);
            }
            if (progressPanelRect != null)
            {
                progressPanelRect.localScale = Vector3.Lerp(progressPanelRect.localScale, progressPanelTargetScale, Time.deltaTime * 12f);
            }

            // Smoothly lerp 0~20 progress bar fill
            currentFillRatio = Mathf.Lerp(currentFillRatio, targetFillRatio, Time.deltaTime * 14f);
            if (progressBarFillRect != null)
            {
                progressBarFillRect.anchorMax = new Vector2(Mathf.Clamp01(currentFillRatio), 1.0f);
            }

            // Sparkle / Flash glow animation on 100% full charge
            if (flashAlpha > 0f)
            {
                flashAlpha -= Time.deltaTime * 3.2f;
                if (progressBarFlashImage != null)
                {
                    progressBarFlashImage.color = new Color(1.0f, 0.95f, 0.6f, Mathf.Clamp01(flashAlpha));
                }
            }

            // Animate point earned banner popup
            if (bannerTimer > 0f)
            {
                bannerTimer -= Time.deltaTime;
                if (bannerRect != null)
                {
                    float t = Mathf.Clamp01(bannerTimer / 2.2f);
                    float alpha = Mathf.Sin(t * Mathf.PI);
                    if (bannerCanvasGroup != null) bannerCanvasGroup.alpha = alpha;

                    // Spring bounce scale
                    float scaleFactor = 1.0f + Mathf.Sin(t * Mathf.PI * 2f) * 0.15f;
                    bannerRect.localScale = Vector3.one * scaleFactor;
                }

                if (bannerTimer <= 0f)
                {
                    if (pointBannerObj != null) pointBannerObj.SetActive(false);
                }
            }
        }

        private void HandleProgressUpdated(int totalOrganized, int points)
        {
            int countInCycle = totalOrganized % 20;
            targetFillRatio = (float)countInCycle / 20.0f;

            if (organizedCountText != null)
            {
                organizedCountText.text = $"📦 정리한 물건: <color=#FFE082>{totalOrganized}</color>개  <size=15><color=#80CBC4>({countInCycle}/20개)</color></size>";
            }

            if (pointCountText != null)
            {
                pointCountText.text = $"⭐ 포인트: <color=#FFD54F>{points}</color> PT";
            }
        }

        private void HandlePointEarned(int amount)
        {
            // 1. Full Charge Sparkle Flash & Progress Panel Scale Punch (Spring Bounce)
            flashAlpha = 1.0f; // Bright white-gold sparkle flash!
            if (progressPanelRect != null)
            {
                progressPanelRect.localScale = Vector3.one * 1.32f; // Scale up & bounce down
            }

            // 2. Point Badge Scale Punch
            if (pointBadgeRect != null)
            {
                pointBadgeRect.localScale = Vector3.one * 1.75f;
            }

            // 3. Trigger banner popup
            if (pointBannerObj != null)
            {
                pointBannerObj.SetActive(true);
                bannerTimer = 2.2f;
                if (pointBannerText != null)
                {
                    pointBannerText.text = $"🎉 20개 정리 완료! (+{amount} PT)";
                }
            }
        }

        public void SetPrompt(string message, bool isHoveringItem = false)
        {
            if (string.IsNullOrEmpty(message))
            {
                HidePrompt();
                return;
            }

            if (promptContainerPanel != null) promptContainerPanel.SetActive(true);

            if (promptText != null) promptText.text = message;
            if (promptShadowText != null) promptShadowText.text = message;

            // Crosshair feedback
            if (isHoveringItem)
            {
                targetCrosshairScale = Vector3.one * 1.5f;
                if (crosshairImage != null) crosshairImage.color = activeCrosshairColor;
            }
            else
            {
                targetCrosshairScale = defaultCrosshairScale;
                if (crosshairImage != null) crosshairImage.color = defaultCrosshairColor;
            }
        }

        public void HidePrompt()
        {
            if (promptContainerPanel != null) promptContainerPanel.SetActive(false);
            targetCrosshairScale = defaultCrosshairScale;
            if (crosshairImage != null) crosshairImage.color = defaultCrosshairColor;
        }

        public void SetHUDVisible(bool isVisible)
        {
            if (hudCanvasObj != null) hudCanvasObj.SetActive(isVisible);
        }

        private void AutoAssembleHUD()
        {
            if (hudCanvasObj != null) return;

            // 1. Create HUD Canvas
            hudCanvasObj = new GameObject("InGameHUDCanvas");
            Canvas canvas = hudCanvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50; // Render above world, below pause menu

            CanvasScaler scaler = hudCanvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            hudCanvasObj.AddComponent<GraphicRaycaster>();

            // 2. Create Center Crosshair (조준점)
            GameObject crosshairObj = new GameObject("CenterCrosshair");
            crosshairObj.transform.SetParent(hudCanvasObj.transform, false);
            crosshairRect = crosshairObj.AddComponent<RectTransform>();
            crosshairRect.sizeDelta = new Vector2(10, 10);
            crosshairRect.anchoredPosition = Vector2.zero;

            crosshairImage = crosshairObj.AddComponent<Image>();
            crosshairImage.sprite = GetOrCreateCircleSprite();
            crosshairImage.color = defaultCrosshairColor;
            crosshairImage.raycastTarget = false;

            // Crosshair outer dot shadow
            GameObject crosshairBg = new GameObject("CrosshairShadow");
            crosshairBg.transform.SetParent(crosshairObj.transform, false);
            RectTransform bgRect = crosshairBg.AddComponent<RectTransform>();
            bgRect.sizeDelta = new Vector2(14, 14);
            bgRect.anchoredPosition = Vector2.zero;
            Image bgImg = crosshairBg.AddComponent<Image>();
            bgImg.sprite = GetOrCreateCircleSprite();
            bgImg.color = new Color(0.1f, 0.1f, 0.15f, 0.6f);
            bgImg.raycastTarget = false;
            crosshairBg.transform.SetAsFirstSibling();

            // 3. Create Interaction Prompt Panel & Text (안내 텍스트 카드)
            promptContainerPanel = new GameObject("PromptPanel");
            promptContainerPanel.transform.SetParent(hudCanvasObj.transform, false);
            RectTransform panelRect = promptContainerPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.32f);
            panelRect.anchorMax = new Vector2(0.5f, 0.32f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(460, 64);

            // Semi-transparent pastel dark pill backdrop
            Image panelImg = promptContainerPanel.AddComponent<Image>();
            panelImg.sprite = GetOrCreateCircleSprite();
            panelImg.type = Image.Type.Sliced;
            panelImg.color = new Color(0.15f, 0.13f, 0.22f, 0.82f); // Cute dark violet pill
            panelImg.raycastTarget = false;

            // Shadow Text (For crisp readability)
            GameObject shadowObj = new GameObject("PromptShadowText");
            shadowObj.transform.SetParent(promptContainerPanel.transform, false);
            RectTransform shadowRect = shadowObj.AddComponent<RectTransform>();
            shadowRect.anchorMin = Vector2.zero;
            shadowRect.anchorMax = Vector2.one;
            shadowRect.anchoredPosition = new Vector2(2, -2);

            promptShadowText = shadowObj.AddComponent<Text>();
            promptShadowText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (promptShadowText.font == null) promptShadowText.font = Font.CreateDynamicFontFromOSFont("Arial", 20);
            promptShadowText.fontSize = 20;
            promptShadowText.alignment = TextAnchor.MiddleCenter;
            promptShadowText.color = new Color(0f, 0f, 0f, 0.8f);
            promptShadowText.fontStyle = FontStyle.Bold;
            promptShadowText.raycastTarget = false;

            // Main Text
            GameObject textObj = new GameObject("PromptText");
            textObj.transform.SetParent(promptContainerPanel.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            promptText = textObj.AddComponent<Text>();
            promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (promptText.font == null) promptText.font = Font.CreateDynamicFontFromOSFont("Arial", 20);
            promptText.fontSize = 20;
            promptText.alignment = TextAnchor.MiddleCenter;
            promptText.color = new Color(1.0f, 0.96f, 0.85f, 1.0f); // Warm soft cream
            promptText.fontStyle = FontStyle.Bold;
            promptText.raycastTarget = false;

            promptContainerPanel.SetActive(false);

            // 4. Create Progress & Points HUD Panel (Top Right Screen)
            progressPanelObj = new GameObject("ProgressHUDPanel");
            progressPanelObj.transform.SetParent(hudCanvasObj.transform, false);
            progressPanelRect = progressPanelObj.AddComponent<RectTransform>();
            progressPanelRect.anchorMin = new Vector2(1.0f, 1.0f);
            progressPanelRect.anchorMax = new Vector2(1.0f, 1.0f);
            progressPanelRect.pivot = new Vector2(1.0f, 1.0f);
            progressPanelRect.anchoredPosition = new Vector2(-25f, -25f);
            progressPanelRect.sizeDelta = new Vector2(340f, 124f);

            Image progBg = progressPanelObj.AddComponent<Image>();
            progBg.sprite = GetOrCreateCircleSprite();
            progBg.type = Image.Type.Sliced;
            progBg.color = new Color(0.12f, 0.14f, 0.22f, 0.88f); // Dark glassmorphism
            progBg.raycastTarget = false;

            // Organized Count Text Line
            GameObject orgObj = new GameObject("OrganizedCountText");
            orgObj.transform.SetParent(progressPanelObj.transform, false);
            RectTransform orgRect = orgObj.AddComponent<RectTransform>();
            orgRect.anchorMin = new Vector2(0.05f, 0.65f);
            orgRect.anchorMax = new Vector2(0.95f, 0.95f);
            orgRect.sizeDelta = Vector2.zero;

            organizedCountText = orgObj.AddComponent<Text>();
            organizedCountText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (organizedCountText.font == null) organizedCountText.font = Font.CreateDynamicFontFromOSFont("Arial", 18);
            organizedCountText.fontSize = 18;
            organizedCountText.alignment = TextAnchor.MiddleLeft;
            organizedCountText.supportRichText = true;
            organizedCountText.color = new Color(0.95f, 0.95f, 1.0f, 1.0f);
            organizedCountText.fontStyle = FontStyle.Bold;
            organizedCountText.text = "📦 정리한 물건: <color=#FFE082>0</color>개  <size=15><color=#80CBC4>(0/20개)</color></size>";
            organizedCountText.raycastTarget = false;

            // 0~20 Progress Bar Track
            GameObject pbTrackObj = new GameObject("ProgressBarTrack");
            pbTrackObj.transform.SetParent(progressPanelObj.transform, false);
            progressBarTrackRect = pbTrackObj.AddComponent<RectTransform>();
            progressBarTrackRect.anchorMin = new Vector2(0.05f, 0.44f);
            progressBarTrackRect.anchorMax = new Vector2(0.95f, 0.58f);
            progressBarTrackRect.sizeDelta = Vector2.zero;

            Image trackImg = pbTrackObj.AddComponent<Image>();
            trackImg.sprite = GetOrCreateCircleSprite();
            trackImg.type = Image.Type.Sliced;
            trackImg.color = new Color(0.06f, 0.07f, 0.12f, 0.9f); // Dark track
            trackImg.raycastTarget = false;

            // 0~20 Progress Bar Fill Image
            GameObject pbFillObj = new GameObject("ProgressBarFill");
            pbFillObj.transform.SetParent(pbTrackObj.transform, false);
            progressBarFillRect = pbFillObj.AddComponent<RectTransform>();
            progressBarFillRect.anchorMin = Vector2.zero;
            progressBarFillRect.anchorMax = new Vector2(0f, 1.0f);
            progressBarFillRect.sizeDelta = Vector2.zero;

            progressBarFillImage = pbFillObj.AddComponent<Image>();
            progressBarFillImage.sprite = GetOrCreateCircleSprite();
            progressBarFillImage.type = Image.Type.Sliced;
            progressBarFillImage.color = new Color(0.25f, 0.88f, 0.70f, 1.0f); // Bright pastel mint
            progressBarFillImage.raycastTarget = false;

            // Sparkle / Flash Glow Overlay Image (100% Full Charge Effect)
            GameObject pbFlashObj = new GameObject("ProgressBarSparkleFlash");
            pbFlashObj.transform.SetParent(pbTrackObj.transform, false);
            RectTransform pbFlashRect = pbFlashObj.AddComponent<RectTransform>();
            pbFlashRect.anchorMin = Vector2.zero;
            pbFlashRect.anchorMax = Vector2.one;
            pbFlashRect.sizeDelta = Vector2.zero;

            progressBarFlashImage = pbFlashObj.AddComponent<Image>();
            progressBarFlashImage.sprite = GetOrCreateCircleSprite();
            progressBarFlashImage.type = Image.Type.Sliced;
            progressBarFlashImage.color = new Color(1.0f, 0.95f, 0.6f, 0.0f); // Starts transparent
            progressBarFlashImage.raycastTarget = false;

            // Point Badge Button (Golden Pill)
            GameObject pBadgeObj = new GameObject("PointBadgePanel");
            pBadgeObj.transform.SetParent(progressPanelObj.transform, false);
            pointBadgeRect = pBadgeObj.AddComponent<RectTransform>();
            pointBadgeRect.anchorMin = new Vector2(0.05f, 0.08f);
            pointBadgeRect.anchorMax = new Vector2(0.95f, 0.38f);
            pointBadgeRect.sizeDelta = Vector2.zero;

            Image pBadgeBg = pBadgeObj.AddComponent<Image>();
            pBadgeBg.sprite = GetOrCreateCircleSprite();
            pBadgeBg.type = Image.Type.Sliced;
            pBadgeBg.color = new Color(0.24f, 0.20f, 0.10f, 0.92f); // Dark golden frame
            pBadgeBg.raycastTarget = false;

            GameObject ptTextObj = new GameObject("PointCountText");
            ptTextObj.transform.SetParent(pBadgeObj.transform, false);
            RectTransform ptTextRect = ptTextObj.AddComponent<RectTransform>();
            ptTextRect.anchorMin = Vector2.zero;
            ptTextRect.anchorMax = Vector2.one;
            ptTextRect.sizeDelta = Vector2.zero;

            pointCountText = ptTextObj.AddComponent<Text>();
            pointCountText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (pointCountText.font == null) pointCountText.font = Font.CreateDynamicFontFromOSFont("Arial", 17);
            pointCountText.fontSize = 17;
            pointCountText.alignment = TextAnchor.MiddleCenter;
            pointCountText.supportRichText = true;
            pointCountText.color = new Color(1.0f, 0.88f, 0.2f, 1.0f); // Bright golden text
            pointCountText.fontStyle = FontStyle.Bold;
            pointCountText.text = "⭐ 보유 포인트: <color=#FFD54F>0</color> PT";
            pointCountText.raycastTarget = false;

            // 5. Create Point Earned Banner Popup (Top Center Screen)
            pointBannerObj = new GameObject("PointEarnedBanner");
            pointBannerObj.transform.SetParent(hudCanvasObj.transform, false);
            bannerRect = pointBannerObj.AddComponent<RectTransform>();
            bannerRect.anchorMin = new Vector2(0.5f, 0.82f);
            bannerRect.anchorMax = new Vector2(0.5f, 0.82f);
            bannerRect.pivot = new Vector2(0.5f, 0.5f);
            bannerRect.sizeDelta = new Vector2(420f, 75f);

            bannerCanvasGroup = pointBannerObj.AddComponent<CanvasGroup>();

            Image bannerBg = pointBannerObj.AddComponent<Image>();
            bannerBg.sprite = GetOrCreateCircleSprite();
            bannerBg.type = Image.Type.Sliced;
            bannerBg.color = new Color(0.95f, 0.75f, 0.15f, 0.95f); // Vibrant gold banner
            bannerBg.raycastTarget = false;

            GameObject bTextObj = new GameObject("BannerText");
            bTextObj.transform.SetParent(pointBannerObj.transform, false);
            RectTransform bTextRect = bTextObj.AddComponent<RectTransform>();
            bTextRect.anchorMin = Vector2.zero;
            bTextRect.anchorMax = Vector2.one;
            bTextRect.sizeDelta = Vector2.zero;

            pointBannerText = bTextObj.AddComponent<Text>();
            pointBannerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (pointBannerText.font == null) pointBannerText.font = Font.CreateDynamicFontFromOSFont("Arial", 22);
            pointBannerText.fontSize = 22;
            pointBannerText.alignment = TextAnchor.MiddleCenter;
            pointBannerText.color = new Color(0.12f, 0.10f, 0.05f, 1.0f); // Dark rich text for contrast
            pointBannerText.fontStyle = FontStyle.Bold;
            pointBannerText.text = "🎉 포인트 획득! (+1 PT)";
            pointBannerText.raycastTarget = false;

            pointBannerObj.SetActive(false);
        }

        private Sprite GetOrCreateCircleSprite()
        {
            if (circleSprite != null) return circleSprite;

            int size = 32;
            float radius = size * 0.5f;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(radius, radius));
                    if (dist > radius)
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                    else if (dist > radius - 1.5f)
                    {
                        float alpha = 1f - (dist - (radius - 1.5f)) / 1.5f;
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

            circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(12, 12, 12, 12));
            return circleSprite;
        }
    }
}
