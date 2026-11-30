using UnityEngine;

[CreateAssetMenu(fileName = "PlantData", menuName = "Game/Plant")]
public class PlantData : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string plantName;
    [SerializeField] private Sprite[] growthStageSprites;
    [SerializeField] private float[] growthStageDurations;
    [SerializeField] private ItemData harvestItem;
    [SerializeField] private ItemData seedItem;
    [SerializeField, Min(0)] private int harvestAmount;
    [SerializeField, Min(0)] private int seedAmount;

    public string Id => id;
    public string PlantName => plantName;
    public Sprite[] GrowthStageSprites => growthStageSprites;
    public float[] GrowthStageDurations => growthStageDurations;
    public ItemData HarvestItem => harvestItem;
    public ItemData SeedItem => seedItem;
    public int HarvestAmount => harvestAmount;
    public int SeedAmount => seedAmount;
}
