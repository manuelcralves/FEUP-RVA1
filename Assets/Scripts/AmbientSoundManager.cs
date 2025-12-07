using UnityEngine;

public class AmbientSoundManager : MonoBehaviour
{
    [Header("Ambient Audio")]
    public AudioSource ambientSource;
    public AudioClip[] ambientClips;  // assign in Inspector

    public void SetAmbientByIndex(int index)
    {
        if (ambientClips == null || ambientClips.Length == 0)
        {
            Debug.LogWarning("AmbientSoundManager: No ambient clips assigned.");
            return;
        }

        if (index < 0 || index >= ambientClips.Length)
        {
            Debug.LogWarning($"AmbientSoundManager: Index {index} is out of range.");
            return;
        }

        var clip = ambientClips[index];
        if (clip == null)
        {
            Debug.LogWarning($"AmbientSoundManager: Clip at index {index} is null.");
            return;
        }

        // If it's already playing this clip, do nothing
        if (ambientSource != null)
        {
            if (ambientSource.clip == clip && ambientSource.isPlaying)
                return;

            ambientSource.clip = clip;
            ambientSource.loop = true;
            ambientSource.Play();
        }
    }
}
