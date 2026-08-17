using UnityEngine;

namespace CleanMarket.Items
{
    [RequireComponent(typeof(Rigidbody))]
    public class CleanableItem : MonoBehaviour
    {
        [Header("Item Info")]
        [SerializeField] private string itemName = "종이 상자 (Box)";
        [SerializeField] private string itemKey = "Box"; // Specific item key identifier (e.g. Cola, Bottle, Milk, Apple)
        [SerializeField] private string itemCategory = "Box"; // Allowed shelf matching category

        [Header("Visual Feedback")]
        [SerializeField] private Color normalColor = new Color(0.82f, 0.64f, 0.46f); // Warm cardboard brown
        [SerializeField] private Color highlightColor = new Color(1.0f, 0.85f, 0.6f); // Bright golden highlight

        private Rigidbody rb;
        private Collider col;
        private MeshRenderer meshRenderer;
        private Material itemMaterial;
        private bool isHeld = false;
        private bool isPlacedOnShelf = false;
        private Transform holdTarget;
        private Vector3 initialScale;

        public string ItemName => itemName;
        public string ItemKey => string.IsNullOrEmpty(itemKey) ? itemCategory : itemKey;
        public string ItemCategory => itemCategory;
        public bool IsHeld => isHeld;
        public bool IsPlacedOnShelf => isPlacedOnShelf;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            }
            col = GetComponent<Collider>();
            meshRenderer = GetComponent<MeshRenderer>();

            initialScale = transform.localScale;

            if (meshRenderer != null)
            {
                itemMaterial = meshRenderer.material;
                if (itemMaterial.shader == null || itemMaterial.shader.name == "Hidden/InternalErrorShader" || itemMaterial.shader.name == "Standard")
                {
                    Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
                    if (urpShader != null) itemMaterial.shader = urpShader;
                }
                itemMaterial.color = normalColor;
            }
        }

        private void Update()
        {
            if (isHeld && holdTarget != null)
            {
                // Smoothly lerp towards hold target position
                transform.position = Vector3.Lerp(transform.position, holdTarget.position, Time.deltaTime * 20f);
                transform.rotation = Quaternion.Slerp(transform.rotation, holdTarget.rotation, Time.deltaTime * 20f);
            }
        }

        public void SetHighlight(bool isHighlighted)
        {
            if (isPlacedOnShelf) return;

            if (itemMaterial != null && !isHeld)
            {
                itemMaterial.color = isHighlighted ? highlightColor : normalColor;
            }
        }

        public void PickUp(Transform holdParent)
        {
            if (isPlacedOnShelf) return; // Prevent picking up placed items

            isHeld = true;
            holdTarget = holdParent;
            rb.isKinematic = true;
            col.enabled = false; // Disable collision while holding to prevent physics glitches
            SetHighlight(false);
        }

        public void Drop(Vector3 throwForce)
        {
            isHeld = false;
            holdTarget = null;
            rb.isKinematic = false;
            col.enabled = true;
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(throwForce, ForceMode.Impulse);
        }

        public void PlaceOnShelf(Transform slotTransform)
        {
            isHeld = false;
            isPlacedOnShelf = true;
            holdTarget = null;
            rb.isKinematic = true;
            col.enabled = true;
            SetHighlight(false);

            // Set parent preserving world scale & reset to exact initial scale
            transform.SetParent(slotTransform, true);
            transform.localScale = initialScale;

            StartCoroutine(AnimatePlacement(slotTransform));
        }

        private System.Collections.IEnumerator AnimatePlacement(Transform targetSlot)
        {
            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;
            Vector3 targetPos = targetSlot.position;
            Quaternion targetRot = targetSlot.rotation;

            float duration = 0.2f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.position = Vector3.Lerp(startPos, targetPos, t);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                transform.localScale = initialScale; // Guarantee scale remains untouched
                yield return null;
            }

            transform.position = targetPos;
            transform.rotation = targetRot;
            transform.localScale = initialScale;
        }
    }
}
