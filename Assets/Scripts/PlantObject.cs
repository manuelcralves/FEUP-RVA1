using UnityEngine;

public class PlantObject : MonoBehaviour, ITimeTracker
{
    private PlantSo plant;
    private WaterableSoil assignedSoil;

    private int currentStage;
    private float currentTime;
    private GameObject currentPlant;
    private bool isFinished = false;

    public void Initialize(PlantSo plantData, WaterableSoil soil)
    {
        this.plant = plantData;
        this.assignedSoil = soil;
        TimeManager.instance.RegisterTracker(this);

        if (plant.GetPlantByStage(currentStage) != null)
        {
            currentPlant = Instantiate(plant.GetPlantByStage(currentStage), transform);
        }
    }

    public void OnTimeTick(float deltaTime)
    {
        if (isFinished || plant == null) return;

        float multiplier = (assignedSoil != null && assignedSoil.isBeingWatered) ? 1.5f : 1.0f;
        currentTime += deltaTime * multiplier;

        if (currentTime >= plant.CropTime)
        {
            currentTime = 0f;

            if (currentStage < plant.PlantPrefabs.Count - 1)
            {
                currentStage++;
                if (currentPlant != null) Destroy(currentPlant);
                
                GameObject nextPrefab = plant.GetPlantByStage(currentStage);
                if (nextPrefab != null)
                {
                    currentPlant = Instantiate(nextPrefab, transform);
                }
            }
            else
            {
                isFinished = true;
                Debug.Log($"Plant {plant.plantName} fully grown!");
                TimeManager.instance.UnregisterTracker(this);
            }
        }
    }

    private void OnDestroy()
    {
        if (TimeManager.instance != null) 
            TimeManager.instance.UnregisterTracker(this);
    }
}