using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using CleanMarket.Items;

namespace CleanMarket.EditorTools
{
    public class PaletteSwapFactory
    {
        public struct ProductVariant
        {
            public string baseKey;
            public string variantKey;
            public string variantName;
            public string category;
            public Color tintColor;
            public bool useTextureAtlas; // True if preserving sub-texture atlas, False if pure vibrant color tinting

            public ProductVariant(string baseKey, string variantKey, string variantName, string category, Color tintColor, bool useTextureAtlas = false)
            {
                this.baseKey = baseKey;
                this.variantKey = variantKey;
                this.variantName = variantName;
                this.category = category;
                this.tintColor = tintColor;
                this.useTextureAtlas = useTextureAtlas;
            }
        }

        [MenuItem("CleanMarket/Generate Palette Swap Variants (100+ Items)")]
        public static void GenerateAllPaletteVariants()
        {
            string outputDir = "Assets/Prefabs/CleanableItems";
            string matDir = "Assets/Materials/GeneratedVariants";

            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }
            if (!AssetDatabase.IsValidFolder(outputDir))
            {
                AssetDatabase.CreateFolder("Assets/Prefabs", "CleanableItems");
            }

            if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            {
                AssetDatabase.CreateFolder("Assets", "Materials");
            }
            if (!AssetDatabase.IsValidFolder(matDir))
            {
                AssetDatabase.CreateFolder("Assets/Materials", "GeneratedVariants");
            }

            Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
            if (urpShader == null) urpShader = Shader.Find("Standard");

            Texture tex01 = AssetDatabase.LoadAssetAtPath<Texture>("Assets/LowPolyInterior/Textures/Texture_01.png");
            Texture colorTex = AssetDatabase.LoadAssetAtPath<Texture>("Assets/LowPolyFoodPackFREE/Texture/Color.png");

            // DRAMATIC HIGH-CONTRAST PURE VIVID COLOR PALETTE DEFINITIONS (100 UNIQUE PRODUCT VARIETIES)
            List<ProductVariant> variants = new List<ProductVariant>()
            {
                // 1-15: Beverages & Dairy (15) - DRAMATIC PURE HIGH CONTRAST
                new ProductVariant("Milk", "Milk_White", "흰 우유", "Beverage", new Color(1.0f, 1.0f, 1.0f)),
                new ProductVariant("Milk", "Milk_Strawberry", "딸기 우유", "Beverage", new Color(1.0f, 0.15f, 0.55f)),   // Neon Strawberry Pink
                new ProductVariant("Milk", "Milk_Banana", "바나나 우유", "Beverage", new Color(1.0f, 0.95f, 0.05f)),  // Electric Yellow
                new ProductVariant("Milk", "Milk_Chocolate", "초코 우유", "Beverage", new Color(0.35f, 0.15f, 0.05f)),  // Deep Cocoa Brown
                new ProductVariant("Milk", "Milk_Melon", "메론 우유", "Beverage", new Color(0.1f, 0.95f, 0.35f)),   // Mint Melon Green

                new ProductVariant("Cola", "Cola_Red", "오리지널 콜라", "Beverage", new Color(1.0f, 0.02f, 0.02f)),   // Crimson Red
                new ProductVariant("Cola", "Cola_Zero", "제로 콜라", "Beverage", new Color(0.05f, 0.05f, 0.08f)),   // Obsidian Black
                new ProductVariant("Cola", "Cola_Lime", "라임 콜라", "Beverage", new Color(0.15f, 1.0f, 0.05f)),   // Neon Lime Green
                new ProductVariant("Cola", "Cola_Cherry", "체리 콜라", "Beverage", new Color(0.95f, 0.0f, 0.45f)),   // Deep Cherry Magenta

                new ProductVariant("Bottle", "Bottle_Blue", "플레인 생수", "Beverage", new Color(0.05f, 0.5f, 1.0f)), // Sapphire Ocean Blue
                new ProductVariant("Bottle", "Bottle_Sparkling", "탄산수", "Beverage", new Color(0.0f, 0.95f, 1.0f)), // Electric Cyan
                new ProductVariant("Bottle", "Bottle_Lemon", "레몬 에이드", "Beverage", new Color(1.0f, 0.95f, 0.0f)),// Sunshine Yellow

                new ProductVariant("CoffeeCup", "Coffee_Americano", "아메리카노", "Beverage", new Color(0.2f, 0.1f, 0.05f)), // Dark Espresso
                new ProductVariant("CoffeeCup", "Coffee_Latte", "카페 라떼", "Beverage", new Color(0.85f, 0.6f, 0.3f)),   // Rich Caramel Gold
                new ProductVariant("CoffeeCup", "Coffee_Matcha", "말차 라떼", "Beverage", new Color(0.2f, 0.8f, 0.15f)),   // Deep Matcha Green

                // 16-35: Bakery & Desserts (20) - DRAMATIC PURE HIGH CONTRAST
                new ProductVariant("Bread", "Bread_White", "우유 식빵", "Bakery", new Color(1.0f, 0.95f, 0.8f)),
                new ProductVariant("Bread", "Bread_Rye", "호밀 식빵", "Bakery", new Color(0.45f, 0.25f, 0.12f)),
                new ProductVariant("Bread", "Bread_Butter", "버터 식빵", "Bakery", new Color(1.0f, 0.85f, 0.1f)),

                new ProductVariant("Donut", "Donut_Glazed", "글레이즈드 도넛", "Bakery", new Color(0.95f, 0.68f, 0.2f)),
                new ProductVariant("Donut", "Donut_Choco", "초코 링 도넛", "Bakery", new Color(0.35f, 0.15f, 0.08f)),
                new ProductVariant("Donut", "Donut_Pink", "딸기 링 도넛", "Bakery", new Color(1.0f, 0.2f, 0.65f)),
                new ProductVariant("Donut", "Donut_Matcha", "녹차 링 도넛", "Bakery", new Color(0.25f, 0.9f, 0.2f)),

                new ProductVariant("Burger", "Burger_Classic", "클래식 버거", "Bakery", new Color(0.85f, 0.45f, 0.15f)),
                new ProductVariant("Burger", "Burger_Cheese", "치즈 버거", "Bakery", new Color(1.0f, 0.75f, 0.0f)),
                new ProductVariant("Burger", "Burger_Spicy", "스파이시 버거", "Bakery", new Color(0.95f, 0.1f, 0.1f)),

                new ProductVariant("Cake", "Cake_Strawberry", "딸기 케이크", "Bakery", new Color(1.0f, 0.35f, 0.55f)),
                new ProductVariant("Cake", "Cake_Choco", "초코 케이크", "Bakery", new Color(0.3f, 0.12f, 0.06f)),

                new ProductVariant("Cupcake", "Cupcake_Vanilla", "바닐라 컵케이크", "Bakery", new Color(1.0f, 0.95f, 0.6f)),
                new ProductVariant("Cupcake", "Cupcake_Pink", "딸기 컵케이크", "Bakery", new Color(1.0f, 0.15f, 0.75f)),

                new ProductVariant("Cookie", "Cookie_ChocoChip", "초코칩 쿠키", "Bakery", new Color(0.85f, 0.55f, 0.25f)),
                new ProductVariant("Cookie", "Cookie_Oatmeal", "오트밀 쿠키", "Bakery", new Color(0.65f, 0.55f, 0.35f)),

                new ProductVariant("Sandwich", "Sandwich_Ham", "햄 샌드위치", "Bakery", new Color(0.95f, 0.4f, 0.5f)),
                new ProductVariant("Sandwich", "Sandwich_Egg", "에그 샌드위치", "Bakery", new Color(1.0f, 0.9f, 0.1f)),

                new ProductVariant("Pie", "Pie_Apple", "애플 파이", "Bakery", new Color(0.95f, 0.55f, 0.15f)),
                new ProductVariant("Pie", "Pie_Berry", "블루베리 파이", "Bakery", new Color(0.45f, 0.15f, 0.75f)),

                // 36-60: Snacks & Prepared Foods (25) - DRAMATIC PURE HIGH CONTRAST
                new ProductVariant("Chocolate", "Choco_Dark", "다크 초콜릿", "Snack", new Color(0.2f, 0.08f, 0.05f)),
                new ProductVariant("Chocolate", "Choco_Milk", "밀크 초콜릿", "Snack", new Color(0.55f, 0.3f, 0.15f)),
                new ProductVariant("Chocolate", "Choco_White", "화이트 초콜릿", "Snack", new Color(0.98f, 0.95f, 0.85f)),

                new ProductVariant("Cheese", "Cheese_Cheddar", "체다 치즈", "Snack", new Color(1.0f, 0.45f, 0.0f)),
                new ProductVariant("Cheese", "Cheese_Swiss", "스위스 치즈", "Snack", new Color(1.0f, 0.95f, 0.0f)),
                new ProductVariant("Cheese", "Cheese_Mozzarella", "모짜렐라 치즈", "Snack", new Color(1.0f, 1.0f, 1.0f)),

                new ProductVariant("Pizza", "Pizza_Pepperoni", "페퍼로니 피자", "Snack", new Color(1.0f, 0.2f, 0.1f)),
                new ProductVariant("Pizza", "Pizza_Combo", "콤비네이션 피자", "Snack", new Color(0.9f, 0.6f, 0.15f)),

                new ProductVariant("Ketchup", "Ketchup_Red", "토마토 케첩", "Snack", new Color(0.95f, 0.02f, 0.02f)),
                new ProductVariant("Mustard", "Mustard_Yellow", "허니 머스타드", "Snack", new Color(1.0f, 0.9f, 0.0f)),

                new ProductVariant("Sausage", "Sausage_Pork", "훈제 소세지", "Snack", new Color(0.75f, 0.25f, 0.2f)),
                new ProductVariant("Sausage", "Sausage_Spicy", "매콤 소세지", "Snack", new Color(0.95f, 0.1f, 0.05f)),

                new ProductVariant("Steak", "Steak_Ribeye", "꽃등심 스테이크", "Snack", new Color(0.6f, 0.15f, 0.15f)),
                new ProductVariant("Steak", "Steak_Sirloin", "안심 스테이크", "Snack", new Color(0.4f, 0.1f, 0.1f)),

                new ProductVariant("Candy", "Candy_Red", "딸기 막대사탕", "Snack", new Color(1.0f, 0.05f, 0.2f)),
                new ProductVariant("Candy", "Candy_Blue", "소다 막대사탕", "Snack", new Color(0.05f, 0.45f, 1.0f)),
                new ProductVariant("Candy", "Candy_Yellow", "레몬 막대사탕", "Snack", new Color(1.0f, 0.95f, 0.0f)),
                new ProductVariant("Candy", "Candy_Green", "멜론 막대사탕", "Snack", new Color(0.0f, 0.95f, 0.2f)),

                new ProductVariant("Yogurt", "Yogurt_Plain", "플레인 요거트", "Snack", new Color(0.95f, 0.95f, 1.0f)),
                new ProductVariant("Yogurt", "Yogurt_Berry", "블루베리 요거트", "Snack", new Color(0.6f, 0.2f, 0.85f)),
                new ProductVariant("Yogurt", "Yogurt_Peach", "복숭아 요거트", "Snack", new Color(1.0f, 0.6f, 0.5f)),

                // 61-85: Fruits & Vegetables (25) - PURE UNMUDDIED HIGH CONTRAST (No texture darkening!)
                new ProductVariant("Apple", "Apple_Red", "부사 빨간 사과", "Fruit", new Color(1.0f, 0.0f, 0.05f)),      // PURE CRIMSON RED
                new ProductVariant("Apple", "Apple_Green", "아오리 청사과", "Fruit", new Color(0.1f, 1.0f, 0.05f)),    // PURE NEON LIME GREEN
                new ProductVariant("Apple", "Apple_Gold", "황금 사과", "Fruit", new Color(1.0f, 0.85f, 0.0f)),       // PURE SHINING GOLD

                new ProductVariant("Banana", "Banana_Yellow", "스위트 바나나", "Fruit", new Color(1.0f, 0.95f, 0.0f)),   // PURE SUNSHINE YELLOW
                new ProductVariant("Banana", "Banana_Green", "그린 바나나", "Fruit", new Color(0.2f, 0.9f, 0.05f)),    // PURE LIME GREEN

                new ProductVariant("Orange", "Orange_Juicy", "제주 감귤", "Fruit", new Color(1.0f, 0.45f, 0.0f)),     // PURE ORANGE
                new ProductVariant("Orange", "Orange_Blood", "자몽 오렌지", "Fruit", new Color(0.95f, 0.0f, 0.25f)),    // PURE BLOOD MAGENTA

                new ProductVariant("Watermelon", "Watermelon_Green", "고창 수박", "Fruit", new Color(0.0f, 0.75f, 0.15f)), // PURE FOREST GREEN
                new ProductVariant("Watermelon", "Watermelon_Yellow", "애플 수박", "Fruit", new Color(1.0f, 0.9f, 0.0f)), // PURE NEON YELLOW

                new ProductVariant("Carrot", "Carrot_Orange", "신선 당근", "Fruit", new Color(1.0f, 0.45f, 0.0f)),     // PURE ORANGE
                new ProductVariant("Carrot", "Carrot_Purple", "자색 당근", "Fruit", new Color(0.55f, 0.05f, 0.65f)),   // PURE PURPLE

                new ProductVariant("Potato", "Potato_Brown", "강원도 감자", "Fruit", new Color(0.75f, 0.5f, 0.25f)),    // PURE POTATO BROWN
                new ProductVariant("Potato", "Potato_Sweet", "꿀 고구마", "Fruit", new Color(0.75f, 0.1f, 0.55f)),     // PURE SWEET PURPLE YAM

                new ProductVariant("Tomato", "Tomato_Red", "완숙 토마토", "Fruit", new Color(1.0f, 0.05f, 0.05f)),    // PURE RUBY RED
                new ProductVariant("Tomato", "Tomato_Yellow", "방울 토마토", "Fruit", new Color(1.0f, 0.85f, 0.0f)),   // PURE CHERRY YELLOW

                new ProductVariant("Pear", "Pear_Green", "서양배", "Fruit", new Color(0.45f, 0.95f, 0.05f)),           // PURE NEON PEAR GREEN
                new ProductVariant("Pear", "Pear_Gold", "신고배", "Fruit", new Color(1.0f, 0.75f, 0.1f)),             // PURE GOLDEN PEAR

                // 86-100: Boxes & Logistics (15) - DRAMATIC PURE HIGH CONTRAST
                new ProductVariant("Box", "Box_Brown", "일반 택배 상자", "Box", new Color(0.75f, 0.48f, 0.25f)),
                new ProductVariant("Box", "Box_Fragile", "취급주의 흰상자", "Box", new Color(0.98f, 0.98f, 1.0f)),
                new ProductVariant("Box", "Box_Heavy", "대형 블랙 상자", "Box", new Color(0.12f, 0.12f, 0.15f)),
                new ProductVariant("Box", "Box_Red", "과일 포장 상자", "Box", new Color(0.95f, 0.08f, 0.08f)),
                new ProductVariant("Box", "Box_Blue", "전자제품 상자", "Box", new Color(0.08f, 0.4f, 0.95f)),
                new ProductVariant("Box", "Box_Green", "유기농 신선 상자", "Box", new Color(0.05f, 0.85f, 0.3f)),
                new ProductVariant("Box", "Box_Yellow", "선물용 옐로우 상자", "Box", new Color(1.0f, 0.9f, 0.0f)),
                new ProductVariant("Box", "Box_Purple", "프리미엄 퍼플 상자", "Box", new Color(0.55f, 0.08f, 0.85f)),
                new ProductVariant("Box", "Box_Orange", "물류 이동 상자", "Box", new Color(1.0f, 0.45f, 0.0f)),
                new ProductVariant("Box", "Box_Cyan", "냉동 보관 상자", "Box", new Color(0.0f, 0.95f, 0.95f)),
                new ProductVariant("Box", "Box_Gold", "VIP 골드 상자", "Box", new Color(1.0f, 0.82f, 0.0f)),
                new ProductVariant("Box", "Box_Silver", "실버 스페셜 상자", "Box", new Color(0.85f, 0.9f, 0.95f)),
                new ProductVariant("Box", "Box_Eco", "친환경 에코 상자", "Box", new Color(0.45f, 0.65f, 0.25f)),
                new ProductVariant("Box", "Box_Pink", "디저트 분홍 상자", "Box", new Color(1.0f, 0.3f, 0.65f)),
                new ProductVariant("Box", "Box_CleanMarket", "슈퍼마켓 시그니처 상자", "Box", new Color(0.05f, 0.95f, 0.75f))
            };

            int count = 0;
            foreach (var v in variants)
            {
                string sourcePath = $"Assets/Prefabs/CleanableItems/{v.baseKey}.prefab";
                GameObject basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
                if (basePrefab == null)
                {
                    Debug.LogWarning($"Base prefab not found for key: {v.baseKey}");
                    continue;
                }

                GameObject instance = Object.Instantiate(basePrefab);
                instance.name = v.variantKey;

                // 1. Create & Save Persistent Asset Material (.mat) to Disk
                string matPath = $"{matDir}/{v.variantKey}.mat";
                Material varMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (varMat == null)
                {
                    varMat = new Material(urpShader);
                    AssetDatabase.CreateAsset(varMat, matPath);
                }

                // Bind URP texture atlas or set to whiteTexture for 100% pure unmuddied vivid colors
                if (v.useTextureAtlas)
                {
                    Texture targetTex = v.baseKey.Contains("Milk") || v.baseKey.Contains("Pie") || v.baseKey.Contains("Candy") || v.baseKey.Contains("Yogurt") ? colorTex : tex01;
                    if (targetTex != null)
                    {
                        varMat.SetTexture("_BaseMap", targetTex);
                        varMat.SetTexture("_MainTex", targetTex);
                    }
                }
                else
                {
                    // Clear texture map so _BaseColor tint shows up with 100% PURE UNMUDDIED VIBRANCE!
                    varMat.SetTexture("_BaseMap", Texture2D.whiteTexture);
                    varMat.SetTexture("_MainTex", Texture2D.whiteTexture);
                }

                varMat.SetColor("_BaseColor", v.tintColor);
                varMat.color = v.tintColor;
                EditorUtility.SetDirty(varMat);

                // Assign persistent saved material to all sub-mesh renderer material slots
                Renderer[] rends = instance.GetComponentsInChildren<Renderer>(true);
                foreach (var rend in rends)
                {
                    int matCount = rend.sharedMaterials != null ? Mathf.Max(1, rend.sharedMaterials.Length) : 1;
                    Material[] mats = new Material[matCount];
                    for (int i = 0; i < matCount; i++) mats[i] = varMat;
                    rend.sharedMaterials = mats;
                }

                // 2. Update CleanableItem metadata
                CleanableItem itemComp = instance.GetComponent<CleanableItem>();
                if (itemComp == null) itemComp = instance.AddComponent<CleanableItem>();

                SerializedObject serObj = new SerializedObject(itemComp);
                serObj.FindProperty("itemName").stringValue = v.variantName;
                serObj.FindProperty("itemKey").stringValue = v.variantKey;
                serObj.FindProperty("itemCategory").stringValue = v.category;
                serObj.FindProperty("normalColor").colorValue = v.tintColor;
                serObj.ApplyModifiedProperties();

                // 3. Save Palette Swap Variant Prefab cleanly
                string savePath = $"{outputDir}/{v.variantKey}.prefab";
                PrefabUtility.SaveAsPrefabAsset(instance, savePath);
                Object.DestroyImmediate(instance);

                count++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Successfully generated {count} 100% PURE UNMUDDIED VIBRANT Palette Swap Material Assets & Prefabs in {outputDir}!");
        }
    }
}
