using UnityEngine;

public class UpgradeUIManager : SingletonBase<UpgradeUIManager>
{
    [SerializeField] private GameObject m_UpgradePanel;
    [SerializeField] private UpgradeButton[] m_Buttons;

    private void Start()
    {
        Init();
        m_UpgradePanel.SetActive(false);
    }

    public void ShowUpgrades(UpgradeData u1, UpgradeData u2, UpgradeData u3)
    {
        m_UpgradePanel.SetActive(true);
        Time.timeScale = 0f;

        m_Buttons[0].Setup(u1);
        m_Buttons[1].Setup(u2);
        m_Buttons[2].Setup(u3);
    }

    public void OnUpgradeSelected(UpgradeData chosen)
    {
        UpgradeManager.Instance.ApplyUpgrade(chosen);
        m_UpgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
