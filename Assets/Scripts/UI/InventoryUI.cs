using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] PlayerInventory playerInventory;
    [SerializeField] SlotUI slot;
    [SerializeField] GameObject panel;
    [SerializeField] Transform slotContainer;
    [SerializeField] Transform craftingSlotContainer;

    KeyCode toggleKey = KeyCode.E;
    Inventory inventory;
    Inventory craftingInventory;

    SlotUI[] slots;
    SlotUI[] craftingSlots;

    public static bool IsOpen;
    private SlotUI pickedSlot;

    void Start()
{
    inventory = playerInventory.Inventory;
    craftingInventory = playerInventory.CraftingInventory;

    slots = new SlotUI[inventory.SlotCount];
    craftingSlots = new SlotUI[craftingInventory.SlotCount];

    for (int i = 0; i < inventory.SlotCount; i++)
    {
        slots[i] = Instantiate(slot, slotContainer);
        slots[i].OwnerInventory = inventory;
        slots[i].SlotIndex = i;
        slots[i].OnClicked += OnSlotClick;
    }

    for (int i = 0; i < craftingInventory.SlotCount; i++)
    {
        craftingSlots[i] = Instantiate(slot, craftingSlotContainer);
        craftingSlots[i].OwnerInventory = craftingInventory;
        craftingSlots[i].SlotIndex = i;
        craftingSlots[i].OnClicked += OnSlotClick;
    }

    inventory.OnChanged += Refresh;
    craftingInventory.OnChanged += Refresh;
    Refresh();
    SetOpen(false);
}

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            SetOpen(!IsOpen);
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && IsOpen)
        {
            SetOpen(false);
        }
    }

    void SetOpen(bool open)
    {
        IsOpen = open;
        panel.SetActive(open);

        if (!open)
        {
            if (pickedSlot != null)
            {
                pickedSlot.SetSelected(false);
                pickedSlot = null;
            }

            playerInventory.ReturnCraftingItems();
        }
    }

    void Refresh()
    {
        if (pickedSlot != null && pickedSlot.OwnerInventory.GetSlot(pickedSlot.SlotIndex).IsEmpty)
        {
            pickedSlot.SetSelected(false);
            pickedSlot = null;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].Refresh(inventory.GetSlot(i));
        }

        for (int i = 0; i < craftingSlots.Length; i++)
        {
            craftingSlots[i].Refresh(craftingInventory.GetSlot(i));
        }
    }

    void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.OnChanged -= Refresh;
        }

        if (craftingInventory != null)
        {
            craftingInventory.OnChanged -= Refresh;
        }
        IsOpen = false;
    }
    public void OnSlotClick(SlotUI clickedSlot)
    {
        if (pickedSlot == null)
        {
            if (clickedSlot.OwnerInventory.GetSlot(clickedSlot.SlotIndex).IsEmpty) return;
            pickedSlot = clickedSlot;
            pickedSlot.SetSelected(true);
        }
        else if (pickedSlot == clickedSlot)
        {
            pickedSlot.SetSelected(false);
            pickedSlot = null;
        }
        else
        {
            pickedSlot.SetSelected(false);
            Inventory.Swap(
                pickedSlot.OwnerInventory, pickedSlot.SlotIndex,
                clickedSlot.OwnerInventory, clickedSlot.SlotIndex
            );
            pickedSlot = null;
        }
    }
}
