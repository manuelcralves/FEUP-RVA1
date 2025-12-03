using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WateringCan : MonoBehaviour
{
    [Header("Pour Settings")]
    public ParticleSystem waterParticles;   // assign in Inspector
    public float pourAngle = 45f;           // degrees from upright

    private bool isPouring = false;

    void Update()
    {
        // Assumption: the can's "up" direction is its upright orientation
        // We compare it to world up (Vector3.up)
        // When the can is tilted enough, we start pouring.

        float angleFromUp = Vector3.Angle(transform.up, Vector3.up);

        bool shouldPour = angleFromUp > pourAngle;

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
        {
            waterParticles.Play();
        }
        Debug.Log("Watering can: START pouring");
    }

    void StopPour()
    {
        isPouring = false;
        if (waterParticles != null)
        {
            waterParticles.Stop();
        }
        Debug.Log("Watering can: STOP pouring");
    }
}
