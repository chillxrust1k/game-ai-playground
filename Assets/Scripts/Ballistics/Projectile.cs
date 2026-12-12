using System;
using UnityEngine;

namespace GameAI.Ballistics
{
    /// <summary>
    /// Projectile moved analytically: p(t) = p0 + v0*t + g*t^2/2.
    /// No rigidbody, so the flight matches the aiming maths exactly.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        public float lifetime = 6f;
        public float groundHeight = 0f;
        public Transform target;
        public float hitRadius = 0.8f;

        public event Action<Projectile, bool> Finished; // bool: hit

        Vector3 firePosition;
        Vector3 initialVelocity;
        float elapsed;
        bool launched;

        public void Launch(Vector3 position, Vector3 velocity)
        {
            firePosition = position;
            initialVelocity = velocity;
            elapsed = 0f;
            launched = true;
            transform.position = position;
        }

        void Update()
        {
            if (!launched) return;

            elapsed += Time.deltaTime;
            Vector3 g = Physics.gravity;
            transform.position = firePosition + initialVelocity * elapsed + 0.5f * elapsed * elapsed * g;

            Vector3 v = initialVelocity + g * elapsed;
            if (v.sqrMagnitude > 1e-4f) transform.rotation = Quaternion.LookRotation(v);

            if (target != null && (target.position - transform.position).magnitude < hitRadius)
            {
                End(true);
                return;
            }
            if (elapsed > lifetime || (v.y < 0f && transform.position.y < groundHeight)) End(false);
        }

        void End(bool hit)
        {
            launched = false;
            Finished?.Invoke(this, hit);
            Destroy(gameObject);
        }
    }
}
