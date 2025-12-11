using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class WateringCan : MonoBehaviour
{
    [Header("Pour Settings")]
    public ParticleSystem waterParticles;
    public float pourThreshold = 40f;
    public float drainRatePerSecond = 0.2f; // units per second while pouring

    [Header("Capacity")]
    public float maxWater = 1.0f;           // total units when full
    [SerializeField] private float currentWater = 1.0f; // starts full

    [Header("Soil Detection")]
    public Transform spoutPoint;
    public float waterRayDistance = 2f;
    public LayerMask soilLayerMask;

    [Header("Refill on Water")]
    public float refillRatePerSecond = 0.5f;
    public LayerMask waterLayerMask;
    public float spoutCheckRadius = 0.05f; // small sphere around spout
    public bool requireHeldToRefill = true;
    
    // Optional XR refererence; if absent, use manual flag
    [Tooltip("Set true from your grab script if not using XRGrabInteractable.")]
    public bool isHeld = false;

    [Header("Debug")]
    public bool debugRays = false;

    private bool isPouring = false;
    private ParticleSystem.EmissionModule emissionModule;

    void Awake()
    {
        if (waterParticles != null)
        {
            emissionModule = waterParticles.emission;
        }

        currentWater = Mathf.Clamp(currentWater, 0f, maxWater);
        UpdateParticleEmission();

        var grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(_ => isHeld = true);
            grab.selectExited.AddListener(_ => isHeld = false);
        }
    }

    void Update()
    {
        UpdatePourState();

        if (IsHeld() && IsSpoutSubmerged())
        {
            RefillContinuous(Time.deltaTime);
        }

        if (isPouring)
        {
            DrainWater(Time.deltaTime);

            if (currentWater > 0f)
            {
                CheckSoilUnderSpout();
            }
        }
        else if (debugRays && spoutPoint != null)
        {
            Debug.DrawRay(spoutPoint.position, Vector3.down * waterRayDistance, Color.gray);
        }
    }

    void UpdatePourState()
    {
        float angleToDown = Vector3.Angle(transform.forward, Vector3.down);
        bool shouldPour = angleToDown < pourThreshold;

        if (shouldPour && !isPouring && currentWater > 0f)
        {
            StartPour();
        }
        else if ((!shouldPour && isPouring) || (isPouring && currentWater <= 0f))
        {
            StopPour();
        }
    }

    void CheckSoilUnderSpout()
    {
        if (spoutPoint == null) return;

        Ray ray = new Ray(spoutPoint.position, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, waterRayDistance, soilLayerMask, QueryTriggerInteraction.Collide))
        {
            var soil = hit.collider.GetComponent<WaterableSoil>();
            if (soil != null)
            {
                soil.SetWateredNow();
            }

            if (debugRays) Debug.DrawLine(ray.origin, hit.point, Color.cyan);
        }
        else
        {
            if (debugRays) Debug.DrawRay(ray.origin, ray.direction * waterRayDistance, Color.red);
        }
    }

    void StartPour()
    {
        isPouring = true;
        if (waterParticles != null && !waterParticles.isPlaying)
            waterParticles.Play();

        UpdateParticleEmission();
    }

    void StopPour()
    {
        isPouring = false;
        if (waterParticles != null && waterParticles.isPlaying)
            waterParticles.Stop();

        UpdateParticleEmission();
    }

    void DrainWater(float deltaTime)
    {
        if (currentWater <= 0f) return;

        currentWater -= drainRatePerSecond * deltaTime;
        if (currentWater <= 0f)
        {
            currentWater = 0f;
            StopPour();
        }

        UpdateParticleEmission();
    }

    // Refill logic: works with trigger or collision
    void OnTriggerStay(Collider other)
    {
        if (IsWater(other))
        {
            RefillContinuous(Time.deltaTime);
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (IsWater(collision.collider))
        {
            RefillContinuous(Time.deltaTime);
        }
    }

    bool IsWater(Collider col)
    {
        return (waterLayerMask.value & (1 << col.gameObject.layer)) != 0;
    }

    bool IsSpoutSubmerged()
    {
        if (spoutPoint == null) return false;
        // Overlap a small sphere at the spout against water layer
        return Physics.OverlapSphere(spoutPoint.position, spoutCheckRadius, waterLayerMask, QueryTriggerInteraction.Collide).Length > 0;
    }
    
    public bool IsHeld()
    {
        if (!requireHeldToRefill) return true;
        return isHeld;
    }

    void RefillContinuous(float deltaTime)
    {
        if (isPouring) return; // don't refill while pouring out
        if (currentWater >= maxWater) return;

        currentWater = Mathf.Min(maxWater, currentWater + refillRatePerSecond * deltaTime);
        UpdateParticleEmission();
    }

    void UpdateParticleEmission()
    {
        if (waterParticles == null) return;

        float pct = GetFillPercent();
        emissionModule = waterParticles.emission;
        var rate = emissionModule.rateOverTime;
        float baseRate = 50f;
        rate.constant = baseRate * pct;
        emissionModule.rateOverTime = rate;
    }

    // Public helpers

    public float GetFillPercent()
    {
        return maxWater <= 0f ? 0f : Mathf.Clamp01(currentWater / maxWater);
    }

    public void Refill()
    {
        currentWater = maxWater;
        UpdateParticleEmission();
    }

    public void AddWater(float amount)
    {
        currentWater = Mathf.Clamp(currentWater + Mathf.Max(0f, amount), 0f, maxWater);
        UpdateParticleEmission();
    }

    public bool IsEmpty()
    {
        return currentWater <= 0f;
    }
}