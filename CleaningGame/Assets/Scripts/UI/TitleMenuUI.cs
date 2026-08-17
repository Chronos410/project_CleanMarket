using System.Collections;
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
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Ensure cursor is free in Title Screen
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            EnsureCanvasAndUI();
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void StartCleaning()
        {
            Debug.Log("청소 시작! Loading Game Scene...");
            StartCoroutine(AnimateAndLoadScene());
        }

        private IEnumerator AnimateAndLoadScene()
        {
            // Brief squishy click feedback before scene load
            yield return new WaitForSecondsRealtime(0.15f);
            SceneManager.LoadScene(gameSceneName);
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
            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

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
                contRect.sizeDelta = new Vector2(650, 750);

                Image contImg = container.AddComponent<Image>();
                contImg.color = new Color(1.0f, 1.0f, 1.0f, 0.95f);

                // Add Shadow / Card Outline
                Shadow shadow = container.AddComponent<Shadow>();
                shadow.effectColor = new Color(0.6f, 0.55f, 0.65f, 0.25f);
                shadow.effectDistance = new Vector2(0, -12);

                // Title Text (Legacy UI Text)
                GameObject titleTextObj = new GameObject("TitleText");
                titleTextObj.transform.SetParent(container.transform, false);
                RectTransform titleRect = titleTextObj.AddComponent<RectTransform>();
                titleRect.anchorMin = new Vector2(0.5f, 0.82f);
                titleRect.anchorMax = new Vector2(0.5f, 0.82f);
                titleRect.sizeDelta = new Vector2(600, 120);

                Text titleTxt = titleTextObj.AddComponent<Text>();
                titleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                titleTxt.text = "🧹 슈퍼마켓 청소부";
                titleTxt.fontSize = 46;
                titleTxt.fontStyle = FontStyle.Bold;
                titleTxt.alignment = TextAnchor.MiddleCenter;
                titleTxt.color = new Color(0.25f, 0.22f, 0.32f);

                // Subtitle Text
                GameObject subTextObj = new GameObject("SubTitleText");
                subTextObj.transform.SetParent(container.transform, false);
                RectTransform subRect = subTextObj.AddComponent<RectTransform>();
                subRect.anchorMin = new Vector2(0.5f, 0.72f);
                subRect.anchorMax = new Vector2(0.5f, 0.72f);
                subRect.sizeDelta = new Vector2(600, 50);

                Text subTxt = subTextObj.AddComponent<Text>();
                subTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                subTxt.text = "CleanMarket Simulator v1.0";
                subTxt.fontSize = 22;
                subTxt.alignment = TextAnchor.MiddleCenter;
                subTxt.color = new Color(0.6f, 0.55f, 0.68f);

                // Create Buttons
                startButton = CreateSquishyButton(container.transform, "StartButton", "🧹 청소시작!", new Vector2(0, 70), new Color(0.45f, 0.85f, 0.72f), StartCleaning);
                settingsButton = CreateSquishyButton(container.transform, "SettingsButton", "⚙️ 환경설정", new Vector2(0, -35), new Color(0.65f, 0.78f, 0.95f), OpenSettings);
                quitButton = CreateSquishyButton(container.transform, "QuitButton", "🚪 게임 종료", new Vector2(0, -140), new Color(0.98f, 0.65f, 0.65f), QuitGame);
            }
        }

        private Button CreateSquishyButton(Transform parent, string objName, string labelText, Vector2 anchoredPos, Color buttonBgColor, UnityEngine.Events.UnityAction onClickAction)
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

            // Button Label Text (Legacy UI Text)
            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);

            RectTransform txtRect = txtObj.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;

            Text txt = txtObj.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.text = labelText;
            txt.fontSize = 30;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;

            // Shadow on text
            Shadow shadow = txtObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.25f);
            shadow.effectDistance = new Vector2(2, -2);

            return btn;
        }
    }
}
