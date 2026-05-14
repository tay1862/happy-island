using UnityEngine;
using Mirror;
using System.Collections.Generic;
using System;

namespace HappyIsland.Core
{
    [System.Serializable]
    public struct InventorySlot
    {
        public string itemID;
        public int count;
        public int durability;

        public bool IsEmpty => string.IsNullOrEmpty(itemID) || count <= 0;
    }

    public class Inventory : NetworkBehaviour
    {
        public const int INVENTORY_SIZE = 25;
        public const int HOTBAR_SIZE = 5;

        [SyncVar] public int selectedHotbarSlot = 0;

        [SyncVar(hook = nameof(OnInventoryChanged))]
        private string inventoryData = "";

        private List<InventorySlot> slots = new List<InventorySlot>();
        public List<InventorySlot> Slots => slots;

        public event Action OnInventoryUpdated;

        void Awake()
        {
            for (int i = 0; i < INVENTORY_SIZE; i++)
            {
                slots.Add(new InventorySlot());
            }
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            DeserializeInventory(inventoryData);
        }

        void OnInventoryChanged(string oldValue, string newValue)
        {
            DeserializeInventory(newValue);
            OnInventoryUpdated?.Invoke();
        }

        [Server]
        public bool AddItem(string itemID, int count, int durability = 100)
        {
            Item item = ItemDatabase.Instance?.GetItem(itemID);
            if (item == null) return false;

            int remaining = count;

            // Try to stack with existing
            for (int i = 0; i < INVENTORY_SIZE && remaining > 0; i++)
            {
                if (slots[i].itemID == itemID && slots[i].count < item.maxStackSize)
                {
                    int canAdd = Mathf.Min(remaining, item.maxStackSize - slots[i].count);
                    slots[i] = new InventorySlot
                    {
                        itemID = itemID,
                        count = slots[i].count + canAdd,
                        durability = slots[i].durability
                    };
                    remaining -= canAdd;
                }
            }

            // Fill empty slots
            for (int i = 0; i < INVENTORY_SIZE && remaining > 0; i++)
            {
                if (slots[i].IsEmpty)
                {
                    int canAdd = Mathf.Min(remaining, item.maxStackSize);
                    slots[i] = new InventorySlot
                    {
                        itemID = itemID,
                        count = canAdd,
                        durability = durability
                    };
                    remaining -= canAdd;
                }
            }

            SerializeInventory();
            return remaining == 0;
        }

        [Server]
        public bool RemoveItem(string itemID, int count)
        {
            int remaining = count;

            for (int i = 0; i < INVENTORY_SIZE && remaining > 0; i++)
            {
                if (slots[i].itemID == itemID)
                {
                    int canRemove = Mathf.Min(remaining, slots[i].count);
                    int newCount = slots[i].count - canRemove;
                    
                    slots[i] = newCount > 0 ? new InventorySlot
                    {
                        itemID = itemID,
                        count = newCount,
                        durability = slots[i].durability
                    } : new InventorySlot();
                    
                    remaining -= canRemove;
                }
            }

            SerializeInventory();
            return remaining == 0;
        }

        [Server]
        public bool HasItem(string itemID, int count = 1)
        {
            int total = 0;
            foreach (var slot in slots)
            {
                if (slot.itemID == itemID)
                    total += slot.count;
            }
            return total >= count;
        }

        [Server]
        public void UseItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= INVENTORY_SIZE) return;
            
            var slot = slots[slotIndex];
            if (slot.IsEmpty) return;

            Item item = ItemDatabase.Instance?.GetItem(slot.itemID);
            if (item == null) return;

            if (item.isConsumable)
            {
                // Apply effects
                RpcConsumeItem(item.foodValue, item.waterValue, item.healthValue);
                
                // Reduce count
                int newCount = slot.count - 1;
                slots[slotIndex] = newCount > 0 ? new InventorySlot
                {
                    itemID = slot.itemID,
                    count = newCount,
                    durability = slot.durability
                } : new InventorySlot();

                SerializeInventory();
            }
            else if (item.toolType != ToolType.None)
            {
                // Reduce durability
                int newDurability = slot.durability - 1;
                slots[slotIndex] = newDurability > 0 ? new InventorySlot
                {
                    itemID = slot.itemID,
                    count = slot.count,
                    durability = newDurability
                } : new InventorySlot();

                SerializeInventory();
            }
        }

        [ClientRpc]
        void RpcConsumeItem(int food, int water, int health)
        {
            // Apply to local player stats
            var playerStats = GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddFood(food);
                playerStats.AddWater(water);
                playerStats.Heal(health);
            }
        }

        [Command]
        public void CmdSelectHotbarSlot(int slot)
        {
            selectedHotbarSlot = Mathf.Clamp(slot, 0, HOTBAR_SIZE - 1);
        }

        [Command]
        public void CmdUseItem(int slotIndex)
        {
            UseItem(slotIndex);
        }

        void SerializeInventory()
        {
            List<string> parts = new List<string>();
            foreach (var slot in slots)
            {
                if (!slot.IsEmpty)
                {
                    parts.Add($"{slot.itemID}:{slot.count}:{slot.durability}");
                }
                else
                {
                    parts.Add("empty");
                }
            }
            inventoryData = string.Join("|", parts);
        }

        void DeserializeInventory(string data)
        {
            if (string.IsNullOrEmpty(data)) return;

            string[] parts = data.Split('|');
            slots.Clear();
            
            for (int i = 0; i < INVENTORY_SIZE; i++)
            {
                if (i < parts.Length && parts[i] != "empty")
                {
                    string[] itemData = parts[i].Split(':');
                    if (itemData.Length >= 3)
                    {
                        slots.Add(new InventorySlot
                        {
                            itemID = itemData[0],
                            count = int.Parse(itemData[1]),
                            durability = int.Parse(itemData[2])
                        });
                    }
                    else
                    {
                        slots.Add(new InventorySlot());
                    }
                }
                else
                {
                    slots.Add(new InventorySlot());
                }
            }
        }
    }
}
