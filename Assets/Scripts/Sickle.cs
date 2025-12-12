using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class Sickle : MonoBehaviour
{
    [Header("Settings")]
    public AudioClip harvestSound;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private PlantObject currentTarget = null;

    void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable == null) 
            Debug.LogError("ERROR: Sickle is missing XRGrabInteractable component!");
    }

    void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.activated.AddListener(OnTriggerPressed);
            Debug.Log("Sickle: Trigger event registered.");
        }
    }

    void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.activated.RemoveListener(OnTriggerPressed);
        }
    }

    private void OnTriggerPressed(ActivateEventArgs args)
    {
        Debug.Log("Sickle: Trigger Pressed!");

        if (currentTarget == null)
        {
            Debug.Log("Sickle: Trigger pressed, but not touching any valid plant.");
            return;
        }

        if (currentTarget.IsFinished())
        {
            Debug.Log($"Sickle: Attempting to harvest {currentTarget.name}...");
            PerformHarvest();
        }
        else
        {
            Debug.Log("Sickle: Plant is not ready yet.");
        }
    }

    private void PerformHarvest()
    {
        if (harvestSound != null)
            AudioSource.PlayClipAtPoint(harvestSound, transform.position);

        currentTarget.Harvest();
        currentTarget = null;
        Debug.Log("Sickle: Harvest complete!");
    }

    void OnTriggerEnter(Collider other)
    {
        PlantObject plant = other.GetComponentInParent<PlantObject>();

        if (plant != null)
        {
            if (plant.IsFinished())
            {
                currentTarget = plant;
                Debug.Log($"Sickle: TARGET DETECTED - {plant.name} (Ready to harvest)");
            }
            else
            {
                Debug.Log($"Sickle: Touched plant {plant.name}, but it hasn't fully grown yet.");
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        PlantObject plant = other.GetComponentInParent<PlantObject>();

        if (plant != null && plant == currentTarget)
        {
            currentTarget = null;
            Debug.Log("Sickle: Left plant (Target lost).");
        }
    }
}