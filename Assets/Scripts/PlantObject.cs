using UnityEngine;

public class PlantObject : MonoBehaviour, ITimeTracker
{
    [Header("Settings")]
    public PlantSo plant;
    [Tooltip("Progress UI prefab to display growth")]
    public GameObject progressUiPrefab;
    public float uiHeightOffset = 0.5f;

    private WaterableSoil assignedSoil;
    private int currentStage;
    private float currentTime;
    private GameObject currentPlant;
    private bool isFinished = false;
    private PlantUI activeUI;

    public void Initialize(PlantSo plantData, WaterableSoil soil)
    {
        this.plant = plantData;
        this.assignedSoil = soil;
        TimeManager.instance.RegisterTracker(this);

        if (plant.GetPlantByStage(currentStage) != null)
        {
            currentPlant = Instantiate(plant.GetPlantByStage(currentStage), transform);
        }

        if (progressUiPrefab != null)
        {
            GameObject uiObj = Instantiate(progressUiPrefab, transform.position + Vector3.up * uiHeightOffset, Quaternion.identity, transform);
            activeUI = uiObj.GetComponent<PlantUI>();
            activeUI.UpdateProgress(0);
        }
    }

    public void OnTimeTick(float deltaTime)
    {
        if (isFinished || plant == null) return;

        float multiplier = (assignedSoil != null && assignedSoil.isBeingWatered) ? 1.5f : 1.0f;
        currentTime += deltaTime * multiplier;
        UpdateProgressUI();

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

                if (currentStage == plant.PlantPrefabs.Count - 1)
                {
                    FinishGrowth();
                }
            }
        }
    }

    private void UpdateProgressUI()
    {
        if (activeUI == null) return;

        int growthStages = plant.PlantPrefabs.Count - 1;
        float totalDuration = plant.CropTime * growthStages;
        float currentTotalTime = (currentStage * plant.CropTime) + currentTime;
        float percentage = currentTotalTime / totalDuration;

        activeUI.UpdateProgress(percentage);
    }

    private void FinishGrowth()
    {
        isFinished = true;
        Debug.Log($"Plant {plant.plantName} fully grown!");
        TimeManager.instance.UnregisterTracker(this);

        if (activeUI != null)
        {
            activeUI.Toggle(false); 
        }
    }

    public bool IsFinished()
    {
        return isFinished;
    }

    public void Harvest()
    {
        if (!isFinished) return;

        if (plant.HarvestPrefab != null)
        {
            for (int i = 0; i < plant.DropAmount; i++)
            {
                Vector3 randomOffset = Random.insideUnitSphere * 0.2f;
                randomOffset.y = 0.5f;
                Instantiate(plant.HarvestPrefab, transform.position + randomOffset, Quaternion.identity);
            }
        }

        if (assignedSoil != null) assignedSoil.ClearPlant();
        if (TimeManager.instance != null) TimeManager.instance.UnregisterTracker(this);
        
        Destroy(gameObject); 
    }

    private void OnDestroy()
    {
        if (TimeManager.instance != null) 
            TimeManager.instance.UnregisterTracker(this);
    }
}