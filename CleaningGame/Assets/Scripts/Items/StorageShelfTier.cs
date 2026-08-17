using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CleanMarket.Items
{
    [RequireComponent(typeof(BoxCollider))]
    public class StorageShelfTier : MonoBehaviour
    {
        [Header("Tier Settings")]
        [SerializeField] private string tierName = "선반 단 (Tier)";
        [SerializeField] private string allowedCategory = "Box"; // Allowed item category for this tier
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

        public string TierName => tierName;
        public string AllowedCategory => allowedCategory;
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

        private void Generate20Slots()
        {
            slotTransforms.Clear();

            // Destroy old slot group if any
            Transform oldGroup = transform.Find("SlotsGroup");
            if (oldGroup != null) DestroyImmediate(oldGroup.gameObject);

            GameObject slotGroup = new GameObject("SlotsGroup");
            // Parent to top-level shelf root if possible to avoid non-uniform parent scale
            Transform parentHolder = transform.parent != null ? transform.parent : transform;
            slotGroup.transform.SetParent(parentHolder, true);

            // Generate 20 slots inside the 5.0m width & 0.7m depth bounds
            int cols = 10;
            int rows = 2;
            float startX = -(widthMeters * 0.5f) + 0.3f;
            float spacingX = (widthMeters - 0.6f) / (cols - 1);
            float[] zRows = new float[] { -0.16f, 0.16f };

            // Base height right on top of board surface
            Vector3 boardPos = transform.position;
            float boardTopY = boardPos.y + 0.14f;

            int slotIndex = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (slotIndex >= totalSlots) break;

                    GameObject slotObj = new GameObject($"Slot_{slotIndex}");
                    slotObj.transform.SetParent(slotGroup.transform, false);

                    float x = boardPos.x + (startX + c * spacingX);
                    float z = boardPos.z + zRows[r];
                    slotObj.transform.position = new Vector3(x, boardTopY, z);
                    slotObj.transform.rotation = transform.rotation;
                    slotObj.transform.localScale = Vector3.one;

                    slotTransforms.Add(slotObj.transform);
                    slotIndex++;
                }
            }
        }
    }
}
