using UnityEngine;

namespace SpaceShooter
{
    /// <summary>
    /// Скрипт прожектайла. Кидается на топ префаба прожектайла.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        public void SetFromOtherProjectile(Projectile other)
        {
            other.GetData(out m_Velocity, out m_Lifetime, out m_Damage);
        }

        private void GetData(out float m_Velocity, out float m_Lifetime, out int m_Damage)
        {
            m_Velocity = this.m_Velocity;
            m_Lifetime = this.m_Lifetime;
            m_Damage = this.m_Damage;
        }

        [SerializeField] private float m_Velocity;
        [SerializeField] private float m_Lifetime;
        private int m_Damage;

        private float m_Timer;

        private void Update()
        {
            float stepLength = Time.deltaTime * m_Velocity;
            Vector3 step = transform.up * stepLength;

            RaycastHit hit;
            bool HasHit = Physics.Raycast(transform.position, transform.up, out hit, stepLength, ~LayerMask.GetMask("Experience"));

            if (HasHit)
            {
                OnHit(hit);

                OnProjectileLifeEnd(hit.collider, hit.point);
            }

            m_Timer += Time.deltaTime;

            if (m_Timer > m_Lifetime)
                Destroy(gameObject);

            transform.position += step;
        }

        protected virtual void OnHit(RaycastHit hit)
        {
            var destructible = hit.collider.transform.root.GetComponent<Destructible>();

            if (destructible != null && destructible != m_Parent)
            {
                destructible.ApplyDamage(m_Damage);

                DamageRecorder.Instance.AddDamage(m_Damage);

                // #Score
                // добавляем очки за уничтожение
                if (Player.Instance != null && destructible.CurrentHitPoints < 0)
                {
                    if (m_Parent == Player.Instance.ActiveCharacter)
                    {
                        Player.Instance.AddScore(destructible.ScoreValue);
                    }
                }
            }
        }

        private void OnProjectileLifeEnd(Collider collider, Vector3 pos)
        {
            //if (m_ImpactEffectPrefab != null)
            //{
            //    var impact = Instantiate(m_ImpactEffectPrefab.gameObject);
            //    impact.transform.position = pos;
            //}

            Destroy(gameObject);
        }

        public void SetDamage(int damage)
        {
            m_Damage = damage;
        }

        private Destructible m_Parent;

        public void SetParentShooter(Destructible parent)
        {
            m_Parent = parent;
        }

        public void SetTarget(Destructible target)
        {

        }
    }
}