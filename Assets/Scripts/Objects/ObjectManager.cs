using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public static ObjectManager Instance;

    Dictionary<Vector3Int, GameObject> placedObjects = new Dictionary<Vector3Int, GameObject>();


    void Awake()
    {
        Instance = this;
    }

    public bool HasObject(Vector3Int cell)
    {
        return placedObjects.ContainsKey(cell);
    }
    public GameObject GetObject(Vector3Int cell)
    {
        if (placedObjects.TryGetValue(cell, out GameObject placedObject))
            {
                return placedObject;
            }
            return null;
    }
    public bool TryPlace(Vector3Int cell, ItemData item)
    {
        if(item == null) return false;
        if(HasObject(cell)) return false;
        if(!IslandGeneral.Instance.HasGround(cell)) return false;
        if(IslandGeneral.Instance.HasWater(cell)) return false;
        if(PlantManager.Instance.HasPlant(cell)) return false;

        GameObject placedObject = item.PlacedObject;

        if(placedObject == null) return false;

        GameObject newObject = Instantiate(placedObject, IslandGeneral.Instance.GetCellCenter(cell), Quaternion.identity);
        PlacedObjectDetails newObjectDetails =  newObject.GetComponent<PlacedObjectDetails>();
        if( newObjectDetails == null)
        {
            newObjectDetails = newObject.AddComponent<PlacedObjectDetails>();
        }

        newObjectDetails.Init(item);

        placedObjects.Add(cell, newObject);

        return true;
    }

    public void RemoveObject(Vector3Int cell)
    {
        if(!HasObject(cell)) return;

        GameObject objectToDestroy = GetObject(cell);
        if(objectToDestroy == null) return;

        placedObjects.Remove(cell);
        Destroy(objectToDestroy.gameObject);
    }
}
