using UnityEngine;
using UnityEngine.UI;

namespace CleanMarket.UI
{
    public class InGameHUD : MonoBehaviour
    {
        public static InGameHUD Instance { get; private set; }

        [Header("HUD UI References (Legacy UI)")]
        [SerializeField] private GameObject hudCanvasObj;
        [SerializeField] private Image crosshairImage;
        [SerializeField] private GameObject promptContainerPanel;
        [SerializeField] private Text promptText;
        [SerializeField] private Text promptShadowText;

        private RectTransform crosshairRect;
        private Vector3 defaultCrosshairScale = Vector3.one;
        private Vector3 targetCrosshairScale = Vector3.one;
        private Color defaultCrosshairColor = new Color(1.0f, 1.0f, 1.0f, 0.85f);
        private Color activeCrosshairColor = new Color(0.66f, 0.9f, 0.81f, 1.0f); // Mint green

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

        private void Update()
        {
            // Smoothly animate crosshair scale
            if (crosshairRect != null)
            {
                crosshairRect.localScale = Vector3.Lerp(crosshairRect.localScale, targetCrosshairScale, Time.deltaTime * 20f);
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
