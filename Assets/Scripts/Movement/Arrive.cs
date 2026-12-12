using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>Seek that slows down inside <see cref="slowRadius"/> and stops inside <see cref="targetRadius"/>.</summary>
    public class Arrive : Seek
    {
        public float targetRadius = 0.5f;
        public float slowRadius = 4f;
        [Tooltip("Ignore targets further than this. 0 = no limit")]
        public float maxDetectionRadius = 0f;
        public float timeToTarget = 0.1f;

        public override SteeringOutput GetSteering()
        {
            var steering = new SteeringOutput();
            if (!TryGetTargetPosition(out Vector3 p)) return steering;

            Vector3 direction = Flat(p - transform.position);
            float distance = direction.magnitude;

            if (distance < targetRadius) return steering;
            if (maxDetectionRadius > 0f && distance > maxDetectionRadius) return steering;

            float targetSpeed = distance > slowRadius
                ? agent.maxSpeed
                : agent.maxSpeed * distance / slowRadius;

            Vector3 desiredVelocity = direction.normalized * targetSpeed;
            steering.linear = Vector3.ClampMagnitude(
                (desiredVelocity - agent.velocity) / timeToTarget, agent.maxAcceleration);
            return steering;
        }
    }
}
