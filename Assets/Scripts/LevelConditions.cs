using System;
using UnityEngine;


public enum ConditionType
{
    ByTime,
    Infinite
}

public class LevelConditions : SingletonBase<LevelConditions>
{
    [SerializeField] private ConditionType m_ConditionType;
    [SerializeField] private float m_WinTime;

    private float m_Timer;
    public float Timer => m_Timer;

    private bool m_VictoryAchieved;

    public event Action OnVictory;

    private void Awake()
    {
        Init();
    }

    private void Start()
    {
        if (m_ConditionType == ConditionType.ByTime)
            m_Timer = m_WinTime;
        if (m_ConditionType == ConditionType.Infinite)
            m_Timer = 0;
    }

    private void Update()
    {
        if (m_VictoryAchieved) return;
        if (m_ConditionType == ConditionType.ByTime)
        {
            m_Timer -= Time.deltaTime;

            if (m_Timer <= 0)
            {
                m_VictoryAchieved = true;
                OnVictory?.Invoke();
            }
        }

        if (m_ConditionType == ConditionType.Infinite)
        {
            m_Timer += Time.deltaTime;
        }
    }
}
