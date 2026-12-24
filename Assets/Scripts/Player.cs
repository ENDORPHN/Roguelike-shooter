using System.Collections;
using UnityEngine;

namespace SpaceShooter
{
    public class Player : SingletonBase<Player>
    {
        public static CharacterMovementController SelectedCharacter;

        [SerializeField] private int m_NumLives;
        [SerializeField] private CharacterMovementController m_CharacterPrefab;
        [SerializeField] private GameObject m_ExplosionPrefab;
        [SerializeField] private bool CanRespawn = false;

        public CharacterMovementController ActiveCharacter => m_CharacterPrefab;

        private CameraFollow m_CameraFollow;
        //private ShipInputController m_ShipInputController;
        private Transform m_SpawnPoint;

        public CameraFollow FollowCamera => m_CameraFollow;

        public void Construct(CameraFollow followCamera, Transform spawnPoint)
        {
            m_CameraFollow = followCamera;
            //m_ShipInputController = shipInputController;
            m_SpawnPoint = spawnPoint;
        }

        private CharacterMovementController m_Character;

        private int m_Score;
        private int m_NumKills;

        public int Score => m_Score;
        public int NumKills => m_NumKills;
        public int NumLives => m_NumLives;

        public CharacterMovementController CharacterPrefab
        {
            get
            {
                if (SelectedCharacter == null)
                {
                    return m_CharacterPrefab;
                }
                else
                {
                    return SelectedCharacter;
                }
            }
        }

        private void Start()
        {
            Respawn();
        }

        private void OnCharacterDeath()
        {
            m_NumLives--;

            if (m_NumLives > 0)
            {
                if (m_ExplosionPrefab != null)
                {
                    Instantiate(m_ExplosionPrefab, new Vector3(m_Character.transform.position.x, m_Character.transform.position.y, m_Character.transform.position.z), Quaternion.identity);
                }
                StartCoroutine(RespawnWithDelay(2f));
            }
        }

        private IEnumerator RespawnWithDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            Respawn();
        }

        private void Respawn()
        {
            if (CanRespawn)
            {
                var newPlayerShip = Instantiate(CharacterPrefab, m_SpawnPoint.position, m_SpawnPoint.rotation);

                m_Character = newPlayerShip.GetComponent<CharacterMovementController>();

                m_CameraFollow.SetTarget(m_Character.transform);
                //m_ShipInputController.SetTargetShip(m_Character);

                //m_Character.EventOnDeath.RemoveListener(OnShipDeath);
                //m_Character.EventOnDeath.AddListener(OnShipDeath);
            }
        }

        public void AddKill()
        {
            m_NumKills++;
        }

        public void AddScore(int num)
        {
            m_Score += num;
        }
    }
}
