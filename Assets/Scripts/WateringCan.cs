using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WateringCan : MonoBehaviour
{
    [Header("Pour Settings")]
    public ParticleSystem waterParticles;
    public float pourAngle = 45f;   // how many degrees away from "upright" before it starts pouring

    private bool isPouring = false;
    private Vector3 initialUp;      // the direction that counts as "upright"

    void Start()
    {
        // Whatever "up" is when the scene starts, we treat as the correct upright orientation
        initialUp = transform.up;
    }

    void Update()
    {
        // How much have we tilted away from our starting upright direction?
        float angleFromUpright = Vector3.Angle(transform.up, initialUp);

        bool shouldPour = angleFromUpright > pourAngle;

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
