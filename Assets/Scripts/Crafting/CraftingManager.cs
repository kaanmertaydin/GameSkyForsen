using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CraftingManager : MonoBehaviour
{
    private PlayerInventory playerInventory;
    private Rigidbody2D rb;
    private Inventory inventory;
    private Inventory craftingInventory;
    private Inventory craftingOutputInventory;

    [SerializeField] RecipeList recipeList;
    CraftingRecipe craftingRecipe;

    void Awake()
    {
        playerInventory = GetComponent<PlayerInventory>();
        rb = GetComponent<Rigidbody2D>();
        inventory = playerInventory.Inventory;
        craftingInventory = playerInventory.CraftingInventory;
        craftingOutputInventory = playerInventory.CraftingOutputInventory;

        craftingInventory.OnChanged += OnGridChanged;
    }
    
    private void OnGridChanged()
    {
        craftingRecipe = FindRecipe();
        if(craftingRecipe != null)
        {
            craftingOutputInventory.GetSlot(0).Clear();
            craftingOutputInventory.Add(craftingRecipe.Result,craftingRecipe.ResultAmount);
        }
        else
        {
            craftingOutputInventory.GetSlot(0).Clear();
        }
    }
    private CraftingRecipe FindRecipe()
    {
        if(recipeList == null) return null;
        CraftingRecipe[] recipes = recipeList.CraftingRecipes;

        for(int i = 0; i < recipes.Length; i++)
        {
            if(recipes[i] == null) continue;
            
            if(recipes[i].CraftingType == CraftingType.Shapeless)
            {
                if (CheckShapeless(recipes[i]))
                {
                    return recipes[i];
                }
            }
            else if(recipes[i].CraftingType == CraftingType.Shaped)
            {
                if (CheckShaped(recipes[i]))
                {
                    return recipes[i];
                }
            }
        }
        return null;
    }

    public bool Craft()
    {
        CraftingRecipe currentRecipe = FindRecipe();

        if(currentRecipe == null) return false;
  
        for(int i = 0; i < craftingInventory.SlotCount; i++)
        {
            ItemStack currentStack = craftingInventory.GetSlot(i);
            if(currentStack != null && !currentStack.IsEmpty)
            {
                craftingInventory.RemoveAt(i,1);
            }
                
        }

        int remainingOutput = inventory.Add(currentRecipe.Result, currentRecipe.ResultAmount);
        if (remainingOutput > 0)
        {
            IslandGeneral.Instance.DropItem(IslandGeneral.Instance.GetCell(rb.position), currentRecipe.Result,remainingOutput);
        }
        
        return true;
    }

    public bool CheckShaped(CraftingRecipe recipe)
    {
        if(recipe == null || recipe.ShapedCraft == null || recipe.ShapedCraft.Length != 9) return false;

        ItemData[] craftingGrid = new ItemData[craftingInventory.SlotCount]; 
        for(int i = 0; i < craftingGrid.Length; i++)
        {
            ItemStack currentSlot = craftingInventory.GetSlot(i);
            if(currentSlot != null && !currentSlot.IsEmpty)
            {
                craftingGrid[i] = currentSlot.Item;
            }
        }

        ItemData[] recipeTemp = new ItemData[9];
        recipeTemp = recipe.ShapedCraft;

        if(CheckShapedMaches(craftingGrid,recipe.ShapedCraft))
        {
            return true;
        }
        else if(recipe.CraftingDirection == CraftingDirection.Mirrored)
        {
            if(CheckShapedMaches(craftingGrid,recipe.ShapedCraft)) return true;

            (recipeTemp[0],recipeTemp[2]) = (recipeTemp[2],recipeTemp[0]);
            (recipeTemp[3],recipeTemp[5]) = (recipeTemp[5],recipeTemp[3]);
            (recipeTemp[6],recipeTemp[8]) = (recipeTemp[8],recipeTemp[6]);

            if(CheckShapedMaches(craftingGrid,recipeTemp)) return true;
        }
        return false;

        
    }

    public bool CheckShapedMaches(ItemData[] craftingGrid, ItemData[] recipeGrid)
    {
        var craftingBox = BoundingBoxShaped(craftingGrid);
        var recipeBox = BoundingBoxShaped(recipeGrid);

        if(craftingBox == null || recipeBox == null) return false;

        int minX_c = craftingBox.Value.Item1;
        int minY_c = craftingBox.Value.Item2; 
        int maxX_c = craftingBox.Value.Item3; 
        int maxY_c = craftingBox.Value.Item4;

        int minX_r = recipeBox.Value.Item1;
        int minY_r = recipeBox.Value.Item2; 
        int maxX_r = recipeBox.Value.Item3; 
        int maxY_r = recipeBox.Value.Item4;

        int width_c = maxX_c - minX_c;
        int width_r = maxX_r - minX_r;
        int height_c = maxY_c - minY_c;
        int height_r = maxY_r - minY_r;

        if(width_c != width_r || height_c != height_r) return false;

        for (int dy = 0; dy <= height_c; dy++)
        {
            for (int dx = 0; dx <= width_c; dx++)
            {
                int recipeX = minX_r + dx;
                int recipeY = minY_r + dy;
                int craftingX = minX_c + dx;
                int craftingY = minY_c + dy;

                int recipeIndex = recipeY * 3 + recipeX;
                int craftingIndex = craftingY * 3 + craftingX;

                ItemData recipeItem = recipeGrid[recipeIndex];
                ItemData craftingItem = craftingGrid[craftingIndex];
                if (recipeItem != craftingItem)
                {
                    return false;
                }
            }
        }

        return true;
    }
    public bool CheckShapeless(CraftingRecipe recipe)
    {
        if(recipe == null || recipe.Ingredients == null) return false;

        List<ItemData> itemsInCrafting = new List<ItemData>();
        for(int i = 0; i < craftingInventory.SlotCount; i++)
        {
            ItemStack currentStack = craftingInventory.GetSlot(i);

            if(currentStack != null && !currentStack.IsEmpty)
            {
                itemsInCrafting.Add(currentStack.Item);
            }
        }
        
        if(itemsInCrafting.Count == 0 ) return false;

        int totalItemAmountInRecipe = 0;

        foreach(ItemAmount ingredient in recipe.Ingredients)
        {
            if(ingredient == null || ingredient.Item == null || ingredient.Amount <= 0) return false;

            totalItemAmountInRecipe += ingredient.Amount;
        }

        if(totalItemAmountInRecipe != itemsInCrafting.Count) return false;

        foreach(ItemAmount ingredientStack in recipe.Ingredients)
        {
            if(ingredientStack == null || ingredientStack.Item == null || ingredientStack.Amount <= 0) return false;

            for(int i = 0; i < ingredientStack.Amount; i++)
            {
                int foundIndex = itemsInCrafting.IndexOf(ingredientStack.Item);

                if(foundIndex < 0)
                {
                    return false;
                }
                else
                {
                    itemsInCrafting.RemoveAt(foundIndex);
                }
            }
        }
        if(itemsInCrafting.Count == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public (int, int, int, int)? BoundingBoxShaped(ItemData[] items)
    {
        if (items == null || items.Length == 0) return null;

        int x = 0;
        int y = 0;
        List<int> xList = new List<int>();
        List<int> yList = new List<int>();

        for(int i = 0; i < items.Length; i++)
        {
            if(items[i] == null) continue;
            x = i % 3;
            y = i / 3;
            xList.Add(x);
            yList.Add(y);
        }

        if (xList.Count == 0 || yList.Count == 0) return null;

        int minX = xList.Min(); int minY = yList.Min(); int maxX = xList.Max(); int maxY = yList.Max();

        return (minX, minY, maxX, maxY);
    }
}