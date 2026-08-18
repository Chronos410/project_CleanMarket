using UnityEngine;
using CleanMarket.Items;
using CleanMarket.UI;

namespace CleanMarket.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Raycast Interaction Settings")]
        [SerializeField] private float interactDistance = 4.0f;
        [SerializeField] private LayerMask interactLayer = ~0; // All layers by default
        [SerializeField] private Transform holdPosition;
        [SerializeField] private float throwForce = 5.0f;

        private Camera mainCamera;
        private CleanableItem targetItem;
        private StorageShelfTier targetTier;
        private CleanableItem heldItem;

        private void Awake()
        {
            mainCamera = GetComponentInChildren<Camera>();
            if (mainCamera == null) mainCamera = Camera.main;

            if (holdPosition == null && mainCamera != null)
            {
                GameObject holdObj = new GameObject("HoldPosition");
                holdObj.transform.SetParent(mainCamera.transform);
                holdObj.transform.localPosition = new Vector3(0.4f, -0.3f, 1.2f); // Held in front right
                holdObj.transform.localRotation = Quaternion.identity;
                holdPosition = holdObj.transform;
            }
        }

        private void Update()
        {
            if (PlayerController.Instance != null && PlayerController.Instance.IsInputLocked)
            {
                ClearTarget();
                if (InGameHUD.Instance != null) InGameHUD.Instance.HidePrompt();
                return;
            }

            // Q Key: Toggle Item Beacon Highlight for all unplaced items across supermarket!
            if (Input.GetKeyDown(KeyCode.Q))
            {
                CleanableItem.ToggleGlobalItemBeacons();
            }

            if (heldItem == null)
            {
                CheckForInteractables();

                if (Input.GetKeyDown(KeyCode.E) && targetItem != null)
                {
                    PickUpItem(targetItem);
                }
            }
            else
            {
                CheckForTierPlacement();

                if (targetTier != null)
                {
                    bool isValidCategory = targetTier.IsItemAllowed(heldItem);

                    if (isValidCategory)
                    {
                        if (InGameHUD.Instance != null)
                        {
                            InGameHUD.Instance.SetPrompt($"[마우스 좌클릭] {targetTier.AllowedItemName} 진열대에 배치 ({targetTier.OccupiedCount}/{targetTier.TotalSlots})  /  [E] 내려놓기\n({heldItem.ItemName})", true);
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            if (targetTier.TryPlaceItem(heldItem))
                            {
                                StorageShelfTier.SetGlobalXRayHighlight(null, false);
                                heldItem = null;
                                ClearTarget();
                                if (InGameHUD.Instance != null) InGameHUD.Instance.HidePrompt();
                            }
                        }
                        else if (Input.GetKeyDown(KeyCode.E))
                        {
                            DropItem(Vector3.zero);
                        }
                    }
                    else
                    {
                        // Mismatched item for this tier
                        if (InGameHUD.Instance != null)
                        {
                            InGameHUD.Instance.SetPrompt($"⚠️ [{targetTier.AllowedItemName}] 전용 진열대입니다! (진열 불가)", false);
                        }

                        if (Input.GetKeyDown(KeyCode.E))
                        {
                            DropItem(Vector3.zero);
                        }
                    }
                }
                else
                {
                    if (InGameHUD.Instance != null)
                    {
                        InGameHUD.Instance.SetPrompt($"[마우스 좌클릭] 던지기  /  [E] 내려놓기\n({heldItem.ItemName})", true);
                    }

                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        DropItem(Vector3.zero);
                    }
                    else if (Input.GetMouseButtonDown(0))
                    {
                        Vector3 force = mainCamera.transform.forward * throwForce;
                        DropItem(force);
                    }
                }
            }
        }

        private void CheckForInteractables()
        {
            Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer, QueryTriggerInteraction.Ignore))
            {
                // Check for item (ignore if already placed on a shelf)
                CleanableItem item = hit.collider.GetComponentInParent<CleanableItem>();
                if (item != null && !item.IsPlacedOnShelf)
                {
                    if (targetItem != item)
                    {
                        ClearTarget();
                        targetItem = item;
                        targetItem.SetHighlight(true);
                    }

                    if (InGameHUD.Instance != null)
                    {
                        InGameHUD.Instance.SetPrompt($"[E] 아이템 줍기 ({targetItem.ItemName})", true);
                    }
                    return;
                }
            }

            ClearTarget();
            if (InGameHUD.Instance != null)
            {
                InGameHUD.Instance.HidePrompt();
            }
        }

        private void CheckForTierPlacement()
        {
            Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer, QueryTriggerInteraction.Ignore))
            {
                StorageShelfTier tier = hit.collider.GetComponentInParent<StorageShelfTier>();
                if (tier != null && tier.HasAvailableSlot())
                {
                    bool isValid = tier.IsItemAllowed(heldItem);
                    if (targetTier != tier)
                    {
                        ClearTarget();
                        targetTier = tier;
                        targetTier.SetHighlight(true, isValid);
                    }
                    return;
                }
            }

            ClearTarget();
        }

        private void ClearTarget()
        {
            if (targetItem != null)
            {
                targetItem.SetHighlight(false);
                targetItem = null;
            }

            if (targetTier != null)
            {
                targetTier.SetHighlight(false);
                targetTier = null;
            }
        }

        private void PickUpItem(CleanableItem item)
        {
            if (item.IsPlacedOnShelf) return; // Prevent picking up placed items

            heldItem = item;
            heldItem.PickUp(holdPosition);
            ClearTarget();

            // Trigger X-Ray Wall-Piercing Highlight on destination shelf tiers across supermarket
            StorageShelfTier.SetGlobalXRayHighlight(heldItem.ItemKey, true);
        }

        private void DropItem(Vector3 throwVec)
        {
            if (heldItem != null)
            {
                StorageShelfTier.SetGlobalXRayHighlight(null, false); // Turn off X-Ray highlight
                heldItem.Drop(throwVec);
                heldItem = null;
                ClearTarget();
                if (InGameHUD.Instance != null) InGameHUD.Instance.HidePrompt();
            }
        }
    }
}
