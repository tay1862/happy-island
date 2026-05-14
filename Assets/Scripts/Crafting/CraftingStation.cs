using UnityEngine;
using HappyIsland.Core;

namespace HappyIsland.Crafting
{
    public class CraftingStation : MonoBehaviour
    {
        [Header("Station Settings")]
        public Crafting.CraftingStation stationType;
        public string stationNameKey;
        public bool requiresFuel;
        public string fuelItemID = "wood";
        public int fuelConsumptionRate = 1; // per craft

        [Header("Visuals")]
        public GameObject activeVisual;
        public GameObject inactiveVisual;
        public ParticleSystem workingParticles;
        public AudioClip workSound;

        [Header("UI")]
        public float interactRange = 3f;

        private bool isActive = false;
        private int currentFuel = 0;

        public string GetStationName()
        {
            return LocalizationManager.Instance?.GetText(stationNameKey) ?? stationType.ToString();
        }

        public void OpenUI()
        {
            // Open crafting UI for this station type
            var craftingUI = FindObjectOfType<UI.CraftingUI>();
            if (craftingUI != null)
            {
                craftingUI.OpenForStation(this);
            }
        }

        public bool CanCraft(CraftingRecipe recipe, Inventory inventory)
        {
            // Check if recipe matches station
            if (recipe.requiredStation != stationType) return false;

            // Check fuel
            if (requiresFuel && currentFuel < fuelConsumptionRate)
            {
                // Check if player has fuel
                if (!inventory.HasItem(fuelItemID, fuelConsumptionRate))
                    return false;
            }

            // Check ingredients
            if (!CraftingManager.Instance?.CanCraft(recipe, inventory) ?? false)
                return false;

            return true;
        }

        public void OnCraftSuccess()
        {
            ConsumeFuel();
            PlayEffects();
        }

        void ConsumeFuel()
        {
            if (requiresFuel)
            {
                currentFuel -= fuelConsumptionRate;
                if (currentFuel < 0) currentFuel = 0;
                UpdateVisuals();
            }
        }

        public void AddFuel(int amount)
        {
            currentFuel += amount;
            UpdateVisuals();
        }

        void PlayEffects()
        {
            if (workingParticles != null)
            {
                workingParticles.Play();
            }

            if (workSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(workSound, transform.position);
            }
        }

        void UpdateVisuals()
        {
            isActive = !requiresFuel || currentFuel > 0;

            if (activeVisual != null) activeVisual.SetActive(isActive);
            if (inactiveVisual != null) inactiveVisual.SetActive(!isActive);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, interactRange);
            
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, GetStationName());
            #endif
        }
    }
}
