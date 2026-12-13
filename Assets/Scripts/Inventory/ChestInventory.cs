using UnityEngine;

public class ChestInventory : MonoBehaviour
{
    private int slotCount = 9;
    public Inventory inventory{get; private set;}
    void Awake()
    {
        inventory = new Inventory(slotCount);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
