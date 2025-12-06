using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Seed : MonoBehaviour
{
    [Tooltip("Name of the layer that represents soil.")]
    public string soilLayerName = "Soil";

    private int soilLayer;

    private void Awake()
    {
        soilLayer = LayerMask.NameToLayer(soilLayerName);
        if (soilLayer == -1)
        {
            Debug.LogWarning($"Soil layer '{soilLayerName}' not found. Check your layer setup.");
        }

        // Ensure the seed collider is NOT a trigger, so it can enter soil triggers
        var col = GetComponent<Collider>();
        col.isTrigger = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (soilLayer == -1) return;

        // We entered a trigger; if it's soil, disappear
        if (other.gameObject.layer == soilLayer)
        {
            Debug.Log("Seed entered soil trigger, destroying seed.");
            Destroy(gameObject);
        }
    }
}
