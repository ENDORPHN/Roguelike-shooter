using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class CharacterMovementController : MonoBehaviour
{
    [SerializeField] private Turret turret;
    [SerializeField] Transform visualModel;
    [SerializeField] private Character character;

    private Rigidbody rb;
    private Vector3 movement;
    private Vector3 moveInput;

    public bool IsMoving => moveInput.magnitude > 0.1f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        MovementUpdate();
        RotationUpdate();
        StabilizePhysics();
    }

    private void Update()
    {
        FireUpdate();
    }

    private void MovementUpdate()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveInput = new Vector3(horizontal, 0, vertical).normalized;
        movement = moveInput * character.Speed;

        movement.y = rb.velocity.y;

        rb.velocity = movement;
    }

    private void RotationUpdate()
    {
        if(visualModel == null) return;

        if (Input.GetMouseButton(0))
        {
            RotateTowardsMouse();
        }

        else if (movement.magnitude > 0.1f)
        {
            RotateTowardsMovement();
        }
    }

    private void RotateTowardsMouse()
    {
        Vector3 mouseWorldPosition = GetMouseWorldPosition();
        Vector3 direction = mouseWorldPosition - transform.position;
        direction.y = 0;

        if (direction.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            visualModel.rotation = Quaternion.Slerp(
                visualModel.rotation,
                targetRotation,
                character.RotationSpeedWhileFire * Time.fixedDeltaTime);
        }
    }
    private void RotateTowardsMovement()
    {
        Vector3 lookDirection = new Vector3(moveInput.x, 0, moveInput.z);
        if (lookDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            visualModel.rotation = Quaternion.Slerp(
                visualModel.rotation,
                targetRotation,
                character.RotationSpeedWhileMovement * Time.fixedDeltaTime);
        }
    }

    private void FireUpdate()
    {
        if (Input.GetMouseButton(0))
        {
            turret.Fire();
        }
    }


    private void StabilizePhysics()
    {
        rb.angularVelocity = Vector3.zero;

        // Выравнивание
        Vector3 currentEuler = transform.rotation.eulerAngles;
        if (Mathf.Abs(currentEuler.x) > 0.1f || Mathf.Abs(currentEuler.z) > 0.1f)
        {
            Quaternion targetRot = Quaternion.Euler(0, currentEuler.y, 0);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                20f * Time.fixedDeltaTime
            );
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }

        return Vector3.zero;
    }
}
