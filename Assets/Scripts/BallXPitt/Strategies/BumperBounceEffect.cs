using UnityEngine;
using BallXPitt.Core;

namespace BallXPitt.Strategies
{
    public class BumperBounceEffect : MonoBehaviour, IEffectStrategy
    {
        [SerializeField] private float bounceForce = 10f;

        public void ApplyEffect(Ball ball, Collision2D collision)
        {
            if (ball == null || collision == null || collision.contactCount == 0) return;

            Rigidbody2D rb = ball.Rb;
            if (rb != null)
            {
                Vector2 normal = collision.GetContact(0).normal;
                rb.AddForce(normal * bounceForce, ForceMode2D.Impulse);
            }
        }
    }
}
