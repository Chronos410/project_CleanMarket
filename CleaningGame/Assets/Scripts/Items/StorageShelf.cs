using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

        private MeshRenderer meshRenderer;
        private Material shelfMaterial;
        private Color normalColor = Color.white;

        // Tracks items placed in each slot index
        private Dictionary<int, CleanableItem> occupiedSlots = new Dictionary<int, CleanableItem>();

        public string ShelfName => shelfName;
        public string AllowedCategory => allowedCategory;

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
