using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class RandomAnimalSounds : MonoBehaviour
{
    public AudioClip[] clips;
    public Vector2 timeBetweenSounds = new Vector2(6f, 18f);
    [Range(0f, 1f)] public float chanceToPlay = 0.8f;

    AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 1f;
    }

    void OnEnable()
    {
        StartCoroutine(Loop());
    }

    IEnumerator Loop()
    {
        while (true)
        {
            float wait = Random.Range(timeBetweenSounds.x, timeBetweenSounds.y);
            yield return new WaitForSeconds(wait);

            if (clips.Length == 0) continue;
            if (Random.value > chanceToPlay) continue;

            var clip = clips[Random.Range(0, clips.Length)];
            src.pitch = Random.Range(0.95f, 1.05f);
            src.volume = Random.Range(0.7f, 1.0f); 
            src.PlayOneShot(clip);
        }
    }
}
