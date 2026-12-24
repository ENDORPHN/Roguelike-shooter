using UnityEngine;
using UnityEngine.UI;

public class UILevelPanel : MonoBehaviour
{
    [SerializeField] private Character m_Character;
    [SerializeField] private Image m_ProgressBar;
    [SerializeField] private Text m_CurrentLevelText;

    private void Start()
    {
        if(m_Character == null) m_Character = FindObjectOfType<Character>();

        m_Character.OnExpiriencePickedUp += UpdateBarAndText;
        m_Character.OnLevelUp += UpdateBarAndText;

        UpdateBarAndText();
    }

    private void OnDestroy()
    {
        m_Character.OnExpiriencePickedUp -= UpdateBarAndText;
        m_Character.OnLevelUp -= UpdateBarAndText;
    }

    private void UpdateBarAndText()
    {
        m_ProgressBar.fillAmount = m_Character.CurrentExpirienceCount / (float)m_Character.ExpToNextLevel;
        m_CurrentLevelText.text = "Lvl " + m_Character.CurrentLevel.ToString();
    }
}
