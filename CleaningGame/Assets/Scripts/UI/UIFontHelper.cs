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

        public static void ApplyNotoSansFont(this TextMeshProUGUI tmpText)
        {
            if (tmpText != null && NotoSansFont != null)
            {
                tmpText.font = NotoSansFont;
            }
        }
    }
}
