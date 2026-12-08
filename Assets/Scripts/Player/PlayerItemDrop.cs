using UnityEngine;

public class PlayerItemDrop : MonoBehaviour
{
    [SerializeField] HotbarUI hotbar;
    [SerializeField] WorldItem worldItemPrefab;

    PlayerInventory playerInventory;
    Player_Movement playerMovement;
    PlayerHealth playerHealth;
    Rigidbody2D rb;

    float dropDistance = 0.7f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInventory = GetComponent<PlayerInventory>();
        playerMovement = GetComponent<Player_Movement>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if(PauseMenu.isPaused) return;
        if(playerHealth.isDead) return;

        bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        ItemStack selectedStack = hotbar.SelectedStack;
        if(selectedStack.IsEmpty) return;

        if (Input.GetKeyDown(KeyCode.Q) && !InventoryUI.IsOpen)
        {
            int amount = ctrlHeld ? selectedStack.Amount : 1;
            Drop(selectedStack, amount);
        }

    }

    void Drop(ItemStack selectedStack,int dropAmount)
    {
 
        ItemData item = selectedStack.Item;

        int removedAmount = playerInventory.Inventory.RemoveAt(hotbar.SelectedIndex, dropAmount);
        if (removedAmount <= 0) return;


        Vector2 spawnPosition = rb.position + playerMovement.facing * dropDistance;
        WorldItem droppedItem = Instantiate(worldItemPrefab,spawnPosition, Quaternion.identity);
        droppedItem.Init(item,removedAmount);
    }

    
}
