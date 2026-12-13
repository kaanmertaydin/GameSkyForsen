using UnityEngine;
using UnityEngine.Tilemaps;

public enum ItemType
{
    Tool,
    Seed,
    Material,
    Placeable
}

public enum ToolType
{
    None,
    Hoe,
    Axe,
    Pickaxe,
    Sword,
    Wand
}

[CreateAssetMenu(fileName = "ItemData", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField, Min(1)] private int maxStack = 99;
    [SerializeField] private ItemType type;
    [SerializeField] private ToolType toolType;
    [SerializeField] private PlantData plantData;
    [SerializeField] private TileBase baseTile;
    [SerializeField] private GameObject placedObject;
    [SerializeField] private int damage;
    [SerializeField] private GameObject projectilePrefab;

    public string Id => id;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public int MaxStack => maxStack;
    public ItemType Type => type;
    public ToolType ToolType => toolType;
    public PlantData PlantData => plantData;
    public TileBase BaseTile => baseTile;
    public GameObject PlacedObject => placedObject;
    public int Damage => damage;
    public GameObject ProjectilePrefab => projectilePrefab;
}


