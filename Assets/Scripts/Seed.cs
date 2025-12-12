using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Seed : MonoBehaviour
{
    [Header("Plant Data")]
    public PlantSo plantData;

    [Header("Plant UI")]
    public GameObject progressUiPrefab;

    [Tooltip("Height offset so the plant doesn't spawn underground.")]
    public float plantYOffset = 0.01f;

    [Header("Soil Detection")]
    [Tooltip("Exact name of the soil Layer.")]
    public string soilLayerName = "soil";

    private int soilLayer;

    private void Awake()
    {
        soilLayer = LayerMask.NameToLayer(soilLayerName);
        if (soilLayer == -1) Debug.LogWarning($"WARNING: Layer '{soilLayerName}' does not exist!");

        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != soilLayer) return;
        TryPlant(other);
    }

    private void TryPlant(Collider soilCollider)
    {
        if (plantData == null)
        {
            Debug.LogError("Error: Seed has no PlantSo assigned in Inspector!");
            return;
        }

        WaterableSoil soil = soilCollider.GetComponent<WaterableSoil>() 
                             ?? soilCollider.GetComponentInParent<WaterableSoil>();

        if (soil == null) return;
        if (soil.IsOccupied) return;

        Bounds b = soilCollider.bounds;
        Vector3 spawnPos = new Vector3(b.center.x, b.max.y + plantYOffset, b.center.z);

        GameObject newPlant = new GameObject($"Plant_{plantData.plantName}");
        newPlant.transform.position = spawnPos;
        newPlant.transform.SetParent(soil.transform);

        PlantObject logic = newPlant.AddComponent<PlantObject>();
        logic.progressUiPrefab = this.progressUiPrefab;
        logic.Initialize(plantData, soil);

        soil.RegisterPlant(newPlant);
        Destroy(gameObject);
        
        Debug.Log("Plant successfully planted!");
    }
}