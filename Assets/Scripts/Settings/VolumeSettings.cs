using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer m_AudioMixer;
    [SerializeField] private Slider m_MasterSlider;
    [SerializeField] private Slider m_MusicSlider;
    [SerializeField] private Slider m_SFXSlider;

    [SerializeField] private const string MasterVolumeParam = "MasterVolume";
    [SerializeField] private const string MusicVolumeParam = "MusicVolume";
    [SerializeField] private const string SFXVolumeParam = "SFXVolume";

    private void Start()
    {
        LoadAndSetupSlider(m_MasterSlider, MasterVolumeParam);
        LoadAndSetupSlider(m_MusicSlider, MusicVolumeParam);
        LoadAndSetupSlider(m_SFXSlider, SFXVolumeParam);
    }

    private void LoadAndSetupSlider(Slider slider, string paramName)
    {
        if (slider == null) return;

        float savedValue = PlayerPrefs.GetFloat(paramName, 1f);
        slider.value = savedValue;
        SetVolume(paramName, savedValue);

        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener((value) => SetVolume(paramName, value));
    }

    private void SetVolume(string paramName, float value)
    {
        float volume = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20;
        m_AudioMixer.SetFloat(paramName, volume);

        PlayerPrefs.SetFloat(paramName, value);
        PlayerPrefs.Save();
    }
}
