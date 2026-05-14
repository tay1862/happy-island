using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using HappyIsland.Crafting;
using HappyIsland.Core;

namespace HappyIsland.UI
{
    public class CraftingUI : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject craftingPanel;
        public Transform recipeListParent;
        public GameObject recipeButtonPrefab;
        public Image resultIcon;
        public Text resultName;
        public Text resultDescription;
        public Transform ingredientsParent;
        public GameObject ingredientItemPrefab;
        public Button craftButton;

        [Header("Details Panel")]
        public Text stationNameText;
        public Image stationIcon;

        private CraftingStation currentStation;
        private CraftingRecipe selectedRecipe;
        private List<RecipeButton> recipeButtons = new List<RecipeButton>();

        void Start()
        {
            craftButton?.onClick.AddListener(OnCraftClicked);
        }

        public void OpenForStation(CraftingStation station)
        {
            currentStation = station;
            
            if (stationNameText != null)
            {
                stationNameText.text = station.GetStationName();
            }

            PopulateRecipeList();
            craftingPanel?.SetActive(true);
        }

        void PopulateRecipeList()
        {
            // Clear existing
            foreach (var button in recipeButtons)
            {
                Destroy(button.gameObject);
            }
            recipeButtons.Clear();

            if (currentStation == null || CraftingManager.Instance == null) return;

            // Get available recipes for this station
            var recipes = CraftingManager.Instance.GetAvailableRecipes(currentStation.stationType);

            foreach (var recipe in recipes)
            {
                GameObject buttonObj = Instantiate(recipeButtonPrefab, recipeListParent);
                RecipeButton recipeButton = buttonObj.GetComponent<RecipeButton>();
                
                if (recipeButton != null)
                {
                    recipeButton.Setup(recipe, this);
                    recipeButtons.Add(recipeButton);
                }
            }
        }

        public void SelectRecipe(CraftingRecipe recipe)
        {
            selectedRecipe = recipe;

            // Update details
            if (resultName != null)
            {
                resultName.text = recipe.GetDisplayName();
            }

            // Get item for icon
            Item resultItem = ItemDatabase.Instance?.GetItem(recipe.resultItemID);
            if (resultIcon != null)
            {
                resultIcon.sprite = resultItem?.icon;
            }

            // Populate ingredients
            foreach (Transform child in ingredientsParent)
            {
                Destroy(child.gameObject);
            }

            foreach (var ingredient in recipe.ingredients)
            {
                Item ingredientItem = ItemDatabase.Instance?.GetItem(ingredient.itemID);
                
                GameObject itemObj = Instantiate(ingredientItemPrefab, ingredientsParent);
                IngredientUI ingredientUI = itemObj.GetComponent<IngredientUI>();
                
                if (ingredientUI != null)
                {
                    ingredientUI.Setup(ingredientItem, ingredient.count);
                }
            }

            UpdateCraftButton();
        }

        void UpdateCraftButton()
        {
            if (craftButton == null || selectedRecipe == null) return;

            var player = FindObjectOfType<Player.PlayerController>();
            if (player == null) return;

            var inventory = player.GetComponent<Inventory>();
            if (inventory == null) return;

            bool canCraft = currentStation?.CanCraft(selectedRecipe, inventory) ?? false;
            craftButton.interactable = canCraft;
        }

        void OnCraftClicked()
        {
            if (selectedRecipe == null || currentStation == null) return;

            var player = FindObjectOfType<Player.PlayerController>();
            if (player == null) return;

            // Request craft from server
            CraftingManager.Instance?.CmdCraft(selectedRecipe.recipeID, player.netIdentity);

            // Play sound
            AudioManager.Instance?.PlaySFX("craft");

            // Update UI
            UpdateCraftButton();
        }

        public void Close()
        {
            craftingPanel?.SetActive(false);
            selectedRecipe = null;
            currentStation = null;
        }

        void Update()
        {
            if (selectedRecipe != null)
            {
                UpdateCraftButton();
            }
        }
    }

    // Helper classes for UI elements
    public class RecipeButton : MonoBehaviour
    {
        public Image icon;
        public Text nameText;
        public Button button;

        private CraftingRecipe recipe;
        private CraftingUI craftingUI;

        public void Setup(CraftingRecipe r, CraftingUI ui)
        {
            recipe = r;
            craftingUI = ui;

            if (nameText != null)
            {
                nameText.text = r.GetDisplayName();
            }

            Item resultItem = ItemDatabase.Instance?.GetItem(r.resultItemID);
            if (icon != null)
            {
                icon.sprite = resultItem?.icon;
            }

            button?.onClick.AddListener(() => craftingUI.SelectRecipe(recipe));
        }
    }

    public class IngredientUI : MonoBehaviour
    {
        public Image icon;
        public Text countText;

        public void Setup(Item item, int requiredCount)
        {
            if (icon != null)
            {
                icon.sprite = item?.icon;
            }

            if (countText != null)
            {
                // Get current count from player inventory
                var player = FindObjectOfType<Player.PlayerController>();
                var inventory = player?.GetComponent<Inventory>();
                
                int currentCount = 0;
                if (inventory != null && item != null)
                {
                    // Count items in inventory
                    foreach (var slot in inventory.Slots)
                    {
                        if (slot.itemID == item.itemID)
                            currentCount += slot.count;
                    }
                }

                countText.text = $"{currentCount}/{requiredCount}";
                countText.color = currentCount >= requiredCount ? Color.white : Color.red;
            }
        }
    }
}
