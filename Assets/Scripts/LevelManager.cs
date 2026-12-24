using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Character m_Character;
    [SerializeField] private GameObject m_LosePanel;
    [SerializeField] private GameObject m_VictoryPanel;

    private void Start()
    {
        m_LosePanel.SetActive(false);
        m_VictoryPanel.SetActive(false);

        m_Character.EventOnDeath.AddListener(OnGameOver);

        LevelConditions.Instance.OnVictory += OnVictory;
    }

    private void OnDestroy()
    {
        m_Character.EventOnDeath.RemoveListener(OnGameOver);
        LevelConditions.Instance.OnVictory -= OnVictory;
    }

    public void OnGameOver()
    {
        AudioManager.Instance.PlayGameOverSound();

        Time.timeScale = 0f;
        m_LosePanel.SetActive(true);
    }

    public void OnVictory()
    {
        AudioManager.Instance.PlayVictorySound();

        Time.timeScale = 0f;
        m_VictoryPanel.SetActive(true);
    }
}
