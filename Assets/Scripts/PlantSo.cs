using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Plant", menuName = "Plants/Plant")]
public class PlantSo : ScriptableObject
{
    public string plantName;
    public List<GameObject> PlantPrefabs;
    
    [Header("Harvest Settings")]
    public GameObject HarvestPrefab;
    
    [Min(1)]
    public int DropAmount = 1;

    public float CropTime;

    public int MaxStage { get { return PlantPrefabs.Count; } }

    public GameObject GetPlantByStage(int stage)
    {
        if (stage < 0 || stage >= MaxStage) return null;
        return PlantPrefabs[stage];
    }
}