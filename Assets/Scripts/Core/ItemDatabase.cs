using UnityEngine;
using System.Collections.Generic;

namespace HappyIsland.Core
{
    public class ItemDatabase : MonoBehaviour
    {
        public static ItemDatabase Instance { get; private set; }

        [SerializeField] private List<Item> items = new List<Item>();
        private Dictionary<string, Item> itemLookup = new Dictionary<string, Item>();

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                BuildLookup();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void BuildLookup()
        {
            itemLookup.Clear();
            foreach (var item in items)
            {
                if (!string.IsNullOrEmpty(item.itemID) && !itemLookup.ContainsKey(item.itemID))
                {
                    itemLookup.Add(item.itemID, item);
                }
            }
        }

        public Item GetItem(string itemID)
        {
            itemLookup.TryGetValue(itemID, out Item item);
            return item;
        }

        public List<Item> GetAllItems()
        {
            return new List<Item>(items);
        }

        public void AddItem(Item item)
        {
            if (!items.Contains(item))
            {
                items.Add(item);
                BuildLookup();
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Auto Assign IDs")]
        void AutoAssignIDs()
        {
            foreach (var item in items)
            {
                if (string.IsNullOrEmpty(item.itemID))
                {
                    item.itemID = item.name.ToLower().Replace(" ", "_");
                    UnityEditor.EditorUtility.SetDirty(item);
                }
            }
            UnityEditor.AssetDatabase.SaveAssets();
        }
#endif
    }
}
