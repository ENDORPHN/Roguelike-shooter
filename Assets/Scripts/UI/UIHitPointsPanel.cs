using UnityEngine;
using UnityEngine.UI;

public class UIHitPointsPanel : MonoBehaviour
{
    [SerializeField] private Character m_Character;
    [SerializeField] private Image m_HPBar;
    [SerializeField] private Text m_HPText;

    private void Start()
    {
        if (m_Character == null) m_Character = FindObjectOfType<Character>();

        if (m_Character != null) m_Character.OnDamageApplied += UpdateBarAndText;

        UpdateBarAndText();
    }

    private void OnDestroy()
    {
        if (m_Character != null) m_Character.OnDamageApplied -= UpdateBarAndText;
    }

    private void UpdateBarAndText()
    {
        if (m_Character != null)
        {
            m_HPBar.fillAmount = (float)m_Character.CurrentHitPoints / m_Character.MaxHitPoints;
            m_HPText.text = $"{m_Character.CurrentHitPoints} / {m_Character.MaxHitPoints}";
        }
    }
}
