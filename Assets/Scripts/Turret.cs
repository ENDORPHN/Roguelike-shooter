using SpaceShooter;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private TurretProperties m_TurretProperties;
    [SerializeField] private AudioSource m_AudioSource;
    [SerializeField] private AudioClip m_ShotSound;

    private float m_RefireTimer;

    public bool CanFire => m_RefireTimer <= 0;

    private CharacterMovementController m_CharacterMovementController;
    private CharacterStatsData m_CharacterStatsData;
    private Character m_Character;

    #region Unity events

    private void Start()
    {
        m_CharacterMovementController = transform.root.GetComponent<CharacterMovementController>();
        m_Character = transform.root.GetComponent<Character>();
        m_CharacterStatsData = m_Character.CharacterStatsData;
    }

    private void Update()
    {
        if (m_RefireTimer > 0)
            m_RefireTimer -= Time.deltaTime;
    }

    #endregion

    #region Public API

    public void Fire()
    {
        if (m_RefireTimer > 0)
            return;

        if (m_TurretProperties == null)
            return;

        // инстанцируем прожектайл который уже сам полетит.
        var projectile = Instantiate(m_TurretProperties.ProjectilePrefab).GetComponent<Projectile>();
        projectile.transform.position = transform.position;
        projectile.transform.up = transform.up;

        // Звук
        m_AudioSource.PlayOneShot(m_ShotSound);

        // метод выставления данных прожектайлу о том кто стрелял для избавления от попаданий в самого себя
        projectile.SetParentShooter(m_Character);

        m_RefireTimer = m_CharacterStatsData.GetFireRate(m_TurretProperties.BaseRateOfFire);
        int finalDamage = m_CharacterStatsData.GetDamage(m_TurretProperties.BaseDamage);

        projectile.SetDamage(finalDamage);
    }

    /// <summary>
    /// Установка свойств турели. Будет использовано в дальнейшем для паверапки.
    /// </summary>
    /// <param name="props"></param>
    public void AssignLoadout(TurretProperties props)
    {
        m_TurretProperties = props;
        m_RefireTimer = 0;
    }

    #endregion
}