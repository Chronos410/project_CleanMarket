using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CleanMarket.UI;

namespace CleanMarket.Items
{
    public class StorageShelf : MonoBehaviour
    {
        [Header("Shelf Settings")]
        [SerializeField] private string shelfName = "마켓 진열대 (Supermarket Shelf)";
        [SerializeField] private string allowedCategory = "Box"; // Only items with this category can be placed
        [SerializeField] private List<Transform> slotTransforms = new List<Transform>();
        
        [Header("Visual Colors")]
        [SerializeField] private Color highlightValidColor = new Color(0.66f, 0.9f, 0.81f, 1.0f); // Mint Green (Valid)
        [SerializeField] private Color highlightInvalidColor = new Color(0.98f, 0.65f, 0.65f, 1.0f); // Soft Coral Red (Invalid)

        [Header("Category Banner Setup")]
        [SerializeField] private bool showCategoryBanner = true;

        private MeshRenderer meshRenderer;
        private Material shelfMaterial;
        private Color normalColor = Color.white;
        private TMPro.TextMeshPro bannerTmpText;
        private TMPro.TextMeshPro backBannerTmpText;

        // Tracks items placed in each slot index
        private Dictionary<int, CleanableItem> occupiedSlots = new Dictionary<int, CleanableItem>();

        public string ShelfName => shelfName;
        public string AllowedCategory => allowedCategory;
        public string LocalizedAllowedCategory
        {
            get
            {
                if (LocalizationManager.Instance != null)
                {
                    return LocalizationManager.GetLocalizedCategory(allowedCategory, allowedCategory);
                }
                return allowedCategory;
            }
        }

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += RefreshCategoryBanner;
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= RefreshCategoryBanner;
        }

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                shelfMaterial = meshRenderer.material;
                normalColor = shelfMaterial.color;
            }

            // Auto generate slot transforms if empty
            if (slotTransforms.Count == 0)
            {
                AutoGenerateSlots();
            }

            if (showCategoryBanner)
            {
                CreateCategoryBanner();
            }
        }

        public void RefreshCategoryBanner()
        {
            string locCategory = LocalizedAllowedCategory;
            if (bannerTmpText != null)
            {
                bannerTmpText.text = locCategory;
            }
            if (backBannerTmpText != null)
            {
                backBannerTmpText.text = locCategory;
            }
        }

        private void CreateCategoryBanner()
        {
            Transform existingBanner = transform.Find("CategoryBanner");
            if (existingBanner != null)
            {
                bannerTmpText = existingBanner.Find("BannerPlate/BannerText")?.GetComponent<TMPro.TextMeshPro>();
                backBannerTmpText = existingBanner.Find("BannerPlate/BannerText_Back")?.GetComponent<TMPro.TextMeshPro>();
                RefreshCategoryBanner();
                return;
            }

            GameObject bannerObj = new GameObject("CategoryBanner");
            bannerObj.transform.SetParent(transform, false);
            bannerObj.transform.localPosition = new Vector3(0f, 2.3f, 0f);
            bannerObj.transform.localRotation = Quaternion.identity;

            // Plate Card
            GameObject cardObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cardObj.name = "BannerPlate";
            cardObj.transform.SetParent(bannerObj.transform, false);
            cardObj.transform.localPosition = Vector3.zero;
            cardObj.transform.localScale = new Vector3(1.6f, 0.4f, 0.05f);

            Collider col = cardObj.GetComponent<Collider>();
            if (col != null) DestroyImmediate(col);

            MeshRenderer rend = cardObj.GetComponent<MeshRenderer>();
            if (rend != null)
            {
                Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
                if (urpShader == null) urpShader = Shader.Find("Standard");
                Material mat = new Material(urpShader);
                mat.color = new Color(0.2f, 0.18f, 0.28f); // Soft dark navy/purple plate
                rend.sharedMaterial = mat;
            }

            // Front Text
            GameObject textObj = new GameObject("BannerText");
            textObj.transform.SetParent(cardObj.transform, false);
            textObj.transform.localPosition = new Vector3(0f, 0f, -0.55f);
            textObj.transform.localRotation = Quaternion.identity;
            textObj.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);

            bannerTmpText = textObj.AddComponent<TMPro.TextMeshPro>();
            bannerTmpText.ApplyNotoSansFont();
            bannerTmpText.fontSize = 4f;
            bannerTmpText.alignment = TMPro.TextAlignmentOptions.Center;
            bannerTmpText.color = new Color(1.0f, 0.95f, 0.85f); // Soft warm white/yellow

            // Back Text (so players can read from either side)
            GameObject backTextObj = new GameObject("BannerText_Back");
            backTextObj.transform.SetParent(cardObj.transform, false);
            backTextObj.transform.localPosition = new Vector3(0f, 0f, 0.55f);
            backTextObj.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            backTextObj.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);

            backBannerTmpText = backTextObj.AddComponent<TMPro.TextMeshPro>();
            backBannerTmpText.ApplyNotoSansFont();
            backBannerTmpText.fontSize = 4f;
            backBannerTmpText.alignment = TMPro.TextAlignmentOptions.Center;
            backBannerTmpText.color = new Color(1.0f, 0.95f, 0.85f);

            RefreshCategoryBanner();
        }

        public bool IsItemAllowed(CleanableItem item)
        {
            if (item == null) return false;
            return string.Equals(item.ItemCategory, allowedCategory, System.StringComparison.OrdinalIgnoreCase);
        }

        public bool HasAvailableSlot()
        {
            return GetNextAvailableSlotIndex() != -1;
        }

        public int GetNextAvailableSlotIndex()
        {
            for (int i = 0; i < slotTransforms.Count; i++)
            {
                if (!occupiedSlots.ContainsKey(i) || occupiedSlots[i] == null)
                {
                    return i;
                }
            }
            return -1;
        }

        public bool TryPlaceItem(CleanableItem item)
        {
            if (!IsItemAllowed(item)) return false;

            int slotIdx = GetNextAvailableSlotIndex();
            if (slotIdx == -1) return false;

            Transform targetSlot = slotTransforms[slotIdx];
            occupiedSlots[slotIdx] = item;

            item.PlaceOnShelf(targetSlot);
            SetHighlight(false);
            return true;
        }

        public void SetHighlight(bool isHighlighted, bool isValidCategory = true)
        {
            if (shelfMaterial != null)
            {
                if (isHighlighted)
                {
                    shelfMaterial.color = isValidCategory ? highlightValidColor : highlightInvalidColor;
                }
                else
                {
                    shelfMaterial.color = normalColor;
                }
            }
        }

        private void AutoGenerateSlots()
        {
            // Create a 2-tier 3x2 grid of slot transforms on top of the shelf mesh
            GameObject slotGroup = new GameObject("SlotsGroup");
            slotGroup.transform.SetParent(transform, false);

            float[] yHeights = new float[] { 0.2f, 0.8f };
            float[] xPositions = new float[] { -0.6f, 0f, 0.6f };

            int slotCount = 0;
            foreach (float y in yHeights)
            {
                foreach (float x in xPositions)
                {
                    GameObject slotObj = new GameObject($"Slot_{slotCount++}");
                    slotObj.transform.SetParent(slotGroup.transform, false);
                    slotObj.transform.localPosition = new Vector3(x, y, 0f);
                    slotObj.transform.localRotation = Quaternion.identity;
                    slotTransforms.Add(slotObj.transform);
                }
            }
        }
    }
}
