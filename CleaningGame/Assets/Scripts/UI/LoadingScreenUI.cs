using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CleanMarket.UI
{
    public class LoadingScreenUI : MonoBehaviour
    {
        public static LoadingScreenUI Instance { get; private set; }

        private Canvas loadingCanvas;
        private CanvasGroup canvasGroup;
        private Image progressBarFill;
        private TextMeshProUGUI loadingText;
        private TextMeshProUGUI tipText;

        private bool isLoading = false;
        private float dotTimer = 0f;
        private int dotCount = 1;

        private readonly string[] tips = new string[]
        {
            "💡 [CYS]를 순서대로 누르면 스킬 포인트 10개를 획득할 수 있습니다!",
            "💡 버리기 키(G)를 누르면 집고 있는 물건을 멀리 던질 수 있습니다.",
            "💡 자석 기능은 물건이 벽에 부딪혀도 5초간 계속 유지됩니다.",
            "💡 마트 정리를 마칠 때마다 스킬 포인트를 획득합니다.",
            "💡 소지 수량을 업그레이드하면 한 번에 더 많은 물품을 들 수 있습니다."
        };

        public static void EnsureInstanceExists()
        {
            if (Instance == null)
            {
                Instance = UnityEngine.Object.FindFirstObjectByType<LoadingScreenUI>();
            }

            if (Instance == null)
            {
                GameObject go = new GameObject("LoadingScreenUI");
                Instance = go.AddComponent<LoadingScreenUI>();
                UnityEngine.Object.DontDestroyOnLoad(go);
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

            BuildUI();
        }

        private void BuildUI()
        {
            // 1. Root Canvas
            loadingCanvas = gameObject.GetComponent<Canvas>();
            if (loadingCanvas == null) loadingCanvas = gameObject.AddComponent<Canvas>();
            loadingCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            loadingCanvas.sortingOrder = 9999; // Top-most rendering layer

            CanvasScaler scaler = gameObject.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            if (gameObject.GetComponent<GraphicRaycaster>() == null)
            {
                gameObject.AddComponent<GraphicRaycaster>();
            }

            canvasGroup = gameObject.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            // 2. Fullscreen Background Overlay
            GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bgObj.transform.SetParent(transform, false);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            Image bgImg = bgObj.GetComponent<Image>();
            bgImg.color = new Color(0.05f, 0.07f, 0.11f, 1.0f); // Sleek dark slate backdrop

            // 3. Center Container
            GameObject container = new GameObject("CenterContainer", typeof(RectTransform));
            container.transform.SetParent(transform, false);
            RectTransform containerRect = container.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.sizeDelta = new Vector2(800, 300);

            // 4. Game Title Header
            GameObject titleObj = new GameObject("TitleText", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleObj.transform.SetParent(container.transform, false);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector3(0, 90, 0);
            titleRect.sizeDelta = new Vector2(700, 50);
            TextMeshProUGUI titleTMP = titleObj.GetComponent<TextMeshProUGUI>();
            titleTMP.ApplyNotoSansFont();
            titleTMP.text = "CLEAN MARKET";
            titleTMP.fontSize = 38;
            titleTMP.fontStyle = FontStyles.Bold;
            titleTMP.alignment = TextAlignmentOptions.Center;
            titleTMP.color = new Color(0.3f, 0.85f, 1.0f, 1.0f); // Cyan accent

            // 5. Progress Bar Background (Track)
            GameObject barTrackObj = new GameObject("ProgressBarTrack", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            barTrackObj.transform.SetParent(container.transform, false);
            RectTransform trackRect = barTrackObj.GetComponent<RectTransform>();
            trackRect.anchoredPosition = new Vector3(0, 10, 0);
            trackRect.sizeDelta = new Vector2(600, 24);
            Image trackImg = barTrackObj.GetComponent<Image>();
            trackImg.color = new Color(0.12f, 0.16f, 0.24f, 1.0f); // Dark track

            // 6. Progress Bar Fill
            GameObject barFillObj = new GameObject("ProgressBarFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            barFillObj.transform.SetParent(barTrackObj.transform, false);
            RectTransform fillRect = barFillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            progressBarFill = barFillObj.GetComponent<Image>();
            progressBarFill.type = Image.Type.Filled;
            progressBarFill.fillMethod = Image.FillMethod.Horizontal;
            progressBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            progressBarFill.fillAmount = 0f;
            progressBarFill.color = new Color(0.0f, 0.9f, 0.45f, 1.0f); // Vibrant emerald green fill

            // 7. Loading Progress Text (e.g. Loading 45%...)
            GameObject textObj = new GameObject("LoadingText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObj.transform.SetParent(container.transform, false);
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchoredPosition = new Vector3(0, -40, 0);
            textRect.sizeDelta = new Vector2(700, 45);
            loadingText = textObj.GetComponent<TextMeshProUGUI>();
            loadingText.ApplyNotoSansFont();
            loadingText.text = "Loading 0%.";
            loadingText.fontSize = 28;
            loadingText.fontStyle = FontStyles.Bold;
            loadingText.alignment = TextAlignmentOptions.Center;
            loadingText.color = Color.white;

            // 8. Tip Text (Bottom)
            GameObject tipObj = new GameObject("TipText", typeof(RectTransform), typeof(TextMeshProUGUI));
            tipObj.transform.SetParent(container.transform, false);
            RectTransform tipRect = tipObj.GetComponent<RectTransform>();
            tipRect.anchoredPosition = new Vector3(0, -100, 0);
            tipRect.sizeDelta = new Vector2(750, 40);
            tipText = tipObj.GetComponent<TextMeshProUGUI>();
            tipText.ApplyNotoSansFont();
            tipText.text = GetRandomTip();
            tipText.fontSize = 18;
            tipText.alignment = TextAlignmentOptions.Center;
            tipText.color = new Color(0.7f, 0.75f, 0.85f, 0.9f);
        }

        private string GetRandomTip()
        {
            if (tips == null || tips.Length == 0) return "";
            return tips[UnityEngine.Random.Range(0, tips.Length)];
        }

        public static void LoadScene(string sceneName, Action onComplete = null)
        {
            EnsureInstanceExists();
            Instance.StartCoroutine(Instance.LoadSceneCoroutine(sceneName, onComplete));
        }

        private IEnumerator LoadSceneCoroutine(string sceneName, Action onComplete)
        {
            isLoading = true;
            dotTimer = 0f;
            dotCount = 1;

            if (tipText != null) tipText.text = GetRandomTip();
            if (progressBarFill != null) progressBarFill.fillAmount = 0f;
            if (loadingText != null) loadingText.text = "Loading 0%.";

            // 1. Fade In Loading Screen Overlay
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
            float fadeTime = 0.25f;
            float elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Clamp01(elapsed / fadeTime);
                yield return null;
            }
            canvasGroup.alpha = 1f;

            // 2. Start Async Scene Load
            AsyncOperation asyncOp = SceneManager.LoadSceneAsync(sceneName);
            asyncOp.allowSceneActivation = false;

            float currentProgress = 0f;
            while (!asyncOp.isDone)
            {
                // Unity asyncOp.progress goes from 0.0 to 0.9 when loading completes
                float targetProgress = Mathf.Clamp01(asyncOp.progress / 0.9f);

                // Smooth progress bar advancement
                currentProgress = Mathf.MoveTowards(currentProgress, targetProgress, Time.unscaledDeltaTime * 1.5f);
                if (progressBarFill != null) progressBarFill.fillAmount = currentProgress;

                // Animate dots (. -> .. -> ...) every 0.35s
                dotTimer += Time.unscaledDeltaTime;
                if (dotTimer >= 0.35f)
                {
                    dotTimer = 0f;
                    dotCount = (dotCount % 3) + 1;
                }

                string dots = new string('.', dotCount);
                int percent = Mathf.Clamp(Mathf.RoundToInt(currentProgress * 100f), 0, 100);
                if (loadingText != null)
                {
                    loadingText.text = $"Loading {percent}%{dots}";
                }

                // When displayed progress reaches 100%, allow scene activation
                if (currentProgress >= 0.999f && asyncOp.progress >= 0.9f)
                {
                    currentProgress = 1.0f;
                    if (progressBarFill != null) progressBarFill.fillAmount = 1.0f;
                    if (loadingText != null) loadingText.text = $"Loading 100%{dots}";
                    yield return new WaitForSecondsRealtime(0.2f);
                    asyncOp.allowSceneActivation = true;
                }

                yield return null;
            }

            // 3. Wait 1 frame for scene initialization scripts to run
            yield return null;

            // 4. Fade Out Loading Screen Overlay
            elapsed = 0f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Clamp01(1f - (elapsed / fadeTime));
                yield return null;
            }
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            isLoading = false;
            onComplete?.Invoke();
        }
    }
}
