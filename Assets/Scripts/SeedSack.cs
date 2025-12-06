using UnityEngine;

public class SeedSack : MonoBehaviour
{
    [Header("Seed Setup")]
    [Tooltip("The seed prefab this sack should spawn (must have XR Grab Interactable).")]
    public GameObject seedPrefab;

    [Tooltip("Where the seed will appear when spawned.")]
    public Transform spawnPoint;

    [Tooltip("Optional max number of seeds (-1 = infinite).")]
    public int maxSeeds = -1;

    private int _spawnedCount = 0;

    public void SpawnSeed()
    {
        if (seedPrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("SeedSack: Missing seedPrefab or spawnPoint.", this);
            return;
        }

        if (maxSeeds >= 0 && _spawnedCount >= maxSeeds)
        {
            Debug.Log("SeedSack: No seeds left in this sack.", this);
            return;
        }

        Instantiate(seedPrefab, spawnPoint.position, spawnPoint.rotation);
        _spawnedCount++;
    }
}
