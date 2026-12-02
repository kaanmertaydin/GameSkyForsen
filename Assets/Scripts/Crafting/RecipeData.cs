using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Game/Recipe")]
public class RecipeData : ScriptableObject
{
    [SerializeField] private ItemAmount[] inputs;
    [SerializeField] private ItemAmount output;
    [SerializeField] private string displayName;

    public ItemAmount[] Inputs => inputs;
    public ItemAmount Output => output;
    public string DisplayName
    {
        get
        {
            if (!string.IsNullOrEmpty(displayName))
                return displayName;

            if (output != null && output.Item != null)
                return output.Item.DisplayName;

            return "";
        }
    }
}
