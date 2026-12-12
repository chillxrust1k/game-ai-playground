using UnityEngine;

namespace GameAI
{
    /// <summary>
    /// Result of a steering behaviour: linear acceleration (XZ plane)
    /// and angular acceleration in degrees per second squared.
    /// </summary>
    public struct SteeringOutput
    {
        public Vector3 linear;
        public float angular;

        public static SteeringOutput None => default;

        public bool IsZero(float epsilon) =>
            linear.sqrMagnitude <= epsilon * epsilon && Mathf.Abs(angular) <= epsilon;

        public static SteeringOutput operator +(SteeringOutput a, SteeringOutput b) =>
            new SteeringOutput { linear = a.linear + b.linear, angular = a.angular + b.angular };

        public static SteeringOutput operator *(SteeringOutput a, float k) =>
            new SteeringOutput { linear = a.linear * k, angular = a.angular * k };
    }
}
