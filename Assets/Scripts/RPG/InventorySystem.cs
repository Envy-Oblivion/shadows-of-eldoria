using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class InventoryStack
{
    public string itemId;
    public int quantity;
}

public class InventorySystem : MonoBehaviour
{
    [SerializeField] private int capacity = 24;
    [SerializeField] private List<InventoryStack> items = new List<InventoryStack>();
    [SerializeField] private UnityEvent onInventoryChanged;

    public IReadOnlyList<InventoryStack> Items => items;

    public bool CanAddItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return false;
        return items.Exists(x => x.itemId == itemId) || items.Count < capacity;
    }

    public bool AddItem(string itemId, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0) return false;

        InventoryStack stack = items.Find(x => x.itemId == itemId);
        if (stack != null)
        {
            stack.quantity += amount;
        }
        else
        {
            if (items.Count >= capacity) return false;
            items.Add(new InventoryStack { itemId = itemId, quantity = amount });
        }

        onInventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveItem(string itemId, int amount = 1)
    {
        if (amount <= 0) return false;
        InventoryStack stack = items.Find(x => x.itemId == itemId);
        if (stack == null || stack.quantity < amount) return false;

        stack.quantity -= amount;
        if (stack.quantity == 0) items.Remove(stack);
        onInventoryChanged?.Invoke();
        return true;
    }

    public int CountItem(string itemId)
    {
        InventoryStack stack = items.Find(x => x.itemId == itemId);
        return stack == null ? 0 : stack.quantity;
    }

    public List<InventoryStack> CreateSaveCopy()
    {
        List<InventoryStack> copy = new List<InventoryStack>();
        foreach (InventoryStack stack in items)
            copy.Add(new InventoryStack { itemId = stack.itemId, quantity = stack.quantity });
        return copy;
    }

    public void Restore(List<InventoryStack> savedItems)
    {
        items = savedItems ?? new List<InventoryStack>();
        if (items.Count > capacity) items.RemoveRange(capacity, items.Count - capacity);
        onInventoryChanged?.Invoke();
    }
}