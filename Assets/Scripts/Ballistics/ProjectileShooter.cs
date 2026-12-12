using System;
using UnityEngine;

namespace GameAI.Ballistics
{
    /// <summary>Turret that leads a moving target and fires along a ballistic arc.</summary>
    public class ProjectileShooter : MonoBehaviour
    {
        public GameObject projectilePrefab;
        public Transform target;
        public float speed = 18f;
        public bool highArc;
        public bool autoFire = true;
        public float fireInterval = 1.2f;
        public bool leadTarget = true;

        public Vector3 LastAimPoint { get; private set; }
        public int Shots { get; private set; }
        public int Hits { get; private set; }

        /// <summary>Optional: creates the projectile object instead of instantiating the prefab.</summary>
        public Func<GameObject> projectileFactory;

        float cooldown;

        void Update()
        {
            cooldown -= Time.deltaTime;
            if (autoFire && cooldown <= 0f) Fire();
        }

        public bool Fire()
        {
            if (target == null) return false;
            cooldown = fireInterval;

            Vector3 targetVelocity = leadTarget ? Kinematics.VelocityOf(target.gameObject) : Vector3.zero;
            if (!BallisticAiming.TryAimAtMovingTarget(transform.position, target.position, targetVelocity,
                    speed, highArc, out Vector3 direction, out Vector3 aimPoint))
                return false;

            LastAimPoint = aimPoint;

            GameObject go = projectileFactory != null ? projectileFactory() : Instantiate(projectilePrefab);
            if (!go.TryGetComponent(out Projectile p)) p = go.AddComponent<Projectile>();
            p.target = target;
            p.Finished += (_, hit) => { if (hit) Hits++; };
            p.Launch(transform.position, direction * speed);
            Shots++;
            return true;
        }

        public void ResetStats() => Shots = Hits = 0;
    }
}
