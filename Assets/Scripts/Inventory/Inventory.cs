using System;
using UnityEngine;

public class Inventory
{
    private readonly ItemStack[] slots;
    public event Action OnChanged;
    public int SlotCount => slots.Length;

    public Inventory(int slotCount)
    {
        slots = new ItemStack[slotCount];
        for(int i = 0 ; i < slotCount; i++)
        {
            slots[i] = new ItemStack();
        }
    }

    public ItemStack GetSlot(int index)
    {
        return slots[index];
    }

    public int Add(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return amount;

        bool changed = false;

        for (int i = 0; i < slots.Length && amount > 0; i++)
        {
            ItemStack s = slots[i];
            if (s.IsEmpty || s.Item != item || s.IsFull) continue;

            int toAdd = Mathf.Min(item.MaxStack - s.Amount, amount);
            s.Amount += toAdd;
            amount -= toAdd;
            changed = true;
        }

        for (int i = 0; i < slots.Length && amount > 0; i++)
        {
            ItemStack s = slots[i];
            if (!s.IsEmpty) continue;

            int toAdd = Mathf.Min(item.MaxStack, amount);
            s.Set(item, toAdd);
            amount -= toAdd;
            changed = true;
        }

        if (changed) OnChanged?.Invoke();
        return amount;
    }

    public bool Has(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return false;
        return CountOf(item) >= amount;
    }
    public bool IsEmpty()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].IsEmpty)
            {
                return false;
            }
        }
        return true;
    }

    public bool Remove(ItemData item, int amount)
    {
        if (!Has(item, amount)) return false;

        for (int i = slots.Length - 1; i >= 0 && amount > 0; i--)
        {
            ItemStack s = slots[i];
            if (s.IsEmpty || s.Item != item) continue;

            int toRemove = Mathf.Min(s.Amount, amount);
            s.Amount -= toRemove;
            amount -= toRemove;

            if (s.Amount <= 0) s.Clear();
        }

        OnChanged?.Invoke();
        return true;
    }

    public int RemoveAt(int index, int amount)
    {
        if (index < 0 || index >= slots.Length || amount <= 0) return 0;

        ItemStack s = slots[index];
        if (s.IsEmpty) return 0;

        int toRemove = Mathf.Min(s.Amount, amount);
        s.Amount -= toRemove;

        if (s.Amount <= 0) s.Clear();
        OnChanged?.Invoke();

        return toRemove;
    }

    public static void Swap(Inventory invA, int indexA, Inventory invB, int indexB)
    {
        if (invA == null || invB == null) return;
        if (indexA < 0 || indexA >= invA.slots.Length) return;
        if (indexB < 0 || indexB >= invB.slots.Length) return;
        if (invA == invB && indexA == indexB) return;

        ItemStack slotA = invA.slots[indexA];
        ItemStack slotB = invB.slots[indexB];



        if(slotA.Item == slotB.Item && !slotA.IsEmpty)
        {
            int moveableAmount = Mathf.Min(slotA.Item.MaxStack - slotB.Amount, slotA.Amount);
            if(moveableAmount > 0)
            {
                
                int remainingAmount = slotA.Amount - moveableAmount;
                int newAmount = moveableAmount + slotB.Amount;

                if(remainingAmount == 0)
                {
                    slotA.Clear();
                }
                else
                {
                    slotA.Set(slotA.Item, remainingAmount);
                }

                slotB.Set(slotB.Item, newAmount); 
                        
                invA.OnChanged?.Invoke();
                invB.OnChanged?.Invoke();

                return;
            }

        }

        ItemData tempItem = slotA.Item;
        int tempAmount = slotA.Amount;
        
        slotA.Set(slotB.Item, slotB.Amount);
        slotB.Set(tempItem, tempAmount);   
        


        invA.OnChanged?.Invoke();
        invB.OnChanged?.Invoke();
        
    }
    public static void PutOrMerge(Inventory invA, int indexA, Inventory invB, int indexB, int transferAmount)
    {
        if (invA == null || invB == null) return;
        if (indexA < 0 || indexA >= invA.slots.Length) return;
        if (indexB < 0 || indexB >= invB.slots.Length) return;
        if (invA == invB && indexA == indexB) return;
        if(transferAmount <= 0) return;

        ItemStack slotA = invA.slots[indexA];
        ItemStack slotB = invB.slots[indexB];

        ItemData tempItem = slotA.Item;

        if(slotA.IsEmpty) return;
        if(slotB.IsEmpty || slotB.Item == slotA.Item)
        {
            int moveableAmount = Mathf.Min(slotA.Item.MaxStack - slotB.Amount, slotA.Amount, transferAmount);
            if(moveableAmount > 0)
            {
                
                int remainingAmount = slotA.Amount - moveableAmount;
                int newAmount = moveableAmount + slotB.Amount;

                if(remainingAmount == 0)
                {
                    slotA.Clear();
                }
                else
                {
                    slotA.Set(slotA.Item, remainingAmount);
                }

                slotB.Set(tempItem, newAmount); 
                        
                invA.OnChanged?.Invoke();
                invB.OnChanged?.Invoke();

                return;
            }

        }    
    }

    public int CountOf(ItemData item)
    {
        int total = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].IsEmpty && slots[i].Item == item)
                total += slots[i].Amount;
        }
        return total;
    }

}
