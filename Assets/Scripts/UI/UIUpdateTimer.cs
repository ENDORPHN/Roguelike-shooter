using System;
using UnityEngine;
using UnityEngine.UI;

public class UIUpdateTimer : MonoBehaviour
{
    [SerializeField] private LevelConditions m_LevelConditions;
    private Text m_Text;

    private void Start()
    {
        m_Text = GetComponent<Text>();
    }

    private void Update()
    {
        if (m_LevelConditions != null)
        {
            m_Text.text = TimeSpan.FromSeconds(m_LevelConditions.Timer).ToString(@"mm\:ss"); ;
        }
    }
}
