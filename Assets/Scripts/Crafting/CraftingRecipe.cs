using UnityEngine;
using System.Collections.Generic;

namespace HappyIsland.Crafting
{
    [System.Serializable]
    public struct Ingredient
    {
        public string itemID;
        public int count;
    }

    [CreateAssetMenu(fileName = "NewRecipe", menuName = "Happy Island/Crafting Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        public string recipeID;
        public string resultItemID;
        public int resultCount = 1;
        public List<Ingredient> ingredients = new List<Ingredient>();
        public CraftingStation requiredStation;
        public string displayNameKey;
        public Sprite icon;
        public bool isUnlockedByDefault = true;
        public string requiredTechUnlock;

        public string GetDisplayName()
        {
            return Core.LocalizationManager.Instance?.GetText(displayNameKey) ?? recipeID;
        }
    }

    public enum CraftingStation
    {
        None, // Hand crafting
        Workbench,
        Smelter,
        Kitchen,
        BoatStation
    }
}
