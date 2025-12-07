using UnityEngine;
using TMPro;

public class SkyboxDropdownHandler : MonoBehaviour
{
    [Header("References")]
    public SkyboxManager skyboxManager;
    public TMP_Dropdown dropdown;

    void Start()
    {
        if (dropdown == null)
            dropdown = GetComponent<TMP_Dropdown>();

        if (skyboxManager == null)
        {
            Debug.LogError("SkyboxDropdownHandler: No SkyboxManager assigned.");
            return;
        }

        // Clear existing TMP options
        dropdown.ClearOptions();

        // Build options list automatically from skyboxManager materials
        var options = new System.Collections.Generic.List<string>();

        for (int i = 0; i < skyboxManager.skyboxMaterials.Length; i++)
        {
            Material mat = skyboxManager.skyboxMaterials[i];
            if (mat != null)
            {
                // Format option name nicely (remove prefixes if needed)
                options.Add(FormatName(mat.name));
            }
            else
            {
                options.Add("Skybox " + i);
            }
        }

        dropdown.AddOptions(options);

        // Add listener for changing skybox by dropdown index
        dropdown.onValueChanged.AddListener(OnDropdownChanged);
    }

    private void OnDropdownChanged(int index)
    {
        skyboxManager.SetSkyboxByIndex(index);
    }

    /// <summary>
    /// Optional: clean up material names (no underscores, no "Skybox_" prefix, etc.)
    /// </summary>
    private string FormatName(string raw)
    {
        raw = raw.Replace("Skybox_", "");
        raw = raw.Replace("_", " ");
        return raw;
    }
}
