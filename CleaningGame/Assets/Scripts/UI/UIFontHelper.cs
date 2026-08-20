using TMPro;
using UnityEngine;

namespace CleanMarket.UI
{
    public static class UIFontHelper
    {
        private static TMP_FontAsset cachedNotoSansFont;

        public static TMP_FontAsset NotoSansFont
        {
            get
            {
                if (cachedNotoSansFont == null)
                {
                    cachedNotoSansFont = Resources.Load<TMP_FontAsset>("Fonts/MyFont/NotoSans-Regular SDF");
                    if (cachedNotoSansFont == null)
                    {
                        cachedNotoSansFont = TMP_Settings.defaultFontAsset;
                    }
                }
                return cachedNotoSansFont;
            }
        }

        public static void ApplyNotoSansFont(this TMP_Text tmpText)
        {
            if (tmpText != null && NotoSansFont != null)
            {
                tmpText.font = NotoSansFont;
            }
        }

        public static void EnsureEventSystemExists()
        {
            UnityEngine.EventSystems.EventSystem currentES = UnityEngine.EventSystems.EventSystem.current;
            if (currentES == null)
            {
                currentES = Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
            }

            if (currentES == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                currentES = esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            if (currentES != null && currentES.gameObject != null)
            {
                Object.DontDestroyOnLoad(currentES.gameObject);
            }
        }
    }
}
