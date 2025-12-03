using UnityEngine;

public class Seed : MonoBehaviour
{
    [Header("Plant Settings")]
    public GameObject plantPrefab;   // Assign your Plant prefab here
    public float growDelay = 1.0f;   // Time (in seconds) before the plant appears

    private bool _hasPlanted = false;
    private Vector3 _plantPosition;

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.name + collision.gameObject.tag);

        // Avoid planting multiple times
        if (_hasPlanted) return;
        // Only plant when hitting the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            _hasPlanted = true;

            // Where to spawn the plant – you can also use transform.position
            _plantPosition = transform.position;

            // Optional: hide the seed visually and disable physics while we "wait"
            var renderer = GetComponent<MeshRenderer>();
            if (renderer != null) renderer.enabled = false;

            var collider = GetComponent<Collider>();
            if (collider != null) collider.enabled = false;

            var rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            // Wait a bit, then spawn the plant
            Invoke(nameof(SpawnPlant), growDelay);
        }
    }

    private void SpawnPlant()
    {
        if (plantPrefab != null)
        {
            Instantiate(plantPrefab, _plantPosition, Quaternion.identity);
        }

        // Destroy the seed object after planting
        Destroy(gameObject);
    }
}
