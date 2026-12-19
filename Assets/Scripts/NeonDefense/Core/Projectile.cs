using UnityEngine;

namespace NeonDefense.Core
{
    public class Projectile : MonoBehaviour
    {
        private Projectile prefabSource;
        private Enemies.Enemy target;
        private int damage;
        private float speed = 20f;

        private float lifeTimer;
        private float maxLifetime = 5f;

        public void Initialize(Enemies.Enemy target, int damage, Projectile sourcePrefab)
        {
            this.target = target;
            this.damage = damage;
            this.prefabSource = sourcePrefab;
            this.lifeTimer = 0f;
        }

        private void Update()
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                ReturnToPool();
                return;
            }

            Vector3 targetPosition = target.transform.position;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) <= 0.2f)
            {
                HitTarget();
                return;
            }

            lifeTimer += Time.deltaTime;
            if (lifeTimer >= maxLifetime)
            {
                ReturnToPool();
            }
        }

        private void HitTarget()
        {
            if (target != null)
            {
                target.TakeDamage(damage);
            }
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if (ProjectilePool.Instance != null && prefabSource != null)
            {
                ProjectilePool.Instance.ReturnToPool(this, prefabSource);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
