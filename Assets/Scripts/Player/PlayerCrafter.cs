using UnityEngine;

public class PlayerCrafter : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerInventory playerInventory;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInventory = GetComponent<PlayerInventory>();

    }

    public bool CanCraft(RecipeData recipe)
    {
        if(recipe == null || recipe.Inputs == null || recipe.Output == null || recipe.Output.Item == null || recipe.Inputs.Length == 0)
        {
            return false;
        }

        foreach(ItemAmount input in recipe.Inputs)
        {
            if(input == null)
            {
                return false;
            }
            if(!playerInventory.Inventory.Has(input.Item, input.Amount))
            {
                return false;
            }
        }

        return true;
    }

    public bool Craft(RecipeData recipe)
    {
        if(!CanCraft(recipe)) return false;

        foreach(ItemAmount input in recipe.Inputs)
        {
            playerInventory.Inventory.Remove(input.Item, input.Amount);

        }
        int remainingOutput = playerInventory.Inventory.Add(recipe.Output.Item, recipe.Output.Amount);
        if (remainingOutput > 0)
        {
            IslandGeneral.Instance.DropItem(IslandGeneral.Instance.GetCell(rb.position), recipe.Output.Item,remainingOutput);
        }
        return true;
    }
}
