using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] PlayerInventory playerInventory;
    [SerializeField] CraftingManager craftingManager;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] SlotUI slot;
    [SerializeField] GameObject panel;
    [SerializeField] Transform slotContainer;
    [SerializeField] Transform craftingSlotContainer;
    [SerializeField] Transform craftingOutputSlotContainer;

    [SerializeField] GameObject chestPanel;
    [SerializeField] Transform chestSlotContainer;

    [SerializeField] Image draggedGhostImage;
    [SerializeField] Image draggedGhostImageIcon;
    [SerializeField] TMP_Text draggedGhostImageAmount;

    [SerializeField] int chestSlotCount = 9;
    
    SlotUI draggedSlot;

    KeyCode toggleKey = KeyCode.E;

    Inventory inventory;
    Inventory craftingInventory;
    Inventory craftingOutputInventory;
    Inventory currentChestInventory;

    SlotUI[] slots;
    SlotUI[] craftingSlots;
    SlotUI[] craftingOutputSlot;
    SlotUI[] chestSlots;

    public static bool IsOpen;
    private SlotUI pickedSlot;

    [SerializeField] private AudioClip clickClip;

    void Start()
    {
        inventory = playerInventory.Inventory;
        craftingInventory = playerInventory.CraftingInventory;
        craftingOutputInventory = playerInventory.CraftingOutputInventory;

        slots = new SlotUI[inventory.SlotCount];
        craftingSlots = new SlotUI[craftingInventory.SlotCount];
        craftingOutputSlot = new SlotUI[craftingOutputInventory.SlotCount];
        chestSlots = new SlotUI[chestSlotCount];
        


        for (int i = 0; i < inventory.SlotCount; i++)
        {
            slots[i] = Instantiate(slot, slotContainer);
            slots[i].OwnerInventory = inventory;
            slots[i].SlotIndex = i;
            SubscribeSlot(slots[i]);
            
        }

        for (int i = 0; i < craftingInventory.SlotCount; i++)
        {
            craftingSlots[i] = Instantiate(slot, craftingSlotContainer);
            craftingSlots[i].OwnerInventory = craftingInventory;
            craftingSlots[i].SlotIndex = i;
            SubscribeSlot(craftingSlots[i]);
        }

        for (int i = 0; i < craftingOutputInventory.SlotCount; i++)
        {
            craftingOutputSlot[i] = Instantiate(slot, craftingOutputSlotContainer);
            craftingOutputSlot[i].OwnerInventory = craftingOutputInventory;
            craftingOutputSlot[i].SlotIndex = i;
            SubscribeSlot(craftingOutputSlot[i]);
        }
        for (int i = 0; i < chestSlotCount; i++)
        {
            chestSlots[i] = Instantiate(slot, chestSlotContainer);
            chestSlots[i].SlotIndex = i;
            SubscribeSlot(chestSlots[i]);
            
        }

        inventory.OnChanged += Refresh;
        craftingInventory.OnChanged += Refresh;
        craftingOutputInventory.OnChanged += Refresh;

        Refresh();
        SetOpen(false);
    }

    void Update()
    {
        if(PauseMenu.isPaused) return;
        if(playerHealth.isDead) return;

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
            if(draggedSlot != null)
            {
                draggedSlot.SetHiddenForDrag(false);
                draggedSlot = null;
            }

            draggedGhostImage.gameObject.SetActive(false);
            draggedSlot = null;

            CloseChest();
            playerInventory.ReturnCraftingItems();
        }
    }
    public void OpenChest(Inventory chestInventory)
    {
        if (chestInventory == null) return;

        if (currentChestInventory != null)
        {
            currentChestInventory.OnChanged -= Refresh;
        }

        SetOpen(true);

        currentChestInventory = chestInventory;
        currentChestInventory.OnChanged += Refresh;

        for (int i = 0; i < chestSlots.Length; i++)
        {
            chestSlots[i].OwnerInventory = currentChestInventory;
        }

        chestPanel.SetActive(true);
        Refresh();
    }

    void CloseChest()
    {
        if (currentChestInventory != null)
        {
            currentChestInventory.OnChanged -= Refresh;
            currentChestInventory = null;
        }

        chestPanel.SetActive(false);
    }
    void Refresh()
    {
        if (pickedSlot != null && pickedSlot.OwnerInventory.GetSlot(pickedSlot.SlotIndex).IsEmpty)
        {
            pickedSlot.SetSelected(false);
            pickedSlot = null;
        }
        if (draggedSlot != null && draggedSlot.OwnerInventory.GetSlot(draggedSlot.SlotIndex).IsEmpty)
        {
            draggedSlot.SetHiddenForDrag(false);
            draggedGhostImage.gameObject.SetActive(false);
            draggedSlot = null;
        }
        if(draggedSlot != null && !draggedSlot.OwnerInventory.GetSlot(draggedSlot.SlotIndex).IsEmpty)
        {
            draggedGhostImageAmount.text = draggedSlot.OwnerInventory.GetSlot(draggedSlot.SlotIndex).Amount.ToString();
        }

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].Refresh(inventory.GetSlot(i));
        }

        for (int i = 0; i < craftingSlots.Length; i++)
        {
            craftingSlots[i].Refresh(craftingInventory.GetSlot(i));
        }
        for (int i = 0; i < craftingOutputSlot.Length; i++)
        {
            craftingOutputSlot[i].Refresh(craftingOutputInventory.GetSlot(i));
        }
        if (currentChestInventory != null)
        {
            for (int i = 0; i < chestSlots.Length; i++)
            {
                chestSlots[i].Refresh(currentChestInventory.GetSlot(i));
            }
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
        if (craftingOutputInventory != null)
        {
            craftingOutputInventory.OnChanged -= Refresh;
        }
        if (currentChestInventory != null)
        {
            currentChestInventory.OnChanged -= Refresh;
        }
        IsOpen = false;
    }
    public void OnSlotClick(SlotUI clickedSlot, PointerEventData eventData)
    {
        if(clickedSlot == craftingOutputSlot[0] && draggedSlot == null)
            {
                craftingManager.Craft();
                AudioManager.Instance.PlaySFX(clickClip,transform,1f);

                return;
            }
        else if (eventData.button == PointerEventData.InputButton.Left)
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
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (draggedSlot != null)
            {
                Inventory.PutOrMerge(
                    draggedSlot.OwnerInventory, draggedSlot.SlotIndex,
                    clickedSlot.OwnerInventory, clickedSlot.SlotIndex,
                    1
                );
            }
            else if(pickedSlot != null)
            {
                Inventory.PutOrMerge(
                        pickedSlot.OwnerInventory, pickedSlot.SlotIndex,
                        clickedSlot.OwnerInventory, clickedSlot.SlotIndex,
                        1
                    );
            }
            else
            {
                return;
            }

        }
    }

    void OnSlotBeginDrag(SlotUI draggedSource, PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if(draggedSource == craftingOutputSlot[0]) return;
            if(draggedSource.OwnerInventory.GetSlot(draggedSource.SlotIndex).IsEmpty) return;

            draggedSource.SetHiddenForDrag(true);

            draggedSlot = draggedSource;
            draggedGhostImageIcon.sprite = draggedSource.OwnerInventory.GetSlot(draggedSource.SlotIndex).Item.Icon;
            draggedGhostImageAmount.text = draggedSource.OwnerInventory.GetSlot(draggedSource.SlotIndex).Amount.ToString();
            draggedGhostImage.gameObject.SetActive(true);
            draggedGhostImage.transform.position = eventData.position;

            if (pickedSlot != null)
            {
                pickedSlot.SetSelected(false);
                pickedSlot = null;
            }

        }
    }
    void OnSlotDrag(SlotUI draggedSource, PointerEventData eventData)
    {
        if(draggedSlot == null) return;

        draggedGhostImage.transform.position = eventData.position;
    }
    void OnSlotDrop(SlotUI draggedSource, PointerEventData eventData)
    {
        if(draggedSlot == null) return;
        if(draggedSource == craftingOutputSlot[0]) return;
        if(draggedSource == draggedSlot) return;

        Inventory.Swap(draggedSlot.OwnerInventory,draggedSlot.SlotIndex,draggedSource.OwnerInventory, draggedSource.SlotIndex);

        if (pickedSlot != null)
            {
                pickedSlot.SetSelected(false);
                pickedSlot = null;
            }
        
    }
    void OnSlotEndDrag(SlotUI draggedSource, PointerEventData eventData)
    {
        if(draggedSlot != null)
        {
            draggedSlot.SetHiddenForDrag(false);
        }

        draggedGhostImage.gameObject.SetActive(false);
        draggedSlot = null;
    }

    void SubscribeSlot(SlotUI s)
    {
        s.OnClicked += OnSlotClick;
        s.OnBeginDragged += OnSlotBeginDrag;
        s.OnDragged += OnSlotDrag;
        s.OnEndDragged += OnSlotEndDrag;
        s.OnDropped += OnSlotDrop;
    }
}
