using UnityEngine;
using CleanMarket.Items;
using CleanMarket.UI;

namespace CleanMarket.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Raycast Interaction Settings")]
        [SerializeField] private float interactDistance = 3.0f;
        [SerializeField] private LayerMask interactLayer = ~0; // All layers by default
        [SerializeField] private Transform holdPosition;
        [SerializeField] private float throwForce = 5.0f;

        private Camera mainCamera;
        private CleanableItem targetItem;
        private StorageShelf targetShelf;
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
                CheckForShelfPlacement();

                if (targetShelf != null)
                {
                    bool isValidCategory = targetShelf.IsItemAllowed(heldItem);

                    if (isValidCategory)
                    {
                        if (InGameHUD.Instance != null)
                        {
                            InGameHUD.Instance.SetPrompt($"[마우스 좌클릭] 선반에 진열하기  /  [E] 내려놓기\n({heldItem.ItemName})", true);
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            if (targetShelf.TryPlaceItem(heldItem))
                            {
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
                        // Mismatched item category
                        if (InGameHUD.Instance != null)
                        {
                            InGameHUD.Instance.SetPrompt($"⚠️ [{targetShelf.AllowedCategory}] 전용 선반입니다! (진열 불가)", false);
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
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer))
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
                        InGameHUD.Instance.SetPrompt($"[E] 상자 줍기 ({targetItem.ItemName})", true);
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

        private void CheckForShelfPlacement()
        {
            Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer))
            {
                StorageShelf shelf = hit.collider.GetComponentInParent<StorageShelf>();
                if (shelf != null && shelf.HasAvailableSlot())
                {
                    bool isValid = shelf.IsItemAllowed(heldItem);
                    if (targetShelf != shelf)
                    {
                        ClearTarget();
                        targetShelf = shelf;
                        targetShelf.SetHighlight(true, isValid);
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

            if (targetShelf != null)
            {
                targetShelf.SetHighlight(false);
                targetShelf = null;
            }
        }

        private void PickUpItem(CleanableItem item)
        {
            if (item.IsPlacedOnShelf) return; // Prevent picking up placed items

            heldItem = item;
            heldItem.PickUp(holdPosition);
            ClearTarget();
        }

        private void DropItem(Vector3 throwVec)
        {
            if (heldItem != null)
            {
                heldItem.Drop(throwVec);
                heldItem = null;
                ClearTarget();
                if (InGameHUD.Instance != null) InGameHUD.Instance.HidePrompt();
            }
        }
    }
}
