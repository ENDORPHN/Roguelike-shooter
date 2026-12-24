using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 12, -3);

    internal void SetTarget(Transform target)
    {
        this.target = target;
    }

    private void LateUpdate()
    {
        if(target == null) return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = desiredPosition;

        transform.LookAt(target);
    }
}
