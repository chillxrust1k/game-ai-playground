using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>
    /// The opposite of Arrive: runs at full speed when the threat is inside
    /// <see cref="escapeRadius"/> and calms down towards <see cref="dangerRadius"/>.
    /// </summary>
    public class Leave : Flee
    {
        public float escapeRadius = 3f;
        public float dangerRadius = 8f;
        public float timeToTarget = 0.1f;

        public override SteeringOutput GetSteering()
        {
            var steering = new SteeringOutput();
            if (!TryGetThreatPosition(out Vector3 p)) return steering;

            Vector3 direction = Flat(transform.position - p);
            float distance = direction.magnitude;
            if (distance > dangerRadius) return steering;

            float targetSpeed = distance < escapeRadius
                ? agent.maxSpeed
                : agent.maxSpeed * (1f - (distance - escapeRadius) / (dangerRadius - escapeRadius));

            if (direction.sqrMagnitude < 1e-4f) direction = agent.Forward;
            Vector3 desiredVelocity = direction.normalized * targetSpeed;
            steering.linear = Vector3.ClampMagnitude(
                (desiredVelocity - agent.velocity) / timeToTarget, agent.maxAcceleration);
            return steering;
        }
    }
}
