using UnityEngine;

public class WaterableSoil : MonoBehaviour
{
    [Header("Soil Models")]
    public GameObject dryModel;
    public GameObject wetModel;

    [Header("Water Logic")]
    public float dryDelay = 0.5f;
    private float lastWaterTime;

    public bool isBeingWatered = false;

    [Header("Plant Occupancy")]
    [Tooltip("Reference to the plant currently occupying this soil (if any).")]
    public GameObject currentPlantRoot;

    public bool IsOccupied => currentPlantRoot != null;

    public void SetWateredNow()
    {
        isBeingWatered = true;
        lastWaterTime = Time.time;
    }

    private void Update()
    {
        if (Time.time - lastWaterTime > dryDelay)
        {
            isBeingWatered = false;
        }

        UpdateVisualState();
    }

    private void UpdateVisualState()
    {
        if (dryModel == null || wetModel == null) return;

        if (isBeingWatered)
        {
            dryModel.SetActive(false);
            wetModel.SetActive(true);
        }
        else
        {
            dryModel.SetActive(true);
            wetModel.SetActive(false);
        }
    }


    public void RegisterPlant(GameObject plantRoot)
    {
        currentPlantRoot = plantRoot;
    }


    public void ClearPlant()
    {
        currentPlantRoot = null;
    }
}
