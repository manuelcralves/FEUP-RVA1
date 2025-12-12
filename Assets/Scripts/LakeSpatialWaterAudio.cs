using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LakeSpatialWaterAudio : MonoBehaviour
{
    [Header("Lake Setup")]
    public Transform lakeRoot;                 // Parent object containing all water tiles
    public string tileNamePrefix = "3D_Tile_Water_01A";
    public bool runOnStart = true;

    [Header("Audio Settings")]
    public AudioClip waterLoop;
    public float minDistance = 3f;
    public float maxDistance = 40f;
    public float volume = 1f;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        SetupAudio();

        if (runOnStart)
            RecenterToLake();
    }

    private void SetupAudio()
    {
        audioSource.clip = waterLoop;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;                 // FULL 3D
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.volume = volume;

        if (waterLoop != null)
            audioSource.Play();
    }

    [ContextMenu("Recenter To Lake")]
    public void RecenterToLake()
    {
        if (lakeRoot == null)
        {
            Debug.LogWarning("LakeSpatialWaterAudio: lakeRoot not assigned.");
            return;
        }

        var renderers = lakeRoot.GetComponentsInChildren<MeshRenderer>(true);
        Bounds? bounds = null;

        foreach (var r in renderers)
        {
            if (r == null)
                continue;

            if (!string.IsNullOrEmpty(tileNamePrefix) &&
                !r.gameObject.name.StartsWith(tileNamePrefix))
                continue;

            if (bounds == null)
                bounds = r.bounds;
            else
                bounds = Merge(bounds.Value, r.bounds);
        }

        if (bounds.HasValue)
        {
            transform.position = bounds.Value.center;
        }
        else
        {
            Debug.LogWarning("LakeSpatialWaterAudio: No matching water tiles found.");
        }
    }

    private Bounds Merge(Bounds a, Bounds b)
    {
        a.Encapsulate(b.min);
        a.Encapsulate(b.max);
        return a;
    }
}
