using UnityEngine;
using TMPro;
using CleanMarket.UI;

namespace CleanMarket.Items
{
    [ExecuteAlways]
    public class CategoryBanner : MonoBehaviour
    {
        [Header("Category Key")]
        [SerializeField] private string categoryKey = "cat_Beverage";
        [SerializeField] private string defaultCategoryName = "Beverage";

        [Header("Text References (Auto-created if null)")]
        [SerializeField] private TextMeshPro frontTmpText;
        [SerializeField] private TextMeshPro backTmpText;

        public string CategoryKey
        {
            get => categoryKey;
            set { categoryKey = value; RefreshText(); }
        }

        public string DefaultCategoryName
        {
            get => defaultCategoryName;
            set { defaultCategoryName = value; RefreshText(); }
        }

        private void Awake()
        {
            SetupTextMeshPro();
        }

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += RefreshText;
            RefreshText();
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= RefreshText;
        }

        private void Start()
        {
            RefreshText();
        }

        public void SetupTextMeshPro()
        {
            Transform bannerTextTr = transform.Find("CategoryBannerText");
            GameObject textHost = bannerTextTr != null ? bannerTextTr.gameObject : gameObject;

            // Remove legacy TextMesh & MeshRenderer if present
            TextMesh legacyMesh = textHost.GetComponent<TextMesh>();
            if (legacyMesh != null)
            {
                DestroyImmediate(legacyMesh);
            }

            MeshRenderer legacyRenderer = textHost.GetComponent<MeshRenderer>();
            if (legacyRenderer != null)
            {
                DestroyImmediate(legacyRenderer);
            }

            // Reset textHost local transform to center cleanly inside banner
            if (bannerTextTr != null)
            {
                bannerTextTr.localPosition = Vector3.zero;
                bannerTextTr.localRotation = Quaternion.identity;
                bannerTextTr.localScale = Vector3.one;
            }

            // 1. Create Front TMP Text if missing
            Transform frontTr = textHost.transform.Find("FrontText");
            if (frontTr == null)
            {
                GameObject frontGo = new GameObject("FrontText");
                frontGo.transform.SetParent(textHost.transform, false);
                frontGo.transform.localPosition = new Vector3(0f, 0f, -0.11f);
                frontGo.transform.localRotation = Quaternion.identity;
                frontGo.transform.localScale = Vector3.one;
                frontTr = frontGo.transform;
            }

            frontTmpText = frontTr.GetComponent<TextMeshPro>();
            if (frontTmpText == null)
            {
                frontTmpText = frontTr.gameObject.AddComponent<TextMeshPro>();
            }
            ConfigureTmpProperties(frontTmpText);

            // 2. Create Back TMP Text if missing
            Transform backTr = textHost.transform.Find("BackText");
            if (backTr == null)
            {
                GameObject backGo = new GameObject("BackText");
                backGo.transform.SetParent(textHost.transform, false);
                backGo.transform.localPosition = new Vector3(0f, 0f, 0.11f);
                backGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                backGo.transform.localScale = Vector3.one;
                backTr = backGo.transform;
            }

            backTmpText = backTr.GetComponent<TextMeshPro>();
            if (backTmpText == null)
            {
                backTmpText = backTr.gameObject.AddComponent<TextMeshPro>();
            }
            ConfigureTmpProperties(backTmpText);

            RefreshText();
        }

        private void ConfigureTmpProperties(TextMeshPro tmp)
        {
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 4.5f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.white;
            tmp.rectTransform.sizeDelta = new Vector2(4.4f, 1.1f);
            tmp.ApplyNotoSansFont();
        }

        public void RefreshText()
        {
            string localizedStr = LocalizationManager.GetLocalizedCategory(categoryKey, defaultCategoryName);

            if (frontTmpText != null)
            {
                frontTmpText.text = localizedStr;
                frontTmpText.ApplyNotoSansFont();
            }

            if (backTmpText != null)
            {
                backTmpText.text = localizedStr;
                backTmpText.ApplyNotoSansFont();
            }
        }
    }
}
