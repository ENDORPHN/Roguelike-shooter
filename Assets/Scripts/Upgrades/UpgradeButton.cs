using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private Image m_Icon;
    [SerializeField] private Text m_NameText;
    [SerializeField] private Text m_DescriptionText;
    [SerializeField] private Image m_BackgroundImage;
    [SerializeField] private Color m_CommonColor = Color.gray;
    [SerializeField] private Color m_RareColor = Color.green;
    [SerializeField] private Color m_EpicColor = Color.magenta;

    private UpgradeData m_UpgradeData;

    public void Setup(UpgradeData data)
    {
        m_UpgradeData = data;
        m_Icon.sprite = data.icon;
        m_NameText.text = $"{data.type} {data.rarity}";

        switch (data.type)
        {
            case UpgradeType.FireRate:
                float percent = Mathf.RoundToInt((1f / data.value - 1f) * 100);
                m_DescriptionText.text = $"+{percent}%";
                break;

            default:
                m_DescriptionText.text = $"+{Mathf.RoundToInt((data.value - 1) * 100)}%";
                break;
        }

        switch (data.rarity)
        {
            case Rarity.Common:
                m_BackgroundImage.color = m_CommonColor;
                break;

            case Rarity.Rare:
                m_BackgroundImage.color = m_RareColor;
                break;

            case Rarity.Epic:
                m_BackgroundImage.color = m_EpicColor;
                break;
        }
    }

    public void OnClick()
    {
        UpgradeUIManager.Instance.OnUpgradeSelected(m_UpgradeData);
    }
}
