using System;
using System.Collections.Generic;
using UnityEngine;

namespace CorruptState.Inventory
{
    [Serializable]
    public sealed class InventoryStack
    {
        public string itemId;
        public int quantity;
    }

    public sealed class InventorySystem : MonoBehaviour
    {
        [SerializeField] private int slotLimit = 24;
        [SerializeField] private List<InventoryStack> stacks = new List<InventoryStack>();
        public IReadOnlyList<InventoryStack> Stacks => stacks;

        public bool Add(InventoryItemDefinition item, int amount)
        {
            if (item == null || amount <= 0) return false;
            InventoryStack existing = stacks.Find(s => s.itemId == item.ItemId && s.quantity < item.MaxStack);
            if (existing != null)
            {
                int accepted = Mathf.Min(amount, item.MaxStack - existing.quantity);
                existing.quantity += accepted;
                amount -= accepted;
            }
            while (amount > 0 && stacks.Count < slotLimit)
            {
                int accepted = Mathf.Min(amount, item.MaxStack);
                stacks.Add(new InventoryStack { itemId = item.ItemId, quantity = accepted });
                amount -= accepted;
            }
            return amount == 0;
        }

        public bool Remove(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId) || amount <= 0 || Count(itemId) < amount) return false;
            for (int i = stacks.Count - 1; i >= 0 && amount > 0; i--)
            {
                if (stacks[i].itemId != itemId) continue;
                int take = Mathf.Min(amount, stacks[i].quantity);
                stacks[i].quantity -= take;
                amount -= take;
                if (stacks[i].quantity <= 0) stacks.RemoveAt(i);
            }
            return true;
        }

        public int Count(string itemId)
        {
            int total = 0;
            foreach (InventoryStack stack in stacks)
                if (stack.itemId == itemId) total += stack.quantity;
            return total;
        }
    }
}