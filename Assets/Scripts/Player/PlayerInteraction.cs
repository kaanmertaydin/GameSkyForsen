using System;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    KeyCode toggleKey_UseTool = KeyCode.F;
    KeyCode toggleKey_AddGrowth = KeyCode.H;

    [SerializeField] HotbarUI hotbarUI;
    [SerializeField] InventoryUI inventoryUI;
    [SerializeField] Transform selectedTileSprite;
    [SerializeField] int selectedRange = 1;

    Player_Movement playerMovement;
    Rigidbody2D rb;
    BoxCollider2D boxCollider2D;
    PlayerInventory playerInventory;
    PlayerHealth playerHealth;

    Vector3Int targetCell = Vector3Int.zero;
    Vector3 targetCellCenter = Vector3.zero;

    [SerializeField] public AudioClip swipe;

    private Camera camera;
    

    void Awake()
    {
        playerMovement = GetComponent<Player_Movement>();
        rb = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        playerInventory = GetComponent<PlayerInventory>();
        playerHealth = GetComponent<PlayerHealth>();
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
        if(PauseMenu.isPaused) return;
        if(playerHealth.isDead) return;
    

        targetCell = GetTargetCell();
        targetCellCenter = IslandGeneral.Instance.GetCellCenter(targetCell);

        SelectionTile();

        if(Input.GetKeyDown(toggleKey_UseTool))
        {
            UseSelectedItem();
        }

        if (Input.GetKeyDown(toggleKey_AddGrowth))
        {
            PlantManager.Instance.AddGrowthInRange(GetPlayerCell(),1,5);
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
        GameObject targetObject = ObjectManager.Instance.GetObject(targetCell);
        if (targetObject != null && targetObject.TryGetComponent<ChestInventory>(out ChestInventory chestInv))
        {
            bool holdingRemoveTool = false;

            if (!hotbarUI.SelectedStack.IsEmpty)
            {
                ToolType heldTool = hotbarUI.SelectedStack.Item.ToolType;
                holdingRemoveTool = heldTool == ToolType.Axe || heldTool == ToolType.Pickaxe;
            }

            if (!holdingRemoveTool)
            {
                inventoryUI.OpenChest(chestInv.inventory);
                return;
            }
        }
        if (targetObject != null && targetObject.TryGetComponent<PortalTeleport>(out PortalTeleport portal))
        {
            portal.TeleportPlayer();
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
        else if(hotbarUI.SelectedStack.Item.Type == ItemType.Placeable)
        {
            UsePlaceable();
        }
    }
    public void UsePlaceable()
    {
        if(hotbarUI.SelectedStack.Item.BaseTile != null)
        {
            if (IslandGeneral.Instance.TryPlaceGround(targetCell, hotbarUI.SelectedStack.Item.BaseTile))
            {
                playerInventory.Inventory.RemoveAt(hotbarUI.SelectedIndex, 1);
            }
        }
        else if(hotbarUI.SelectedStack.Item.PlacedObject != null)
        {
            if (ObjectManager.Instance.TryPlace(targetCell, hotbarUI.SelectedStack.Item))
            {
                playerInventory.Inventory.RemoveAt(hotbarUI.SelectedIndex, 1);
            }
        }
    }
    public void UseTool()
    {
        if(hotbarUI.SelectedStack.Item.ToolType == ToolType.Hoe)
        {
            UseHoe();
        }
        else if(hotbarUI.SelectedStack.Item.ToolType == ToolType.Axe)
        {
            UseAxe();
        }
        else if(hotbarUI.SelectedStack.Item.ToolType == ToolType.Pickaxe)
        {
            UsePickaxe();
        }
        else if(hotbarUI.SelectedStack.Item.ToolType == ToolType.Sword)
        {
            UseSword();
        }
        else if(hotbarUI.SelectedStack.Item.ToolType == ToolType.Wand)
        {
            UseWand();
        }
    }
    public void UseHoe()
    {
        IslandGeneral.Instance.TryTill(targetCell);
    }
    public void UsePickaxe()
    {
        UseRemoveTool();
    }
    public void UseAxe()
    {
        UseRemoveTool();
    }
    public void UseSword()
    {
        Collider2D[] allTargetObjects = Physics2D.OverlapCircleAll(targetCellCenter, 0.5f);
        foreach( var targetObject in allTargetObjects)
        {
            if (targetObject.gameObject.CompareTag("Enemy"))
            {
                Enemy enemy = targetObject.GetComponent<Enemy>();
                if(enemy == null) continue;
                enemy.TakeDamage(hotbarUI.SelectedStack.Item.Damage);
                AudioManager.Instance.PlaySFX(swipe,transform,1f);

            }
        }
    }
    public void UseWand()
    {
        ShootProjectile(hotbarUI.SelectedStack.Item.Damage,gameObject,hotbarUI.SelectedStack.Item.ProjectilePrefab);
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
    public void UseRemoveTool()
    {
        GameObject objectToRemove = ObjectManager.Instance.GetObject(targetCell);
        if(objectToRemove == null) return;
        if(objectToRemove != null && objectToRemove.TryGetComponent<ChestInventory>(out ChestInventory chestInv))
        {
            if (!chestInv.inventory.IsEmpty()) return;
        }

        PlacedObjectDetails objectToRemoveDetails = objectToRemove.GetComponent<PlacedObjectDetails>();
        if(objectToRemoveDetails == null) return;
        
        ItemData item = objectToRemoveDetails.Item;

        ObjectManager.Instance.RemoveObject(targetCell);

        if(item != null)
        {
            IslandGeneral.Instance.DropItem(targetCell, item, 1);
        }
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
    public void ShootProjectile(int damage, GameObject source, GameObject projectilePrefab)
    {
        Vector3 mousePos = Input.mousePosition;
        Vector2 cameraPos = camera.ScreenToWorldPoint(mousePos);
        Vector2 playerPosition = transform.position;
        Vector2 direction = (cameraPos - playerPosition).normalized;
        
        if(direction == Vector2.zero)
        {
            direction = playerMovement.facing;
        }

        GameObject newProjectile = Instantiate(projectilePrefab,playerPosition + (direction * 0.5f),Quaternion.identity);
        Projectile newProjectileScript = newProjectile.GetComponent<Projectile>();
        newProjectileScript.Init(direction,damage,source, projectilePrefab);


    }
}
