using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>Seek towards the point where the target will be, not where it is now.</summary>
    public class Pursue : Seek
    {
        [Tooltip("Maximum look-ahead time, seconds")]
        public float maxPrediction = 1.5f;

        public Vector3 PredictedPosition { get; private set; }

        public override bool TryGetTargetPosition(out Vector3 position)
        {
            if (target == null)
            {
                position = default;
                return false;
            }
            PredictedPosition = position = Prediction.Predict(transform.position, agent.velocity.magnitude,
                target, maxPrediction);
            return true;
        }
    }

    public static class Prediction
    {
        /// <summary>
        /// Look-ahead time is distance / own speed, capped by <paramref name="maxPrediction"/>,
        /// then the target is extrapolated with its current velocity.
        /// </summary>
        public static Vector3 Predict(Vector3 self, float speed, GameObject target, float maxPrediction)
        {
            Vector3 targetPos = target.transform.position;
            float distance = (targetPos - self).magnitude;
            float t = speed <= distance / maxPrediction ? maxPrediction : distance / speed;
            return targetPos + Kinematics.VelocityOf(target) * t;
        }
    }
}
