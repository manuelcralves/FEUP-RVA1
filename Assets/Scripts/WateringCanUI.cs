using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WateringCanUI : MonoBehaviour
{
    public WateringCan can;
    public Slider slider;
    public TextMeshProUGUI label;

    void Start()
    {
        if (slider != null) slider.minValue = 0f;
        if (slider != null) slider.maxValue = 1f;
    }

    void Update()
    {
        if (can == null) return;
        float pct = can.GetFillPercent();
        if (slider != null) slider.value = pct;
        if (label != null) label.text = $"Water level: {Mathf.RoundToInt(pct * 100f)}%";
    }
}