using UnityEngine;

public class PlantGrowth : MonoBehaviour
{
    [Header("Stage Prefabs (in order)")]
    public GameObject[] stagePrefabs;

    [Header("Stage Durations (seconds per stage)")]
    public float[] stageDurations = { 5f, 5f, 5f, 5f };

    private int currentStageIndex = -1;
    private float stageTimer = 0f;
    private GameObject currentStageInstance;

    void Start()
    {
        if (stagePrefabs == null || stagePrefabs.Length == 0)
        {
            Debug.LogWarning("PlantGrowth has no stagePrefabs assigned.", this);
            enabled = false;
            return;
        }

        if (stageDurations.Length < stagePrefabs.Length)
        {
            Debug.LogWarning("PlantGrowth: stageDurations array is shorter than stagePrefabs. Filling with defaults.", this);
            var newDurations = new float[stagePrefabs.Length];
            for (int i = 0; i < stagePrefabs.Length; i++)
                newDurations[i] = i < stageDurations.Length ? stageDurations[i] : 5f;
            stageDurations = newDurations;
        }

        AdvanceToStage(0);
    }

    void Update()
    {
        if (currentStageIndex < 0 || currentStageIndex >= stagePrefabs.Length)
            return;

        stageTimer += Time.deltaTime;

        if (stageTimer >= stageDurations[currentStageIndex])
        {
            int nextIndex = currentStageIndex + 1;
            if (nextIndex < stagePrefabs.Length)
            {
                AdvanceToStage(nextIndex);
            }
            else
            {
                enabled = false;
            }
        }
    }

    private void AdvanceToStage(int stageIndex)
    {
        if (currentStageInstance != null)
            Destroy(currentStageInstance);

        currentStageIndex = stageIndex;
        stageTimer = 0f;

        var prefab = stagePrefabs[stageIndex];
        if (prefab != null)
        {
            currentStageInstance = Instantiate(
                prefab,
                transform.position,
                transform.rotation,
                transform
            );
        }
        else
        {
            Debug.LogWarning($"PlantGrowth: stage prefab {stageIndex} is null.", this);
        }
    }
}
