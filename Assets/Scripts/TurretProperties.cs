using UnityEngine;

[CreateAssetMenu]
public class TurretProperties : ScriptableObject
{
    [SerializeField] private int m_BaseDamage;
    public int BaseDamage => m_BaseDamage;
    [SerializeField] private float m_BaseFireRate;
    public float BaseRateOfFire => m_BaseFireRate;
    [SerializeField] private GameObject m_ProjectilePrefab;
    public GameObject ProjectilePrefab => m_ProjectilePrefab;
}
