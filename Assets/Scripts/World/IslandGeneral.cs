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

  [SerializeField] private AudioClip tillClip;
  [SerializeField] private AudioClip grassClip;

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
        if(ObjectManager.Instance.HasObject(cell)) return false;
        
        if(HasGround(cell) && !HasWater(cell) && !IsTilled(cell) )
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
            AudioManager.Instance.PlaySFX(tillClip,transform, 1f);
            return true;
        }
        return false;
    }

    public bool TryPlaceGround(Vector3Int cell, TileBase tile)
    {
        if(HasGround(cell)) return false;
        if(HasWater(cell)) return false;
        if(!CheckTileNeighbors(cell)) return false;

        groundTilemap.SetTile(cell,tile);
        AudioManager.Instance.PlaySFX(grassClip,transform, 1f);

        return true;
    }

    public bool CheckTileNeighbors(Vector3Int cell)
    {
        Vector3Int[] neighborCells =
        {
            cell + Vector3Int.up,
            cell + Vector3Int.down,
            cell + Vector3Int.left,
            cell + Vector3Int.right
        };

        foreach(var neighbor in neighborCells)
        {
            if(HasGround(neighbor)) return true;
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
