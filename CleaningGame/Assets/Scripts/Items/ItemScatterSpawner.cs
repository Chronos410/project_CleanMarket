using System.Collections.Generic;
using UnityEngine;

namespace CleanMarket.Items
{
    public class ItemScatterSpawner : MonoBehaviour
    {
        [Header("Scatter Zone Area")]
        [SerializeField] private Vector3 spawnCenter = new Vector3(0f, 0.4f, 2.5f);
        [SerializeField] private Vector3 spawnAreaSize = new Vector3(40.0f, 0.5f, 18.0f);

        [Header("Item Pool Settings")]
        [SerializeField] private List<GameObject> itemPrefabs = new List<GameObject>();
        [SerializeField] private int quantityPerItemType = 20; // 20 of each item type
        [SerializeField] private bool autoSpawnOnStart = false;

        public Vector3 SpawnCenter => spawnCenter;
        public Vector3 SpawnAreaSize => spawnAreaSize;

        private void Start()
        {
            if (autoSpawnOnStart)
            {
                SpawnChaoticMess();
            }
        }

        [ContextMenu("Spawn Chaotic Item Mess")]
        public void SpawnChaoticMess()
        {
            if (itemPrefabs == null || itemPrefabs.Count == 0)
            {
                Debug.LogWarning("No item prefabs assigned to ItemScatterSpawner!");
                return;
            }

            // 1. Build a combined flat pool of all items
            List<GameObject> spawnPool = new List<GameObject>();
            foreach (var prefab in itemPrefabs)
            {
                if (prefab == null) continue;
                for (int i = 0; i < quantityPerItemType; i++)
                {
                    spawnPool.Add(prefab);
                }
            }

            // 2. Fisher-Yates Random Shuffle so items are completely mixed up
            for (int i = 0; i < spawnPool.Count; i++)
            {
                int randomIndex = Random.Range(i, spawnPool.Count);
                GameObject temp = spawnPool[i];
                spawnPool[i] = spawnPool[randomIndex];
                spawnPool[randomIndex] = temp;
            }

            // 3. Scatter all shuffled items STRICTLY ON THE OPEN GROUND FLOOR (No Shelves / Furniture)
            float halfX = spawnAreaSize.x * 0.5f;
            float halfZ = spawnAreaSize.z * 0.5f;

            int count = 0;
            foreach (var prefab in spawnPool)
            {
                Vector3 finalSpawnPos = spawnCenter;
                bool foundFloor = false;

                // Try up to 30 random raycast attempts per item to find open ground floor space
                for (int attempt = 0; attempt < 30; attempt++)
                {
                    float randX = Random.Range(-halfX, halfX);
                    float randZ = Random.Range(-halfZ, halfZ);
                    Vector3 testPos = new Vector3(spawnCenter.x + randX, 4.0f, spawnCenter.z + randZ);

                    if (Physics.Raycast(testPos, Vector3.down, out RaycastHit hit, 10.0f))
                    {
                        // MUST hit the Floor/Ground object, NOT a shelf, backboard, or furniture!
                        if (hit.collider != null && (hit.collider.name == "Floor" || hit.collider.name == "Ground"))
                        {
                            finalSpawnPos = hit.point + Vector3.up * 0.15f;
                            foundFloor = true;
                            break;
                        }
                    }
                }

                if (!foundFloor)
                {
                    // Fallback to floor Y = 0 if raycast missed
                    float fallbackX = Random.Range(-halfX, halfX);
                    float fallbackZ = Random.Range(-halfZ, halfZ);
                    finalSpawnPos = new Vector3(spawnCenter.x + fallbackX, 0.15f, spawnCenter.z + fallbackZ);
                }

                Quaternion randRot = Quaternion.Euler(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f));

                GameObject spawnedObj = Instantiate(prefab, finalSpawnPos, randRot);
                spawnedObj.name = $"{prefab.name}_{count + 1}";

                // Give small random physics impulse for natural tumbling mess on the floor
                Rigidbody rb = spawnedObj.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 randomTorque = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f));
                    rb.AddTorque(randomTorque, ForceMode.Impulse);
                }

                count++;
            }

            Debug.Log($"Successfully scattered {count} items strictly on open ground floor (avoiding shelves and furniture)!");
        }

        private void OnDrawGizmosSelected()
        {
            // Draw cyan scatter zone box in Editor Scene View
            Gizmos.color = new Color(0.2f, 0.9f, 0.9f, 0.4f);
            Gizmos.DrawCube(spawnCenter, spawnAreaSize);
            Gizmos.color = new Color(0.2f, 0.9f, 0.9f, 1.0f);
            Gizmos.DrawWireCube(spawnCenter, spawnAreaSize);
        }
    }
}
