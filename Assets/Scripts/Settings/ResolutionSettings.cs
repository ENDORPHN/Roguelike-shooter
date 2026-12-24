using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionSettings : MonoBehaviour
{
    [SerializeField] private Dropdown m_ResolutionDropdown;

    private Resolution[] m_Resolutions;
    private int m_CurrentResolutionIndex;

    private void Start()
    {
        InitializeResolutions();
        LoadSavedResolution();

        m_ResolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    private void InitializeResolutions()
    {
        m_Resolutions = Screen.resolutions;
        m_ResolutionDropdown.ClearOptions();

        List<string> options = new List<string>();

        for (int i = 0; i < m_Resolutions.Length; i++)
        {
            string option = m_Resolutions[i].width + "x" + m_Resolutions[i].height;
            options.Add(option);
        }

        m_ResolutionDropdown.AddOptions(options);
    }

    private void LoadSavedResolution()
    {
        int savedWidth = PlayerPrefs.GetInt("ResolutionWidth", Screen.currentResolution.width);
        int savedHeight = PlayerPrefs.GetInt("ResolutionHeight", Screen.currentResolution.height);

        for (int i = 0; i < m_Resolutions.Length; i++)
        {
            if (m_Resolutions[i].width == savedWidth && m_Resolutions[i].height == savedHeight)
            {
                m_CurrentResolutionIndex = i;
                break;
            }
        }

        m_ResolutionDropdown.value = m_CurrentResolutionIndex;
        SetResolution(m_CurrentResolutionIndex);
    }

    private void SetResolution(int index)
    {
        Resolution resolution = m_Resolutions[index];

        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

        PlayerPrefs.SetInt("ResolutionWidth", resolution.width);
        PlayerPrefs.SetInt("ResolutionHeight", resolution.height);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        m_ResolutionDropdown.onValueChanged.RemoveListener(SetResolution);
    }
}
