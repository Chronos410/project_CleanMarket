using UnityEngine;
using CleanMarket.UI;

namespace CleanMarket.Items
{
    public class ShelfProductIndicator : MonoBehaviour
    {
        [Header("Indicator Setup")]
        [SerializeField] private string targetItemKey = "Box";
        [SerializeField] private string itemDisplayName = "종이 상자";

        private GameObject tagBackingCard;
        private GameObject sampleModelObj;
        private TMPro.TextMeshPro tagTmpText;

        private void OnEnable()
        {
            CleanMarket.UI.LocalizationManager.OnLanguageChanged += RefreshText;
        }

        private void OnDisable()
        {
            CleanMarket.UI.LocalizationManager.OnLanguageChanged -= RefreshText;
        }

        public void RefreshText()
        {
            if (tagTmpText != null)
            {
                string locName = CleanMarket.UI.LocalizationManager.GetLocalizedItemName(targetItemKey, itemDisplayName);
                tagTmpText.text = locName;
            }
        }

        public void SetupIndicator(string itemKey, string displayName, Transform tierTransform, GameObject sourcePrefab = null)
        {
            targetItemKey = itemKey;
            itemDisplayName = displayName;

            CreateVisualTag(tierTransform, sourcePrefab);
        }

        private void CreateVisualTag(Transform tierTransform, GameObject sourcePrefab)
        {
            // Clear previous tag children
            foreach (Transform child in transform)
            {
                SafeDestroy(child.gameObject);
            }

            // Position directly on front-left edge of the SPECIFIC tier board (unscaled transform point)
            Vector3 tagWorldPos = tierTransform != null ? tierTransform.TransformPoint(new Vector3(-0.44f, 1.2f, -0.51f)) : transform.position;
            transform.position = tagWorldPos;
            transform.rotation = tierTransform != null ? tierTransform.rotation : Quaternion.identity;
            transform.localScale = Vector3.one;

            // 1. Tag Backing Card Plate (Restored with exact user-adjusted Cola tag layout)
            tagBackingCard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tagBackingCard.name = "TagBackingCard";
            tagBackingCard.transform.SetParent(transform, false);
            tagBackingCard.transform.localPosition = new Vector3(0f, 0.107f, 0f);
            tagBackingCard.transform.localRotation = Quaternion.identity; // 0 degree tilt angle
            tagBackingCard.transform.localScale = new Vector3(0.35f, 0.5159f, 0.03f); // 35cm x 51.6cm tag card

            MeshRenderer cardRenderer = tagBackingCard.GetComponent<MeshRenderer>();
            if (cardRenderer != null)
            {
                cardRenderer.sharedMaterial = GetOrCreateCardMaterial();
            }

            // Remove collider from backing card
            Collider cardCol = tagBackingCard.GetComponent<Collider>();
            if (cardCol != null) SafeDestroy(cardCol);

            // 3D Text Label for localized item name
            GameObject textObj = new GameObject("TagText");
            textObj.transform.SetParent(tagBackingCard.transform, false);
            textObj.transform.localPosition = new Vector3(0f, 0.42f, -0.6f);
            textObj.transform.localRotation = Quaternion.identity;
            textObj.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);

            tagTmpText = textObj.AddComponent<TMPro.TextMeshPro>();
            tagTmpText.ApplyNotoSansFont();
            tagTmpText.fontSize = 4f;
            tagTmpText.alignment = TMPro.TextAlignmentOptions.Center;
            tagTmpText.color = new Color(0.12f, 0.12f, 0.22f);
            RefreshText();

            // Try dynamic asset load if sourcePrefab is null
            if (sourcePrefab == null && !string.IsNullOrEmpty(targetItemKey))
            {
#if UNITY_EDITOR
                sourcePrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/CleanableItems/{targetItemKey}.prefab");
#endif
            }

            // 2. 3D Sample Display Model (Only created if valid 3D model exists - NO fallback model cube!)
            if (sourcePrefab != null)
            {
                GameObject sampleHolder = new GameObject("Sample3DModel");
                sampleHolder.transform.SetParent(transform, false);
                sampleHolder.transform.localPosition = new Vector3(0f, 0.02f, -0.06f);
                sampleHolder.transform.localRotation = Quaternion.identity;
                sampleHolder.transform.localScale = Vector3.one;

                sampleModelObj = Instantiate(sourcePrefab, sampleHolder.transform, false);
                sampleModelObj.transform.localPosition = Vector3.zero;
                sampleModelObj.transform.localRotation = Quaternion.Euler(0, 20f, 0); // Slight 3D angle

                // Normalize scale to ~0.27m height (upright sample size, 50% larger)
                Renderer rend = sampleModelObj.GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    Vector3 size = rend.bounds.size;
                    float maxDim = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
                    if (maxDim > 0.001f)
                    {
                        float scaleFactor = 0.27f / maxDim;
                        sampleModelObj.transform.localScale = Vector3.one * scaleFactor;
                    }
                }
                else
                {
                    sampleModelObj.transform.localScale = new Vector3(0.27f, 0.27f, 0.27f);
                }

                // Immediately disable and strip physics/interactive components so sample display NEVER falls
                foreach (var script in sampleModelObj.GetComponentsInChildren<CleanableItem>())
                {
                    script.enabled = false;
                    SafeDestroy(script);
                }
                foreach (var r in sampleModelObj.GetComponentsInChildren<Rigidbody>())
                {
                    r.isKinematic = true;
                    r.useGravity = false;
                    SafeDestroy(r);
                }
                foreach (var c in sampleModelObj.GetComponentsInChildren<Collider>())
                {
                    c.enabled = false;
                    SafeDestroy(c);
                }
            }
        }

        private static Shader GetUniversalShader()
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Simple Lit");
            if (s == null) s = Shader.Find("Standard");
            return s;
        }

        private static Material cardMat;
        private Material GetOrCreateCardMaterial()
        {
            if (cardMat == null)
            {
                cardMat = new Material(GetUniversalShader());
                cardMat.color = new Color(0.98f, 0.95f, 0.88f); // Soft warm cream card
            }
            return cardMat;
        }

        private void SafeDestroy(Object obj)
        {
            if (obj == null) return;
            DestroyImmediate(obj);
        }
    }
}
