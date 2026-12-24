using UnityEngine;

public class ExpiriencePickup : MonoBehaviour
{
    private int m_ExpirienceCount;
    public int ExpirienceCount => m_ExpirienceCount;

    public void Initialize(int count)
    {
        if (count <= 0) m_ExpirienceCount = 0;
        m_ExpirienceCount = count;
    }

    private void OnTriggerEnter(Collider other)
    {
        Character character = other.transform.root.GetComponent<Character>();
        if (character != null)
        {
            character.GetExpirience(m_ExpirienceCount);

            AudioManager.Instance.PlayExpiriencePickupSound();

            Destroy(gameObject);
        }
    }
}
