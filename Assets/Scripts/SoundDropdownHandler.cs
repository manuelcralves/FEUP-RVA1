using UnityEngine;
using TMPro;

public class SoundDropdownHandler : MonoBehaviour
{
    [Header("References")]
    public AmbientSoundManager soundManager;
    public TMP_Dropdown dropdown;

    void Start()
    {
        if (dropdown == null)
            dropdown = GetComponent<TMP_Dropdown>();

        if (soundManager == null)
        {
            Debug.LogError("SoundDropdownHandler: No AmbientSoundManager assigned.");
            return;
        }

        if (soundManager.ambientClips == null || soundManager.ambientClips.Length == 0)
        {
            Debug.LogWarning("SoundDropdownHandler: No ambient clips set on AmbientSoundManager.");
            return;
        }

        // Clear existing options
        dropdown.ClearOptions();

        // Build options based on clip names
        var options = new System.Collections.Generic.List<string>();

        for (int i = 0; i < soundManager.ambientClips.Length; i++)
        {
            var clip = soundManager.ambientClips[i];
            if (clip != null)
                options.Add(FormatName(clip.name));
            else
                options.Add("Sound " + i);
        }

        dropdown.AddOptions(options);

        // Start listening for changes
        dropdown.onValueChanged.AddListener(OnDropdownChanged);

        // Optionally start at index 0
        dropdown.value = 0;
        OnDropdownChanged(0);
    }

    private void OnDropdownChanged(int index)
    {
        soundManager.SetAmbientByIndex(index);
    }

    private string FormatName(string raw)
    {
        // Optional: clean up names
        raw = raw.Replace("Ambience_", "");
        raw = raw.Replace("_", " ");
        return raw;
    }
}
