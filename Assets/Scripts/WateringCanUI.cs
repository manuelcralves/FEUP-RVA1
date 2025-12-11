using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WateringCanUI : MonoBehaviour
{
    public WateringCan can;
    public TextMeshProUGUI label;


    void Update()
    {
        if (can == null) return;
        bool held = can.IsHeld();
        if (label != null)
        {
            label.enabled = held;
            if (held)
            {
                float pct = can.GetFillPercent();
                label.text = $"{Mathf.RoundToInt(pct * 100f)}%";
            }
        }
    }
}