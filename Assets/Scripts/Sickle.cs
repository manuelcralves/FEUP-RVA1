using UnityEngine;


[RequireComponent(typeof(Collider))]
public class Sickle : MonoBehaviour
{
    [Header("Harvest")]
    public GameObject harvestedPrefab; // optional prefab to spawn when harvesting
    public AudioClip harvestSound;

    [Header("XR")]
    public bool requireHeld = true;

    UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable xrInteractable;
    bool isHeld = false;

    void Awake()
    {
        xrInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();
        if (xrInteractable != null)
        {
            xrInteractable.selectEntered.AddListener(_ => isHeld = true);
            xrInteractable.selectExited.AddListener(_ => isHeld = false);
        }
    }

    void OnDestroy()
    {
        if (xrInteractable != null)
        {
            xrInteractable.selectEntered.RemoveListener(_ => isHeld = true);
            xrInteractable.selectExited.RemoveListener(_ => isHeld = false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        TryHarvest(other);
    }

    void OnTriggerStay(Collider other)
    {
        TryHarvest(other);
    }

    void TryHarvest(Collider other)
    {
        if (requireHeld && !isHeld) return;

        var plant = other.GetComponentInParent<PlantObject>();
        if (plant == null) return;

        if (!plant.IsFinished()) return;

        // Spawn harvested prefab if assigned
        if (harvestedPrefab != null)
        {
            var pos = plant.transform.position;
            var rot = Quaternion.identity;
            Instantiate(harvestedPrefab, pos, rot);
        }

        if (harvestSound != null)
            AudioSource.PlayClipAtPoint(harvestSound, transform.position);

        plant.Harvest();
    }
}
