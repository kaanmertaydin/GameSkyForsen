using UnityEngine;

public class Plant : MonoBehaviour
{
    private PlantData plantData;
    private Vector3Int cell;
    private SpriteRenderer spriteRenderer;

    [SerializeField] private int stage;
    [SerializeField] private float timer;

    public PlantData PlantData => plantData;
    public Vector3Int Cell => cell;



    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        if(plantData == null) return;
        if(IsMature()) return;

        timer += Time.deltaTime;
        StageGrowth();
    }

    public void Init(PlantData newPlantData,Vector3Int newCell)
    {
        plantData = newPlantData;
        cell = newCell;
        timer = 0;
        stage = 0;
        RefreshSprite();
    }

    public void AddGrowth(float seconds)
    {
        if(IsMature()) return;
        if(seconds <= 0) return;

        timer += seconds;
        StageGrowth();
    }

    public void StageGrowth()
    {
        while(!IsMature() && timer >= plantData.GrowthStageDurations[stage])
        {
            timer -= plantData.GrowthStageDurations[stage];
            stage++;
        }
        RefreshSprite();
    }

    public bool IsMature()
    {
        if(plantData != null && stage >= plantData.GrowthStageSprites.Length - 1)
        {
            return true;
        }
        return false;
    }
    public void RefreshSprite()
    {
        if(plantData == null) return;

        spriteRenderer.sprite = plantData.GrowthStageSprites[stage];
    }
}
