using UnityEditor;
using UnityEngine;
using CleanMarket.Items;

namespace CleanMarket.EditorTools
{
    public class ItemPrefabGenerator
    {
        [MenuItem("CleanMarket/Generate LowPoly Item Prefabs")]
        public static void GenerateAllPrefabs()
        {
            string outputDir = "Assets/Prefabs/CleanableItems";
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }
            if (!AssetDatabase.IsValidFolder(outputDir))
            {
                AssetDatabase.CreateFolder("Assets/Prefabs", "CleanableItems");
            }

            // 30 Product Item Definitions from LowPolyInterior and LowPolyFoodPackFREE
            var itemsToBuild = new (string sourcePath, string key, string name, string cat, Color color)[]
            {
                // Beverages
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Cola.prefab", "Cola", "콜라 (Cola)", "Beverage", new Color(0.85f, 0.15f, 0.15f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Bottle.prefab", "Bottle", "생수병 (Water Bottle)", "Beverage", new Color(0.3f, 0.7f, 1.0f)),
                ("Assets/LowPolyFoodPackFREE/Prefab/SM_Milk_1.1.prefab", "Milk", "우유 (Milk)", "Beverage", new Color(0.95f, 0.95f, 1.0f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/CoffeeCup.prefab", "CoffeeCup", "커피잔 (Coffee Cup)", "Beverage", new Color(0.45f, 0.3f, 0.2f)),

                // Bakery
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Bread.prefab", "Bread", "식빵 (Bread)", "Bakery", new Color(0.9f, 0.75f, 0.45f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Donut_01.prefab", "Donut", "도넛 (Donut)", "Bakery", new Color(0.98f, 0.6f, 0.8f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Burger.prefab", "Burger", "햄버거 (Burger)", "Bakery", new Color(0.8f, 0.5f, 0.2f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Cake.prefab", "Cake", "조각 케이크 (Cake)", "Bakery", new Color(0.95f, 0.7f, 0.75f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Cupcake.prefab", "Cupcake", "컵케이크 (Cupcake)", "Bakery", new Color(0.9f, 0.6f, 0.7f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Cookie_01.prefab", "Cookie", "쿠키 (Cookie)", "Bakery", new Color(0.85f, 0.6f, 0.35f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Sandwich.prefab", "Sandwich", "샌드위치 (Sandwich)", "Bakery", new Color(0.8f, 0.75f, 0.4f)),
                ("Assets/LowPolyFoodPackFREE/Prefab/SM_Pie_2.prefab", "Pie", "파이 (Pie)", "Bakery", new Color(0.88f, 0.65f, 0.3f)),

                // Snacks & Food
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Chocolate.prefab", "Chocolate", "초콜릿 (Chocolate)", "Snack", new Color(0.35f, 0.2f, 0.15f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Cheese.prefab", "Cheese", "치즈 (Cheese)", "Snack", new Color(1.0f, 0.85f, 0.2f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Pizza_01.prefab", "Pizza", "피자 (Pizza)", "Snack", new Color(0.95f, 0.5f, 0.2f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Ketchup.prefab", "Ketchup", "케첩 (Ketchup)", "Snack", new Color(0.85f, 0.1f, 0.1f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Mustard.prefab", "Mustard", "머스타드 (Mustard)", "Snack", new Color(0.95f, 0.8f, 0.1f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Sausage.prefab", "Sausage", "소세지 (Sausage)", "Snack", new Color(0.75f, 0.3f, 0.25f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Steak_01.prefab", "Steak", "스테이크 (Steak)", "Snack", new Color(0.55f, 0.25f, 0.2f)),
                ("Assets/LowPolyFoodPackFREE/Prefab/SM_Candy_3.prefab", "Candy", "막대사탕 (Candy)", "Snack", new Color(0.98f, 0.4f, 0.6f)),
                ("Assets/LowPolyFoodPackFREE/Prefab/SM_Yogurt_2.4.prefab", "Yogurt", "요거트 (Yogurt)", "Snack", new Color(0.95f, 0.95f, 1.0f)),

                // Fruits & Vegetables
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Apple.prefab", "Apple", "사과 (Apple)", "Fruit", new Color(0.95f, 0.2f, 0.2f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Banana.prefab", "Banana", "바나나 (Banana)", "Fruit", new Color(1.0f, 0.9f, 0.2f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Orange.prefab", "Orange", "오렌지 (Orange)", "Fruit", new Color(1.0f, 0.55f, 0.1f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Watermelon_01.prefab", "Watermelon", "수박 (Watermelon)", "Fruit", new Color(0.2f, 0.65f, 0.3f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Carrot.prefab", "Carrot", "당근 (Carrot)", "Fruit", new Color(0.98f, 0.5f, 0.1f)),
                ("Assets/LowPolyInterior/Prefabs/KitchenObjects/Potato.prefab", "Potato", "감자 (Potato)", "Fruit", new Color(0.75f, 0.6f, 0.4f)),
                ("Assets/LowPolyFoodPackFREE/Prefab/SM_Tomato_1.1.prefab", "Tomato", "토마토 (Tomato)", "Fruit", new Color(0.9f, 0.2f, 0.15f)),
                ("Assets/LowPolyFoodPackFREE/Prefab/SM_Pear_1.1.prefab", "Pear", "서양배 (Pear)", "Fruit", new Color(0.7f, 0.85f, 0.3f)),

                // Box
                ("Assets/Prefabs/CleanableItems/Box.prefab", "Box", "종이 상자 (Box)", "Box", new Color(0.82f, 0.64f, 0.46f))
            };

            int count = 0;
            foreach (var itemDef in itemsToBuild)
            {
                GameObject sourceModel = AssetDatabase.LoadAssetAtPath<GameObject>(itemDef.sourcePath);
                GameObject itemInstance = null;
                if (sourceModel != null)
                {
                    itemInstance = Object.Instantiate(sourceModel);
                }
                else if (itemDef.key == "Box")
                {
                    itemInstance = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    itemInstance.transform.localScale = new Vector3(0.5f, 0.4f, 0.5f);
                }
                else
                {
                    Debug.LogWarning($"Source model not found at path: {itemDef.sourcePath}");
                    continue;
                }
                itemInstance.name = itemDef.key;

                // 1. Remove all old broken/non-convex MeshColliders
                Collider[] oldCols = itemInstance.GetComponentsInChildren<Collider>(true);
                foreach (var c in oldCols) Object.DestroyImmediate(c);

                // 2. Normalize mesh scale to fit ~0.25m bounding box
                Renderer[] rends = itemInstance.GetComponentsInChildren<Renderer>();
                if (rends != null && rends.Length > 0)
                {
                    Bounds bounds = rends[0].bounds;
                    for (int i = 1; i < rends.Length; i++) bounds.Encapsulate(rends[i].bounds);

                    float maxDim = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
                    if (maxDim > 0.001f)
                    {
                        float scaleFactor = 0.25f / maxDim;
                        itemInstance.transform.localScale = itemInstance.transform.localScale * scaleFactor;
                    }
                }
                else
                {
                    itemInstance.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
                }

                // 3. Add clean BoxCollider based on fresh renderer bounds
                BoxCollider boxCol = itemInstance.AddComponent<BoxCollider>();
                rends = itemInstance.GetComponentsInChildren<Renderer>();
                if (rends != null && rends.Length > 0)
                {
                    Bounds localBounds = itemInstance.transform.InverseTransformBounds(rends[0].bounds);
                    for (int i = 1; i < rends.Length; i++)
                    {
                        localBounds.Encapsulate(itemInstance.transform.InverseTransformBounds(rends[i].bounds));
                    }
                    boxCol.center = localBounds.center;
                    boxCol.size = localBounds.size;
                }

                // 4. Setup Rigidbody with Continuous Collision Detection
                Rigidbody rb = itemInstance.GetComponent<Rigidbody>();
                if (rb == null) rb = itemInstance.AddComponent<Rigidbody>();
                rb.mass = 0.8f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

                // 5. Attach CleanableItem
                CleanableItem itemComp = itemInstance.GetComponent<CleanableItem>();
                if (itemComp == null) itemComp = itemInstance.AddComponent<CleanableItem>();

                SerializedObject serObj = new SerializedObject(itemComp);
                serObj.FindProperty("itemName").stringValue = itemDef.name;
                serObj.FindProperty("itemKey").stringValue = itemDef.key;
                serObj.FindProperty("itemCategory").stringValue = itemDef.cat;
                serObj.FindProperty("normalColor").colorValue = itemDef.color;
                serObj.ApplyModifiedProperties();

                // Save Prefab
                string savePath = $"{outputDir}/{itemDef.key}.prefab";
                PrefabUtility.SaveAsPrefabAsset(itemInstance, savePath);
                Object.DestroyImmediate(itemInstance);

                count++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Successfully generated {count} CleanableItem low-poly prefabs with solid BoxColliders and Continuous Rigidbody Physics!");
        }
    }

    public static class TransformExtensions
    {
        public static Bounds InverseTransformBounds(this Transform transform, Bounds worldBounds)
        {
            Vector3 center = transform.InverseTransformPoint(worldBounds.center);
            Vector3 extents = worldBounds.extents;
            Vector3 worldX = transform.InverseTransformVector(new Vector3(extents.x, 0, 0));
            Vector3 worldY = transform.InverseTransformVector(new Vector3(0, extents.y, 0));
            Vector3 worldZ = transform.InverseTransformVector(new Vector3(0, 0, extents.z));
            Vector3 size = new Vector3(
                Mathf.Abs(worldX.x) + Mathf.Abs(worldY.x) + Mathf.Abs(worldZ.x),
                Mathf.Abs(worldX.y) + Mathf.Abs(worldY.y) + Mathf.Abs(worldZ.y),
                Mathf.Abs(worldX.z) + Mathf.Abs(worldY.z) + Mathf.Abs(worldZ.z)
            ) * 2f;
            return new Bounds(center, size);
        }
    }
}
