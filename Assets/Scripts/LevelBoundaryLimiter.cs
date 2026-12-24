using UnityEngine;

public class LevelBoundaryLimiter : MonoBehaviour
{
    private void Update()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -LevelBoundary.Bounds.x, LevelBoundary.Bounds.x);
        pos.y = Mathf.Clamp(pos.y, -LevelBoundary.Bounds.y, LevelBoundary.Bounds.y);
        pos.z = Mathf.Clamp(pos.z, -LevelBoundary.Bounds.z, LevelBoundary.Bounds.z);
        transform.position = pos;
    }
}
