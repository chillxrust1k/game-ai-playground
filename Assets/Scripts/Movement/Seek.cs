using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>Accelerates at full power towards the target.</summary>
    public class Seek : AgentBehaviour
    {
        /// <summary>Point to move to. Derived behaviours override it (prediction, paths...).</summary>
        public virtual bool TryGetTargetPosition(out Vector3 position)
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
            if (!TryGetTargetPosition(out Vector3 p)) return steering;

            Vector3 direction = Flat(p - transform.position);
            if (direction.sqrMagnitude < 1e-4f) return steering;

            steering.linear = direction.normalized * agent.maxAcceleration;
            return steering;
        }
    }
}
