using System.Collections.Generic;
using UnityEngine;

namespace CleanMarket.Items
{
    [RequireComponent(typeof(BoxCollider))]
    public class StorageShelfTier : MonoBehaviour
    {
        [Header("Tier Settings")]
        [SerializeField] private string tierName = "선반 단";
        [SerializeField] private string allowedItemKey = "Box"; // Specific required item key for this tier
        [SerializeField] private string allowedItemName = "종이 상자"; // Display name for prompt
        [SerializeField] private int totalSlots = 20; // 20 items capacity per tier
        [SerializeField] private float widthMeters = 5.0f; // 5 meters wide

        [Header("Visual Colors")]
        [SerializeField] private Color highlightValidColor = new Color(0.66f, 0.9f, 0.81f, 1.0f); // Mint Green (Valid)
        [SerializeField] private Color highlightInvalidColor = new Color(0.98f, 0.65f, 0.65f, 1.0f); // Soft Coral Red (Invalid)

        private List<Transform> slotTransforms = new List<Transform>();
        private Dictionary<int, CleanableItem> occupiedSlots = new Dictionary<int, CleanableItem>();

        private MeshRenderer meshRenderer;
        private Material tierMaterial;
        private Color normalColor = Color.white;
        private ShelfProductIndicator indicator;

        // X-Ray Wall-Piercing Highlight Object & Material
        private GameObject xrayHighlightObj;
        private static Material sharedXRayMaterial;

        public string TierName => tierName;
        public string AllowedItemKey => allowedItemKey;
        public string AllowedItemName
        {
            get
            {
                if (CleanMarket.UI.LocalizationManager.Instance != null)
                {
                    return CleanMarket.UI.LocalizationManager.GetLocalizedItemName(allowedItemKey, string.IsNullOrEmpty(allowedItemName) ? allowedItemKey : allowedItemName);
                }
                return string.IsNullOrEmpty(allowedItemName) ? allowedItemKey : allowedItemName;
            }
        }
        public int TotalSlots => totalSlots;
        public int OccupiedCount => occupiedSlots.Count;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                tierMaterial = meshRenderer.material;
                normalColor = tierMaterial.color;
            }

            Generate20Slots();
        }

        private void Update()
        {
            if (xrayHighlightObj != null && xrayHighlightObj.activeSelf)
            {
                // Smooth breathing pulse (Sine wave blinking between 15% and 85% opacity)
                float pulse = (Mathf.Sin(Time.time * 4.5f) + 1.0f) * 0.5f;
                float alpha = Mathf.Lerp(0.15f, 0.85f, pulse);

                if (sharedXRayMaterial != null)
                {
                    Color pulseBlue = new Color(0.1f, 0.65f, 1.0f, alpha);
                    sharedXRayMaterial.SetColor("_Color", pulseBlue);
                    sharedXRayMaterial.SetColor("_BaseColor", pulseBlue);
                    sharedXRayMaterial.color = pulseBlue;
                }
            }
        }

        public bool IsItemAllowed(CleanableItem item)
        {
            if (item == null) return false;
            return IsItemKeyAllowed(item.ItemKey);
        }

        public bool IsItemKeyAllowed(string itemKey)
        {
            if (string.IsNullOrEmpty(itemKey)) return false;
            return string.Equals(allowedItemKey, itemKey, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(allowedItemName, itemKey, System.StringComparison.OrdinalIgnoreCase);
        }

        public bool HasAvailableSlot()
        {
            return GetNextAvailableSlotIndex() != -1;
        }

        public int GetNextAvailableSlotIndex()
        {
            for (int i = 0; i < totalSlots; i++)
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

            if (slotTransforms == null || slotTransforms.Count == 0)
            {
                Generate20Slots();
            }

            Transform targetSlot = slotTransforms[slotIdx];
            occupiedSlots[slotIdx] = item;

            item.PlaceOnShelf(targetSlot);
            SetHighlight(false);

            if (CleanMarket.Player.PlayerProgressManager.Instance != null)
            {
                CleanMarket.Player.PlayerProgressManager.Instance.RecordItemOrganized();
            }

            CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
            CleanMarket.Save.GameSaveManager.Instance?.SaveGame();

            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.PlayItemSuccess();

            return true;
        }

        public int GetOccupiedSlotIndex(CleanableItem item)
        {
            if (item == null || occupiedSlots == null) return -1;
            foreach (var pair in occupiedSlots)
            {
                if (pair.Value == item) return pair.Key;
            }
            return -1;
        }

        public bool LoadPlacedItem(CleanableItem item, int slotIdx)
        {
            if (item == null) return false;
            if (slotTransforms == null || slotTransforms.Count == 0) Generate20Slots();
            if (slotIdx < 0 || slotIdx >= totalSlots) return false;

            Transform targetSlot = slotTransforms[slotIdx];
            occupiedSlots[slotIdx] = item;
            item.PlaceOnShelf(targetSlot);
            SetHighlight(false);
            return true;
        }

        public void SetHighlight(bool isHighlighted, bool isValidCategory = true)
        {
            if (tierMaterial != null)
            {
                tierMaterial.color = isHighlighted ? (isValidCategory ? highlightValidColor : highlightInvalidColor) : normalColor;
            }
        }

        public void SetXRayHighlight(bool active)
        {
            if (xrayHighlightObj == null)
            {
                CreateXRayHighlightObj();
            }

            if (xrayHighlightObj != null)
            {
                if (active)
                {
                    xrayHighlightObj.transform.position = transform.position;
                    xrayHighlightObj.transform.rotation = transform.rotation;
                }
                xrayHighlightObj.SetActive(active);
            }
        }

        private void CreateXRayHighlightObj()
        {
            if (xrayHighlightObj != null) return;

            xrayHighlightObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            xrayHighlightObj.name = "XRayWallPiercingHighlight";
            xrayHighlightObj.layer = 2; // Set to Ignore Raycast layer so it never blocks raycasts!
            
            // Parent to unscaled shelf root (MarketShelf_X) so localScale is not squished by tier board's scale
            Transform shelfRoot = transform.parent != null ? transform.parent : transform;
            xrayHighlightObj.transform.SetParent(shelfRoot, false);
            xrayHighlightObj.transform.position = transform.position;
            xrayHighlightObj.transform.rotation = transform.rotation;
            xrayHighlightObj.transform.localScale = new Vector3(widthMeters, 0.06f, 0.68f); // Sleek 6cm highlight pad sitting flush on shelf surface!

            Collider col = xrayHighlightObj.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }

            if (sharedXRayMaterial == null)
            {
                Shader guiShader = Shader.Find("GUI/Text Shader");
                if (guiShader == null) guiShader = Shader.Find("Sprites/Default");
                if (guiShader == null) guiShader = Shader.Find("Universal Render Pipeline/Unlit");

                sharedXRayMaterial = new Material(guiShader);
                // Render Queue = Overlay (5000) for 100% reliable wall piercing!
                sharedXRayMaterial.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Overlay + 1000;
                sharedXRayMaterial.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
                sharedXRayMaterial.SetInt("_ZWrite", 0);
                
                Color softTranslucentBlue = new Color(0.1f, 0.65f, 1.0f, 0.5f);
                sharedXRayMaterial.SetColor("_Color", softTranslucentBlue);
                sharedXRayMaterial.SetColor("_BaseColor", softTranslucentBlue);
                sharedXRayMaterial.color = softTranslucentBlue;
            }

            MeshRenderer rend = xrayHighlightObj.GetComponent<MeshRenderer>();
            if (rend != null)
            {
                rend.sharedMaterial = sharedXRayMaterial;
            }

            xrayHighlightObj.SetActive(false);
        }

        public static void SetGlobalXRayHighlight(string itemKey, bool active)
        {
            bool isGuideEnabled = PlayerPrefs.GetInt("EnableShelfGuide", 1) == 1;

            StorageShelfTier[] allTiers = Object.FindObjectsByType<StorageShelfTier>(FindObjectsSortMode.None);
            foreach (var tier in allTiers)
            {
                if (tier == null) continue;
                if (isGuideEnabled && active && !string.IsNullOrEmpty(itemKey) && tier.IsItemKeyAllowed(itemKey) && tier.HasAvailableSlot())
                {
                    tier.SetXRayHighlight(true);
                }
                else
                {
                    tier.SetXRayHighlight(false);
                }
            }
        }

        public void SetupProductIndicator(GameObject samplePrefab = null)
        {
            // Destroy existing indicators on this tier if any
            ShelfProductIndicator[] existingInds = GetComponentsInChildren<ShelfProductIndicator>(true);
            foreach (var oldInd in existingInds)
            {
                if (oldInd != null) DestroyImmediate(oldInd.gameObject);
            }
            indicator = null;

            Transform shelfRoot = transform.parent != null ? transform.parent : transform;

            GameObject indObj = new GameObject("ShelfProductIndicator");
            indObj.transform.SetParent(shelfRoot, false);
            indicator = indObj.AddComponent<ShelfProductIndicator>();

            indicator.SetupIndicator(allowedItemKey, AllowedItemName, transform, samplePrefab);
        }

        private void Generate20Slots()
        {
            slotTransforms.Clear();

            Transform shelfRoot = transform.parent != null ? transform.parent : transform;
            string groupName = $"{name}_SlotsGroup";

            // Destroy old slot group on shelf root if any
            Transform oldGroupOnRoot = shelfRoot.Find(groupName);
            if (oldGroupOnRoot != null)
            {
                if (Application.isPlaying) Destroy(oldGroupOnRoot.gameObject);
                else DestroyImmediate(oldGroupOnRoot.gameObject);
            }

            // Destroy old stray slot group on tier board if any
            Transform oldGroupOnTier = transform.Find("SlotsGroup");
            if (oldGroupOnTier != null)
            {
                if (Application.isPlaying) Destroy(oldGroupOnTier.gameObject);
                else DestroyImmediate(oldGroupOnTier.gameObject);
            }

            GameObject slotGroup = new GameObject(groupName);
            slotGroup.transform.SetParent(shelfRoot, false);
            slotGroup.transform.localPosition = Vector3.zero;
            slotGroup.transform.localRotation = Quaternion.identity;
            slotGroup.transform.localScale = Vector3.one;

            // Generate 20 slots inside 5.0m width & 0.7m depth relative to unscaled shelf root space
            int cols = 10;
            int rows = 2;
            float startLocalX = -2.2f;
            float spacingLocalX = 4.4f / (cols - 1);
            float[] zRows = new float[] { -0.175f, 0.175f };

            float boardTopY = transform.localPosition.y + 0.05f;

            int slotIndex = 0;
            for (int c = 0; c < cols; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    if (slotIndex >= totalSlots) break;

                    GameObject slotObj = new GameObject($"Slot_{slotIndex}");
                    slotObj.transform.SetParent(slotGroup.transform, false);

                    Vector3 slotLocalToShelf = new Vector3(startLocalX + c * spacingLocalX, boardTopY, zRows[r]);
                    slotObj.transform.localPosition = slotLocalToShelf;
                    slotObj.transform.localRotation = Quaternion.identity;
                    slotObj.transform.localScale = Vector3.one;

                    slotTransforms.Add(slotObj.transform);
                    slotIndex++;
                }
            }
        }

        public static StorageShelfTier FindNearestMatchingTier(CleanableItem item, float radius)
        {
            if (item == null || radius <= 0f) return null;

            StorageShelfTier[] allTiers = Object.FindObjectsByType<StorageShelfTier>(FindObjectsSortMode.None);
            StorageShelfTier bestTier = null;
            float minDistance = float.MaxValue;

            Vector3 itemPos = item.transform.position;

            foreach (var tier in allTiers)
            {
                if (tier == null || !tier.HasAvailableSlot() || !tier.IsItemAllowed(item)) continue;

                Vector3 shelfTargetPos;
                Collider shelfCollider = tier.GetComponentInParent<Collider>();

                if (shelfCollider != null)
                {
                    shelfTargetPos = shelfCollider.ClosestPoint(itemPos);
                }
                else if (tier.transform.parent != null)
                {
                    shelfTargetPos = tier.transform.parent.position;
                }
                else
                {
                    shelfTargetPos = tier.transform.position;
                }

                float dist = Vector3.Distance(itemPos, shelfTargetPos);

                if (dist <= radius && dist < minDistance)
                {
                    minDistance = dist;
                    bestTier = tier;
                }
            }

            return bestTier;
        }
    }
}
