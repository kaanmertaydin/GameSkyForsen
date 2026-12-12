using Unity.Collections;
using UnityEngine;

public class WorldItem : MonoBehaviour
{

    [SerializeField] public ItemData item;
    [SerializeField] public int amount;

    private float pickupDelay = 0.5f;
    private float spawnTime;
    private SpriteRenderer spriteRenderer;

    [SerializeField] private AudioClip pickupClip;


    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        spawnTime = Time.time;
        RefreshSprite();
    }

    public void Init(ItemData newItem, int newAmount)
    {
        item = newItem;
        amount = newAmount;
        spawnTime = Time.time;
        RefreshSprite();
    }

    void RefreshSprite()
    {
        if(item != null)
        {
            spriteRenderer.sprite = item.Icon;
        }
    }

    void OnTriggerStay2D(Collider2D collidedObject)
    {
        if(Time.time - spawnTime < pickupDelay) return;
        if(item == null || amount <= 0) return;
   
        PlayerInventory playerInventory = collidedObject.GetComponentInParent<PlayerInventory>();
        if(playerInventory == null) return;

        amount = playerInventory.Inventory.Add(item, amount);

        AudioManager.Instance.PlaySFX(pickupClip,transform,1f);

        if(amount <= 0){Destroy(gameObject);}
    
    }
}
