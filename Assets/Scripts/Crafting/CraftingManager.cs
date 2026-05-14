using UnityEngine;
using Mirror;
using System.Collections.Generic;
using System.Linq;
using HappyIsland.Core;

namespace HappyIsland.Crafting
{
    public class CraftingManager : NetworkBehaviour
    {
        public static CraftingManager Instance { get; private set; }

        [SerializeField] private List<CraftingRecipe> allRecipes = new List<CraftingRecipe>();
        [SyncVar] private string unlockedTech = "";

        private HashSet<string> unlockedRecipes = new HashSet<string>();

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            // Unlock default recipes
            foreach (var recipe in allRecipes)
            {
                if (recipe.isUnlockedByDefault)
                {
                    UnlockRecipe(recipe.recipeID);
                }
            }
        }

        [Server]
        public void UnlockRecipe(string recipeID)
        {
            if (!unlockedRecipes.Contains(recipeID))
            {
                unlockedRecipes.Add(recipeID);
                RpcRecipeUnlocked(recipeID);
            }
        }

        [Server]
        public void UnlockTech(string techID)
        {
            unlockedTech += techID + ",";
            
            // Unlock recipes that require this tech
            foreach (var recipe in allRecipes)
            {
                if (recipe.requiredTechUnlock == techID)
                {
                    UnlockRecipe(recipe.recipeID);
                }
            }
        }

        [ClientRpc]
        void RpcRecipeUnlocked(string recipeID)
        {
            unlockedRecipes.Add(recipeID);
            Debug.Log($"Recipe unlocked: {recipeID}");
        }

        public List<CraftingRecipe> GetAvailableRecipes(CraftingStation station)
        {
            return allRecipes.Where(r => 
                unlockedRecipes.Contains(r.recipeID) && 
                r.requiredStation == station).ToList();
        }

        public bool CanCraft(CraftingRecipe recipe, Inventory inventory)
        {
            if (!unlockedRecipes.Contains(recipe.recipeID)) return false;

            foreach (var ingredient in recipe.ingredients)
            {
                if (!inventory.HasItem(ingredient.itemID, ingredient.count))
                    return false;
            }
            return true;
        }

        [Command(requiresAuthority = false)]
        public void CmdCraft(string recipeID, NetworkIdentity playerInventory)
        {
            CraftingRecipe recipe = GetRecipe(recipeID);
            if (recipe == null) return;

            Inventory inventory = playerInventory.GetComponent<Inventory>();
            if (inventory == null) return;

            if (!CanCraft(recipe, inventory)) return;

            // Remove ingredients
            foreach (var ingredient in recipe.ingredients)
            {
                inventory.RemoveItem(ingredient.itemID, ingredient.count);
            }

            // Add result
            inventory.AddItem(recipe.resultItemID, recipe.resultCount);

            // Check for tech unlocks
            CheckTechUnlocks(inventory);
        }

        void CheckTechUnlocks(Inventory inventory)
        {
            // Tier 1: After gathering 50 wood + 30 stone
            if (inventory.HasItem("wood", 50) && inventory.HasItem("stone", 30))
            {
                if (!unlockedTech.Contains("tier1"))
                {
                    UnlockTech("tier1");
                }
            }

            // Tier 2: After building workbench and having 200+ resources
            // Tier 3: After smelter built and metal ingots
            // Tier 4: Blueprint found
        }

        CraftingRecipe GetRecipe(string recipeID)
        {
            return allRecipes.Find(r => r.recipeID == recipeID);
        }

        public CraftingRecipe GetRecipeForItem(string itemID)
        {
            return allRecipes.Find(r => r.resultItemID == itemID);
        }
    }
}
