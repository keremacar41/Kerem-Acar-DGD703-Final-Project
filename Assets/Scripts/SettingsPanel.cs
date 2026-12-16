using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages volume, music mute, and graphics quality controls, persisting values in PlayerPrefs.
/// </summary>
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Text volumeValueText;
    [SerializeField] private PanelAnimator panelAnimator;

    public event Action Closed;

    private void Awake()
    {
        PopulateQualityDropdown();

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
        }
        if (musicToggle != null)
        {
            musicToggle.onValueChanged.AddListener(HandleMusicToggleChanged);
        }
        if (qualityDropdown != null)
        {
            qualityDropdown.onValueChanged.AddListener(HandleQualityChanged);
        }
    }

    private void OnEnable()
    {
        LoadPreferencesIntoControls();
    }

    private void OnDestroy()
    {
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);
        if (musicToggle != null) musicToggle.onValueChanged.RemoveListener(HandleMusicToggleChanged);
        if (qualityDropdown != null) qualityDropdown.onValueChanged.RemoveListener(HandleQualityChanged);
    }

    private void PopulateQualityDropdown()
    {
        if (qualityDropdown == null) return;

        qualityDropdown.ClearOptions();
        List<string> options = new List<string>(QualitySettings.names);
        qualityDropdown.AddOptions(options);
    }

    private void LoadPreferencesIntoControls()
    {
        float volume = PlayerPrefs.GetFloat(AudioManager.PrefMasterVolume, 0.8f);
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(volume);
        }
        UpdateVolumeLabel(volume);

        bool musicOn = PlayerPrefs.GetInt(AudioManager.PrefMusicOn, 1) == 1;
        if (musicToggle != null)
        {
            musicToggle.SetIsOnWithoutNotify(musicOn);
        }

        int defaultQuality = Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        int quality = PlayerPrefs.GetInt(AudioManager.PrefQuality, defaultQuality);
        if (qualityDropdown != null && QualitySettings.names.Length > 0)
        {
            quality = Mathf.Clamp(quality, 0, QualitySettings.names.Length - 1);
            qualityDropdown.SetValueWithoutNotify(quality);
            qualityDropdown.RefreshShownValue();
        }
    }

    private void HandleVolumeChanged(float value)
    {
        UpdateVolumeLabel(value);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(value);
        }
        else
        {
            AudioListener.volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(AudioManager.PrefMasterVolume, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }

    private void HandleMusicToggleChanged(bool isOn)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicOn(isOn);
        }
        else
        {
            PlayerPrefs.SetInt(AudioManager.PrefMusicOn, isOn ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    private void HandleQualityChanged(int index)
    {
        if (QualitySettings.names.Length == 0) return;
        int clamped = Mathf.Clamp(index, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(clamped);
        PlayerPrefs.SetInt(AudioManager.PrefQuality, clamped);
        PlayerPrefs.Save();
    }

    private void UpdateVolumeLabel(float volume)
    {
        if (volumeValueText != null)
        {
            volumeValueText.text = $"{Mathf.RoundToInt(Mathf.Clamp01(volume) * 100f)}%";
        }
    }

    public void OnBackClicked()
    {
        if (panelAnimator != null)
        {
            panelAnimator.Hide(() => Closed?.Invoke());
        }
        else
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }
    }
}
