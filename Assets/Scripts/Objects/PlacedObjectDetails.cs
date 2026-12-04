using UnityEngine;

public class PlacedObjectDetails : MonoBehaviour
{
    private ItemData item;

    public ItemData Item => item;

    public void Init(ItemData newItemData)
    {
        item = newItemData;
    }
}
