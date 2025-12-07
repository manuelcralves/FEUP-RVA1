using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [Header("Mixer Reference")]
    public AudioMixer mixer;

    [Header("Slider")]
    public Slider slider;

    private void Start()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        // Initialize
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        slider.value = savedVolume;
        SetVolume(savedVolume);
        
        slider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float value)
    {
        // Convert linear value (0–1) to decibels
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;

        mixer.SetFloat("MasterVolume", dB);
        PlayerPrefs.SetFloat("MasterVolume", value);
    }
}
