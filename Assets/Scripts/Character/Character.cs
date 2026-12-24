using SpaceShooter;
using System;
using UnityEngine;

public class Character : Destructible
{
    [SerializeField] private float m_Speed = 5f;
    [SerializeField] private float m_RotationSpeedWhileMovement = 10;
    [SerializeField] private float m_RotationSpeedWhileFire = 50;
    [SerializeField] private int m_ExpToNextLevel = 100;

    [SerializeField] private CharacterStatsData m_CharacterStatsData; // סונטאכאיחה הכÿ הובאדא
    public CharacterStatsData CharacterStatsData => m_CharacterStatsData;

    private int m_CurrentLevel = 1;
    private int m_CurrentExpirienceCount = 0;

    public float Speed => m_Speed;
    public float RotationSpeedWhileMovement => m_RotationSpeedWhileMovement;
    public float RotationSpeedWhileFire => m_RotationSpeedWhileFire;
    public int CurrentExpirienceCount => m_CurrentExpirienceCount;
    public int ExpToNextLevel => m_ExpToNextLevel;
    public int CurrentLevel => m_CurrentLevel;

    public event Action OnLevelUp;
    public event Action OnExpiriencePickedUp;

    private void Update()
    {
        LevelUpdate();
    }
    public void GetExpirience(int expCount)
    {
        m_CurrentExpirienceCount += expCount;

        OnExpiriencePickedUp?.Invoke();
    }
    private void LevelUpdate()
    {
        if (m_CurrentExpirienceCount >= m_ExpToNextLevel)
        {
            m_CurrentLevel++;
            m_CurrentExpirienceCount -= m_ExpToNextLevel;

            AudioManager.Instance.PlayLevelUpSound();

            OnLevelUp?.Invoke();
        }
    }
}