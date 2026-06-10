using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("UI")]
    public Slider volumeSlider;
    public TextMeshProUGUI volumeText;

    [Header("Audio")]
    public AudioSource musicSource;

    void Start()
    {
        // Load saved volume
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);

        volumeSlider.value = savedVolume;
        ApplyVolume(savedVolume);

        volumeSlider.onValueChanged.AddListener(ApplyVolume);
    }

    public void ApplyVolume(float value)
    {
        // Apply to audio
        if (musicSource != null)
        {
            musicSource.volume = value;
        }

        // Show percentage
        if (volumeText != null)
        {
            int percent = Mathf.RoundToInt(value * 100f);
            volumeText.text = percent + "%";
        }

        // Save value
        PlayerPrefs.SetFloat("MusicVolume", value);
    }
}