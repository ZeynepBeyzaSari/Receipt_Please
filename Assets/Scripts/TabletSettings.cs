
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TabletSettings : MonoBehaviour
{
    public TMP_Text fullScreenButtonText;

    public Slider musicVolumeSlider;
    public Slider soundEffectsSlider;

    private bool isFullScreen;
    private bool initialized;

    private void OnEnable()
    {
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float soundVolume = PlayerPrefs.GetFloat("SoundEffectsVolume", 1f);

        if (musicVolumeSlider != null)
            musicVolumeSlider.SetValueWithoutNotify(musicVolume);

        if (soundEffectsSlider != null)
            soundEffectsSlider.SetValueWithoutNotify(soundVolume);

        if (!initialized)
        {
            isFullScreen = Screen.fullScreen;
            initialized = true;
        }

        UpdateFullScreenText();
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
    }

    public void SetSoundEffectsVolume(float value)
    {
        PlayerPrefs.SetFloat("SoundEffectsVolume", value);
        PlayerPrefs.Save();
    }

    public void ToggleFullScreen()
    {
        isFullScreen = !isFullScreen;

        Screen.fullScreen = isFullScreen;

        UpdateFullScreenText();
    }

    private void UpdateFullScreenText()
    {
        if (fullScreenButtonText != null)
            fullScreenButtonText.text =
                isFullScreen ? "ON" : "OFF";
    }
}

