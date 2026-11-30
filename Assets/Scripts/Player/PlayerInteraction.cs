using System;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] HotbarUI hotbarUI;
    [SerializeField] Transform selectedTileSprite;
    [SerializeField] int selectedRange = 1;

    Player_Movement playerMovement;
    Rigidbody2D rb;
    BoxCollider2D boxCollider2D;
    KeyCode toggleKey_UseTool = KeyCode.F;
    PlayerInventory playerInventory;

    Vector3Int targetCell = Vector3Int.zero;
    Vector3 targetCellCenter = Vector3.zero;

    private Camera camera;
    

    void Awake()
    {
        playerMovement = GetComponent<Player_Movement>();
        rb = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        playerInventory = GetComponent<PlayerInventory>();
        camera = Camera.main;
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (InventoryUI.IsOpen)
        {
            selectedTileSprite.gameObject.SetActive(false);
            return;
        }
    

        targetCell = GetTargetCell();
        targetCellCenter = IslandGeneral.Instance.GetCellCenter(targetCell);

        SelectionTile();

        if(Input.GetKeyDown(toggleKey_UseTool))
        {
            UseSelectedItem();
        }

    }

    public Vector3Int GetMouseCell()
    {
        Vector3 mousePos = Input.mousePosition;
        Vector2 cameraPos = camera.ScreenToWorldPoint(mousePos);
        return IslandGeneral.Instance.GetCell(cameraPos);
    }

    public Vector3Int GetPlayerCell()
    {
        return IslandGeneral.Instance.GetCell(rb.position + boxCollider2D.offset);
    }

    public Vector3Int GetTargetCell()
    {
        Vector3Int mouseCellPos = GetMouseCell();
        Vector3Int playerCellPos = GetPlayerCell();

        Vector3Int difference = mouseCellPos - playerCellPos;
        difference.x = Mathf.Clamp(difference.x, -selectedRange, +selectedRange);
        difference.y = Mathf.Clamp(difference.y, -selectedRange, +selectedRange);
        return playerCellPos + difference;
    }

    public void SelectionTile()
    {

        selectedTileSprite.gameObject.SetActive(true);
        selectedTileSprite.position = targetCellCenter;  
    }

    public void UseSelectedItem()
    {
        if(PlantManager.Instance.GetPlant(targetCell) != null)
        {
            if (PlantManager.Instance.GetPlant(targetCell).IsMature())
            {
                Harvest();
            }
            return;
        }
        if(hotbarUI.SelectedStack.IsEmpty) return;
        if(hotbarUI.SelectedStack.Item.ToolType != ToolType.None)
        {
            UseTool();
        }
        else if(hotbarUI.SelectedStack.Item.Type == ItemType.Seed)
        {
            UseSeed();
        }
    }
    public void UseTool()
    {
        if(hotbarUI.SelectedStack.Item.ToolType == ToolType.Hoe)
        {
            UseHoe();
        }
    }
    public void UseHoe()
    {
        IslandGeneral.Instance.TryTill(targetCell);
    }
    public void UseSeed()
    {
        if(!IslandGeneral.Instance.IsTilled(targetCell)) return;
        if(PlantManager.Instance.HasPlant(targetCell)) return;
        if(hotbarUI.SelectedStack.Item.PlantData == null) return;

        ItemData item = hotbarUI.SelectedStack.Item;
        int removedAmount = playerInventory.Inventory.RemoveAt(hotbarUI.SelectedIndex, 1);
        if (removedAmount <= 0) return;
        PlantManager.Instance.TryPlant(targetCell, item.PlantData);
    }
    public void Harvest()
    {
        Plant plantToHarvest = PlantManager.Instance.GetPlant(targetCell);
        int remainingHarvest = 0;
        int remainingSeed = 0;


        if(plantToHarvest.PlantData.HarvestItem != null)
        {
            remainingHarvest = playerInventory.Inventory.Add(plantToHarvest.PlantData.HarvestItem,plantToHarvest.PlantData.HarvestAmount);
        }
        if(plantToHarvest.PlantData.SeedItem != null)
        {
            remainingSeed = playerInventory.Inventory.Add(plantToHarvest.PlantData.SeedItem,plantToHarvest.PlantData.SeedAmount);
        }

        if(remainingHarvest > 0)
        {
            IslandGeneral.Instance.DropItem(targetCell,plantToHarvest.PlantData.HarvestItem,remainingHarvest);
        }
        if(remainingSeed > 0)
        {
            IslandGeneral.Instance.DropItem(targetCell,plantToHarvest.PlantData.SeedItem,remainingSeed);
        }

        PlantManager.Instance.RemovePlant(targetCell);

    }
}
