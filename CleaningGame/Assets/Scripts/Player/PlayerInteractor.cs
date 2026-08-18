using System.Collections.Generic;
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
        [SerializeField] private float defaultThrowForce = 5.0f;

        private Camera mainCamera;
        private CleanableItem targetItem;
        private StorageShelfTier targetTier;
        private CashierCounter targetCashier;

        // Multi-Item LIFO Stack
        private Stack<CleanableItem> itemStack = new Stack<CleanableItem>();

        public CleanableItem CurrentHeldItem => itemStack.Count > 0 ? itemStack.Peek() : null;
        public int CurrentHeldCount => itemStack.Count;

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

            CleanableItem topItem = CurrentHeldItem;
            int maxCapacity = PlayerUpgradeManager.Instance != null ? PlayerUpgradeManager.Instance.MaxCarryCapacity : 1;

            if (topItem == null)
            {
                CheckForInteractables();

                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (targetCashier != null)
                    {
                        targetCashier.OpenUpgradeWindow();
                    }
                    else if (targetItem != null)
                    {
                        PickUpItem(targetItem);
                    }
                }
            }
            else
            {
                // If capacity allows picking up more items, still check for stray items or cashier counter
                if (itemStack.Count < maxCapacity)
                {
                    CheckForInteractablesOrShelf();
                }
                else
                {
                    CheckForTierPlacement();
                }

                // Handle E Key interaction for Cashier Counter or Picking up extra item
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (targetCashier != null)
                    {
                        targetCashier.OpenUpgradeWindow();
                        return;
                    }
                    else if (targetItem != null && itemStack.Count < maxCapacity)
                    {
                        PickUpItem(targetItem);
                        return;
                    }
                    else
                    {
                        // Drop top item
                        DropItem(Vector3.zero);
                        return;
                    }
                }

                if (targetTier != null)
                {
                    bool isValidCategory = targetTier.IsItemAllowed(topItem);

                    if (isValidCategory)
                    {
                        if (InGameHUD.Instance != null)
                        {
                            string stackTag = maxCapacity > 1 ? $" [{itemStack.Count}/{maxCapacity}]" : "";
                            InGameHUD.Instance.SetPrompt(LocalizationManager.GetText("prompt_place_shelf", targetTier.AllowedItemName, targetTier.OccupiedCount, targetTier.TotalSlots, topItem.ItemName, stackTag), true);
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            if (targetTier.TryPlaceItem(topItem))
                            {
                                itemStack.Pop();
                                ClearTarget();

                                if (itemStack.Count > 0)
                                {
                                    CleanableItem newTop = itemStack.Peek();
                                    newTop.gameObject.SetActive(true);
                                    newTop.PickUp(holdPosition);
                                    StorageShelfTier.SetGlobalXRayHighlight(newTop.ItemKey, true);
                                }
                                else
                                {
                                    StorageShelfTier.SetGlobalXRayHighlight(null, false);
                                    if (InGameHUD.Instance != null) InGameHUD.Instance.HidePrompt();
                                }
                            }
                        }
                    }
                    else
                    {
                        // Mismatched item for this tier
                        if (InGameHUD.Instance != null)
                        {
                            InGameHUD.Instance.SetPrompt(LocalizationManager.GetText("prompt_invalid_shelf", targetTier.AllowedItemName), false);
                        }
                    }
                }
                else
                {
                    if (targetCashier == null && targetItem == null && InGameHUD.Instance != null)
                    {
                        string stackTag = maxCapacity > 1 ? $" [{itemStack.Count}/{maxCapacity}]" : "";
                        InGameHUD.Instance.SetPrompt(LocalizationManager.GetText("prompt_drop_throw", topItem.ItemName, stackTag), true);
                    }

                    if (Input.GetMouseButtonDown(0))
                    {
                        float currentThrowForce = PlayerUpgradeManager.Instance != null ? PlayerUpgradeManager.Instance.ThrowPower : defaultThrowForce;
                        Vector3 force = mainCamera.transform.forward * currentThrowForce;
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
                // Check Cashier Counter first
                CashierCounter cashier = hit.collider.GetComponentInParent<CashierCounter>();
                if (cashier != null)
                {
                    if (targetCashier != cashier)
                    {
                        ClearTarget();
                        targetCashier = cashier;
                    }

                    if (InGameHUD.Instance != null)
                    {
                        InGameHUD.Instance.SetPrompt(LocalizationManager.GetText("cashier_prompt", cashier.CounterName), true);
                    }
                    return;
                }

                // Check Cleanable Item
                CleanableItem item = hit.collider.GetComponentInParent<CleanableItem>();
                if (item != null && !item.IsPlacedOnShelf && !item.IsHeld)
                {
                    if (targetItem != item)
                    {
                        ClearTarget();
                        targetItem = item;
                        targetItem.SetHighlight(true);
                    }

                    if (InGameHUD.Instance != null)
                    {
                        InGameHUD.Instance.SetPrompt(LocalizationManager.GetText("prompt_pickup", targetItem.ItemName), true);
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

        private void CheckForInteractablesOrShelf()
        {
            Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer, QueryTriggerInteraction.Ignore))
            {
                // 1. Check Cashier Counter
                CashierCounter cashier = hit.collider.GetComponentInParent<CashierCounter>();
                if (cashier != null)
                {
                    if (targetCashier != cashier)
                    {
                        ClearTarget();
                        targetCashier = cashier;
                    }

                    if (InGameHUD.Instance != null)
                    {
                        InGameHUD.Instance.SetPrompt(LocalizationManager.GetText("cashier_prompt", cashier.CounterName), true);
                    }
                    return;
                }

                // 2. Check Shelf Tier
                StorageShelfTier tier = hit.collider.GetComponentInParent<StorageShelfTier>();
                CleanableItem topItem = CurrentHeldItem;
                if (tier != null && tier.HasAvailableSlot() && topItem != null)
                {
                    bool isValid = tier.IsItemAllowed(topItem);
                    if (targetTier != tier)
                    {
                        ClearTarget();
                        targetTier = tier;
                        targetTier.SetHighlight(true, isValid);
                    }
                    return;
                }

                // 3. Check Stray Item for Multi-Item Pick Up
                CleanableItem item = hit.collider.GetComponentInParent<CleanableItem>();
                if (item != null && !item.IsPlacedOnShelf && !item.IsHeld)
                {
                    if (targetItem != item)
                    {
                        ClearTarget();
                        targetItem = item;
                        targetItem.SetHighlight(true);
                    }

                    int maxCapacity = PlayerUpgradeManager.Instance != null ? PlayerUpgradeManager.Instance.MaxCarryCapacity : 1;
                    if (InGameHUD.Instance != null)
                    {
                        InGameHUD.Instance.SetPrompt(LocalizationManager.GetText("prompt_pickup_extra", item.ItemName, itemStack.Count, maxCapacity), true);
                    }
                    return;
                }
            }

            ClearTarget();
        }

        private void CheckForTierPlacement()
        {
            Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer, QueryTriggerInteraction.Ignore))
            {
                StorageShelfTier tier = hit.collider.GetComponentInParent<StorageShelfTier>();
                CleanableItem topItem = CurrentHeldItem;
                if (tier != null && tier.HasAvailableSlot() && topItem != null)
                {
                    bool isValid = tier.IsItemAllowed(topItem);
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

            targetCashier = null;
        }

        private void PickUpItem(CleanableItem item)
        {
            if (item.IsPlacedOnShelf || item.IsHeld) return;

            int maxCapacity = PlayerUpgradeManager.Instance != null ? PlayerUpgradeManager.Instance.MaxCarryCapacity : 1;
            if (itemStack.Count >= maxCapacity) return;

            // Hide previous top item
            if (itemStack.Count > 0)
            {
                CleanableItem prevTop = itemStack.Peek();
                if (prevTop != null)
                {
                    prevTop.gameObject.SetActive(false);
                }
            }

            // Push new item to LIFO stack
            itemStack.Push(item);
            item.gameObject.SetActive(true);
            item.PickUp(holdPosition);

            ClearTarget();

            // Trigger X-Ray Wall-Piercing Highlight on destination shelf tiers across supermarket
            StorageShelfTier.SetGlobalXRayHighlight(item.ItemKey, true);
        }

        private void DropItem(Vector3 throwVec)
        {
            if (itemStack.Count == 0) return;

            CleanableItem droppedItem = itemStack.Pop();
            droppedItem.gameObject.SetActive(true);

            float magnetRadius = PlayerUpgradeManager.Instance != null ? PlayerUpgradeManager.Instance.MagnetRadius : 0.0f;
            bool suckedIntoShelf = false;

            // 🧲 Shelf Magnet Attraction Feature: Thrown/Dropped item near matching shelf tier gets sucked into slot!
            if (throwVec != Vector3.zero && magnetRadius > 0f)
            {
                StorageShelfTier nearestTier = FindNearestMatchingShelfTier(droppedItem, magnetRadius);
                if (nearestTier != null && nearestTier.TryPlaceItem(droppedItem))
                {
                    suckedIntoShelf = true;
                    Debug.Log($"🧲 Magnet Sucked item {droppedItem.ItemName} into shelf {nearestTier.AllowedItemName}!");
                }
            }

            if (!suckedIntoShelf)
            {
                droppedItem.Drop(throwVec);
            }

            ClearTarget();

            // Reveal previous item underneath in LIFO stack
            if (itemStack.Count > 0)
            {
                CleanableItem newTop = itemStack.Peek();
                newTop.gameObject.SetActive(true);
                newTop.PickUp(holdPosition);
                StorageShelfTier.SetGlobalXRayHighlight(newTop.ItemKey, true);
            }
            else
            {
                StorageShelfTier.SetGlobalXRayHighlight(null, false);
                if (InGameHUD.Instance != null) InGameHUD.Instance.HidePrompt();
            }
        }

        private StorageShelfTier FindNearestMatchingShelfTier(CleanableItem item, float radius)
        {
            if (item == null || radius <= 0f) return null;

            StorageShelfTier[] allTiers = Object.FindObjectsByType<StorageShelfTier>(FindObjectsSortMode.None);
            StorageShelfTier bestTier = null;
            float minDistance = float.MaxValue;

            Vector3 origin = transform.position;

            foreach (var tier in allTiers)
            {
                if (tier == null || !tier.HasAvailableSlot() || !tier.IsItemAllowed(item)) continue;

                float dist = Vector3.Distance(origin, tier.transform.position);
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
