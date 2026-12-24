using SpaceShooter;
using UnityEngine;

public class ExpirienceDropper : MonoBehaviour
{
    [SerializeField] private GameObject m_ExpSpherePrefab;
    private Destructible m_Destructible;

    private void Start()
    {
        m_Destructible = GetComponent<Destructible>();

        m_Destructible.EventOnDeath.AddListener(DropExp);
    }

    private void OnDestroy()
    {
        m_Destructible.EventOnDeath.RemoveListener(DropExp);
    }

    private void DropExp()
    {
        var expSphere = Instantiate(m_ExpSpherePrefab, transform.position, Quaternion.identity);

        var expiriencePickup = expSphere.GetComponent<ExpiriencePickup>();
        expiriencePickup.Initialize(m_Destructible.ScoreValue);
    }
}
