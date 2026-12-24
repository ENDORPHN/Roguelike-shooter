using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject m_EnemyPrefab;
    [SerializeField] private BoxCollider m_SpawnArea;
    [SerializeField] private float m_SpawnInterval = 1f;
    private float m_SpawnTimer;

    private void Start()
    {
        m_SpawnTimer = m_SpawnInterval;
    }

    private void Update()
    {
        if (m_SpawnTimer > 0)
        {
            m_SpawnTimer -= Time.deltaTime;
        }

        if (m_SpawnTimer <= 0)
        {
            Spawn();
            m_SpawnTimer = m_SpawnInterval;
        }
    }

    private void Spawn()
    {
        for (int i = 0; i < 30; i++) // пытаемся спавнить пока не получился
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(GetRandomPointInBox(m_SpawnArea), out hit, 100f, NavMesh.AllAreas))
            {
                Instantiate(m_EnemyPrefab, hit.position, Quaternion.identity);
                return;
            }
        }
    }

    private Vector3 GetRandomPointInBox(BoxCollider box)
    {
        Bounds bounds = box.bounds;
        return new Vector3
            (
            Random.Range(bounds.min.x, bounds.max.x),
            bounds.max.y,
            Random.Range(bounds.min.z, bounds.max.z)
            );
    }
}
