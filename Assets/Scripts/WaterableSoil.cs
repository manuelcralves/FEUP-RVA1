using UnityEngine;

public class WaterableSoil : MonoBehaviour, ITimeTracker
{
    [Header("Visuals")]
    public GameObject dryModel;
    public GameObject wetModel;

    [Header("Settings")]
    public float dryDelay = 15f;
    private float currentWetTime;

    public bool isBeingWatered = false;
    
    public GameObject currentPlantRoot;
    public bool IsOccupied => currentPlantRoot != null;

    private void Start()
    {
        TimeManager.instance.RegisterTracker(this);
        UpdateVisualState();
    }

    private void OnDestroy()
    {
        if (TimeManager.instance != null) 
            TimeManager.instance.UnregisterTracker(this);
    }

    public void SetWateredNow()
    {
        isBeingWatered = true;
        currentWetTime = dryDelay;
        UpdateVisualState();
    }

    public void OnTimeTick(float deltaTime)
    {
        if (isBeingWatered)
        {
            currentWetTime -= deltaTime;

            if (currentWetTime <= 0)
            {
                isBeingWatered = false;
                UpdateVisualState();
            }
        }
    }

    private void UpdateVisualState()
    {
        if (dryModel) dryModel.SetActive(!isBeingWatered);
        if (wetModel) wetModel.SetActive(isBeingWatered);
    }

    public void RegisterPlant(GameObject plant) => currentPlantRoot = plant;
    public void ClearPlant() => currentPlantRoot = null;
}