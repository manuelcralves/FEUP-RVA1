using UnityEngine;

public class WateringCanAudio : MonoBehaviour
{
    public WateringCan can;

    [Header("Audio Clips")]
    public AudioClip wateringClip; // som de regar (loop)
    public AudioClip fillingClip;  // som de encher (loop)

    [Range(0f, 1f)]
    public float volume = 1f;

    [Tooltip("Histerese em graus para evitar oscilações perto do ângulo de verter.")]
    public float pourHysteresisDegrees = 2f;

    private AudioSource source;
    private State currentState = State.None;

    enum State { None, Watering, Filling }

    void Awake()
    {
        // Usa ou cria um AudioSource no mesmo GameObject
        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();

        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 1f; // 3D
        source.volume = volume;
    }

    void OnEnable()
    {
        StopAudio();
        currentState = State.None;
    }

    void OnDisable()
    {
        StopAudio();
        currentState = State.None;
    }

    void Update()
    {
        if (can == null)
        {
            SetState(State.None);
            return;
        }

        bool watering = ShouldPour() && !can.IsEmpty();
        bool filling  = ShouldFill() && !watering;

        if (watering) SetState(State.Watering);
        else if (filling) SetState(State.Filling);
        else SetState(State.None);
    }

    void SetState(State newState)
    {
        if (newState == currentState) return; // evita reiniciar o som se não mudou

        currentState = newState;

        switch (currentState)
        {
            case State.Watering:
                PlayClip(wateringClip);
                break;
            case State.Filling:
                PlayClip(fillingClip);
                break;
            default:
                StopAudio();
                break;
        }
    }

    void PlayClip(AudioClip clip)
    {
        if (clip == null)
        {
            StopAudio();
            return;
        }

        if (source.clip != clip)
        {
            source.clip = clip;
        }

        source.volume = volume;
        if (!source.isPlaying) source.Play();
    }

    void StopAudio()
    {
        if (source == null) return;
        if (source.isPlaying) source.Stop();
        source.clip = null;
    }

    bool ShouldPour()
    {
        float angleToDown = Vector3.Angle(can.transform.forward, Vector3.down);
        return angleToDown < (can.pourThreshold - pourHysteresisDegrees) && !can.IsEmpty();
    }

    bool ShouldFill()
    {
        if (can.spoutPoint == null) return false;

        bool spoutInWater = Physics.OverlapSphere(
            can.spoutPoint.position,
            can.spoutCheckRadius,
            can.waterLayerMask,
            QueryTriggerInteraction.Collide
        ).Length > 0;

        bool heldOk = !can.requireHeldToRefill || can.IsHeld();
        bool notFull = can.GetFillPercent() < 0.999f;

        return spoutInWater && heldOk && !ShouldPour() && notFull;
    }
}