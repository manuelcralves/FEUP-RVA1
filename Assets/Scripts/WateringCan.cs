using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WateringCan : MonoBehaviour
{
    [Header("Pour Settings")]
    public ParticleSystem waterParticles;
    public float pourThreshold = 40f;

    [Header("Soil Detection")]
    public Transform spoutPoint;
    public float waterRayDistance = 2f;
    public LayerMask soilLayerMask;

    [Header("Debug")]
    public bool debugRays = true;

    private bool isPouring = false;

    void Update()
    {
        UpdatePourState();

        if (isPouring)
        {
            CheckSoilUnderSpout();
        }
        else if (debugRays && spoutPoint != null)
        {
            // Show a gray ray when not pouring
            Debug.DrawRay(spoutPoint.position, Vector3.down * waterRayDistance, Color.gray);
        }
    }

    void UpdatePourState()
    {
        // Spout is +Z. Compare with world down.
        float angleToDown = Vector3.Angle(transform.forward, Vector3.down);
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

    void CheckSoilUnderSpout()
    {
        if (spoutPoint == null)
            return;

        Ray ray = new Ray(spoutPoint.position, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, waterRayDistance, soilLayerMask, QueryTriggerInteraction.Ignore))
        {
            // we hit soil
            var soil = hit.collider.GetComponent<WaterableSoil>();
            if (soil != null)
            {
                soil.SetWateredNow();
            }

            if (debugRays)
            {
                Debug.DrawLine(ray.origin, hit.point, Color.cyan);     // hit segment
            }
        }
        else
        {
            if (debugRays)
            {
                Debug.DrawRay(ray.origin, ray.direction * waterRayDistance, Color.red);  // miss
            }
        }
    }

    void StartPour()
    {
        isPouring = true;
        if (waterParticles != null && !waterParticles.isPlaying)
            waterParticles.Play();
    }

    void StopPour()
    {
        isPouring = false;
        if (waterParticles != null && waterParticles.isPlaying)
            waterParticles.Stop();
    }
}
