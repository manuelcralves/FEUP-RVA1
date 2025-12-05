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

    void Update()
    {
        // If we haven't been watered recently, turn off "being watered"
        if (Time.time - lastWaterTime > dryDelay)
        {
            isBeingWatered = false;
        }

        UpdateVisualState();
    }

    public void SetWateredNow()
    {
        isBeingWatered = true;
        lastWaterTime = Time.time;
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
}
