using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>Accelerates at full power away from the threat.</summary>
    public class Flee : AgentBehaviour
    {
        [Tooltip("Flee only when the threat is closer than this. 0 = always")]
        public float panicRadius = 0f;

        public virtual bool TryGetThreatPosition(out Vector3 position)
        {
            if (target == null)
            {
                position = default;
                return false;
            }
            position = target.transform.position;
            return true;
        }

        public override SteeringOutput GetSteering()
        {
            var steering = new SteeringOutput();
            if (!TryGetThreatPosition(out Vector3 p)) return steering;

            Vector3 away = Flat(transform.position - p);
            if (panicRadius > 0f && away.magnitude > panicRadius) return steering;
            if (away.sqrMagnitude < 1e-4f) away = agent.Forward;

            steering.linear = away.normalized * agent.maxAcceleration;
            return steering;
        }
    }
}
