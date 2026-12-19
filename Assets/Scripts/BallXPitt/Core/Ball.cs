// Ball-x-Pitt System - Updated for Release Workflow (Code generated and updated)
using UnityEngine;
using BallXPitt.ScriptableObjects;
using BallXPitt.Strategies;

namespace BallXPitt.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class Ball : MonoBehaviour
    {
        public Rigidbody2D Rb { get; private set; }
        public BallConfig Config { get; private set; }

        private bool _inPlay;

        private void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
        }

        public void Initialize(BallConfig config)
        {
            Config = config;
            if (Config != null)
            {
                Rb.mass = Config.mass;

            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {

            if (Config != null && Config.collisionVFXPrefab != null)
            {
                if (BallPool.Instance != null && collision.contactCount > 0)
                {
                    BallPool.Instance.PlayVFX(Config.collisionVFXPrefab, collision.GetContact(0).point);
                }
            }


            if (collision.gameObject.TryGetComponent<IEffectStrategy>(out var effectStrategy))
            {
                effectStrategy.ApplyEffect(this, collision);
            }


            if (Config != null)
            {
                GameEvents.OnScoreGained?.Invoke(Config.baseScore, transform.position);
            }
        }

        private void Update()
        {

            if (transform.position.y < -15f)
            {
                Despawn();
            }
        }

        public void NotifySpawned()
        {
            if (_inPlay) return;
            _inPlay = true;
            GameEvents.OnBallSpawned?.Invoke(this);
        }

        public void Despawn()
        {
            if (_inPlay)
            {
                _inPlay = false;
                GameEvents.OnBallDestroyed?.Invoke(this);
            }

            if (BallPool.Instance != null && Config != null)
            {
                BallPool.Instance.ReturnToPool(this, Config);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
