using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WateringCan : MonoBehaviour
{
    public ParticleSystem waterParticles;

    // The can should pour when rotation.x is between 0 and -60
    public float minAngle = -60f;
    public float maxAngle = 0f;

    private bool isPouring = false;

    void Update()
    {
        float xAngle = NormalizeAngle(transform.eulerAngles.x);

        // Check if X rotation is between minAngle and maxAngle
        bool shouldPour = xAngle <= maxAngle && xAngle >= minAngle;

        if (shouldPour && !isPouring)
            StartPour();
        else if (!shouldPour && isPouring)
            StopPour();
    }

    float NormalizeAngle(float angle)
    {
        // Converts 0-360 range into -180 to +180 range
        if (angle > 180f)
            angle -= 360f;
        return angle;
    }

    void StartPour()
    {
        isPouring = true;
        if (waterParticles != null)
            waterParticles.Play();
        Debug.Log("Watering can: START pouring");
    }

    void StopPour()
    {
        isPouring = false;
        if (waterParticles != null)
            waterParticles.Stop();
        Debug.Log("Watering can: STOP pouring");
    }
}
