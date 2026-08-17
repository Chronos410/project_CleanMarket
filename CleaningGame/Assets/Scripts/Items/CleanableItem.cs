using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CleanMarket.Items
{
    public class CleanableItem : MonoBehaviour
    {
        [Header("Item Properties")]
        [SerializeField] private string itemName = "아이템";
        [SerializeField] private string itemKey = "Box"; // Key for matching with shelf (e.g. Cola, Bottle, Milk, Apple, Bread)
        [SerializeField] private string itemCategory = "General"; // Beverage, Bakery, Snack, Produce, Box
        [SerializeField] private Color normalColor = Color.white;

        private Rigidbody rb;
        private Collider col;
        private Renderer itemRenderer;
        private Vector3 initialScale;

        private bool isHeld = false;
        private bool isPlacedOnShelf = false;
        private Transform holdTarget;
        private Coroutine placementCoroutine;

        public string ItemName => itemName;
        public string ItemKey => itemKey;
        public string ItemCategory => itemCategory;
        public Color NormalColor => normalColor;
        public bool IsHeld => isHeld;
        public bool IsPlacedOnShelf => isPlacedOnShelf;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            col = GetComponent<Collider>();
            itemRenderer = GetComponentInChildren<Renderer>();
            initialScale = transform.localScale;

            // Set layer to Layer 9 ("CleanableItem") for player pass-through physics
            gameObject.layer = 9;

            // Configure ignore collision with Player collider (Layer 8)
            Collider playerCol = null;
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) playerCol = playerObj.GetComponent<Collider>();
            if (playerCol != null)
            {
                Collider[] itemCols = GetComponentsInChildren<Collider>(true);
                foreach (var c in itemCols)
                {
                    if (c != null) Physics.IgnoreCollision(c, playerCol, true);
                }
            }

            // Fix all sub-mesh material slots to eliminate purple/null materials
            Renderer[] allRends = GetComponentsInChildren<Renderer>(true);
            Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");

            foreach (var r in allRends)
            {
                if (r == null) continue;
                r.gameObject.layer = 9;
                Material[] mats = r.sharedMaterials;
                if (mats == null || mats.Length == 0) continue;

                bool modified = false;
                Material baseMat = mats[0];
                if (baseMat == null || baseMat.shader == null || baseMat.shader.name == "Hidden/InternalErrorShader")
                {
                    if (urpShader != null)
                    {
                        baseMat = new Material(urpShader);
                        baseMat.color = normalColor;
                        mats[0] = baseMat;
                        modified = true;
                    }
                }

                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null || mats[i].shader == null || mats[i].shader.name == "Hidden/InternalErrorShader" || mats[i].shader.name == "Standard")
                    {
                        mats[i] = baseMat;
                        modified = true;
                    }
                }

                if (modified)
                {
                    r.sharedMaterials = mats;
                }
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
            if (isPlacedOnShelf || itemRenderer == null || itemRenderer.material == null) return;

            if (isHighlighted)
            {
                itemRenderer.material.EnableKeyword("_EMISSION");
                itemRenderer.material.SetColor("_EmissionColor", new Color(0.2f, 0.2f, 0.1f));
            }
            else
            {
                itemRenderer.material.DisableKeyword("_EMISSION");
                itemRenderer.material.SetColor("_EmissionColor", Color.black);
            }
        }

        public void PickUp(Transform targetParent)
        {
            if (isPlacedOnShelf) return;

            if (placementCoroutine != null)
            {
                StopCoroutine(placementCoroutine);
                placementCoroutine = null;
            }

            isHeld = true;
            holdTarget = targetParent;

            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            if (col != null)
            {
                col.enabled = false;
            }
        }

        public void Drop(Vector3 throwForce)
        {
            if (placementCoroutine != null)
            {
                StopCoroutine(placementCoroutine);
                placementCoroutine = null;
            }

            isHeld = false;
            holdTarget = null;
            transform.SetParent(null);

            if (col != null)
            {
                col.enabled = true;
            }

            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.AddForce(throwForce, ForceMode.Impulse);
            }

            SetHighlight(false);
        }

        public void PlaceOnShelf(Transform shelfSlotTransform)
        {
            isHeld = false;
            isPlacedOnShelf = true;
            holdTarget = null;

            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            if (col != null)
            {
                col.enabled = false; // Temporarily disable collider while gliding
            }

            SetHighlight(false);

            if (placementCoroutine != null)
            {
                StopCoroutine(placementCoroutine);
            }
            placementCoroutine = StartCoroutine(AnimatePlacementCoroutine(shelfSlotTransform, 0.25f));
        }

        private IEnumerator AnimatePlacementCoroutine(Transform shelfSlotTransform, float duration)
        {
            transform.SetParent(shelfSlotTransform, true); // Preserve world position during parent attach

            Vector3 startLocalPos = transform.localPosition;
            Quaternion startLocalRot = transform.localRotation;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float smoothT = Mathf.SmoothStep(0f, 1f, t);

                transform.localPosition = Vector3.Lerp(startLocalPos, Vector3.zero, smoothT);
                transform.localRotation = Quaternion.Slerp(startLocalRot, Quaternion.identity, smoothT);

                yield return null;
            }

            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            if (col != null)
            {
                col.enabled = true;
            }
            placementCoroutine = null;
        }

        public void ResetScale()
        {
            transform.localScale = initialScale;
        }
    }
}
