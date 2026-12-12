using GameAI.Movement;
using UnityEngine;

namespace GameAI.Paths
{
    /// <summary>
    /// Follows a path by seeking a point that runs <see cref="pathOffset"/> metres ahead
    /// of the agent's projection on the path. On an open path it slows down at the end.
    /// </summary>
    public class PathFollower : Arrive
    {
        public Path path;
        public float pathOffset = 1.5f;

        public float CurrentParam { get; private set; }
        public bool Finished => path != null && !path.loop && CurrentParam >= path.Length - targetRadius;

        public void ResetProgress(float param = 0f) => CurrentParam = param;

        public override bool TryGetTargetPosition(out Vector3 position)
        {
            if (path == null || path.Points.Count == 0)
            {
                position = default;
                return false;
            }
            CurrentParam = path.GetParam(transform.position, CurrentParam, 1f, pathOffset + 4f);
            position = path.GetPosition(CurrentParam + pathOffset);
            return true;
        }

        public override SteeringOutput GetSteering()
        {
            if (path != null && path.loop)
            {
                // Never slow down on a loop: behave like plain Seek.
                var s = new SteeringOutput();
                if (!TryGetTargetPosition(out Vector3 p)) return s;
                Vector3 d = Flat(p - transform.position);
                if (d.sqrMagnitude > 1e-4f) s.linear = d.normalized * agent.maxAcceleration;
                return s;
            }
            return base.GetSteering();
        }
    }
}
