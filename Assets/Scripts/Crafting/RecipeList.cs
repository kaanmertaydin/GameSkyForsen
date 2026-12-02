using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Game/RecipeList")]
public class RecipeList : ScriptableObject
{
    [SerializeField] private CraftingRecipe[] craftingRecipes;

    public CraftingRecipe[] CraftingRecipes => craftingRecipes;
}
