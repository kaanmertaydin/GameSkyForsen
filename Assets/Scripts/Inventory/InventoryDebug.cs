using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
public class InventoryDebug : MonoBehaviour
{
    [SerializeField] private ItemData hoe;
    [SerializeField] private ItemData seed;
    [SerializeField] private ItemData essence;
    [SerializeField] private ItemData wood;
    [SerializeField] private ItemData stick;
    [SerializeField] private ItemData stone;

    [SerializeField] private RecipeData recipe;

    private PlayerCrafter playerCrafter;
    private Inventory inventory;

    void Awake()
    {
        playerCrafter = GetComponent<PlayerCrafter>();
    }

    private void Start()
    {
        inventory = GetComponent<PlayerInventory>().Inventory;
        inventory.OnChanged += PrintInventory;
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.OnChanged -= PrintInventory;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            int left = inventory.Add(wood, 10);
            Debug.Log("Wood +10, sığmayan: " + left);
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {
            int left = inventory.Add(seed, 5);
            Debug.Log("Seed +5, sığmayan: " + left);
        }

        if (Input.GetKeyDown(KeyCode.F3))
        {
            bool ok = inventory.Remove(wood, 5);
            Debug.Log("Wood -5, başarılı: " + ok);
        }

        if (Input.GetKeyDown(KeyCode.F4))
        {
            int left = inventory.Add(hoe, 1);
            Debug.Log("Hoe +1, sığmayan: " + left);
        }

        if (Input.GetKeyDown(KeyCode.F6))
        {
            inventory.Add(stick, 5);
            inventory.Add(stone, 5);
        }

        if (Input.GetKeyDown(KeyCode.F7))
        {
            int left = inventory.Add(essence, 10);
            Debug.Log("Essence +10, sığmayan: " + left);
        }

        if (Input.GetKeyDown(KeyCode.F10))
        {
            PrintInventory();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            playerCrafter.Craft(recipe);
        }
    }

    private void PrintInventory()
    {
        string text = "--- Envanter ---\n";
        for (int i = 0; i < inventory.SlotCount; i++)
        {
            ItemStack s = inventory.GetSlot(i);
            if (s.IsEmpty) continue;
            text += i + ": " + s.Item.DisplayName + " x" + s.Amount + "\n";
        }
        Debug.Log(text);
    }
}