using UnityEngine;
using UnityEngine.Tilemaps;

public class IslandGeneral : MonoBehaviour
{
  public static IslandGeneral Instance;

  [SerializeField] private Tilemap groundTilemap;
  [SerializeField] private Tilemap soilTilemap;
  [SerializeField] private Tilemap waterTilemap;

  [SerializeField] private TileBase TilledSoil;

  [SerializeField] WorldItem worldItemPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public bool IsWalkable(Vector2 worldPosition)
    {
        Vector3Int cell = GetCell(worldPosition);
        return groundTilemap.HasTile(cell);
    }

    public Vector3Int GetCell(Vector2 worldPosition)
    {
        return groundTilemap.WorldToCell(worldPosition);
    }

    public Vector3 GetCellCenter(Vector3Int cell)
    {
        return groundTilemap.GetCellCenterWorld(cell);
    }
    public bool HasGround(Vector3Int cell)
    {
        return groundTilemap.HasTile(cell);
    }
    public bool HasWater(Vector3Int cell)
    {
        return waterTilemap.HasTile(cell);
    }
    public bool IsTilled(Vector3Int cell)
    {
        return soilTilemap.HasTile(cell);
    }   
    public bool IsTillable(Vector3Int cell)
    {
        if(HasGround(cell) && !HasWater(cell) && !IsTilled(cell))
        {
            return true;
        }
        return false;
    }
    public bool TryTill(Vector3Int cell)
    {
        if (IsTillable(cell))
        {
            soilTilemap.SetTile(cell,TilledSoil);
            return true;
        }
        return false;
    }
    public void DropItem(Vector3Int cell, ItemData item, int droppedAmount)
    {
        Vector3 centerCellPosition = GetCellCenter(cell);
        WorldItem droppedItem = Instantiate(worldItemPrefab,centerCellPosition, Quaternion.identity);
        droppedItem.Init(item,droppedAmount);
    }

}
