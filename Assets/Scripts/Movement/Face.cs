using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>Align that turns the agent to look at a point.</summary>
    public class Face : Align
    {
        public virtual bool TryGetFacePosition(out Vector3 position)
        {
            if (target == null)
            {
                position = default;
                return false;
            }
            position = target.transform.position;
            return true;
        }

        public override bool TryGetTargetOrientation(out float degrees)
        {
            degrees = 0f;
            if (!TryGetFacePosition(out Vector3 p)) return false;

            Vector3 direction = Flat(p - transform.position);
            if (direction.sqrMagnitude < 1e-6f) return false;

            degrees = VectorToOrientation(direction);
            return true;
        }
    }
}
