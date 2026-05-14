using UnityEngine;

namespace HappyIsland.Core
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Happy Island/Item")]
    public class Item : ScriptableObject
    {
        public string itemID;
        public string displayNameKey;
        public Sprite icon;
        public GameObject worldPrefab;
        public int maxStackSize = 99;
        public ItemType type;
        public ToolType toolType;
        public int toolPower = 1;
        public int durability = 100;
        public bool isConsumable;
        public int foodValue;
        public int waterValue;
        public int healthValue;

        public string GetDisplayName()
        {
            return LocalizationManager.Instance?.GetText(displayNameKey) ?? itemID;
        }
    }

    public enum ItemType
    {
        Resource,
        Tool,
        Weapon,
        Food,
        Structure,
        Blueprint
    }

    public enum ToolType
    {
        None,
        Axe,
        Pickaxe,
        FishingRod
    }
}
