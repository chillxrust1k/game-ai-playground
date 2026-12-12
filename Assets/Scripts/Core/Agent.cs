using System.Collections.Generic;
using UnityEngine;

namespace GameAI
{
    /// <summary>
    /// Kinematic agent that moves on the XZ plane.
    /// Every frame it asks its enabled behaviours for steering in component order
    /// and uses the first non-zero result (priority arbitration).
    /// </summary>
    [DisallowMultipleComponent]
    public class Agent : MonoBehaviour
    {
        [Header("Limits")]
        public float maxSpeed = 5f;
        public float maxAcceleration = 10f;
        [Tooltip("Degrees per second")]
        public float maxRotation = 270f;
        [Tooltip("Degrees per second squared")]
        public float maxAngularAcceleration = 900f;

        [Header("Integration")]
        [Tooltip("Turn towards the velocity when no behaviour controls rotation")]
        public bool faceMovement = true;
        [Tooltip("Steering below this value counts as zero")]
        public float epsilon = 0.01f;

        [Header("State (read only)")]
        public float orientation;
        public float rotation;
        public Vector3 velocity;

        public AgentBehaviour ActiveBehaviour { get; private set; }
        public Vector3 Forward => AgentBehaviour.OrientationToVector(orientation);

        readonly List<AgentBehaviour> behaviours = new List<AgentBehaviour>();

        void Awake()
        {
            orientation = transform.eulerAngles.y;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            SteeringOutput steering = SelectSteering();

            // Linear
            if (steering.linear.sqrMagnitude > epsilon * epsilon)
            {
                velocity += steering.linear * dt;
            }
            else
            {
                // Nobody wants to move: brake instead of stopping instantly.
                velocity = Vector3.MoveTowards(velocity, Vector3.zero, maxAcceleration * dt);
            }
            velocity.y = 0f;
            velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

            // Angular
            if (Mathf.Abs(steering.angular) > epsilon)
            {
                rotation = Mathf.Clamp(rotation + steering.angular * dt, -maxRotation, maxRotation);
                orientation += rotation * dt;
            }
            else
            {
                rotation = 0f;
                if (faceMovement && velocity.sqrMagnitude > 0.01f)
                {
                    float heading = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;
                    orientation = Mathf.MoveTowardsAngle(orientation, heading, maxRotation * dt);
                }
            }
            orientation = Mathf.Repeat(orientation, 360f);

            transform.position += velocity * dt;
            transform.rotation = Quaternion.Euler(0f, orientation, 0f);
        }

        SteeringOutput SelectSteering()
        {
            GetComponents(behaviours);
            foreach (AgentBehaviour b in behaviours)
            {
                if (!b.enabled) continue;
                SteeringOutput s = b.GetSteering();
                if (!s.IsZero(epsilon))
                {
                    ActiveBehaviour = b;
                    return s;
                }
            }
            ActiveBehaviour = null;
            return SteeringOutput.None;
        }
    }
}
