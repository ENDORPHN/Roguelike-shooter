using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShooter
{
    public class Destructible : MonoBehaviour
    {
        #region Properties

        /// <summary>
        /// Объект игнорирует повреждения.
        /// </summary>
        [SerializeField] private bool m_Indestructible;
        public bool IsIndestructible => m_Indestructible;

        /// <summary>
        /// Стартовое кол-во хитпоинтов.
        /// </summary>
        [SerializeField] private int m_MaxHitPoints;

        /// <summary>
        /// Звук уничтожения объекта
        /// </summary>
        [Header("Sounds")]
        [SerializeField] private AudioClip m_DestroySound;
        [Range(0f, 1f)] [SerializeField] private float m_DestroySoundVolume = 1f;

        [SerializeField] private AudioClip m_TakeDamageSound;
        [Range(0f, 1f)] [SerializeField] private float m_TakeDamagSoundVolume = 1f;

        /// <summary>
        /// Текущие хит поинты
        /// </summary>
        private int m_CurrentHitPoints;
        public int CurrentHitPoints => m_CurrentHitPoints;
        public int MaxHitPoints => m_MaxHitPoints;

        public event Action OnDamageApplied;

        #endregion

        #region Unity events

        protected virtual void Awake()
        {
            m_CurrentHitPoints = m_MaxHitPoints;
        }

        #region Безтеговая коллекция скриптов на сцене

        private static HashSet<Destructible> m_AllDestructibles;

        public static IReadOnlyCollection<Destructible> AllDestructibles => m_AllDestructibles;

        protected virtual void OnEnable()
        {
            if (m_AllDestructibles == null)
                m_AllDestructibles = new HashSet<Destructible>();

            m_AllDestructibles.Add(this);
        }

        protected virtual void OnDestroy()
        {
            m_AllDestructibles.Remove(this);
        }

        #endregion 

        #endregion

        #region Public API

        /// <summary>
        /// Применение дамага к объекту.
        /// </summary>
        /// <param name="damage"></param>
        public void ApplyDamage(int damage)
        {
            if (m_Indestructible)
                return;

            m_CurrentHitPoints -= damage;

            if (m_TakeDamageSound != null)
            {
                AudioManager.Instance.PlaySoundAtPoint(m_TakeDamageSound, transform.position, m_TakeDamagSoundVolume);
            }

            OnDamageApplied?.Invoke();

            if (m_CurrentHitPoints <= 0)
                OnDeath();
        }

        public void AddHitPoints(float hp)
        {
            m_CurrentHitPoints = (int)Mathf.Clamp(m_CurrentHitPoints + hp, 0, m_MaxHitPoints);
        }

        #endregion

        /// <summary>
        /// Перепоределяемое событие уничтожения объекта, когда хит поинты ниже нуля.
        /// </summary>
        protected virtual void OnDeath()
        {
            //if(m_EffectOfDeathPrefab != null)
            //{
            //    var explosion = Instantiate(m_EffectOfDeathPrefab.gameObject);
            //    explosion.transform.position = transform.position;
            //}

            if (AudioManager.Instance != null && m_DestroySound != null)
            {
                AudioManager.Instance.PlaySoundAtPoint(m_DestroySound, transform.position, m_DestroySoundVolume);
            }

            Destroy(gameObject);

            m_EventOnDeath?.Invoke();
        }

        [SerializeField] private UnityEvent m_EventOnDeath;
        public UnityEvent EventOnDeath => m_EventOnDeath;

        //[SerializeField] private ImpactEffect m_EffectOfDeathPrefab;

        #region Teams

        /// <summary>
        /// Полностью нейтральный тим ид. Боты будут игнорировать такие объекты.
        /// </summary>
        public const int TeamIdNeutral = 0;

        /// <summary>
        /// ИД стороны. Боты будут атаковать всех кто не свой.
        /// </summary>
        [SerializeField] private int m_TeamId;
        public int TeamId => m_TeamId;

        #endregion

        #region Score

        /// <summary>
        /// Кол-во очков за уничтожение.
        /// </summary>
        [SerializeField] private int m_ScoreValue;
        public int ScoreValue => m_ScoreValue;

        #endregion

        //protected void Use(EnemyAsset asset)
        //{
        //    m_HitPoints = asset.hp;
        //    m_ScoreValue = asset.score;
        //}
    }
}