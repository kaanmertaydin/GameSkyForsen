using System;
using UnityEngine;

[Serializable]
public class ItemStack
{
    public ItemData Item;
    public int Amount;

    public bool IsEmpty => Item == null || Amount <= 0;
    public bool IsFull => Item != null && Amount >= Item.MaxStack;

    public void Set(ItemData item, int amount)
    {
        Item = item;
        Amount = amount;
    }

    public void Clear()
    {
        Item = null;
        Amount = 0;
    }
}
