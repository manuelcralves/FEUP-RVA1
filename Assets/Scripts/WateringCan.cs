using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WateringCan : MonoBehaviour
{
    [Header("Pour Settings")]
    public ParticleSystem waterParticles;
    
    // Angle between spout direction and world down
    public float pourThreshold = 40f; 

    private bool isPouring = false;

    void Update()
    {
        // How much is the spout (forward) pointing downward?
        float angleToDown = Vector3.Angle(transform.forward, Vector3.down);

        // If the spout is mostly pointing downward, start pouring
        bool shouldPour = angleToDown < pourThreshold;

        if (shouldPour && !isPouring)
        {
            StartPour();
        }
        else if (!shouldPour && isPouring)
        {
            StopPour();
        }
    }

    void StartPour()
    {
        isPouring = true;
        if (waterParticles != null)
            waterParticles.Play();

        Debug.Log("START POUR");
    }

    void StopPour()
    {
        isPouring = false;
        if (waterParticles != null)
            waterParticles.Stop();

        Debug.Log("STOP POUR");
    }
}
