using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>Flee from the point where the threat is going to be.</summary>
    public class Evade : Flee
    {
        public float maxPrediction = 1f;

        public override bool TryGetThreatPosition(out Vector3 position)
        {
            if (target == null)
            {
                position = default;
                return false;
            }
            position = Prediction.Predict(transform.position, agent.velocity.magnitude, target, maxPrediction);
            return true;
        }
    }
}
