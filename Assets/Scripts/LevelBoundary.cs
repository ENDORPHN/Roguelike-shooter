using UnityEngine;

public class LevelBoundary : MonoBehaviour
{
    public static Vector3 Bounds { get; private set; }

    [SerializeField] private float m_lbX = 10f;
    [SerializeField] private float m_lbY = 10f;
    [SerializeField] private float m_lbZ = 10f;

    private void Awake()
    {
        Bounds = new Vector3(m_lbX, m_lbY, m_lbZ);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 center = Vector3.zero;
        Vector3 size = new Vector3(m_lbX * 2, m_lbY * 2, m_lbZ * 2);
        Gizmos.DrawWireCube(center, size);
    }
#endif
}
