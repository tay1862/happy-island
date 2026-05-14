using UnityEngine;
using UnityEditor;
using HappyIsland.Core;

namespace HappyIsland.Editor
{
    public class ItemCreator : EditorWindow
    {
        private string itemName = "";
        private ItemType itemType = ItemType.Resource;
        private int maxStack = 99;

        [MenuItem("Happy Island/Create/Item")]
        static void Init()
        {
            ItemCreator window = (ItemCreator)GetWindow(typeof(ItemCreator));
            window.titleContent = new GUIContent("Create Item");
            window.Show();
        }

        void OnGUI()
        {
            GUILayout.Label("Create New Item", EditorStyles.boldLabel);
            
            itemName = EditorGUILayout.TextField("Item Name (English):", itemName);
            itemType = (ItemType)EditorGUILayout.EnumPopup("Item Type:", itemType);
            maxStack = EditorGUILayout.IntField("Max Stack Size:", maxStack);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Item"))
            {
                CreateNewItem();
            }
        }

        void CreateNewItem()
        {
            if (string.IsNullOrEmpty(itemName))
            {
                EditorUtility.DisplayDialog("Error", "Please enter an item name", "OK");
                return;
            }

            // Create the asset
            Item newItem = ScriptableObject.CreateInstance<Item>();
            newItem.itemID = itemName.ToLower().Replace(" ", "_");
            newItem.displayNameKey = newItem.itemID;
            newItem.type = itemType;
            newItem.maxStackSize = maxStack;

            // Save to file
            string path = $"Assets/ScriptableObjects/Items/{itemName.Replace(" ", "")}.asset";
            AssetDatabase.CreateAsset(newItem, path);
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog("Success", $"Item created at {path}", "OK");
            
            // Clear fields
            itemName = "";
            maxStack = 99;
        }
    }

    public class RecipeCreator : EditorWindow
    {
        private string recipeName = "";
        private CraftingStation station = CraftingStation.None;
        private string resultItem = "";
        private int resultCount = 1;

        [MenuItem("Happy Island/Create/Recipe")]
        static void Init()
        {
            RecipeCreator window = (RecipeCreator)GetWindow(typeof(RecipeCreator));
            window.titleContent = new GUIContent("Create Recipe");
            window.Show();
        }

        void OnGUI()
        {
            GUILayout.Label("Create New Recipe", EditorStyles.boldLabel);
            
            recipeName = EditorGUILayout.TextField("Recipe Name:", recipeName);
            station = (CraftingStation)EditorGUILayout.EnumPopup("Crafting Station:", station);
            resultItem = EditorGUILayout.TextField("Result Item ID:", resultItem);
            resultCount = EditorGUILayout.IntField("Result Count:", resultCount);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Recipe"))
            {
                CreateNewRecipe();
            }
        }

        void CreateNewRecipe()
        {
            if (string.IsNullOrEmpty(recipeName) || string.IsNullOrEmpty(resultItem))
            {
                EditorUtility.DisplayDialog("Error", "Please fill all fields", "OK");
                return;
            }

            Crafting.CraftingRecipe newRecipe = ScriptableObject.CreateInstance<Crafting.CraftingRecipe>();
            newRecipe.recipeID = recipeName.ToLower().Replace(" ", "_");
            newRecipe.resultItemID = resultItem;
            newRecipe.resultCount = resultCount;
            newRecipe.requiredStation = station;
            newRecipe.displayNameKey = newRecipe.recipeID;

            string path = $"Assets/ScriptableObjects/Recipes/{recipeName.Replace(" ", "")}Recipe.asset";
            AssetDatabase.CreateAsset(newRecipe, path);
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog("Success", $"Recipe created at {path}", "OK");
        }
    }
}
