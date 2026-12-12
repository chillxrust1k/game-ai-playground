using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>Rotates the agent to match the target orientation, slowing down near it.</summary>
    public class Align : AgentBehaviour
    {
        [Tooltip("Degrees. Stop rotating inside this angle")]
        public float targetRadius = 2f;
        [Tooltip("Degrees. Start slowing down inside this angle")]
        public float slowRadius = 30f;
        public float timeToTarget = 0.1f;

        public virtual bool TryGetTargetOrientation(out float degrees)
        {
            if (target == null)
            {
                degrees = 0f;
                return false;
            }
            degrees = target.TryGetComponent(out Agent other) ? other.orientation : target.transform.eulerAngles.y;
            return true;
        }

        public override SteeringOutput GetSteering()
        {
            var steering = new SteeringOutput();
            if (!TryGetTargetOrientation(out float targetOrientation)) return steering;

            float delta = MapToRange(targetOrientation - agent.orientation);
            float size = Mathf.Abs(delta);
            if (size < targetRadius) return steering;

            float targetRotation = size > slowRadius ? agent.maxRotation : agent.maxRotation * size / slowRadius;
            targetRotation *= Mathf.Sign(delta);

            steering.angular = (targetRotation - agent.rotation) / timeToTarget;
            steering.angular = Mathf.Clamp(steering.angular, -agent.maxAngularAcceleration, agent.maxAngularAcceleration);
            return steering;
        }
    }
}
