using UnityEngine;

public class CharacterAnimationController : MonoBehaviour
{
    [SerializeField] private Animator m_Animator;
    [SerializeField] private CharacterMovementController m_MovementController;

    private void Update()
    {
        if (m_Animator == null || m_MovementController == null) return;

        m_Animator.SetBool("IsMoving", m_MovementController.IsMoving);
    }
}
