using System;
using UnityEngine;

[Serializable]
public class ItemAmount
{
    [SerializeField] private ItemData itemData;
    [SerializeField, Min(1)] private int amount;

    public ItemData Item => itemData;
    public int Amount => amount;
}
