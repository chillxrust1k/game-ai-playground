using UnityEngine;

namespace GameAI.Ballistics
{
    public static class BallisticAiming
    {
        /// <summary>
        /// Direction to launch a projectile with speed <paramref name="speed"/> from
        /// <paramref name="start"/> so that it lands at <paramref name="end"/> under gravity.
        /// Solves tan(a) = (v^2 ± sqrt(v^4 - g(g x^2 + 2 y v^2))) / (g x).
        /// Returns false if the point is out of range.
        /// </summary>
        public static bool TryGetLaunchDirection(Vector3 start, Vector3 end, float speed, bool highArc,
            out Vector3 direction, out float flightTime)
        {
            direction = Vector3.zero;
            flightTime = 0f;

            Vector3 delta = end - start;
            Vector3 horizontal = new Vector3(delta.x, 0f, delta.z);
            float x = horizontal.magnitude;
            float y = delta.y;
            float g = Physics.gravity.magnitude;
            float v2 = speed * speed;

            float root = v2 * v2 - g * (g * x * x + 2f * y * v2);
            if (root < 0f || x < 1e-4f) return false;

            float sqrt = Mathf.Sqrt(root);
            float angle = Mathf.Atan2(highArc ? v2 + sqrt : v2 - sqrt, g * x);

            direction = horizontal.normalized * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
            flightTime = x / (speed * Mathf.Cos(angle));
            return true;
        }

        /// <summary>
        /// Aims at a moving target: guesses the flight time, predicts where the target
        /// will be, re-aims and repeats. A few iterations are enough to converge.
        /// </summary>
        public static bool TryAimAtMovingTarget(Vector3 start, Vector3 targetPosition, Vector3 targetVelocity,
            float speed, bool highArc, out Vector3 direction, out Vector3 aimPoint, int iterations = 4)
        {
            aimPoint = targetPosition;
            direction = Vector3.zero;
            float time = Vector3.Distance(start, targetPosition) / speed;

            for (int i = 0; i < iterations; i++)
            {
                aimPoint = targetPosition + targetVelocity * time;
                if (!TryGetLaunchDirection(start, aimPoint, speed, highArc, out direction, out time))
                    return false;
            }
            return true;
        }
    }
}
