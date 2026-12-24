using SpaceShooter;
using UnityEngine;

public class Enemy : Destructible
{
    [SerializeField] private float m_AtackRange = 2f;
    public float AtackRange => m_AtackRange;
    [SerializeField] private float m_AtackCoolDown = 1f;
    public float AtackCoolDown => m_AtackCoolDown;
    [SerializeField] private int m_Damage = 10;

    [Header("Sounds")]
    [SerializeField] private AudioClip m_AttackSound;
    [Range(0f, 1f)] [SerializeField] private float m_AttackSoundVolume = 1f;

    public int Damage => m_Damage;

    private float m_AttackTimer = 0;

    public bool CanAttack()
    {
        if (m_AttackTimer > 0) return false;

        // Могут быть много других условий

        return m_AttackTimer <= 0;
    }

    private void Update()
    {
        if (m_AttackTimer > 0)
        {
            m_AttackTimer -= Time.deltaTime;
        }
    }

    public void Attack(Destructible destructible)
    {
        if (m_AttackTimer > 0) return;

        destructible.ApplyDamage(m_Damage);
        m_AttackTimer = m_AtackCoolDown;

        // TODO: Анимации, звук и тд
        if (m_AttackSound != null)
        {
            AudioManager.Instance.PlaySoundAtPoint(m_AttackSound, transform.position, m_AttackSoundVolume);
        }
    }
}
