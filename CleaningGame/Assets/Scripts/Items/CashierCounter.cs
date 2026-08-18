using UnityEngine;
using CleanMarket.UI;

namespace CleanMarket.Items
{
    public class CashierCounter : MonoBehaviour
    {
        [Header("Cashier Interaction Settings")]
        [SerializeField] private string counterName = "계산대";

        public string CounterName => counterName;

        private void Awake()
        {
            // Set layer to Layer 9 or Layer 0 so player raycast can detect it
            if (gameObject.layer == 0)
            {
                gameObject.layer = 9; // CleanableItem / Interactable layer
            }

            // Ensure BoxCollider exists for interaction raycast
            if (GetComponent<Collider>() == null)
            {
                BoxCollider col = gameObject.AddComponent<BoxCollider>();
                col.size = new Vector3(2.5f, 1.2f, 1.2f);
            }
        }

        public void OpenUpgradeWindow()
        {
            UpgradeUI.EnsureInstanceExists();
            if (UpgradeUI.Instance != null)
            {
                UpgradeUI.Instance.OpenUI();
            }
        }
    }
}
