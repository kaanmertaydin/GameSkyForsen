using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private SlotUI slotPrefab;
    [SerializeField] private int hotbarSize = 9;
    [SerializeField] private InventoryUI inventoryUI;

    private SlotUI[] slotUIs;
    private Inventory inventory;
    private int selectedIndex;

    public int SelectedIndex => selectedIndex;
    public ItemStack SelectedStack => inventory.GetSlot(selectedIndex);

    private void Start()
    {
        inventory = playerInventory.Inventory;

        slotUIs = new SlotUI[hotbarSize];
        for (int i = 0; i < hotbarSize; i++)
            slotUIs[i] = Instantiate(slotPrefab, transform);

        inventory.OnChanged += Refresh;

        Refresh();
        Select(0);
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.OnChanged -= Refresh;
    }

    private void Update()
    {
        if(PauseMenu.isPaused) return;
        if(InventoryUI.IsOpen) return;
        
        for (int i = 0; i < hotbarSize && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                Select(i);
        }

        float scroll = Input.mouseScrollDelta.y;
        if (scroll > 0f)
            Select((selectedIndex - 1 + hotbarSize) % hotbarSize);
        else if (scroll < 0f)
            Select((selectedIndex + 1) % hotbarSize);
    }

    private void Refresh()
    {
        for (int i = 0; i < hotbarSize; i++)
            slotUIs[i].Refresh(inventory.GetSlot(i));
    }

    private void Select(int index)
    {
        slotUIs[selectedIndex].SetSelected(false);
        selectedIndex = index;
        slotUIs[selectedIndex].SetSelected(true);
    }
}