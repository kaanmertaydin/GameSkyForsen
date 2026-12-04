using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private int slotCount = 27;
    private int craftingSlotCount = 9;
    private int craftingOutputSlotCount = 1;

    [SerializeField] private ItemAmount[] startingItems;

    public Inventory Inventory{get; private set;}
    public Inventory CraftingInventory{get; private set;}
    public Inventory CraftingOutputInventory{get; private set;}

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Inventory = new Inventory(slotCount);
        CraftingInventory = new Inventory(craftingSlotCount);
        CraftingOutputInventory = new Inventory(craftingOutputSlotCount);

        foreach(var item in startingItems)
        {
            if(item == null) continue;
            if(item.Item == null) continue;

            Inventory.Add(item.Item, item.Amount);
        }   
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
                IslandGeneral.Instance.DropItem(IslandGeneral.Instance.GetCell(rb.position) ,slot.Item,remaining);
                CraftingInventory.RemoveAt(i, remaining);
            }
        }
    }
}
