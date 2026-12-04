using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Game/CraftingRecipe")]
public class CraftingRecipe : ScriptableObject
{
    [SerializeField] private CraftingType craftingType;

    [SerializeField] private ItemData result;
    [SerializeField, Min(1)] private int resultAmount = 1;

    [SerializeField] private ItemAmount[] ingredients;
    [SerializeField] private ItemData[] shapedCraft = new ItemData[9];
    [SerializeField] private CraftingDirection craftingDirection;


    public CraftingType CraftingType => craftingType;
    public ItemData Result => result;
    public int ResultAmount => resultAmount;
    public ItemAmount[] Ingredients => ingredients;
    public ItemData[] ShapedCraft => shapedCraft;
    public CraftingDirection CraftingDirection => craftingDirection;

}
