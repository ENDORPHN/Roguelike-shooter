using UnityEngine;
using UnityEngine.UI;

public class UIRecordDamage : MonoBehaviour
{
    [SerializeField] private Text m_RecordDamageText;

    private void Start()
    {
        DamageRecorder.Instance.OnTotalDamageUpdated += UpdateText;

        UpdateText();
    }

    private void OnDestroy()
    {
        DamageRecorder.Instance.OnTotalDamageUpdated -= UpdateText;
    }

    private void UpdateText()
    {
        m_RecordDamageText.text = DamageRecorder.Instance.TotalDamageDealt.ToString();
    }
}
