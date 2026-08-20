using System.Collections.Generic;
using UnityEngine;

namespace CleanMarket.Items
{
    [RequireComponent(typeof(BoxCollider))]
    public class ItemScatterSpawner : MonoBehaviour
    {
        public static ItemScatterSpawner Instance { get; private set; }
        private Dictionary<string, GameObject> prefabLookupMap = new Dictionary<string, GameObject>(System.StringComparer.OrdinalIgnoreCase);

        [Header("Spawn Zone (BoxCollider)")]
        [Tooltip("Primary BoxCollider for visual spawn zone editing in Scene View")]
        [SerializeField] private BoxCollider primarySpawnZone;

        [Tooltip("Optional list of multiple BoxColliders for multi-zone spawning")]
        [SerializeField] private List<BoxCollider> spawnZones = new List<BoxCollider>();

        [Header("Item Pool Settings")]
        [SerializeField] private List<GameObject> itemPrefabs = new List<GameObject>();
        [SerializeField] private int quantityPerItemType = 20; // 20 of each item type
        [SerializeField] private bool autoSpawnOnStart = false;

        [Header("Clustering Settings (Pure Random Organic Piles)")]
        [Tooltip("Number of random cluster focal points across spawn zones")]
        [SerializeField] private int clusterCount = 12;
        [Tooltip("Max radial dispersion distance from cluster center")]
        [SerializeField] private float maxClusterRadius = 3.2f;

        [Tooltip("Percentage of items (0.0 ~ 1.0) that scatter individually into empty open spaces as stray items")]
        [Range(0.0f, 0.4f)]
        [SerializeField] private float strayItemRatio = 0.15f; // 15% stray items scattered in open spaces

        private void Reset()
        {
            SetupDefaultBoxCollider();
        }

        private void Awake()
        {
            Instance = this;
            SetupDefaultBoxCollider();
            BuildPrefabLookupMap();
        }

        private void SetupDefaultBoxCollider()
        {
            // Set ItemScatterSpawner GameObject to Layer 2 (Ignore Raycast) so it never blocks player interaction raycasts!
            gameObject.layer = 2;

            if (primarySpawnZone == null)
            {
                primarySpawnZone = GetComponent<BoxCollider>();
            }

            if (primarySpawnZone == null)
            {
                primarySpawnZone = gameObject.AddComponent<BoxCollider>();
            }

            if (primarySpawnZone != null)
            {
                primarySpawnZone.gameObject.layer = 2;
                primarySpawnZone.isTrigger = true;
                if (primarySpawnZone.size == Vector3.one)
                {
                    primarySpawnZone.center = new Vector3(0f, 0.4f, 2.5f);
                    primarySpawnZone.size = new Vector3(40.0f, 1.0f, 18.0f);
                }
            }
        }

        public List<BoxCollider> GetActiveSpawnZones()
        {
            List<BoxCollider> activeList = new List<BoxCollider>();
            if (spawnZones != null)
            {
                foreach (var col in spawnZones)
                {
                    if (col != null && col.enabled) activeList.Add(col);
                }
            }

            if (activeList.Count == 0)
            {
                if (primarySpawnZone == null) primarySpawnZone = GetComponent<BoxCollider>();
                if (primarySpawnZone != null && primarySpawnZone.enabled)
                {
                    activeList.Add(primarySpawnZone);
                }
            }

            return activeList;
        }

        public void BuildPrefabLookupMap()
        {
            prefabLookupMap.Clear();
            if (itemPrefabs != null)
            {
                foreach (var prefab in itemPrefabs)
                {
                    if (prefab == null) continue;
                    CleanableItem itemComp = prefab.GetComponent<CleanableItem>();
                    if (itemComp != null && !string.IsNullOrEmpty(itemComp.ItemKey))
                    {
                        prefabLookupMap[itemComp.ItemKey] = prefab;
                    }
                }
            }
        }

        public GameObject GetItemPrefab(string itemKey)
        {
            if (string.IsNullOrEmpty(itemKey)) return null;
            if (prefabLookupMap == null || prefabLookupMap.Count == 0) BuildPrefabLookupMap();

            if (prefabLookupMap.TryGetValue(itemKey, out var prefab))
            {
                return prefab;
            }
            return null;
        }

        private void Start()
        {
            bool isContinueGame = CleanMarket.Save.GameSaveManager.ShouldAutoLoadOnSceneLoad && CleanMarket.Save.GameSaveManager.HasSaveFile;

            if (isContinueGame)
            {
                Debug.Log("⏩ [Continue Game] Skipping chaotic item spawner. Restoring exact saved world state...");
                CleanMarket.Save.GameSaveManager.ShouldAutoLoadOnSceneLoad = false;
                CleanMarket.Save.GameSaveManager.EnsureInstanceExists();
                CleanMarket.Save.GameSaveManager.Instance?.LoadGame();
            }
            else
            {
                if (autoSpawnOnStart)
                {
                    Debug.Log("🎲 [New Game] Spawning chaotic item mess...");
                    SpawnChaoticMess();
                }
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

            List<BoxCollider> activeZones = GetActiveSpawnZones();
            if (activeZones.Count == 0)
            {
                Debug.LogWarning("No active BoxCollider spawn zone found on ItemScatterSpawner!");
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

            // 3. Generate random cluster focal points across active spawn zones
            List<Vector3> clusterCenters = new List<Vector3>();
            int numClusters = Mathf.Max(1, clusterCount);
            for (int c = 0; c < numClusters; c++)
            {
                BoxCollider zone = activeZones[Random.Range(0, activeZones.Count)];
                float rx = Random.Range(-zone.size.x * 0.42f, zone.size.x * 0.42f);
                float rz = Random.Range(-zone.size.z * 0.42f, zone.size.z * 0.42f);
                Vector3 localPoint = zone.center + new Vector3(rx, 0f, rz);
                clusterCenters.Add(zone.transform.TransformPoint(localPoint));
            }

            // 4. Scatter items using Hybrid Clustered + Stray Open Space Distribution
            int count = 0;
            int strayCount = 0;
            int clusterItemCount = 0;

            foreach (var prefab in spawnPool)
            {
                bool isStray = (Random.value < strayItemRatio);
                Vector3 finalSpawnPos = Vector3.zero;
                bool foundFloor = false;

                if (isStray)
                {
                    // Stray Item Mode: Pick uniform random point across BoxCollider empty spaces
                    strayCount++;
                    BoxCollider zone = activeZones[Random.Range(0, activeZones.Count)];
                    for (int attempt = 0; attempt < 30; attempt++)
                    {
                        float rx = Random.Range(-zone.size.x * 0.5f, zone.size.x * 0.5f);
                        float rz = Random.Range(-zone.size.z * 0.5f, zone.size.z * 0.5f);
                        Vector3 localPoint = zone.center + new Vector3(rx, zone.size.y * 0.5f, rz);
                        Vector3 testRayOrigin = zone.transform.TransformPoint(localPoint);

                        if (Physics.Raycast(testRayOrigin, Vector3.down, out RaycastHit hit, 10.0f))
                        {
                            if (hit.collider != null && (hit.collider.name == "Floor" || hit.collider.name == "Ground" || hit.collider.name.StartsWith("Floor_")))
                            {
                                finalSpawnPos = hit.point + Vector3.up * 0.15f;
                                foundFloor = true;
                                break;
                            }
                        }
                    }

                    if (!foundFloor)
                    {
                        float rx = Random.Range(-zone.size.x * 0.5f, zone.size.x * 0.5f);
                        float rz = Random.Range(-zone.size.z * 0.5f, zone.size.z * 0.5f);
                        Vector3 localPoint = zone.center + new Vector3(rx, 0f, rz);
                        finalSpawnPos = zone.transform.TransformPoint(localPoint);
                        finalSpawnPos.y = 0.15f;
                    }
                }
                else
                {
                    // Clustered Pile Mode: Pick random cluster center + radial falloff
                    clusterItemCount++;
                    Vector3 chosenClusterCenter = clusterCenters[Random.Range(0, clusterCenters.Count)];
                    for (int attempt = 0; attempt < 30; attempt++)
                    {
                        float u = Random.value;
                        float dist = u * u * maxClusterRadius;
                        float angle = Random.Range(0f, Mathf.PI * 2f);

                        Vector3 offset = new Vector3(Mathf.Cos(angle) * dist, 0f, Mathf.Sin(angle) * dist);
                        Vector3 testRayOrigin = chosenClusterCenter + offset + Vector3.up * 4.0f;

                        if (Physics.Raycast(testRayOrigin, Vector3.down, out RaycastHit hit, 10.0f))
                        {
                            if (hit.collider != null && (hit.collider.name == "Floor" || hit.collider.name == "Ground" || hit.collider.name.StartsWith("Floor_")))
                            {
                                finalSpawnPos = hit.point + Vector3.up * 0.15f;
                                foundFloor = true;
                                break;
                            }
                        }
                    }

                    if (!foundFloor)
                    {
                        float u = Random.value;
                        float dist = u * maxClusterRadius;
                        float angle = Random.Range(0f, Mathf.PI * 2f);
                        Vector3 offset = new Vector3(Mathf.Cos(angle) * dist, 0f, Mathf.Sin(angle) * dist);
                        finalSpawnPos = chosenClusterCenter + offset;
                        finalSpawnPos.y = 0.15f;
                    }
                }

                Quaternion randRot = Quaternion.Euler(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f));

                GameObject spawnedObj = Instantiate(prefab, finalSpawnPos, randRot);
                spawnedObj.name = $"{prefab.name}_{count + 1}";

                Rigidbody rb = spawnedObj.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 randomTorque = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f));
                    rb.AddTorque(randomTorque, ForceMode.Impulse);
                }

                count++;
            }

            Debug.Log($"Successfully scattered {count} items! ({clusterItemCount} in {numClusters} piles + {strayCount} stray items in open spaces)");
        }

        private void OnDrawGizmosSelected()
        {
            List<BoxCollider> activeZones = GetActiveSpawnZones();
            foreach (var zone in activeZones)
            {
                if (zone == null) continue;
                Gizmos.matrix = zone.transform.localToWorldMatrix;
                Gizmos.color = new Color(0.2f, 0.9f, 0.9f, 0.35f);
                Gizmos.DrawCube(zone.center, zone.size);
                Gizmos.color = new Color(0.2f, 0.9f, 0.9f, 0.9f);
                Gizmos.DrawWireCube(zone.center, zone.size);
            }
        }
    }
}
