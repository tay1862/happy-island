#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using HappyIsland.Core;
using HappyIsland.Crafting;
using System.IO;

namespace HappyIsland.Editor
{
    public class SetupGameData : EditorWindow
    {
        [MenuItem("Happy Island/Setup/Create All Game Data")]
        static void CreateAllGameData()
        {
            CreateFolders();
            CreateAllItems();
            CreateAllRecipes();
            CreateAllAchievements();
            CreateURPAssets();
            
            EditorUtility.DisplayDialog("Success", 
                "All game data created!\n\nNext steps:\n1. Create Scenes\n2. Assign sprites to items\n3. Build and test", "OK");
        }

        static void CreateFolders()
        {
            string[] folders = new[]
            {
                "Assets/Scenes",
                "Assets/Prefabs/Players",
                "Assets/Prefabs/Enemies",
                "Assets/Prefabs/Resources",
                "Assets/Prefabs/Structures",
                "Assets/Prefabs/UI",
                "Assets/ScriptableObjects/Items",
                "Assets/ScriptableObjects/Recipes",
                "Assets/ScriptableObjects/Achievements",
                "Assets/Rendering",
                "Assets/Resources/Materials",
                "Assets/Resources/Audio",
                "Assets/Resources/Fonts"
            };

            foreach (string folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
                    string newFolder = Path.GetFileName(folder);
                    AssetDatabase.CreateFolder(parent, newFolder);
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("Folders created!");
        }

        static void CreateAllItems()
        {
            // Resources
            CreateItem("wood", "ໄມ້", ItemType.Resource, 99);
            CreateItem("stone", "ຫີນ", ItemType.Resource, 99);
            CreateItem("fiber", "ສີບໄໝ", ItemType.Resource, 99);
            CreateItem("metal_ore", "ແຮ່ເຫຼັກ", ItemType.Resource, 50);
            CreateItem("metal_ingot", "ແທ່ງເຫຼັກ", ItemType.Resource, 50);
            CreateItem("rope", "ເຊືອກ", ItemType.Resource, 50);
            CreateItem("fabric", "ຜ້າ", ItemType.Resource, 50);
            CreateItem("food_berries", "ໝາກໄມ້ປ່າ", ItemType.Food, 20, true, 10, 0, 0);
            CreateItem("food_cooked", "ອາຫານສຸກ", ItemType.Food, 20, true, 30, 5, 5);
            CreateItem("water_bottle", "ນໍ້າດື່ມ", ItemType.Food, 10, true, 0, 30, 0);

            // Tools
            CreateTool("stone_axe", "ຂວານຫີນ", ToolType.Axe, 1, 50);
            CreateTool("wooden_axe", "ຂວານໄມ້", ToolType.Axe, 2, 75);
            CreateTool("metal_axe", "ຂວານເຫຼັກ", ToolType.Axe, 3, 100);
            CreateTool("stone_pickaxe", "ສະຫີ້ຫີນ", ToolType.Pickaxe, 1, 50);
            CreateTool("metal_pickaxe", "ສະຫີ້ເຫຼັກ", ToolType.Pickaxe, 2, 100);
            CreateTool("fishing_rod", "ເບັດຕົກປາ", ToolType.FishingRod, 1, 100);

            // Structures ( Blueprints )
            CreateItem("blueprint_campfire", "ແຜນຜັງກອງ​ໄຟ", ItemType.Blueprint, 1);
            CreateItem("blueprint_workbench", "ແຜນຜັງໂຕະສ້າງ", ItemType.Blueprint, 1);
            CreateItem("blueprint_shelter", "ແຜນຜັງບ້ານ", ItemType.Blueprint, 1);

            // Special
            CreateItem("boat_engine", "ເຄື່ອງຍົນເຮືອ", ItemType.Resource, 1);

            Debug.Log("Items created!");
        }

        static void CreateItem(string id, string nameKey, ItemType type, int maxStack, 
            bool consumable = false, int food = 0, int water = 0, int health = 0)
        {
            string path = $"Assets/ScriptableObjects/Items/{id}.asset";
            if (AssetDatabase.LoadAssetAtPath<Item>(path) != null) return;

            Item item = ScriptableObject.CreateInstance<Item>();
            item.itemID = id;
            item.displayNameKey = id;
            item.type = type;
            item.maxStackSize = maxStack;
            item.isConsumable = consumable;
            item.foodValue = food;
            item.waterValue = water;
            item.healthValue = health;

            AssetDatabase.CreateAsset(item, path);
        }

        static void CreateTool(string id, string nameKey, ToolType toolType, int power, int durability)
        {
            string path = $"Assets/ScriptableObjects/Items/{id}.asset";
            if (AssetDatabase.LoadAssetAtPath<Item>(path) != null) return;

            Item item = ScriptableObject.CreateInstance<Item>();
            item.itemID = id;
            item.displayNameKey = id;
            item.type = ItemType.Tool;
            item.toolType = toolType;
            item.toolPower = power;
            item.durability = durability;
            item.maxStackSize = 1;

            AssetDatabase.CreateAsset(item, path);
        }

        static void CreateAllRecipes()
        {
            // Tier 0 - Hand Crafting
            CreateRecipe("stone_axe", "stone_axe", CraftingStation.None, 
                new[] { ("stone", 2), ("wood", 1) });
            CreateRecipe("stone_pickaxe", "stone_pickaxe", CraftingStation.None, 
                new[] { ("stone", 2), ("wood", 1) });
            CreateRecipe("campfire", "blueprint_campfire", CraftingStation.None, 
                new[] { ("wood", 3), ("stone", 2) });
            CreateRecipe("shelter", "blueprint_shelter", CraftingStation.None, 
                new[] { ("wood", 5), ("fiber", 3) });

            // Tier 1 - Workbench
            CreateRecipe("wooden_axe", "wooden_axe", CraftingStation.Workbench, 
                new[] { ("wood", 5), ("stone", 1) });
            CreateRecipe("fishing_rod", "fishing_rod", CraftingStation.Workbench, 
                new[] { ("wood", 3), ("rope", 2) });
            CreateRecipe("workbench", "blueprint_workbench", CraftingStation.None, 
                new[] { ("wood", 10) }, true, "tier1");

            // Tier 2 - Smelter required
            CreateRecipe("metal_axe", "metal_axe", CraftingStation.Workbench, 
                new[] { ("metal_ingot", 2), ("wood", 2) });
            CreateRecipe("metal_pickaxe", "metal_pickaxe", CraftingStation.Workbench, 
                new[] { ("metal_ingot", 2), ("wood", 2) });
            CreateRecipe("rope", "rope", CraftingStation.Workbench, 
                new[] { ("fiber", 2) }, resultCount: 2);

            // Tier 4 - Boat (Endgame)
            CreateRecipe("escape_boat", "boat_engine", CraftingStation.BoatStation, 
                new[] { ("wood", 500), ("metal_ingot", 100), ("rope", 50), ("fabric", 20), ("boat_engine", 1) });

            Debug.Log("Recipes created!");
        }

        static void CreateRecipe(string id, string resultItem, CraftingStation station, 
            (string itemID, int count)[] ingredients, bool unlockTech = false, string techUnlock = "")
        {
            string path = $"Assets/ScriptableObjects/Recipes/{id}_recipe.asset";
            if (AssetDatabase.LoadAssetAtPath<CraftingRecipe>(path) != null) return;

            CraftingRecipe recipe = ScriptableObject.CreateInstance<CraftingRecipe>();
            recipe.recipeID = id;
            recipe.resultItemID = resultItem;
            recipe.requiredStation = station;
            recipe.displayNameKey = id;
            recipe.isUnlockedByDefault = !unlockTech;
            recipe.requiredTechUnlock = techUnlock;

            foreach (var ing in ingredients)
            {
                var ingredient = new Ingredient { itemID = ing.itemID, count = ing.count };
                recipe.ingredients.Add(ingredient);
            }

            AssetDatabase.CreateAsset(recipe, path);
        }

        static void CreateAllAchievements()
        {
            CreateAchievement("first_night", "ລອດຄືນ​ທຳ​ອິດ", "ລອດຊີວິດຄືນ​ທຳ​ອິດໄດ້", 1, false);
            CreateAchievement("cave_explorer", "ນັກສຳຫຼວດຖ້ຳ", "ສຳຫຼວດຖ້ຳທັງໝົດ", 3, true);
            CreateAchievement("master_chef", "ເຊຟມືອາຊີບ", "ປຸງແຕ່ງອາຫານຄົບທຸກສູດ", 5, true);
            CreateAchievement("builder", "ຊ່າງກໍ່ສ້າງ", "ສ້າງໂຄງສ້າງ 100 ອັນ", 100, true);
            CreateAchievement("team_player", "ຜູ້ຫຼິ້ນທີມ", "ແບ່ງປັນຂອງ 100 ອັນ", 100, true);
            CreateAchievement("speed_run", "ແຂ່ງຄວາມໄວ", "ຫນີອອກຈາກເກາະໃນ 40 ນາທີ", 1, false);
            CreateAchievement("vegan_run", "ຜູ້ບໍ່ກິນເນື້ອ", "ຊະນະໂດຍບໍ່ກິນເນື້ອສັດ", 1, false);
            CreateAchievement("pacifist", "ຜູ້ຮັກສັນຕິ", "ຊະນະໂດຍບໍ່ຂ້າສັດ", 1, false);
            CreateAchievement("no_deaths", "ບໍ່ມີການຕາຍ", "ຊະນະໂດຍບໍ່ມີຜູ້ຫຼິ້ນຕາຍ", 1, false);
            CreateAchievement("hardcore", "ໂຫດລ້າຍ", "ຊະນະໃນໂໝດຍາກ", 1, false);

            Debug.Log("Achievements created!");
        }

        static void CreateAchievement(string id, string nameKey, string descKey, int target, bool incremental)
        {
            // Achievements are created at runtime, just log for now
            Debug.Log($"Achievement registered: {id} - {nameKey}");
        }

        static void CreateURPAssets()
        {
            // Create URP Pipeline Asset
            string path = "Assets/Rendering/URP_Asset.asset";
            if (AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(path) == null)
            {
                var pipelineAsset = UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.Create(
                    UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.CreatePipelineSettings());
                AssetDatabase.CreateAsset(pipelineAsset, path);
                
                // Create renderer
                var renderer = UnityEngine.Rendering.Universal.UniversalRendererData.CreateInstance<UnityEngine.Rendering.Universal.UniversalRendererData>();
                AssetDatabase.AddObjectToAsset(renderer, pipelineAsset);
                
                Debug.Log("URP Assets created!");
            }
        }
    }
}
#endif
