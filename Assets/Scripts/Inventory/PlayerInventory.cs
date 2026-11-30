using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int slotCount = 27;
    private int craftingSlotCount = 9;

    public Inventory Inventory{get; private set;}
    public Inventory CraftingInventory{get; private set;}

    private void Awake()
    {
        Inventory = new Inventory(slotCount);
        CraftingInventory = new Inventory(craftingSlotCount);
        
    }
    public void ReturnCraftingItems()
    {
        for (int i = 0; i < CraftingInventory.SlotCount; i++)
        {
            ItemStack slot = CraftingInventory.GetSlot(i);
            if (slot.IsEmpty) continue;

            int remaining = Inventory.Add(slot.Item, slot.Amount);
            int transferred = slot.Amount - remaining;

            if (transferred > 0)
            {
                CraftingInventory.RemoveAt(i, transferred);
            }
            if(remaining > 0)
            {
                IslandGeneral.Instance.DropItem(Vector3Int.RoundToInt(transform.position) ,slot.Item,remaining);
                CraftingInventory.RemoveAt(i, remaining);
            }
        }
    }
}
