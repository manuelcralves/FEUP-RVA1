using UnityEngine;

public class SkyboxManager : MonoBehaviour
{
    [Header("Available Skyboxes")]
    public Material[] skyboxMaterials;  // assign in Inspector

    public void SetSkyboxByIndex(int index)
    {
        if (skyboxMaterials == null || skyboxMaterials.Length == 0)
        {
            Debug.LogWarning("SkyboxManager: No skybox materials assigned.");
            return;
        }

        if (index < 0 || index >= skyboxMaterials.Length)
        {
            Debug.LogWarning($"SkyboxManager: Index {index} is out of range.");
            return;
        }

        RenderSettings.skybox = skyboxMaterials[index];
        DynamicGI.UpdateEnvironment();
    }
}
