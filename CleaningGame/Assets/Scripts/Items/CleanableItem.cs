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
        private Coroutine magnetFlyCheckCoroutine;

        // Item Beacon Pillar System (Q Key Feature)
        private GameObject beaconObj;
        private bool isBeaconActive = false;
        private static bool globalBeaconActive = false;
        private static Material sharedBeaconMaterial;

        public string ItemName
        {
            get
            {
                if (CleanMarket.UI.LocalizationManager.Instance != null)
                {
                    return CleanMarket.UI.LocalizationManager.GetLocalizedItemName(itemKey, itemName);
                }
                return itemName;
            }
        }
        public string ItemKey => itemKey;
        public string ItemCategory => itemCategory;
        public string LocalizedCategory
        {
            get
            {
                if (CleanMarket.UI.LocalizationManager.Instance != null)
                {
                    return CleanMarket.UI.LocalizationManager.GetLocalizedCategory(itemCategory, itemCategory);
                }
                return itemCategory;
            }
        }
        public Color NormalColor => normalColor;
        public bool IsHeld => isHeld;
        public bool IsPlacedOnShelf => isPlacedOnShelf;
        public bool IsBeaconActive => isBeaconActive;
        public static bool IsGlobalBeaconActive => globalBeaconActive;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            col = GetComponent<Collider>();
            itemRenderer = GetComponentInChildren<Renderer>();
            transform.localScale *= 1.5f;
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

            // If global beacon search was active when spawned, activate beacon!
            if (globalBeaconActive && !isPlacedOnShelf && !isHeld)
            {
                SetBeaconActive(true);
            }
        }

        private void Update()
        {
            if (isBeaconActive && beaconObj != null && beaconObj.activeSelf)
            {
                // Smooth sine wave pulse (blinking between 20% and 85% alpha)
                float pulse = (Mathf.Sin(Time.time * 5.0f) + 1.0f) * 0.5f;
                float alpha = Mathf.Lerp(0.2f, 0.85f, pulse);

                if (sharedBeaconMaterial != null)
                {
                    Color cyanPulse = new Color(0.1f, 0.85f, 1.0f, alpha);
                    sharedBeaconMaterial.SetColor("_Color", cyanPulse);
                    sharedBeaconMaterial.SetColor("_BaseColor", cyanPulse);
                    sharedBeaconMaterial.color = cyanPulse;
                }
            }
        }

        private void LateUpdate()
        {
            if (isHeld && transform.parent != null)
            {
                // Lock rigidly to hand position with zero movement, sway, or drift
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
            }
        }

        public void SetBeaconActive(bool active)
        {
            if (isPlacedOnShelf || isHeld)
            {
                active = false;
            }

            isBeaconActive = active;

            if (active)
            {
                if (beaconObj == null || beaconObj.name != "ItemMeshOverlayGlow")
                {
                    if (beaconObj != null)
                    {
                        if (Application.isPlaying) Destroy(beaconObj);
                        else DestroyImmediate(beaconObj);
                    }
                    CreateBeaconObj();
                }

                if (beaconObj != null)
                {
                    beaconObj.SetActive(true);
                }

                if (itemRenderer != null && itemRenderer.material != null)
                {
                    itemRenderer.material.EnableKeyword("_EMISSION");
                    itemRenderer.material.SetColor("_EmissionColor", new Color(0.1f, 0.45f, 0.65f));
                }
            }
            else
            {
                if (beaconObj != null)
                {
                    beaconObj.SetActive(false);
                }

                if (itemRenderer != null && itemRenderer.material != null && !isHeld)
                {
                    itemRenderer.material.DisableKeyword("_EMISSION");
                    itemRenderer.material.SetColor("_EmissionColor", Color.black);
                }
            }
        }

        private void CreateBeaconObj()
        {
            if (beaconObj != null && beaconObj.name == "ItemMeshOverlayGlow") return;

            // Destroy any leftover cylinder beam children
            Transform oldCyl = transform.Find("ItemBeaconBeam");
            if (oldCyl != null)
            {
                if (Application.isPlaying) Destroy(oldCyl.gameObject);
                else DestroyImmediate(oldCyl.gameObject);
            }

            if (sharedBeaconMaterial == null)
            {
                Shader guiShader = Shader.Find("GUI/Text Shader");
                if (guiShader == null) guiShader = Shader.Find("Sprites/Default");
                if (guiShader == null) guiShader = Shader.Find("Universal Render Pipeline/Unlit");

                sharedBeaconMaterial = new Material(guiShader);
                // Render Queue = Overlay (5000) with ZTest Always for 100% reliable wall-piercing mesh glow!
                sharedBeaconMaterial.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Overlay + 1000;
                sharedBeaconMaterial.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
                sharedBeaconMaterial.SetInt("_ZWrite", 0);

                Color softCyanGlow = new Color(0.1f, 0.85f, 1.0f, 0.6f);
                sharedBeaconMaterial.SetColor("_Color", softCyanGlow);
                sharedBeaconMaterial.SetColor("_BaseColor", softCyanGlow);
                sharedBeaconMaterial.color = softCyanGlow;
            }

            beaconObj = new GameObject("ItemMeshOverlayGlow");
            beaconObj.layer = 2; // Ignore Raycast layer so player raycast is never blocked!

            beaconObj.transform.SetParent(transform, false);
            beaconObj.transform.localPosition = Vector3.zero;
            beaconObj.transform.localRotation = Quaternion.identity;
            beaconObj.transform.localScale = Vector3.one;

            // Duplicate MeshFilters to match exact 3D item geometry
            MeshFilter[] sourceFilters = GetComponentsInChildren<MeshFilter>(true);
            foreach (var filter in sourceFilters)
            {
                if (filter == null || filter.sharedMesh == null) continue;
                if (filter.transform.IsChildOf(beaconObj.transform)) continue;

                GameObject subGlow;
                if (sourceFilters.Length == 1 && filter.gameObject == gameObject)
                {
                    // Single mesh on root object -> apply directly to beaconObj
                    subGlow = beaconObj;
                }
                else
                {
                    subGlow = new GameObject($"Glow_{filter.gameObject.name}");
                    subGlow.layer = 2;
                    subGlow.transform.SetParent(beaconObj.transform, false);

                    if (filter.gameObject == gameObject)
                    {
                        subGlow.transform.localPosition = Vector3.zero;
                        subGlow.transform.localRotation = Quaternion.identity;
                        subGlow.transform.localScale = Vector3.one;
                    }
                    else
                    {
                        subGlow.transform.position = filter.transform.position;
                        subGlow.transform.rotation = filter.transform.rotation;
                        subGlow.transform.SetParent(beaconObj.transform, true);
                    }
                }

                MeshFilter mf = subGlow.GetComponent<MeshFilter>();
                if (mf == null) mf = subGlow.AddComponent<MeshFilter>();
                mf.sharedMesh = filter.sharedMesh;

                MeshRenderer mr = subGlow.GetComponent<MeshRenderer>();
                if (mr == null) mr = subGlow.AddComponent<MeshRenderer>();
                int subMeshCount = filter.sharedMesh.subMeshCount;
                Material[] glowMats = new Material[subMeshCount];
                for (int i = 0; i < subMeshCount; i++) glowMats[i] = sharedBeaconMaterial;
                mr.sharedMaterials = glowMats;
            }
        }

        public static bool ToggleGlobalItemBeacons()
        {
            globalBeaconActive = !globalBeaconActive;
            SetGlobalItemBeacons(globalBeaconActive);
            return globalBeaconActive;
        }

        public static void SetGlobalItemBeacons(bool active)
        {
            globalBeaconActive = active;
            CleanableItem[] allItems = Object.FindObjectsByType<CleanableItem>(FindObjectsSortMode.None);
            foreach (var item in allItems)
            {
                if (item == null) continue;
                if (!item.IsPlacedOnShelf && !item.IsHeld)
                {
                    item.SetBeaconActive(active);
                }
                else
                {
                    item.SetBeaconActive(false);
                }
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
            else if (!isBeaconActive)
            {
                itemRenderer.material.DisableKeyword("_EMISSION");
                itemRenderer.material.SetColor("_EmissionColor", Color.black);
            }
        }

        public void PickUp(Transform targetParent)
        {
            if (isPlacedOnShelf) return;

            SetBeaconActive(false); // Disable beacon beam when picked up!

            if (magnetFlyCheckCoroutine != null)
            {
                StopCoroutine(magnetFlyCheckCoroutine);
                magnetFlyCheckCoroutine = null;
            }

            if (placementCoroutine != null)
            {
                StopCoroutine(placementCoroutine);
                placementCoroutine = null;
            }

            isHeld = true;
            holdTarget = targetParent;
            if (targetParent != null)
            {
                transform.SetParent(targetParent);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
            }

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
            if (magnetFlyCheckCoroutine != null)
            {
                StopCoroutine(magnetFlyCheckCoroutine);
                magnetFlyCheckCoroutine = null;
            }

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

            // Start mid-air magnet attraction check as the item flies towards shelves
            magnetFlyCheckCoroutine = StartCoroutine(CheckMagnetAttractionWhileFlyingCoroutine());
        }

        private IEnumerator CheckMagnetAttractionWhileFlyingCoroutine()
        {
            float maxFlyDuration = 5.0f; // 5-second grace period for magnet attraction after throwing
            float elapsed = 0f;

            while (elapsed < maxFlyDuration && !isHeld && !isPlacedOnShelf)
            {
                elapsed += Time.deltaTime;

                float magnetRadius = CleanMarket.Player.PlayerUpgradeManager.Instance != null 
                    ? CleanMarket.Player.PlayerUpgradeManager.Instance.MagnetRadius 
                    : 0.0f;

                if (magnetRadius > 0f)
                {
                    StorageShelfTier nearestTier = StorageShelfTier.FindNearestMatchingTier(this, magnetRadius);
                    if (nearestTier != null && nearestTier.HasAvailableSlot() && nearestTier.IsItemAllowed(this))
                    {
                        if (nearestTier.TryPlaceItem(this))
                        {
                            Debug.Log($"🧲 Mid-air Magnet Sucked item {ItemName} into shelf {nearestTier.AllowedItemName}!");
                            magnetFlyCheckCoroutine = null;
                            yield break;
                        }
                    }
                }

                yield return null;
            }

            magnetFlyCheckCoroutine = null;
        }

        public void PlaceOnShelf(Transform shelfSlotTransform)
        {
            isHeld = false;
            isPlacedOnShelf = true;
            holdTarget = null;

            if (magnetFlyCheckCoroutine != null)
            {
                StopCoroutine(magnetFlyCheckCoroutine);
                magnetFlyCheckCoroutine = null;
            }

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
