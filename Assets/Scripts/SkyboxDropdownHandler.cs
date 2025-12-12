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

        dropdown.ClearOptions();

        var options = new System.Collections.Generic.List<string>();

        for (int i = 0; i < skyboxManager.skyboxMaterials.Length; i++)
        {
            Material mat = skyboxManager.skyboxMaterials[i];
            if (mat != null)
            {
                options.Add(FormatName(mat.name));
            }
            else
            {
                options.Add("Skybox " + i);
            }
        }

        dropdown.AddOptions(options);

        dropdown.onValueChanged.AddListener(OnDropdownChanged);
    }

    private void OnDropdownChanged(int index)
    {
        skyboxManager.SetSkyboxByIndex(index);
    }


    private string FormatName(string raw)
    {
        raw = raw.Replace("Skybox_", "");
        raw = raw.Replace("_", " ");
        return raw;
    }
}
