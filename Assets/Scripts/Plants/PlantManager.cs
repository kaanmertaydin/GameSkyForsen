using System.Collections.Generic;
using UnityEngine;

public class PlantManager : MonoBehaviour
{
    public static PlantManager Instance;
    [SerializeField] Plant plantPrefab;
    Dictionary<Vector3Int, Plant> plants = new Dictionary<Vector3Int, Plant>();

    [SerializeField] Vector3 plantOffset = new Vector3(0,0.25f,0);

    void Awake()
    {
        Instance = this;
    }

    public bool HasPlant(Vector3Int cell)
    {
        return plants.ContainsKey(cell);
    }

    public Plant GetPlant(Vector3Int cell)
    {
        if (plants.TryGetValue(cell, out Plant plant))
            {
                return plant;
            }
            return null;
    }

    public bool TryPlant(Vector3Int cell, PlantData plantData)
    {
        if(HasPlant(cell)) return false;

        Plant newPlant = Instantiate(plantPrefab, IslandGeneral.Instance.GetCellCenter(cell) + plantOffset, Quaternion.identity);
        newPlant.Init(plantData,cell);
        plants.Add(cell,newPlant);

        return true;
    }

    public void RemovePlant(Vector3Int cell)
    {
        if(!HasPlant(cell)) return;
        Plant plantToDestroy = GetPlant(cell);
        if(plantToDestroy == null) return;

        plants.Remove(cell);
        Destroy(plantToDestroy.gameObject);

    }
}
