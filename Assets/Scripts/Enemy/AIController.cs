using SpaceShooter;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Enemy))]
public class AIController : MonoBehaviour
{
    private NavMeshAgent m_Agent;
    private Character m_Target;
    private Enemy m_Enemy;
    private Destructible m_Destructible;

    private void Start()
    {
        m_Target = FindObjectOfType<Character>();

        m_Agent = GetComponent<NavMeshAgent>();
        m_Enemy = GetComponent<Enemy>();
    }

    private void Update()
    {
        if (m_Target != null)
        {
            m_Agent.SetDestination(m_Target.transform.position);
            AtackUpdate();
        }
    }

    private void AtackUpdate()
    {
        float distanceToTarget = Vector3.Distance(transform.position, m_Target.transform.position);
        if (distanceToTarget <= m_Enemy.AtackRange && m_Enemy.CanAttack())
        {
            m_Enemy.Attack(m_Target);
        }
    }
}
