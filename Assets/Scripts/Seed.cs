using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Seed : MonoBehaviour
{
    [Header("Plant Growth Setup")]
    [Tooltip("The 4 prefabs for this plant's stages (0..3).")]
    public GameObject[] plantStagePrefabs; 

    [Tooltip("Vertical offset to place plant above the soil surface.")]
    public float plantYOffset = 0.01f;

    [Header("Soil Detection")]
    [Tooltip("Name of the soil layer.")]
    public string soilLayerName = "Soil";

    private int soilLayer;

    private void Awake()
    {
        soilLayer = LayerMask.NameToLayer(soilLayerName);
        if (soilLayer == -1)
        {
            Debug.LogWarning($"Seed: Soil layer '{soilLayerName}' not found. Check layer setup.", this);
        }

        var col = GetComponent<Collider>();
        col.isTrigger = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (soilLayer == -1) return;

        if (other.gameObject.layer == soilLayer)
        {
            SpawnPlantOnSoil(other);
            Destroy(gameObject);
        }
    }

    private void SpawnPlantOnSoil(Collider soilCollider)
    {
        if (plantStagePrefabs == null || plantStagePrefabs.Length == 0)
        {
            Debug.LogWarning("Seed has no plantStagePrefabs assigned.", this);
            return;
        }

        WaterableSoil soil = soilCollider.GetComponent<WaterableSoil>()
                              ?? soilCollider.GetComponentInParent<WaterableSoil>();

        if (soil == null)
        {
            Debug.LogWarning("Seed hit a Soil-layer collider without a WaterableSoil component.", soilCollider);
            return;
        }

        if (soil.IsOccupied)
        {
            Debug.Log("Seed: soil tile is already occupied, not planting another plant.", soilCollider);
            return;
        }

        Bounds soilBounds = soilCollider.bounds;
        float middleX = soilBounds.min.x + (soilBounds.max.x - soilBounds.min.x) / 2f;
        float middleZ = soilBounds.min.z + (soilBounds.max.z - soilBounds.min.z) / 2f;

        Vector3 spawnPos = new Vector3(
            middleX,
            soilBounds.max.y + plantYOffset,
            middleZ
        );

        GameObject plantRoot = new GameObject("Plant_" + plantStagePrefabs[0].name);
        plantRoot.transform.position = spawnPos;

        PlantGrowth growth = plantRoot.AddComponent<PlantGrowth>();
        growth.stagePrefabs = plantStagePrefabs;

        soil.RegisterPlant(plantRoot);
    }
}
